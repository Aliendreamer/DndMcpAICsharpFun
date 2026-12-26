using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>A hero with its newest sheet.</summary>
internal sealed record HeroInfo(
    long Id, long? CampaignId, DndVersion Edition, string Name, CharacterSheet Sheet,
    HeroStanding Standing = HeroStanding.Active, bool UsesEncumbrance = false, bool SeesSecrets = false)
{
    /// <summary>The campaign's day; 1 for a practice hero.</summary>
    public required int Day { get; init; }

    /// <summary>The sheet as the current user may see it. What is returned is built from this, what is saved from
    /// <see cref="Sheet"/>.</summary>
    public CharacterSheet Seen => SecretItems.For(Sheet, SeesSecrets);
}

/// <summary>The reads and the locked read-change-save of a hero's state, shared by its steps and its rests.</summary>
internal static partial class HeroStateAccess
{
    /// <summary>Null when the user cannot see the hero.</summary>
    public static async Task<HeroInfo?> HeroAsync(AppDbContext db, long heroId, CancellationToken ct)
    {
        var hero = await db.Heroes.AsNoTracking().FirstOrDefaultAsync(h => h.Id == heroId, ct);
        if (hero is null) return null;

        var campaign = hero.CampaignId is { } campaignId
            ? await db.Campaigns.AsNoTracking().Where(c => c.Id == campaignId)
                .Select(c => new { c.Edition, c.UsesEncumbrance, c.Day }).FirstOrDefaultAsync(ct)
            : null;
        var edition = hero.CampaignId is null ? hero.PracticeEdition : campaign?.Edition;
        var sheet = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == heroId)
            .OrderByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id)
            .Select(s => s.Sheet).FirstOrDefaultAsync(ct);
        return new HeroInfo(
            hero.Id, hero.CampaignId, edition ?? DndVersion.Edition2014, hero.Name, sheet ?? new CharacterSheet(),
            hero.Standing, campaign?.UsesEncumbrance ?? false,
            (await SeesSecretsAsync(db, [hero.Id], ct)).Contains(hero.Id))
        {
            Day = campaign?.Day ?? 1,
        };
    }

    /// <summary>Whether the user is the Owner or a Co-DM of the campaign; a practice hero has none.</summary>
    public static Task<bool> RunsHeroAsync(AppDbContext db, long? campaignId, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"""
            SELECT COALESCE(app_campaign_role({campaignId}) IN ('Owner','CoDm'), false) AS "Value"
            """).SingleAsync(ct);

    /// <summary>The names of the special facilities that count in the Bastions the hero is linked to, as far as the user
    /// sees them; none while the campaign doesn't use Bastions. One its contributor doesn't qualify for gives nothing on
    /// a turn (<see cref="BastionBonusOffers"/>), so neither on a rest.</summary>
    public static async Task<IReadOnlyList<string>> BastionFacilitiesAsync(
        AppDbContext db, IBastionDataSource data, ILogger? logger, HeroInfo hero, CancellationToken ct)
    {
        if (hero is not { CampaignId: { } campaignId, Edition: DndVersion.Edition2024 }) return [];
        var bastions = await db.Bastions.AsNoTracking()
            .Where(b => b.CampaignId == campaignId && db.Campaigns.Any(c => c.Id == campaignId && c.UsesBastions)
                && db.BastionHeroes.Any(l => l.BastionId == b.Id && l.HeroId == hero.Id))
            .Select(b => new { b.Id, b.Layout })
            .ToListAsync(ct);
        if (bastions.Count == 0) return [];

        var ids = bastions.Select(b => b.Id).ToArray();
        var links = await db.BastionHeroes.AsNoTracking().Where(l => ids.Contains(l.BastionId)).ToListAsync(ct);
        var linked = links.Select(l => l.HeroId).Distinct().ToArray();
        var facts = (await db.HeroSnapshots
                .FromSql($"""
                    SELECT DISTINCT ON ("HeroId") * FROM "HeroSnapshots" WHERE "HeroId" = ANY({linked})
                     ORDER BY "HeroId", "CreatedAt" DESC, "Id" DESC
                    """)
                .AsNoTracking().ToListAsync(ct))
            .ToDictionary(s => s.HeroId, s => ContributorFacts.FromSheet(s.HeroId, string.Empty, s.Sheet));
        IReadOnlyList<FacilityData> facilities;
        BastionRules rules;
        try
        {
            facilities = await data.GetFacilitiesAsync(ct);
            rules = await data.GetRulesAsync(ct);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            // Without the book nobody knows what counts; the hero and its rests work without the Bastion.
            if (logger is not null) LogFacilitiesUnknown(logger, hero.Id);
            return [];
        }

        return
        [
            .. bastions.SelectMany(b => BastionEngine.Plan(
                    b.Layout,
                    [.. links.Where(l => l.BastionId == b.Id).Select(l => facts.GetValueOrDefault(l.HeroId)).OfType<ContributorFacts>()],
                    facilities, rules).Picks)
                .Where(p => p is { Special: true, Unqualified: false })
                .Select(p => p.Facility).Distinct(),
        ];
    }

    /// <summary>The heroes among <paramref name="heroIds"/> whose secret items the current user sees: their own, those
    /// of a campaign they run, and for an admin all. The database is asked who the user is.</summary>
    public static async Task<HashSet<long>> SeesSecretsAsync(AppDbContext db, long[] heroIds, CancellationToken ct) =>
        [.. await db.Database.SqlQuery<long>($"""
            SELECT h."Id" AS "Value" FROM "Heroes" h
             WHERE h."Id" = ANY({heroIds})
               AND (app_is_system() OR app_is_admin() OR h."UserId" = app_user_id()
                    OR COALESCE(app_campaign_role(h."CampaignId") IN ('Owner','CoDm'), false))
            """).ToListAsync(ct)];

    /// <summary>The extra die of a short rest: the largest among the campaign's active heroes and the hero itself.
    /// Whoever reads one hero of a campaign reads them all.</summary>
    public static async Task<ExtraDieChoice?> ExtraDieAsync(
        AppDbContext db, HeroInfo hero, IReadOnlyList<FeatureUse> uses, CancellationToken ct)
    {
        if (uses.All(u => u.Use.Kind != FeatureUseKind.ShortRestDie)) return null;

        List<CharacterSheet> sheets = [hero.Sheet];
        if (hero.CampaignId is { } campaignId)
        {
            var newest = await db.HeroSnapshots
                .FromSql($"""
                    SELECT DISTINCT ON (s."HeroId") s.* FROM "HeroSnapshots" s JOIN "Heroes" h ON h."Id" = s."HeroId"
                     WHERE h."CampaignId" = {campaignId} AND h."Standing" = 'Active'
                     ORDER BY s."HeroId", s."CreatedAt" DESC, s."Id" DESC
                    """)
                .AsNoTracking().ToListAsync(ct);
            sheets.AddRange(newest.Select(s => s.Sheet));
        }

        return RestRules.ExtraDie(sheets, uses);
    }

    /// <summary>The hero's state as stored, without a lock.</summary>
    public static async Task<HeroState> StateAsync(AppDbContext db, long heroId, CancellationToken ct) =>
        await db.HeroStates.AsNoTracking().FirstOrDefaultAsync(s => s.HeroId == heroId, ct)
        ?? new HeroState { HeroId = heroId };

    /// <summary>The hero's state row, held until the transaction ends. Row-level security gives no row to lock to someone
    /// who may not change it.</summary>
    public static async Task<HeroState?> LockAsync(AppDbContext db, long heroId, CancellationToken ct)
    {
        var rows = await db.HeroStates
            .FromSql($"""SELECT * FROM "HeroStates" WHERE "HeroId" = {heroId} FOR UPDATE""")
            .AsTracking().ToListAsync(ct);
        return rows.SingleOrDefault();
    }

    /// <summary>Asked after the row is locked: joining a fight locks it too, so the answer holds until the end.</summary>
    public static Task<bool> InFightAsync(AppDbContext db, long heroId, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"""SELECT app_hero_in_fight({heroId}) AS "Value" """).SingleAsync(ct);

    /// <summary>Copies <paramref name="next"/> onto the locked row and saves it; false when nothing differs.</summary>
    public static async Task<bool> SaveAsync(
        AppDbContext db, HeroState row, HeroState next, TimeProvider time, CancellationToken ct)
    {
        row.CurrentHp = next.CurrentHp;
        row.TempHp = next.TempHp;
        row.UsedSlots = next.UsedSlots;
        row.UsedPactSlots = next.UsedPactSlots;
        row.SpentHitDice = next.SpentHitDice;
        row.Exhaustion = next.Exhaustion;
        row.Conditions = next.Conditions;
        row.UsedFeatures = next.UsedFeatures;
        row.OwnCounters = next.OwnCounters;
        row.Coins = next.Coins;
        row.ItemCharges = next.ItemCharges;
        row.Boons = next.Boons;
        row.ShortRest = next.ShortRest;
        row.LastLongRestAt = next.LastLongRestAt;
        db.ChangeTracker.DetectChanges();
        if (!db.ChangeTracker.HasChanges()) return false;

        row.UpdatedAt = time.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>The Hit Dice and the use counts that hold for the hero.</summary>
    public static async Task<HeroBooks> BooksAsync(
        IClassDataSource classes, IFeatureUseSource uses, ILogger? logger, HeroInfo hero, CancellationToken ct,
        IItemChargeSource? charges = null, IBastionBonusSource? bonuses = null) =>
        new(await HitDiceAsync(classes, logger, hero, ct), await uses.ListAsync(hero.Edition, ct), hero.Edition,
            charges is null ? null : await charges.GetAsync(ct))
        {
            Bonuses = bonuses is null ? null : await bonuses.GetAsync(ct),
            Day = hero.Day,
        };

    /// <summary>The Hit Die of each of the hero's classes, from the class entry; null where the books give none.</summary>
    private static async Task<IReadOnlyDictionary<string, int?>> HitDiceAsync(
        IClassDataSource classes, ILogger? logger, HeroInfo hero, CancellationToken ct)
    {
        var dice = new Dictionary<string, int?>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in hero.Sheet.Classes.Select(c => c.Class).Where(n => !string.IsNullOrWhiteSpace(n)))
        {
            if (!dice.ContainsKey(name))
                dice[name] = await HitDieAsync(classes, logger, hero, name, ct);
        }

        return dice;
    }

    /// <summary>A search that is down makes the die unknown, so slots, hit points and exhaustion keep working.</summary>
    private static async Task<int?> HitDieAsync(
        IClassDataSource classes, ILogger? logger, HeroInfo hero, string className, CancellationToken ct)
    {
        try
        {
            return (await classes.GetClassAsync(className, hero.Edition, ct))?.Fields.Hd?.Faces;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            if (logger is not null) LogHitDieUnknown(logger, hero.Id);
            return null;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The Bastion facilities of hero {HeroId} could not be looked up")]
    private static partial void LogFacilitiesUnknown(ILogger logger, long heroId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "A Hit Die of hero {HeroId} could not be looked up")]
    private static partial void LogHitDieUnknown(ILogger logger, long heroId);
}