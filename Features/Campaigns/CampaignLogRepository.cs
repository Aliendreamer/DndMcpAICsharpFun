using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>
/// The campaign's shared log of dice rolls and encounter resolutions, behind the access gate: every entry is inserted
/// as the caller, hidden entries are read only by Owner, Co-DM and admin, and reveal/delete are Owner and Co-DM only.
/// </summary>
public sealed class CampaignLogRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null,
    DbSessionContext? session = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>The fixed system-mode reason for the table actor's roll writes.</summary>
    private const string TableRollReason = "table roll";

    // ---- table rolls: written by the table actor for no user, in quiet system mode; the actor checked the role ----

    /// <summary>Adds a table roll's final result as a <c>Roll</c> entry written for <paramref name="userId"/>, revealed
    /// unless <paramref name="hidden"/>; for the table actor only (system mode). Does not announce: the actor does, after
    /// this commits.</summary>
    public async Task<long> AddTableRollAsync(
        long campaignId, long userId, PoolResult result, RollLogPayload payload, string label, bool hidden = false)
    {
        using var _ = SystemMode();
        await using var db = await dbf.CreateDbContextAsync();
        var entry = new CampaignLogEntry
        {
            CampaignId = campaignId,
            UserId = userId,
            Kind = CampaignLogKind.Roll,
            Label = label,
            Hidden = hidden,
            CreatedAt = time.GetUtcNow().UtcDateTime,
            PayloadJson = JsonSerializer.Serialize(PayloadWithResult(payload, result, rerolled: false)),
        };
        db.CampaignLogEntries.Add(entry);
        await db.SaveChangesAsync();
        return entry.Id;
    }

    /// <summary>Replaces a table roll's result with a reroll's and marks it rerolled; only a <c>Roll</c> entry of that campaign
    /// changes. For the table actor only (system mode); does not announce.</summary>
    public async Task<bool> UpdateTableRollAsync(long entryId, long campaignId, PoolResult result, RollLogPayload payload)
    {
        using var _ = SystemMode();
        await using var db = await dbf.CreateDbContextAsync();
        var json = JsonSerializer.Serialize(PayloadWithResult(payload, result, rerolled: true));
        var changed = await db.CampaignLogEntries
            .Where(x => x.Id == entryId && x.CampaignId == campaignId && x.Kind == CampaignLogKind.Roll)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.PayloadJson, json));
        return changed > 0;
    }

    /// <summary>The campaign's latest rolls, newest first, as the caller (row-level security applies); empty without access.</summary>
    public async Task<IReadOnlyList<CampaignLogEntry>> GetRollsAsync(long campaignId, long userId, int take = 50)
    {
        if (await access.ForAsync(campaignId, userId) is not { CanSee: true } info) return [];
        var canSeeHidden = CampaignPermissions.CanReadLogEntry(info.Viewer, hidden: true);
        await using var db = await dbf.CreateDbContextAsync();
        return await db.CampaignLogEntries.AsNoTracking()
            .Where(x => x.CampaignId == campaignId && x.Kind == CampaignLogKind.Roll && (canSeeHidden || !x.Hidden))
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>The names of who a <c>Day</c> entry can name, by user id; empty for someone who is not a member.</summary>
    public async Task<IReadOnlyDictionary<long, string>> NamesAsync(long campaignId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await NamesAsync(db, campaignId, CancellationToken.None);
    }

    /// <summary>From the database function of the sessions: it gives names to members and admins only, so a watcher of
    /// a public campaign gets none.</summary>
    internal static async Task<IReadOnlyDictionary<long, string>> NamesAsync(
        AppDbContext db, long campaignId, CancellationToken ct) =>
        await db.Database
            .SqlQuery<MemberName>($"""SELECT user_id AS "UserId", name AS "Name" FROM app_session_people({campaignId})""")
            .ToDictionaryAsync(p => p.UserId, p => p.Name, ct);

    private sealed record MemberName(long UserId, string Name);

    private IDisposable SystemMode() =>
        (session ?? throw new InvalidOperationException(
            $"{nameof(CampaignLogRepository)} needs a {nameof(DbSessionContext)} for table rolls"))
        .EnterSystemMode(TableRollReason, quiet: true);

    /// <summary>The payload with the dice, bonus and total of <paramref name="result"/>, and the old fields filled so
    /// readers that know only those keep working.</summary>
    public static RollLogPayload PayloadWithResult(RollLogPayload payload, PoolResult result, bool rerolled)
    {
        var conditions = ConditionRules.RollText(
            payload.AdvantageFrom, payload.DisadvantageFrom, payload.FailsFrom, payload.ConditionsUnknown,
            payload.HeavyLoad, payload.AdvantageFromBoons);
        // An automatic failure: no dice, so no total either.
        if (payload.FailsFrom is { Count: > 0 })
            return payload with
            {
                Expression = string.Empty,
                Breakdown = conditions,
                Total = 0,
                Dice = [],
                Kept = [],
                Pool = [],
                Bonus = null,
                BonusUnknown = false,
                Rerolled = rerolled,
                Buffs = null,
            };

        // The pool's bonus holds exhaustion's penalty; the roll shows the hero's own bonus and names the penalty.
        var own = result.Bonus + payload.ExhaustionPenalty;
        var bonus = own switch { 0 => string.Empty, > 0 => $"+{own}", _ => own.ToString() };
        var parts = result.Pool.Counts
            .OrderBy(c => c.Key != DicePool.D20).ThenBy(c => c.Key)
            .Select(c => c.Value == 1 ? $"d{c.Key}" : $"{c.Value}d{c.Key}");
        var expression = string.Join("+", parts) + bonus;
        var faces = string.Join(",", result.Dice.Select(d => d.Kept ? d.Face.ToString() : $"({d.Face})"));
        var exhaustion = payload.Exhaustion is { } level
            ? $", {ExhaustionRules.RollText(level, payload.ExhaustionPenalty, payload.AdvantageCancelled)}"
            : string.Empty;
        var named = conditions.Length == 0 ? string.Empty : $", {conditions}";
        return payload with
        {
            Expression = expression,
            Breakdown = $"{expression} → [{faces}]{bonus}{BuffText(result)} = {result.Total}{exhaustion}{named}",
            Total = result.Total,
            Dice = result.Dice.Select(d => d.Face).ToList(),
            Kept = result.Dice.Where(d => d.Kept).Select(d => d.Face).ToList(),
            Mode = result.Pool.Mode.ToString(),
            Pool = result.Dice.Select(d => new RolledDieLog(d.Size, d.Face, d.Kept)).ToList(),
            Bonus = own,
            Rerolled = rerolled,
            Buffs = result.Buffs?.Select(b => new BuffDieLog(b.Buff, b.Face)).ToList(),
        };
    }

    private static string BuffText(PoolResult result) =>
        result.Buffs is { Count: > 0 } buffs ? string.Concat(buffs.Select(b => $" + {RollBuffs.Text(b.Buff, b.Face)}")) : string.Empty;

    public async Task<long> AddEncounterAsync(long userId, long campaignId, EncounterLogPayload payload, string? label, bool hidden)
    {
        return await AddAsync(userId, campaignId, CampaignLogKind.Encounter, JsonSerializer.Serialize(payload), label, hidden);
    }

    public async Task<long> AddCombatAsync(long userId, long campaignId, CombatLogPayload payload, string? label)
    {
        return await AddAsync(userId, campaignId, CampaignLogKind.Combat, JsonSerializer.Serialize(payload), label, hidden: false);
    }

    /// <summary>The campaign's log, newest first, whoever wrote it: what the caller's role may read (row-level security hides
    /// the hidden entries from Players, Viewers and watchers); empty when the caller has no role in the campaign.</summary>
    public async Task<List<CampaignLogEntry>> GetByCampaignAsync(long campaignId, long userId, int? take = null)
    {
        if (await access.ForAsync(campaignId, userId) is not { CanSee: true } info) return [];
        if (!CampaignPermissions.CanReadLogEntry(info.Viewer, hidden: false)) return [];
        // Hidden rows are left out by the query, so a page of N is N entries the caller may see.
        var canSeeHidden = CampaignPermissions.CanReadLogEntry(info.Viewer, hidden: true);
        await using var db = await dbf.CreateDbContextAsync();
        IQueryable<CampaignLogEntry> entries = db.CampaignLogEntries.AsNoTracking()
            .Where(x => x.CampaignId == campaignId && (canSeeHidden || !x.Hidden
                || db.HeroesOfAnyGame.Any(h => h.Id == x.ForHeroId && h.UserId == userId && h.CampaignId == campaignId)))
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id);
        if (take is { } count) entries = entries.Take(count);
        return await entries.ToListAsync();
    }

    /// <summary>Reveals a hidden entry; Owner and Co-DM of a live campaign only (others change nothing). The entry of a secret
    /// gift opens the item on its hero's sheet in the same transaction, so it can be refused: by a running fight.</summary>
    public async Task<GiftResult> RevealAsync(long id, long campaignId, long userId)
    {
        if (!await CanChangeAsync(campaignId, userId)) return GiftResult.NotAllowed;
        await using var db = await dbf.CreateDbContextAsync();
        // A secret gift whose hero is still in the campaign; a hero who left has no line here to open.
        var secret = await db.CampaignLogEntries.AsNoTracking()
            .Where(x => x.Id == id && x.CampaignId == campaignId
                        && (x.Kind == CampaignLogKind.Gift || x.Kind == CampaignLogKind.HandOver)
                        && db.HeroesOfAnyGame.Any(h => h.Id == x.ForHeroId && h.CampaignId == campaignId))
            .Select(x => new { HeroId = x.ForHeroId!.Value, x.Kind, x.PayloadJson })
            .FirstOrDefaultAsync();
        if (secret is not null)
        {
            // Only an item is ever hidden: a hand-over of coins has no hero to open it for.
            var item = secret.Kind == CampaignLogKind.Gift
                ? JsonSerializer.Deserialize<GiftLogPayload>(secret.PayloadJson)!.Item
                : JsonSerializer.Deserialize<HandOverLogPayload>(secret.PayloadJson)!.Item!;
            var answer = GiftResult.NotAllowed;
            var written = await _write.RunInTransactionAsync(
                async write =>
                {
                    answer = await HeroGiftRepository.RevealInAsync(write, secret.HeroId, item, CancellationToken.None);
                    return answer == GiftResult.Given ? Change.Done(true) : Change.Nothing<bool>();
                },
                _ => HeroGiftRepository.RevealSignals(campaignId, secret.HeroId),
                CancellationToken.None);
            return written switch
            {
                Saved<bool> => GiftResult.Given,
                NothingToChange => answer,
                _ => GiftResult.NotAllowed,
            };
        }

        var revealed = await db.CampaignLogEntries
            .Where(x => x.Id == id && x.CampaignId == campaignId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Hidden, false).SetProperty(x => x.ForHeroId, (long?)null));
        if (revealed == 0) return GiftResult.NotAllowed;
        live?.CampaignChanged(campaignId, CampaignPart.Log);
        return GiftResult.Given;
    }

    /// <summary>Deletes an entry; Owner and Co-DM of a live campaign only (others change nothing).</summary>
    public async Task DeleteAsync(long id, long campaignId, long userId)
    {
        if (!await CanChangeAsync(campaignId, userId)) return;
        await using var db = await dbf.CreateDbContextAsync();
        var deleted = await db.CampaignLogEntries
            .Where(x => x.Id == id && x.CampaignId == campaignId)
            .ExecuteDeleteAsync();
        if (deleted > 0) live?.CampaignChanged(campaignId, CampaignPart.Log);
    }

    private async Task<bool> CanChangeAsync(long campaignId, long userId) =>
        await access.ForAsync(campaignId, userId) is { } info && CampaignPermissions.CanChangeLogEntry(info.Viewer, info.IsArchived);

    /// <summary>Adds an entry as the caller; 0 when the caller's role may not (a Player adds only their own non-hidden roll,
    /// a Viewer nothing, nobody in an archived campaign).</summary>
    private async Task<long> AddAsync(long userId, long campaignId, CampaignLogKind kind, string payloadJson, string? label, bool hidden)
    {
        if (await access.ForAsync(campaignId, userId) is not { } info
            || !CampaignPermissions.CanAddLogEntry(info.Viewer, kind, hidden, RowOwner.Self, info.IsArchived))
            return 0;
        var result = await _write.RunAsync(
            async db =>
            {
                var entry = new CampaignLogEntry
                {
                    CampaignId = campaignId,
                    UserId = userId,
                    Kind = kind,
                    Label = label,
                    Hidden = hidden,
                    CreatedAt = time.GetUtcNow().UtcDateTime,
                    PayloadJson = payloadJson,
                };
                db.CampaignLogEntries.Add(entry);
                await db.SaveChangesAsync();
                return Change.Done(entry.Id);
            },
            _ => [LiveSignal.Campaign(campaignId, CampaignPart.Log)],
            CancellationToken.None);
        return result is Saved<long> saved ? saved.Value : 0;
    }
}