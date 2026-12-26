using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;
using DndMcpAICsharpFun.Features.Campaigns.Days;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.StartingGear;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>
/// Everything the hero page shows about a hero. <paramref name="Access"/> and <paramref name="CampaignName"/> are null for a
/// practice hero, and for a campaign hero whose campaign the reader can't open.
/// </summary>
public sealed record HeroRead(
    Hero Hero, DndVersion Edition, CampaignAccessInfo? Access, IReadOnlyList<HeroSnapshotMeta> Snapshots,
    HeroBuildStatus? Build, IReadOnlyList<BastionLink> Bastions, string? CampaignName);

/// <summary>What the hero page reads; the real one wraps the repositories and services.</summary>
public interface IHeroPageSource : IHeroNowSource
{
    /// <summary>The hero and what is shown beside it, through the ownership check. Null: not found (or not visible).</summary>
    Task<HeroRead?> ReadAsync(long heroId, long userId, CancellationToken ct);
    Task<CampaignAccessInfo?> AccessAsync(long campaignId, long userId, CancellationToken ct);
    /// <summary>An old sheet, for the hero's owner and whoever runs the campaign. Null: not visible.</summary>
    Task<HeroSnapshot?> SnapshotAsync(long snapshotId, long userId, CancellationToken ct);
    /// <summary>The spell of that name in the edition, or null when the books on file do not have it.</summary>
    Task<SpellInfo?> SpellAsync(string name, DndVersion edition, CancellationToken ct);
    HeroMovePicker MovePicker(long userId, DndVersion edition);
    HeroCopyForm CopyForm(long userId);

    // ----- the editor and saving

    ILanguageCatalog Languages { get; }
    Task<Func<string, MulticlassRules.MulticlassInfo?>> ClassRulesAsync(
        IReadOnlyList<string> classes, DndVersion edition, CancellationToken ct);
    Task<IReadOnlyList<CitedOption>> SpellOptionsAsync(
        ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct);
    Task<IReadOnlyList<CatalogItem>> CatalogAsync(DndVersion edition, CancellationToken ct);
    Task<ReplayResult> ReplayAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct);
    /// <summary>Why the hero may not attune to the item, or null when it may.</summary>
    Task<string?> AttuneErrorAsync(CharacterSheet sheet, string item, DndVersion edition, CancellationToken ct);
    Task<CharacterSheet> RecomputeAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct);
    /// <param name="editedFrom">The id of the version the editor was opened from; 0: the hero had none. Items that changed
    /// hands since are kept, or the save is refused (<see cref="HeroItemsChangedException"/>).</param>
    Task SaveSheetAsync(
        long userId, long heroId, int sessionNumber, string sessionLabel, CharacterSheet sheet, long editedFrom);
    // ----- the DM's correction

    Task<SessionView?> OpenSessionAsync(long campaignId, CancellationToken ct);
    /// <summary>The campaign's day, for the question of "End session".</summary>
    Task<int?> DayAsync(long campaignId, CancellationToken ct);
    Task<EndResult> EndSessionAsync(long campaignId, long sessionId, int daysPassed, int expectedDay, CancellationToken ct);
    /// <param name="seen">The id of the version the editor was opened from.</param>
    Task<CorrectionResult> CorrectAsync(
        long heroId, long seen, CharacterSheet sheet, HpCorrection hp, string reason, DateOnly day, CancellationToken ct);

    /// <summary>Null when the newest version can be read, so there is nothing to repair.</summary>
    Task<SheetRepair?> RepairSheetAsync(long userId, long heroId);
    Task<Hero?> HeroAsync(long heroId, long userId);
    Task<IReadOnlyList<HeroSnapshotMeta>> SnapshotsAsync(long heroId, long userId);

    // ----- the other buttons

    Task<HeroBuildStatus?> BuildStatusAsync(long heroId, long userId);
    Task UnlinkBuildAsync(long heroId, long userId);
    Task<HeroDeleteResult> DeleteAsync(long heroId, long userId);
    Task<BuildCritique> CritiqueAsync(long snapshotId, long userId, CancellationToken ct);

    // ----- magic items

    Task<GiftRead> GiftsAsync(DndVersion edition, int level, CancellationToken ct);
    Task<GiftResult> GiveAsync(long heroId, string item, bool secret, CancellationToken ct);
    Task<GiftResult> RevealAsync(long heroId, string item, CancellationToken ct);

    // ----- giving between heroes

    /// <summary>The party without this hero.</summary>
    Task<IReadOnlyList<HandOverTaker>> TakersAsync(long heroId, long campaignId, long userId, CancellationToken ct);
    /// <param name="copies">Which counted copies of a charged item go, 0 the first; null: the last ones.</param>
    Task<HandOverResult> HandOverItemAsync(
        long giver, long taker, long seen, EquipmentLine line, int quantity, IReadOnlyList<int>? copies,
        CancellationToken ct);
    Task<HandOverResult> HandOverCoinsAsync(long giver, long taker, Coin coin, int amount, CancellationToken ct);

    // ----- rests

    /// <summary>The rest as it would be with these choices. Null: hidden or gone.</summary>
    Task<HeroRestRead?> RestAsync(long heroId, LongRestOptions options, CancellationToken ct);
    Task<RestResult> StartShortRestAsync(long heroId, CancellationToken ct);
    Task<RestResult> RollHitDieAsync(long heroId, int size, CancellationToken ct);
    Task<RestResult> FinishShortRestAsync(long heroId, ShortRestOptions options, CancellationToken ct);
    Task<RestResult> CancelShortRestAsync(long heroId, CancellationToken ct);
    Task<RestResult> LongRestAsync(long heroId, LongRestOptions options, DateTime seenStamp, CancellationToken ct);
}

public sealed class HeroPageSource(
    HeroRepository heroes, CampaignRepository campaigns, CampaignAccess access, CampaignMemberService members,
    BastionService bastions, BuildFollowService builds, ISpellInfoService spells, IClassDataSource classData,
    LevelUpEngine engine, HeroLevelUpService levelUps, IEquipmentCatalog equipment, ILanguageCatalog languages,
    BuildCritiqueService critiques, HeroStateRepository states, IFightHeroHp fightHp, RestRepository rests,
    HeroPlaceRepository places, HeroGiftRepository gifts, HeroHandOverRepository handOvers, IStartingGearSource gearBooks,
    SessionRepository sessions, CampaignDayRepository days, ILogger<HeroPageSource> log)
    : HeroNowSource(states, fightHp, places), IHeroPageSource
{
    private readonly HeroPlaceRepository _places = places;

    public Task<SessionView?> OpenSessionAsync(long campaignId, CancellationToken ct) => sessions.OpenAsync(campaignId, ct);

    public Task<int?> DayAsync(long campaignId, CancellationToken ct) => days.DayAsync(campaignId, ct);

    public Task<EndResult> EndSessionAsync(
        long campaignId, long sessionId, int daysPassed, int expectedDay, CancellationToken ct) =>
        sessions.EndAsync(campaignId, sessionId, daysPassed, expectedDay, ct);

    public Task<CorrectionResult> CorrectAsync(
        long heroId, long seen, CharacterSheet sheet, HpCorrection hp, string reason, DateOnly day, CancellationToken ct) =>
        heroes.CorrectAsync(heroId, seen, sheet, hp, reason, day, ct);

    public async Task<IReadOnlyList<HandOverTaker>> TakersAsync(
        long heroId, long campaignId, long userId, CancellationToken ct) =>
        [.. (await heroes.GetPartyAsync(campaignId, userId)).Where(h => h.Id != heroId)
            .Select(h => new HandOverTaker(h.Id, h.Name))];

    public Task<HandOverResult> HandOverItemAsync(
        long giver, long taker, long seen, EquipmentLine line, int quantity, IReadOnlyList<int>? copies,
        CancellationToken ct) =>
        handOvers.GiveItemAsync(giver, taker, seen, line, quantity, ct, copies);

    public Task<HandOverResult> HandOverCoinsAsync(long giver, long taker, Coin coin, int amount, CancellationToken ct) =>
        handOvers.GiveCoinsAsync(giver, taker, coin, amount, ct);

    public async Task<GiftRead> GiftsAsync(DndVersion edition, int level, CancellationToken ct)
    {
        var items = MagicItemGifts.Of(await equipment.GetAsync(edition, ct));
        var books = await gearBooks.GetAsync(ct);
        return new GiftRead(items, MagicItemGifts.GuideText(books.HasGuide(edition), level, books.GuideFor(edition, level)));
    }

    public Task<GiftResult> GiveAsync(long heroId, string item, bool secret, CancellationToken ct) =>
        gifts.GiveAsync(heroId, item, secret, ct);

    public Task<GiftResult> RevealAsync(long heroId, string item, CancellationToken ct) =>
        gifts.RevealAsync(heroId, item, ct);

    public Task<HeroRestRead?> RestAsync(long heroId, LongRestOptions options, CancellationToken ct) =>
        rests.ReadAsync(heroId, options, ct);

    public Task<RestResult> StartShortRestAsync(long heroId, CancellationToken ct) => rests.StartShortAsync(heroId, ct);

    public Task<RestResult> RollHitDieAsync(long heroId, int size, CancellationToken ct) =>
        rests.RollAsync(heroId, size, ct);

    public Task<RestResult> FinishShortRestAsync(long heroId, ShortRestOptions options, CancellationToken ct) =>
        rests.FinishShortAsync(heroId, options, ct);

    public Task<RestResult> CancelShortRestAsync(long heroId, CancellationToken ct) => rests.CancelShortAsync(heroId, ct);

    public Task<RestResult> LongRestAsync(long heroId, LongRestOptions options, DateTime seenStamp, CancellationToken ct) =>
        rests.LongAsync(heroId, options, seenStamp, ct);

    public Task<HeroBuildStatus?> BuildStatusAsync(long heroId, long userId) => builds.StatusAsync(heroId, userId);

    public Task UnlinkBuildAsync(long heroId, long userId) => builds.UnlinkAsync(heroId, userId);

    public Task<HeroDeleteResult> DeleteAsync(long heroId, long userId) => heroes.DeleteAsync(heroId, userId);

    public Task<BuildCritique> CritiqueAsync(long snapshotId, long userId, CancellationToken ct) =>
        critiques.CritiqueForUserAsync(snapshotId, userId, ct);

    public ILanguageCatalog Languages => languages;

    public Task<Func<string, MulticlassRules.MulticlassInfo?>> ClassRulesAsync(
        IReadOnlyList<string> classes, DndVersion edition, CancellationToken ct) =>
        MulticlassRules.LoadAsync(classData, classes, edition, ct);

    public Task<IReadOnlyList<CitedOption>> SpellOptionsAsync(
        ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) =>
        classData.OptionsAsync(kind, className, spellLevel, edition, ct);

    public Task<IReadOnlyList<CatalogItem>> CatalogAsync(DndVersion edition, CancellationToken ct) =>
        equipment.GetAsync(edition, ct);

    public Task<ReplayResult> ReplayAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct) =>
        engine.ReplayAsync(sheet, edition, ct);

    public Task<string?> AttuneErrorAsync(CharacterSheet sheet, string item, DndVersion edition, CancellationToken ct) =>
        engine.AttuneErrorAsync(sheet, item, edition, ct);

    public Task<CharacterSheet> RecomputeAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct) =>
        levelUps.RecomputeAsync(sheet, edition, ct);

    public Task SaveSheetAsync(
        long userId, long heroId, int sessionNumber, string sessionLabel, CharacterSheet sheet, long editedFrom) =>
        heroes.SaveSnapshotAsync(userId, heroId, sessionNumber, sessionLabel, sheet, editedFrom: editedFrom);

    public Task<SheetRepair?> RepairSheetAsync(long userId, long heroId) => heroes.RepairSheetAsync(userId, heroId);

    public async Task<Hero?> HeroAsync(long heroId, long userId) => (await heroes.GetVisibleAsync(heroId, userId))?.Hero;

    public async Task<IReadOnlyList<HeroSnapshotMeta>> SnapshotsAsync(long heroId, long userId) =>
        await heroes.GetVisibleSnapshotsAsync(heroId, userId);

    public Task<SpellInfo?> SpellAsync(string name, DndVersion edition, CancellationToken ct) =>
        spells.GetAsync(name, edition, ct);

    public async Task<HeroRead?> ReadAsync(long heroId, long userId, CancellationToken ct)
    {
        var found = await heroes.GetVisibleAsync(heroId, userId);
        if (found is null) return null;
        var (hero, edition) = found.Value;

        string? campaignName = null;
        CampaignAccessInfo? rights = null;
        if (hero.CampaignId is long campaignId)
        {
            campaignName = (await campaigns.GetByIdAsync(campaignId, userId))?.Name;
            if (campaignName is not null) rights = await access.ForAsync(campaignId, userId, ct);
        }

        var snapshots = await heroes.GetVisibleSnapshotsAsync(heroId, userId);
        List<BastionLink> links = [];
        if (edition == DndVersion.Edition2024)
        {
            try
            {
                links = await bastions.ListForHeroAsync(heroId, userId);
            }
            catch (Exception ex)
            {
                // The links are a convenience; the hero page works without them.
                log.LogWarning(ex, "Hero page: reading the Bastions of hero {HeroId} failed", heroId);
            }
        }
        var build = await builds.StatusAsync(heroId, userId, ct);
        return new HeroRead(hero, edition, rights, snapshots, build, links, campaignName);
    }

    public Task<CampaignAccessInfo?> AccessAsync(long campaignId, long userId, CancellationToken ct) =>
        access.ForAsync(campaignId, userId, ct);

    public Task<HeroSnapshot?> SnapshotAsync(long snapshotId, long userId, CancellationToken ct) =>
        heroes.GetSnapshotForUserAsync(snapshotId, userId);

    public HeroMovePicker MovePicker(long userId, DndVersion edition) =>
        new(new CampaignDetailSource(campaigns, heroes, members, _places), userId, edition, log);

    public HeroCopyForm CopyForm(long userId) =>
        new(new CampaignDetailSource(campaigns, heroes, members, _places), userId);
}