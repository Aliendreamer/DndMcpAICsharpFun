using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>What a user hands over to keep an encounter (the panel's built encounter plus how it was asked for).</summary>
public sealed record EncounterDraft(
    string Name,
    DndVersion Edition,
    IReadOnlyList<EncounterMonster> Monsters,
    Difficulty Target,
    Difficulty Rated,
    int TotalXp,
    int AdjustedXp,
    string? Environment,
    string? Theme,
    IReadOnlyList<int> PartyLevels,
    IReadOnlyList<long>? PartyHeroIds = null,
    EncounterReward? Reward = null);

/// <summary>A campaign an encounter is used in.</summary>
public sealed record EncounterUse(long CampaignId, string CampaignName);

/// <summary>A campaign the user can add encounters to (Owner or Co-DM, not archived).</summary>
public sealed record CampaignChoice(long Id, string Name);

/// <summary>One page of saved encounters and how many match in all.</summary>
public sealed record EncounterPage(IReadOnlyList<SavedEncounterView> Items, int Total);

/// <summary>One saved encounter as the library shows it, with the campaigns the reader can see it used in.</summary>
public sealed record SavedEncounterView(
    long Id,
    string Name,
    DndVersion Edition,
    IReadOnlyList<EncounterMonster> Monsters,
    Difficulty Target,
    Difficulty Rated,
    int TotalXp,
    int AdjustedXp,
    string? Environment,
    string? Theme,
    IReadOnlyList<int> PartyLevels,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    IReadOnlyList<EncounterUse> UsedIn,
    IReadOnlyList<long>? PartyHeroIds = null,
    EncounterReward? Reward = null);

/// <summary>One encounter kept in a campaign. <see cref="SourceEncounterId"/> is null when the source was deleted.</summary>
public sealed record CampaignEncounterView(
    long Id,
    long CampaignId,
    long? SourceEncounterId,
    string? SourceName,
    string Name,
    DndVersion Edition,
    IReadOnlyList<EncounterMonster> Monsters,
    Difficulty Target,
    Difficulty Rated,
    int TotalXp,
    int AdjustedXp,
    string? Environment,
    string? Theme,
    IReadOnlyList<int> PartyLevels,
    string? AddedBy,
    DateTime AddedAt,
    bool Defeated = false,
    EncounterReward? Reward = null,
    DateTime? RewardGivenAt = null,
    bool Fighting = false);

/// <summary>The outcome of a change: <see cref="Error"/> is null on success (<see cref="Id"/> is the row), else the refusal message.</summary>
public sealed record EncounterResult(long? Id, string? Error);

/// <summary>
/// The user's saved encounters and the copies kept in campaigns. Row-level security decides who reads and writes (a
/// user's own encounters; a campaign's copies for its Owner and Co-DMs while it is live); a refusal reads as a message,
/// never as an error. A change to what a campaign shows is announced after it commits.
/// </summary>
public sealed class EncounterLibraryRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    public const int MaxEncountersPerUser = 200;
    public const int MaxMonsterLines = 30;
    public const int MaxCountPerLine = 100;
    public const int MaxPerCampaign = 100;
    public const int MaxNameLength = 80;
    public const int MaxPartySize = 10;

    public const string NameRequired = "Give the encounter a name.";
    public const string NameTooLong = "An encounter name is at most 80 characters.";
    public const string NameTaken = "You already have an encounter with that name.";
    public const string TooManyEncounters = "You can keep at most 200 encounters.";
    public const string TooManyLines = "An encounter can hold at most 30 different monsters.";
    public const string NoMonsters = "An encounter needs at least one monster.";
    public const string BadMonster = "A monster line needs a name and a count from 1 to 100.";
    public const string BadParty = "The party needs 1 to 10 heroes of level 1 to 20.";
    public const string NotFound = "That encounter does not exist.";
    public const string NotAllowed = "You cannot change that.";
    public const string CampaignNotAllowed = "Only a campaign's Owner or Co-DM can use an encounter there, and not in an archived campaign.";
    public const string TooManyInCampaign = "A campaign can keep at most 100 encounters.";

    public const string RewardGiven = "That reward has already been given.";
    public const string RewardInFight = "A fight of this encounter is running.";

    private static EncounterResult Fail(string error) => new(null, error);

    // ---- the user's library ----

    /// <summary>The page size the library and pickers use.</summary>
    public const int PageSize = 20;

    /// <summary>
    /// One page of the user's encounters, newest change first, optionally those whose name or theme contains the search
    /// text (case ignored; % and _ are plain characters) and those made for one environment. Only this page's encounters get their "used in" campaigns, in one query.
    /// A page past the end is empty; <see cref="EncounterPage.Total"/> counts every match.
    /// </summary>
    public async Task<EncounterPage> ListPageAsync(
        long userId, string? search, int page, int pageSize, CancellationToken ct, string? environment = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        await using var db = await dbf.CreateDbContextAsync(ct);
        var query = db.SavedEncounters.AsNoTracking().Where(e => e.UserId == userId);
        var filter = search?.Trim();
        if (!string.IsNullOrEmpty(filter))
        {
            var pattern = "%" + filter.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
            query = query.Where(e => EF.Functions.ILike(e.Name, pattern, "\\")
                || (e.Theme != null && EF.Functions.ILike(e.Theme, pattern, "\\")));
        }

        if (!string.IsNullOrWhiteSpace(environment))
        {
            var place = environment.Trim().ToLowerInvariant();
            query = query.Where(e => e.Environment != null && e.Environment.ToLower() == place);
        }

        var total = await query.CountAsync(ct);
        var rows = await query.OrderByDescending(e => e.UpdatedAt).ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var ids = rows.Select(r => r.Id).ToList();
        var uses = ids.Count == 0
            ? []
            : await (from ce in db.CampaignEncounters.AsNoTracking()
                     join c in db.Campaigns.AsNoTracking() on ce.CampaignId equals c.Id
                     where ce.SourceEncounterId != null && ids.Contains(ce.SourceEncounterId.Value)
                     select new { Source = ce.SourceEncounterId!.Value, CampaignId = c.Id, c.Name }).ToListAsync(ct);
        var items = rows.Select(r => new SavedEncounterView(
            r.Id, r.Name, r.Edition, r.Monsters, r.Target,
            ListedRating.Of(r.Edition, r.Rated, r.PartyLevels, r.TotalXp, r.Monsters), r.TotalXp, r.AdjustedXp, r.Environment, r.Theme,
            r.PartyLevels, r.CreatedAt, r.UpdatedAt,
            uses.Where(u => u.Source == r.Id).GroupBy(u => u.CampaignId)
                .Select(g => new EncounterUse(g.Key, g.First().Name)).OrderBy(u => u.CampaignName, StringComparer.OrdinalIgnoreCase).ToList(),
            r.PartyHeroIds, r.Reward)).ToList();
        return new EncounterPage(items, total);
    }

    public async Task<EncounterResult> SaveAsync(long userId, EncounterDraft draft, CancellationToken ct)
    {
        var (trimmed, invalid) = Check(draft);
        if (invalid is not null) return Fail(invalid);
        string? error = null;
        return await SettleAsync(_write.RunInTransactionAsync(
            async db =>
            {
                // One saver per user at a time, so the count below cannot be raced past the limit.
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7001, {(int)userId})", ct);
                var names = await db.SavedEncounters.Where(e => e.UserId == userId).Select(e => e.Name).ToListAsync(ct);
                if (names.Count >= MaxEncountersPerUser) return Stop<Stored>(out error, TooManyEncounters);
                if (names.Any(n => string.Equals(n, trimmed, StringComparison.OrdinalIgnoreCase))) return Stop<Stored>(out error, NameTaken);

                var now = time.GetUtcNow().UtcDateTime;
                var row = new SavedEncounter { UserId = userId, CreatedAt = now, UpdatedAt = now };
                Fill(row, draft, trimmed);
                db.SavedEncounters.Add(row);
                await db.SaveChangesAsync(ct);
                return Change.Done(new Stored(row.Id, [])); // a new encounter is in no campaign yet
            },
            TellUsers, ct), () => error);
    }

    /// <summary>Replaces an encounter's name, monsters and rating. The copies kept in campaigns do not change.</summary>
    public async Task<EncounterResult> UpdateAsync(long encounterId, EncounterDraft draft, CancellationToken ct)
    {
        var (trimmed, invalid) = Check(draft);
        if (invalid is not null) return Fail(invalid);
        string? error = null;
        return await SettleAsync(_write.RunAsync(
            async db =>
            {
                var row = await db.SavedEncounters.FirstOrDefaultAsync(e => e.Id == encounterId, ct);
                if (row is null) return Stop<Stored>(out error, NotFound);
                var taken = await db.SavedEncounters.AnyAsync(
                    e => e.UserId == row.UserId && e.Id != encounterId && e.Name.ToLower() == trimmed.ToLower(), ct);
                if (taken) return Stop<Stored>(out error, NameTaken);
                Fill(row, draft, trimmed);
                row.UpdatedAt = time.GetUtcNow().UtcDateTime;
                await db.SaveChangesAsync(ct);
                return Change.Done(new Stored(encounterId, await UsingCampaignsAsync(db, encounterId, ct)));
            },
            TellUsers, ct), () => error);
    }

    public async Task<EncounterResult> RenameAsync(long encounterId, string name, CancellationToken ct)
    {
        var (trimmed, invalid) = CheckName(name);
        if (invalid is not null) return Fail(invalid);
        string? error = null;
        return await SettleAsync(_write.RunAsync(
            async db =>
            {
                var owner = await db.SavedEncounters.AsNoTracking().Where(e => e.Id == encounterId)
                    .Select(e => (long?)e.UserId).FirstOrDefaultAsync(ct);
                if (owner is null) return Stop<Stored>(out error, NotFound);
                var taken = await db.SavedEncounters.AnyAsync(
                    e => e.UserId == owner && e.Id != encounterId && e.Name.ToLower() == trimmed.ToLower(), ct);
                if (taken) return Stop<Stored>(out error, NameTaken);
                var now = time.GetUtcNow().UtcDateTime;
                var n = await db.SavedEncounters.Where(e => e.Id == encounterId)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.Name, trimmed).SetProperty(e => e.UpdatedAt, now), ct);
                var campaigns = n == 0 ? [] : await UsingCampaignsAsync(db, encounterId, ct);
                return Change.Rows(n, new Stored(encounterId, campaigns));
            },
            TellUsers, ct), () => error);
    }

    /// <summary>Deletes an encounter. The copies kept in campaigns stay; their link to it is cleared.</summary>
    public Task<EncounterResult> DeleteAsync(long encounterId, CancellationToken ct)
    {
        string? error = null;
        return SettleAsync(_write.RunAsync(
            async db =>
            {
                var campaigns = await UsingCampaignsAsync(db, encounterId, ct);
                var n = await db.SavedEncounters.Where(e => e.Id == encounterId).ExecuteDeleteAsync(ct);
                return n == 0 ? Stop<Stored>(out error, NotFound) : Change.Done(new Stored(encounterId, campaigns));
            },
            TellUsers, ct), () => error);
    }

    /// <summary>The campaigns the user may add encounters to: Owner or Co-DM, not archived.</summary>
    public async Task<IReadOnlyList<CampaignChoice>> DmCampaignsAsync(long userId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await (from m in db.CampaignMembers.AsNoTracking()
                      join c in db.Campaigns.AsNoTracking() on m.CampaignId equals c.Id
                      where m.UserId == userId && m.Status == MembershipStatus.Accepted
                            && (m.Role == CampaignRole.Owner || m.Role == CampaignRole.CoDm) && c.ArchivedAt == null
                      orderby c.Name
                      select new CampaignChoice(c.Id, c.Name)).ToListAsync(ct);
    }

    // ---- the copies kept in a campaign ----

    /// <summary>Copies one of the user's encounters into a campaign they run. The copy never follows the source.</summary>
    public async Task<EncounterResult> UseInCampaignAsync(long userId, long encounterId, long campaignId, CancellationToken ct)
    {
        string? error = null;
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                var source = await db.SavedEncounters.AsNoTracking().FirstOrDefaultAsync(e => e.Id == encounterId && e.UserId == userId, ct);
                if (source is null) return Stop<long>(out error, NotFound);
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7002, {(int)campaignId})", ct);
                var count = await db.CampaignEncounters.CountAsync(c => c.CampaignId == campaignId, ct);
                if (count >= MaxPerCampaign) return Stop<long>(out error, TooManyInCampaign);

                var copy = new CampaignEncounter
                {
                    CampaignId = campaignId,
                    SourceEncounterId = source.Id,
                    AddedByUserId = userId,
                    Name = source.Name,
                    Edition = source.Edition,
                    Monsters = [.. source.Monsters],
                    Target = source.Target,
                    Rated = source.Rated,
                    TotalXp = source.TotalXp,
                    AdjustedXp = source.AdjustedXp,
                    Environment = source.Environment,
                    Theme = source.Theme,
                    PartyLevels = [.. source.PartyLevels],
                    Reward = source.Reward,
                    AddedAt = time.GetUtcNow().UtcDateTime,
                };
                db.CampaignEncounters.Add(copy);
                await db.SaveChangesAsync(ct);
                return Change.Done(copy.Id);
            },
            copyId => [LiveSignal.Campaign(campaignId, CampaignPart.Encounters, copyId)],
            ct);
        return CampaignCopy(result, error);
    }

    /// <summary>The encounters kept in a campaign, newest first; empty for anyone but its Owner and Co-DMs.</summary>
    public async Task<IReadOnlyList<CampaignEncounterView>> ListForCampaignAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var rows = await db.CampaignEncounters.AsNoTracking().Where(c => c.CampaignId == campaignId)
            .OrderByDescending(c => c.AddedAt).ThenByDescending(c => c.Id).ToListAsync(ct);
        if (rows.Count == 0) return [];
        var sourceIds = rows.Where(r => r.SourceEncounterId != null).Select(r => r.SourceEncounterId!.Value).Distinct().ToList();
        // Row-level security shows the source only to its owner; anyone else reads the copy's own name.
        var sourceNames = sourceIds.Count == 0
            ? []
            : await db.SavedEncounters.AsNoTracking().Where(e => sourceIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => e.Name, ct);
        var adderIds = rows.Where(r => r.AddedByUserId != null).Select(r => r.AddedByUserId!.Value).Distinct().ToList();
        var adders = adderIds.Count == 0
            ? []
            : await db.Users.AsNoTracking().Where(u => adderIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.Username, ct);
        var defeated = (await db.Combats.AsNoTracking()
            .Where(c => c.CampaignId == campaignId && c.Status == CombatStatus.Ended && c.Defeated && c.CampaignEncounterId != null)
            .Select(c => c.CampaignEncounterId!.Value).ToListAsync(ct)).ToHashSet();
        var fighting = (await db.Combats.AsNoTracking()
            .Where(c => c.CampaignId == campaignId && c.Status == CombatStatus.Active && c.CampaignEncounterId != null)
            .Select(c => c.CampaignEncounterId!.Value).ToListAsync(ct)).ToHashSet();
        return rows.Select(r => new CampaignEncounterView(
            r.Id, r.CampaignId, r.SourceEncounterId,
            r.SourceEncounterId is { } s ? sourceNames.GetValueOrDefault(s) ?? r.Name : null,
            r.Name, r.Edition, r.Monsters, r.Target,
            ListedRating.Of(r.Edition, r.Rated, r.PartyLevels, r.TotalXp, r.Monsters), r.TotalXp, r.AdjustedXp, r.Environment,
            r.Theme, r.PartyLevels,
            r.AddedByUserId is { } a ? adders.GetValueOrDefault(a) : null, r.AddedAt, defeated.Contains(r.Id),
            r.Reward, r.RewardGivenAt, fighting.Contains(r.Id))).ToList();
    }

    /// <summary>Removes a copy from its campaign (the source encounter is not touched).</summary>
    public async Task<EncounterResult> RemoveFromCampaignAsync(long campaignEncounterId, CancellationToken ct)
    {
        long campaignId = 0;
        string? error = null;
        var result = await _write.RunAsync(
            async db =>
            {
                var found = await db.CampaignEncounters.AsNoTracking().Where(c => c.Id == campaignEncounterId)
                    .Select(c => (long?)c.CampaignId).FirstOrDefaultAsync(ct);
                if (found is null) return Stop<long>(out error, NotFound);
                campaignId = found.Value;
                return Change.Rows(
                    await db.CampaignEncounters.Where(c => c.Id == campaignEncounterId).ExecuteDeleteAsync(ct),
                    campaignEncounterId);
            },
            copyId => [LiveSignal.Campaign(campaignId, CampaignPart.Encounters, copyId)],
            ct);
        return CampaignCopy(result, error);
    }

    /// <summary>Makes a defeated encounter "not used" again.</summary>
    public async Task<EncounterResult> SetNotUsedAsync(long campaignEncounterId, CancellationToken ct)
    {
        long campaignId = 0;
        var changed = 0;
        string? error = null;
        var result = await _write.RunAsync(
            async db =>
            {
                var found = await (from e in db.CampaignEncounters.AsNoTracking()
                                   join c in db.Campaigns.AsNoTracking() on e.CampaignId equals c.Id
                                   where e.Id == campaignEncounterId
                                   select new { e.CampaignId, c.ArchivedAt }).FirstOrDefaultAsync(ct);
                if (found is null) return Stop<long>(out error, NotFound);
                // Row-level security would only match nothing, which reads like an encounter that was not defeated.
                if (found.ArchivedAt is not null) return Stop<long>(out error, CampaignNotAllowed);
                campaignId = found.CampaignId;
                changed = await db.Combats
                    .Where(c => c.CampaignId == campaignId && c.CampaignEncounterId == campaignEncounterId
                                && c.Status == CombatStatus.Ended && c.Defeated)
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.Defeated, false), ct);
                return Change.Done(campaignEncounterId); // already "not used" is fine too
            },
            // Without an id: the message reaches players, who know nothing of encounters.
            _ => changed > 0 ? [LiveSignal.Campaign(campaignId, CampaignPart.Encounters)] : [],
            ct);
        return CampaignCopy(result, error);
    }

    /// <summary>
    /// Changes a copy's reward, which only the checked database function can: the Owner or a Co-DM of a live campaign,
    /// while it is not given and no fight of it runs.
    /// </summary>
    public async Task<EncounterResult> SetCampaignRewardAsync(
        long campaignEncounterId, EncounterReward reward, CancellationToken ct)
    {
        if (TreasureRules.Check(reward) is { } invalid) return Fail(invalid);
        long campaignId = 0;
        string? error = null;
        var result = await _write.RunAsync(
            async db =>
            {
                var found = await db.CampaignEncounters.AsNoTracking().Where(c => c.Id == campaignEncounterId)
                    .Select(c => (long?)c.CampaignId).FirstOrDefaultAsync(ct);
                if (found is null) return Stop<long>(out error, NotFound);
                campaignId = found.Value;
                var json = RewardJson.Write(reward);
                var answer = Enum.Parse<RewardAnswer>(await db.Database
                    .SqlQuery<string>($"SELECT app_encounter_reward_set({campaignEncounterId}, {json}::jsonb) AS \"Value\"")
                    .SingleAsync(ct));
                return answer switch
                {
                    RewardAnswer.Done => Change.Done(campaignEncounterId),
                    RewardAnswer.Given => Stop<long>(out error, RewardGiven),
                    RewardAnswer.InFight => Stop<long>(out error, RewardInFight),
                    _ => Stop<long>(out error, CampaignNotAllowed),
                };
            },
            copyId => [LiveSignal.Campaign(campaignId, CampaignPart.Encounters, copyId)],
            ct);
        return CampaignCopy(result, error);
    }

    // ---- helpers ----

    private static (string Name, string? Error) CheckName(string? name)
    {
        var trimmed = (name ?? "").Trim();
        if (trimmed.Length == 0) return ("", NameRequired);
        return trimmed.Length > MaxNameLength ? (trimmed, NameTooLong) : (trimmed, null);
    }

    private static (string Name, string? Error) Check(EncounterDraft d)
    {
        var (name, error) = CheckName(d.Name);
        if (error is not null) return (name, error);
        if (d.Monsters.Count == 0) return (name, NoMonsters);
        if (d.Monsters.Count > MaxMonsterLines) return (name, TooManyLines);
        if (d.Monsters.Any(m => string.IsNullOrWhiteSpace(m.Id) || string.IsNullOrWhiteSpace(m.Name) || m.Count is < 1 or > MaxCountPerLine))
            return (name, BadMonster);
        if (d.PartyLevels.Count is < 1 or > MaxPartySize || d.PartyLevels.Any(l => l is < 1 or > 20)) return (name, BadParty);
        if (d.Reward is { } reward && TreasureRules.Check(reward) is { } wrong) return (name, wrong);
        return (name, null);
    }

    private static void Fill(SavedEncounter row, EncounterDraft d, string name)
    {
        row.Name = name;
        row.Edition = d.Edition;
        row.Monsters = [.. d.Monsters];
        row.Target = d.Target;
        row.Rated = d.Rated;
        row.TotalXp = d.TotalXp;
        row.AdjustedXp = d.AdjustedXp;
        row.Environment = Clip(d.Environment, 32);
        row.Theme = Clip(d.Theme, 200);
        row.PartyLevels = [.. d.PartyLevels];
        row.PartyHeroIds = [.. (d.PartyHeroIds ?? []).Distinct().Take(MaxPartySize)];
        // A draft without one (no treasure tables on file) keeps what is stored.
        if (d.Reward is not null) row.Reward = d.Reward;
    }

    private static string? Clip(string? text, int max)
    {
        var t = text?.Trim();
        if (string.IsNullOrEmpty(t)) return null;
        return t.Length > max ? t[..max] : t;
    }

    /// <summary>The campaigns holding a copy of the encounter that this reader can see (to tell their pages).</summary>
    private static async Task<IReadOnlyList<long>> UsingCampaignsAsync(AppDbContext db, long encounterId, CancellationToken ct) =>
        await db.CampaignEncounters.AsNoTracking().Where(c => c.SourceEncounterId == encounterId)
            .Select(c => c.CampaignId).Distinct().ToListAsync(ct);

    /// <summary>A saved library write: the encounter, and the campaigns whose pages show it.</summary>
    private sealed record Stored(long Id, IReadOnlyList<long> Campaigns);

    private static IReadOnlyList<LiveSignal> TellUsers(Stored stored) =>
        [.. stored.Campaigns.Select(id => LiveSignal.Campaign(id, CampaignPart.Encounters))];

    /// <summary>Ends a change that writes nothing, keeping <paramref name="message"/> to say why.</summary>
    private static Change<T> Stop<T>(out string? error, string message)
    {
        error = message;
        return Change.Nothing<T>();
    }

    /// <summary>A library write as the pages read it. <paramref name="error"/> is read after the write ended.</summary>
    private static async Task<EncounterResult> SettleAsync(Task<WriteResult<Stored>> write, Func<string?> error) =>
        await write switch
        {
            Saved<Stored> saved => new EncounterResult(saved.Value.Id, null),
            NothingToChange => Fail(error()!),
            Conflict => Fail(NameTaken),
            _ => Fail(NotAllowed),
        };

    /// <summary>A write to a campaign's copies: any refusal means the user may not use encounters there.</summary>
    private static EncounterResult CampaignCopy(WriteResult<long> result, string? error) => result switch
    {
        Saved<long> saved => new EncounterResult(saved.Value, null),
        NothingToChange => Fail(error!),
        _ => Fail(CampaignNotAllowed),
    };
}