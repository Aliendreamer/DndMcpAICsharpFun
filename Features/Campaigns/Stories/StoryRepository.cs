using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Stash;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories;

/// <summary>What a story is planned against. <paramref name="Open"/> is the session that takes what happens now.</summary>
public sealed record StorySource(IReadOnlyList<StoryHero> Heroes, SessionView? Open)
{
    /// <summary>Each hero before the story; its ChangedOn is the UTC day, which the page turns into the browser's.</summary>
    public IReadOnlyList<StoryHeroNow> Now { get; init; } = [];

    /// <summary>The heroes who joined the open session.</summary>
    public IReadOnlyCollection<long> Joined { get; init; } = [];

    public ItemNames Names { get; init; } = ItemNames.None;

    public GameSystem Game { get; init; } = GameSystem.Dnd;
}

/// <summary><c>Changed</c>: what the plan was made against is not so any more.</summary>
public enum StorySave { Saved, SameText, Changed, NotAllowed, StashFull }

/// <summary><paramref name="SessionId"/> is the session the story went into, when saved.</summary>
public sealed record StorySaved(StorySave Result, long? SessionId);

/// <summary>
/// Saves a planned story in one transaction, as the caller, so row-level security decides: everything or nothing. Only
/// the Owner and Co-DMs of a live campaign. The story's text is never stored or logged, only its hash.
/// </summary>
public sealed partial class StoryRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, SessionRepository sessions,
    IClassDataSource classes, IFeatureUseSource uses, IEquipmentCatalog catalog, ITreasureSource treasure,
    ILiveAnnouncer? live = null, IItemChargeSource? charges = null, ILogger<StoryRepository>? logger = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>The heroes of every standing and the open session; null when the caller may not paste a story here.</summary>
    public async Task<StorySource?> ReadAsync(long userId, long campaignId, CancellationToken ct)
    {
        if (await WriterAsync(userId, campaignId, ct) is not { } info) return null;
        var names = await NamesAsync(info.Edition, ct);
        var open = await sessions.TakingAsync(campaignId, ct);
        await using var db = await dbf.CreateDbContextAsync(ct);
        var playing = (await db.Database
                .SqlQuery<long>($"SELECT user_id AS \"Value\" FROM app_session_people({campaignId})")
                .ToListAsync(ct))
            .ToHashSet();
        var heroes = await db.Heroes.AsNoTracking()
            .Where(h => h.CampaignId == campaignId)
            .OrderBy(h => h.Id)
            .Select(h => new { h.Id, h.UserId, h.Name })
            .ToListAsync(ct);
        var now = new List<StoryHeroNow>(heroes.Count);
        foreach (var id in heroes.Select(h => h.Id))
        {
            if (await HeroStateAccess.HeroAsync(db, id, ct) is not { } hero) continue;
            var state = await HeroStateAccess.StateAsync(db, id, ct);
            now.Add(new StoryHeroNow(
                id, hero.Name, hero.Sheet, state, await BooksAsync(hero, ct), hero.Standing,
                await HeroStateAccess.InFightAsync(db, id, ct), DateOnly.FromDateTime(state.UpdatedAt)));
        }

        var joined = open is null ? null : await AttendanceRepository.HeroIdsAsync(db, campaignId, ct);
        return new StorySource(
            heroes.Select(h => new StoryHero(h.Id, h.UserId, h.Name, playing.Contains(h.UserId))).ToList(), open)
        {
            Now = now,
            Joined = joined ?? new HashSet<long>(),
            Names = names,
            Game = info.Game,
        };
    }

    /// <summary>
    /// Saves <paramref name="plan"/>, which must be one that can be saved. <paramref name="openSessionId"/> is the open
    /// session the plan was made against, used when the plan goes into it. A text whose <paramref name="hash"/> was saved
    /// before is refused unless <paramref name="again"/>.
    /// </summary>
    public async Task<StorySaved> SaveAsync(
        long userId, long campaignId, StoryPlan plan, string hash, long? openSessionId, bool again, CancellationToken ct)
    {
        if (!plan.CanSave || plan.Date is not { } date || plan.Entries.Any(e => Refusal(e) is not null)
            || SessionRepository.Validate(plan.Title) is not null)
            throw new ArgumentException("The plan can't be saved.", nameof(plan));
        if (await WriterAsync(userId, campaignId, ct) is not { } info)
            return new StorySaved(StorySave.NotAllowed, null);
        // The preview takes these out; what a hero or a fight is, is D&D's here.
        if (info.Game != GameSystem.Dnd && (plan.Changes.Count > 0 || plan.Results.Count > 0 || plan.Stash.Count > 0
                || plan.Entries.Any(e => e.Tag is not (StoryTag.History or StoryTag.Note))))
            throw new ArgumentException("The plan has parts this game does not take.", nameof(plan));
        // A session that was ended or forgotten since the preview takes nothing.
        var taking = plan.IntoOpenSession ? await sessions.TakingAsync(campaignId, ct) : null;
        if (plan.IntoOpenSession && (openSessionId is null || taking?.Id != openSessionId))
            return new StorySaved(StorySave.Changed, null);

        // The books are asked before anything is locked.
        var moved = plan.Results.OrderBy(r => r.HeroId).ToList();
        var stashed = plan.Stash.Where(s => s.Ticked).ToList();
        var names = moved.Count > 0 ? await NamesAsync(info.Edition, ct) : ItemNames.None;
        var books = new Dictionary<long, HeroBooks>();
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            foreach (var id in moved.Select(r => r.HeroId))
            {
                if (await HeroStateAccess.HeroAsync(db, id, ct) is not { } hero)
                    return new StorySaved(StorySave.Changed, null);
                books[id] = await BooksAsync(hero, ct);
            }
        }

        // The session's title says where treasure came from.
        var origin = plan.IntoOpenSession ? taking!.Title : plan.Title.Trim();
        var why = StorySave.Changed;
        IReadOnlyList<LiveSignal> signals = [];
        var result = await _write.RunOnceInTransactionAsync(
            async db =>
            {
                why = StorySave.Changed;
                // The order of the locks: the campaign's fight lock, the session lock, the stash's row, the heroes' rows
                // by id. The fight lock only when the story changes a hero or the stash, or holds a fight (whose insert
                // takes it too, so it must be taken before the session lock).
                if (moved.Count > 0 || stashed.Count > 0 || plan.Fights.Count > 0)
                    await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7007, {(int)campaignId})", ct);
                // The session lock of SessionRepository.RunAsync.
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7005, {(int)campaignId})", ct);
                var now = time.GetUtcNow().UtcDateTime;
                var pasted = await db.Database.ExecuteSqlAsync($"""
                    INSERT INTO "CampaignStoryPastes" ("CampaignId", "Hash", "PastedAt")
                    VALUES ({campaignId}, {hash}, {now})
                    ON CONFLICT DO NOTHING
                    """, ct);
                if (pasted == 0 && !again)
                {
                    why = StorySave.SameText;
                    return Change.Nothing<long>();
                }

                var stash = StashOf(stashed);
                if (stashed.Count > 0)
                {
                    var put = stash is null
                        ? StashResult.TooMany
                        : await StashRepository.PutInAsync(db, campaignId, stash.Value.Coins, stash.Value.Items, ct);
                    if (put != StashResult.Done)
                    {
                        why = put switch
                        {
                            StashResult.TooMany => StorySave.StashFull,
                            StashResult.NotAllowed => StorySave.NotAllowed,
                            _ => StorySave.Changed,
                        };
                        return Change.Nothing<long>();
                    }
                }

                // Every hero is checked and worked out before the first write to one.
                if (await LockHeroesAsync(db, campaignId, plan, moved, books, names, ct) is not { } heroes)
                    return Change.Nothing<long>();
                var log = Log(heroes, stash, origin);

                long sessionId;
                var at = now;
                if (plan.IntoOpenSession)
                {
                    sessionId = openSessionId!.Value;
                    // Held until the commit, so it can't be ended or deleted in between.
                    var stillOpen = await db.Database
                        .SqlQuery<long>($"""
                            SELECT "Id" AS "Value" FROM "CampaignSessions"
                             WHERE "Id" = {sessionId} AND "CampaignId" = {campaignId} AND "EndedAt" IS NULL
                               FOR SHARE
                            """)
                        .ToListAsync(ct);
                    if (stillOpen.Count == 0) return Change.Nothing<long>();
                }
                else
                {
                    // Noon of the day, or now for today (and for a noon that has not come yet).
                    var noon = date.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc);
                    if (date < plan.Today && noon <= now) at = noon;
                    var session = new CampaignSession
                    {
                        CampaignId = campaignId,
                        Title = plan.Title,
                        StartedAt = at,
                        EndedAt = at.AddMilliseconds(plan.Entries.Count + log.Count),
                        FromStory = true,
                        CreatedByUserId = userId,
                        CreatedAt = now,
                        UpdatedAt = now,
                    };
                    db.CampaignSessions.Add(session);
                    await db.SaveChangesAsync(ct);
                    sessionId = session.Id;
                }

                // One millisecond apart, so the journal reads in the order of the text. Saved one by one for that order.
                for (var i = 0; i < plan.Entries.Count; i++)
                {
                    // An ended fight has no fighters' rows: its lines say who was in it.
                    if (plan.Entries[i].Fight is { } fight)
                        db.Combats.Add(Ended(fight, userId, campaignId, info.DndEdition, at.AddMilliseconds(i)));
                    db.Add(Row(plan.Entries[i], userId, campaignId, sessionId, info.Edition, date, at.AddMilliseconds(i)));
                    await db.SaveChangesAsync(ct);
                }

                foreach (var hero in heroes)
                {
                    // The state first: receiving moves its stamp.
                    await HeroStateAccess.SaveAsync(db, hero.Row, hero.Result.Next, time, ct);
                    if (hero.Result.Items.Count == 0 && hero.Result.Xp == 0) continue;
                    var received = await ReceiveAsync(db, hero.Result, ct);
                    if (received != GiftResult.Given)
                    {
                        if (received == GiftResult.NotAllowed) why = StorySave.NotAllowed;
                        return Change.Nothing<long>();
                    }
                }

                for (var i = 0; i < log.Count; i++)
                {
                    var row = log[i];
                    row.CampaignId = campaignId;
                    row.UserId = userId;
                    row.SessionId = sessionId;
                    row.CreatedAt = at.AddMilliseconds(plan.Entries.Count + i);
                    db.CampaignLogEntries.Add(row);
                }

                await db.SaveChangesAsync(ct);
                signals = Signals(userId, campaignId, plan, moved, stashed.Count > 0, log.Count > 0);

                if (!plan.IntoOpenSession)
                {
                    var present = plan.HeroIds.ToArray();
                    var recorded = await db.Database
                        .SqlQuery<bool>($"SELECT app_session_record({campaignId}, {sessionId}, {present}) AS \"Value\"")
                        .SingleAsync(ct);
                    if (!recorded) return Change.Nothing<long>();
                }

                return Change.Done(sessionId);
            },
            _ => signals,
            ct);

        return result switch
        {
            Saved<long> saved => new StorySaved(StorySave.Saved, saved.Value),
            NothingToChange => new StorySaved(why, null),
            Conflict => new StorySaved(StorySave.Changed, null),
            Refused => new StorySaved(StorySave.NotAllowed, null),
        };
    }

    /// <summary>The campaign, for who may save a story in it; null otherwise.</summary>
    private async Task<CampaignAccessInfo?> WriterAsync(long userId, long campaignId, CancellationToken ct) =>
        await access.ForAsync(campaignId, userId, ct) is { } info
        && CampaignPermissions.CanWriteSessions(info.Viewer, info.IsArchived)
            ? info
            : null;

    /// <summary>Without the catalog no item is known, and the story is still read.</summary>
    private async Task<ItemNames> NamesAsync(DndVersion? of, CancellationToken ct)
    {
        if (of is not { } edition) return ItemNames.None;
        try
        {
            return ItemNames.Of(await catalog.GetAsync(edition, ct), await treasure.GetAsync(ct), edition);
        }
        catch (Exception e) when (!ct.IsCancellationRequested)
        {
            if (logger is not null) CatalogUnread(logger, e.GetType().Name);
            return ItemNames.None;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The item catalog could not be read for a story: {Error}")]
    private static partial void CatalogUnread(ILogger logger, string error);

    private Task<HeroBooks> BooksAsync(HeroInfo hero, CancellationToken ct) =>
        HeroStateAccess.BooksAsync(classes, uses, logger, hero, ct, charges);

    /// <summary>A hero the story changes, its row held, and what the story makes of it now.</summary>
    private sealed record Touched(string Name, HeroState Row, StoryHeroResult Result);

    /// <summary>
    /// Holds the rows of the heroes the plan changes, by id, and works the ticked changes out again on them. Null when
    /// one is not as the preview showed it: its stamp, its place, a fight, its sheet, or a change that can't be made.
    /// </summary>
    private static async Task<IReadOnlyList<Touched>?> LockHeroesAsync(
        AppDbContext db, long campaignId, StoryPlan plan, IReadOnlyList<StoryHeroResult> moved,
        Dictionary<long, HeroBooks> books, ItemNames names, CancellationToken ct)
    {
        var now = new List<StoryHeroNow>(moved.Count);
        foreach (var result in moved)
        {
            var row = await HeroStateAccess.LockAsync(db, result.HeroId, ct);
            var hero = await HeroStateAccess.HeroAsync(db, result.HeroId, ct);
            if (row is null || hero is null || hero.CampaignId != campaignId || row.UpdatedAt != result.Stamp
                || hero.Standing != HeroStanding.Active || hero.Sheet.Unreadable
                || await HeroStateAccess.InFightAsync(db, result.HeroId, ct))
                return null;
            now.Add(new StoryHeroNow(
                hero.Id, hero.Name, hero.Sheet, row, books[hero.Id], hero.Standing, InFight: false, DateOnly.MinValue));
        }

        var changes = plan.Changes.Where(c => c.Ticked && books.ContainsKey(c.Of.HeroId)).Select(c => c.Of).ToList();
        var (rows, results) = StoryChanges.Work(
            changes, now, DateOnly.MaxValue, changes.ToDictionary(c => c.Key, _ => true), names);
        if (rows.Any(r => r.Problem is not null) || results.Count != moved.Count) return null;
        var byId = now.ToDictionary(h => h.Id);
        return [.. results.OrderBy(r => r.HeroId)
            .Select(r => new Touched(byId[r.HeroId].Name, byId[r.HeroId].State, r))];
    }

    /// <summary>All ticked lines for the stash as one move; null when it is more coin than the stash can hold.</summary>
    private static (Coins Coins, List<StashItem> Items)? StashOf(IReadOnlyList<StoryStashRow> lines)
    {
        var coins = new Coins();
        foreach (var coin in Enum.GetValues<Coin>())
        {
            var sum = lines.Sum(l => (long)l.Coins.Of(coin));
            if (sum > Coins.Max) return null;
            coins = coins.With(coin, (int)sum);
        }

        return (coins, [.. lines.SelectMany(l => l.Items).Select(i => new StashItem(i.Name, i.Quantity))]);
    }

    /// <summary>The heroes' new versions, through the checked database function.</summary>
    private static async Task<GiftResult> ReceiveAsync(AppDbContext db, StoryHeroResult result, CancellationToken ct)
    {
        var newest = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == result.HeroId)
            .OrderByDescending(s => s.CreatedAt).Select(s => s.Id).FirstOrDefaultAsync(ct);
        var items = JsonSerializer.Serialize(result.Items);
        return Enum.Parse<GiftResult>(await db.Database
            .SqlQuery<string>(
                $"""SELECT app_hero_receive({result.HeroId}, {newest}, {items}::jsonb, {result.Xp}) AS "Value" """)
            .SingleAsync(ct));
    }

    /// <summary>The log's rows of the changes, without campaign, writer, session and time. Hit points, slots and uses
    /// have none, as at the table; a secret item's row is hidden, and nothing else names or counts it.</summary>
    private static List<CampaignLogEntry> Log(
        IReadOnlyList<Touched> heroes, (Coins Coins, List<StashItem> Items)? stash, string origin)
    {
        List<CampaignLogEntry> log = [];

        var experienced = heroes.Where(h => h.Result.Xp > 0)
            .Select(h => new ExperienceLogHero(h.Result.HeroId, h.Name, h.Result.Xp)).ToList();
        if (experienced.Count > 0)
            log.Add(Entry(CampaignLogKind.Experience, new ExperienceLogPayload(experienced, FromStory: true)));

        var paid = heroes.Where(h => h.Result.Coins != new Coins()).OrderBy(h => h.Name, StringComparer.Ordinal)
            .Select(h => new RewardLogHero(h.Result.HeroId, h.Name, h.Result.Coins)).ToList();
        if (paid.Count > 0)
            log.Add(Entry(CampaignLogKind.Reward, new RewardLogPayload(origin, paid, [], [], FromStory: true)));

        foreach (var hero in heroes)
        {
            foreach (var item in hero.Result.Items)
            {
                var row = Entry(CampaignLogKind.Gift, new GiftLogPayload(
                    hero.Result.HeroId, hero.Name, item.Name.Trim(), origin.Length > 0 ? origin : null,
                    item.Quantity, FromStory: true));
                row.Hidden = item.Secret;
                row.ForHeroId = item.Secret ? hero.Result.HeroId : null;
                log.Add(row);
            }
        }

        if (stash is { } put && (put.Coins != new Coins() || put.Items.Count > 0))
        {
            log.Add(Entry(
                CampaignLogKind.Stash,
                new StashLogPayload(StashMove.In, put.Coins, put.Items, null, FromStory: true)));
        }

        return log;

        static CampaignLogEntry Entry<T>(CampaignLogKind kind, T payload) =>
            new() { Kind = kind, PayloadJson = JsonSerializer.Serialize(payload) };
    }

    /// <summary>The limits of the repositories that write these rows one at a time.</summary>
    private static string? Refusal(StoryEntry entry) => entry.Tag switch
    {
        StoryTag.History => HistoryRepository.Validate(entry.Title, entry.Body),
        StoryTag.Note => NoteRepository.Validate(entry.Title, entry.Body),
        StoryTag.Roll when entry.Roll is { } roll && roll.Label.Length <= RollService.MaxPurposeLength => null,
        StoryTag.Fight when entry.Fight is { Name.Length: > 0 and <= StoryFights.MaxName } fight
            && fight.Lines.Count <= StoryFights.MaxLines => null,
        _ => "Not an entry.",
    };

    private static int Rounds(StoryFight fight) => fight.Lines.Count > 0 ? fight.Lines.Max(l => l.Round) : 1;

    /// <summary>The fight as it is over, marked as pasted.</summary>
    private static Combat.Combat Ended(
        StoryFight fight, long userId, long campaignId, DndVersion edition, DateTime at) => new()
        {
            CampaignId = campaignId,
            UserId = userId,
            Name = fight.Name,
            Edition = edition,
            Status = CombatStatus.Ended,
            Round = Rounds(fight),
            CreatedAt = at,
            EndedAt = at,
            LinesJson = FightLineJson.Write(fight.Lines),
            FromStory = true,
        };

    /// <summary>What every member reads of the fight: no hidden fighter and no number on a monster.</summary>
    private static CombatLogPayload FightLog(StoryFight fight, DndVersion edition)
    {
        var rounds = FightLineTexts.ForPlayers(fight.Lines, []);
        return new(
            fight.Name, edition.ToString(), Rounds(fight),
            [.. fight.Fighters.Where(f => !f.Hidden)
                .Select(f => new CombatCombatantLog(f.Name, f.IsPlayer, null, null, null))],
            rounds.Count == 0 ? null : rounds,
            FromStory: true);
    }

    /// <summary>The row of one entry. It names its session, or the database would file it under the open one.</summary>
    private static object Row(
        StoryEntry entry, long userId, long campaignId, long sessionId, DndVersion? edition, DateOnly date,
        DateTime at) => entry.Tag switch
        {
            StoryTag.Fight => new CampaignLogEntry
            {
                CampaignId = campaignId,
                UserId = userId,
                Kind = CampaignLogKind.Combat,
                Label = entry.Title,
                CreatedAt = at,
                SessionId = sessionId,
                PayloadJson = JsonSerializer.Serialize(FightLog(entry.Fight!, edition!.Value)),
            },
            StoryTag.History => new CampaignHistoryEntry
            {
                CampaignId = campaignId,
                Title = entry.Title.Trim(),
                SessionDate = date,
                Body = entry.Body,
                CreatedByUserId = userId,
                CreatedAt = at,
                UpdatedAt = at,
                SessionId = sessionId,
            },
            StoryTag.Note => new Note
            {
                UserId = userId,
                CampaignId = campaignId,
                Title = entry.Title,
                Content = entry.Body,
                CreatedAt = at,
                UpdatedAt = at,
                SessionId = sessionId,
            },
            // A typed-in roll: a total under the hero's name, no dice behind it.
            _ => new CampaignLogEntry
            {
                CampaignId = campaignId,
                UserId = userId,
                Kind = CampaignLogKind.Roll,
                Label = entry.Roll!.Label.Length == 0 ? null : entry.Roll.Label,
                CreatedAt = at,
                SessionId = sessionId,
                PayloadJson = JsonSerializer.Serialize(new RollLogPayload(
                    string.Empty, string.Empty, entry.Roll.Total, [], [], nameof(RollMode.Normal),
                    Roller: entry.Roll.Hero, HeroId: entry.Roll.HeroId, FromStory: true)),
            },
        };

    /// <summary>One signal per part that got something.</summary>
    private static IReadOnlyList<LiveSignal> Signals(
        long userId, long campaignId, StoryPlan plan, IReadOnlyList<StoryHeroResult> moved, bool stash, bool logged)
    {
        List<LiveSignal> signals = [LiveSignal.Campaign(campaignId, CampaignPart.Sessions)];
        if (plan.Entries.Any(e => e.Tag == StoryTag.History))
            signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.History));
        var rolls = plan.Entries.Any(e => e.Tag == StoryTag.Roll);
        var fought = plan.Fights.Count > 0;
        if (rolls || logged || fought) signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.Log));
        if (fought) signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.Combat));
        if (rolls) signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.Rolls));
        if (stash) signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.Stash));
        signals.AddRange(moved.Select(r => LiveSignal.Campaign(campaignId, CampaignPart.Party, r.HeroId)));

        if (!plan.IntoOpenSession && plan.HeroIds.Count > 0)
            signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.Attendance));
        // The sessions are told above; this adds the writer's notes.
        if (plan.Entries.Any(e => e.Tag == StoryTag.Note))
            signals.AddRange(NoteRepository.Changed(userId, campaignId));
        return signals;
    }
}