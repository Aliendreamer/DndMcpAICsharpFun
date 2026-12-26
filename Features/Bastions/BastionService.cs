using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>A hero linked to a Bastion, as the pages show it.</summary>
public sealed record LinkedHero(long Id, string Name, int Level, string ClassLine, long? CampaignId, string? Flag = null);

/// <summary>A hero that can still be linked (2024, level 5 or more, in the Bastion's campaign when it has one).</summary>
public sealed record LinkableHero(long Id, string Name, int Level, string ClassLine);

/// <summary>A 2024 campaign a Bastion can be tied to.</summary>
public sealed record CampaignChoice(long Id, string Name);

/// <summary>A Bastion as a link on a campaign or hero page.</summary>
public sealed record BastionLink(long Id, string Name);

/// <summary>One row of the Bastions list.</summary>
public sealed record BastionSummary(
    long Id, string Name, IReadOnlyList<string> HeroNames, string? CampaignName, int SpecialUsed, int SpecialTotal,
    int SpecialFlagged = 0, long? CampaignId = null, int Day = 0, int StoreItems = 0, uint Version = 0,
    BastionDue? Due = null);

/// <summary>A Bastion that could be attached to a campaign; <see cref="Reason"/> says why it cannot (null = it can).</summary>
public sealed record AttachableBastion(long Id, string Name, string? Reason);

/// <summary>A loaded Bastion with its working copy: pages edit <see cref="Draft"/> through <see cref="BastionService"/>
/// and the plan follows; <see cref="Saved"/> is what the database holds.</summary>
public sealed class BastionContext
{
    internal BastionContext(
        Bastion saved, string? campaignName, IReadOnlyList<FacilityData> facilities, BastionRules rules)
    {
        Saved = saved;
        Draft = Clone(saved);
        CampaignName = campaignName;
        Facilities = facilities;
        Rules = rules;
    }

    public Bastion Saved { get; internal set; }
    public Bastion Draft { get; }
    public string? CampaignName { get; internal set; }

    /// <summary>The campaign's day; null outside a campaign.</summary>
    public int? CampaignDay { get; internal set; }

    /// <summary>The turns due on the campaign's day; null when the Bastion takes no turns.</summary>
    public BastionDue? Due => TurnsEnabled && CampaignDay is { } day
        ? BastionDue.Of(day, Saved.LastTurnDay, Saved.TurnDays)
        : null;

    public IReadOnlyList<LinkedHero> Heroes { get; internal set; } = [];

    /// <summary>True only when the Bastion has a 2024 campaign ticked "uses Bastions" and at least one linked hero that
    /// contributes (the Turns tab needs it).</summary>
    public bool TurnsEnabled { get; internal set; }

    /// <summary>Why turns are not available (null when they are, or when the Bastion has no campaign).</summary>
    public string? TurnsHint { get; internal set; }
    public IReadOnlyList<FacilityData> Facilities { get; }
    public BastionRules Rules { get; }

    /// <summary>What the facilities give a hero.</summary>
    public BastionBonusBook Bonuses { get; internal set; } = BastionBonusBook.Empty;
    public IReadOnlyList<ContributorFacts> Contributors { get; private set; } = [];
    public BastionPlan Plan { get; private set; } = default!;

    internal IReadOnlyList<ContributorFacts> HeroFacts { get; set; } = [];

    public bool FunMode => Heroes.Count == 0;

    /// <summary>True when the working copy differs from what is saved.</summary>
    public bool Dirty => BastionService.Describe(Saved, Draft, Facilities).Count > 0;

    public FacilityData? Facility(string name) =>
        Facilities.FirstOrDefault(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    internal void Replan()
    {
        Contributors = FunMode ? [ContributorFacts.FromTicks(Draft.FunLevel, Draft.FunTicks)] : HeroFacts;
        Plan = BastionEngine.Plan(Draft.Layout, Contributors, Facilities, Rules);
    }

    internal static Bastion Clone(Bastion b) => new()
    {
        Id = b.Id,
        UserId = b.UserId,
        Name = b.Name,
        CampaignId = b.CampaignId,
        FunLevel = b.FunLevel,
        FunTicks = b.FunTicks,
        TurnDays = b.TurnDays,
        Version = b.Version,
        Day = b.Day,
        Layout = CloneLayout(b.Layout),
        Stores = [.. b.Stores],
        StoreGold = b.StoreGold,
        History = [.. b.History],
        LastTurnDay = b.LastTurnDay,
        CreatedAt = b.CreatedAt,
    };

    internal static BastionLayout CloneLayout(BastionLayout l) =>
        new() { Special = [.. l.Special], Basic = [.. l.Basic], Pending = [.. l.Pending] };
}

/// <summary>The one thing the Bastion pages call: loads a Bastion with its linked heroes and the book data, edits a
/// working copy with the engine's rules checked first (an error string comes back when refused), and saves.</summary>
public sealed class BastionService(
    BastionRepository bastions,
    HeroRepository heroes,
    CampaignRepository campaigns,
    IBastionDataSource data,
    TimeProvider time,
    IRandomSource rng,
    ILogger<BastionService>? log = null,
    IBastionBonusSource? bonuses = null)
{
    /// <summary>A turn's die for a bonus that only an odd number gives: the book says "roll a die".</summary>
    private const int BonusDie = 6;

    public const int MinFunLevel = 5;
    public const int MaxFunLevel = 20;
    public const int MinHeroLevel = 5;

    public Task<List<BastionSummary>> ListAsync(long userId, CancellationToken ct = default) =>
        SummariesAsync(userId, onlyCampaignId: null, ct);

    private async Task<List<BastionSummary>> SummariesAsync(long userId, long? onlyCampaignId, CancellationToken ct)
    {
        var list = await bastions.ListAsync(userId);
        if (onlyCampaignId is { } only) list = list.Where(b => b.CampaignId == only).ToList();
        if (list.Count == 0) return [];
        var facilities = await data.GetFacilitiesAsync(ct);
        var rules = await data.GetRulesAsync(ct);
        var allHeroes = await heroes.GetAllByUserAsync(userId);
        var campaignsById = await CampaignMapAsync(userId);
        var links = await bastions.ListOwnHeroIdsAsync([.. list.Select(b => b.Id)], userId);
        var rows = new List<BastionSummary>();
        foreach (var b in list)
        {
            var ctx = Build(b, [.. links[b.Id]], allHeroes, campaignsById, facilities, rules);
            rows.Add(new BastionSummary(
                b.Id, b.Name, ctx.Heroes.Select(h => h.Name).ToList(), ctx.CampaignName,
                ctx.Plan.Slots.Sum(s => s.Used), ctx.Plan.Slots.Sum(s => s.Total),
                ctx.Plan.Picks.Count(p => p.Special && p.Unqualified),
                b.CampaignId, b.Day, b.Stores.Sum(s => s.Quantity), b.Version, ctx.Due));
        }
        return rows;
    }

    /// <summary>The campaign's Bastions with a turn due that this user is told about; see the repository.</summary>
    public Task<List<DueBastion>> ListDueAsync(long campaignId, long userId) => bastions.ListDueAsync(campaignId, userId);

    /// <summary>The list-page summaries of the user's Bastions tied to one campaign (empty when it is not the user's).</summary>
    public Task<List<BastionSummary>> ListForCampaignSummariesAsync(long campaignId, long userId, CancellationToken ct = default) =>
        SummariesAsync(userId, campaignId, ct);

    /// <summary>The user's Bastions that are tied to no campaign, for a live campaign that uses Bastions (else none). One whose linked heroes are not all in the campaign
    /// carries the reason it cannot be attached (the same rule <see cref="AttachToCampaignAsync"/> enforces).</summary>
    public async Task<List<AttachableBastion>> ListAttachableAsync(long campaignId, long userId)
    {
        var campaign = await campaigns.GetByIdAsync(campaignId, userId);
        // A campaign that is archived, or does not use Bastions, takes none (the repository refuses them too).
        if (campaign is null || campaign.ArchivedAt is not null || !campaign.UsesBastions) return [];
        var allHeroes = await heroes.GetAllByUserAsync(userId);
        var result = new List<AttachableBastion>();
        var free = (await bastions.ListAsync(userId)).Where(b => b.CampaignId is null).ToList();
        var links = await bastions.ListOwnHeroIdsAsync([.. free.Select(b => b.Id)], userId);
        foreach (var b in free)
        {
            var outside = links[b.Id]
                .Select(id => allHeroes.FirstOrDefault(h => h.Hero.Id == id)?.Hero)
                .FirstOrDefault(h => h is not null && h.CampaignId != campaignId);
            var reason = campaign.Edition != DndVersion.Edition2024 ? LinkMessage(LinkResult.WrongEdition)
                : outside is not null ? $"{outside.Name} is not in this campaign" : null;
            result.Add(new AttachableBastion(b.Id, b.Name, reason));
        }
        return result.OrderBy(b => b.Name).ToList();
    }

    /// <summary>Ties a free Bastion to one of the user's 2024 campaigns. The repository enforces ownership, edition and
    /// that every linked hero is in the campaign.</summary>
    public async Task<string?> AttachToCampaignAsync(long bastionId, long campaignId, long userId)
    {
        var row = await bastions.GetAsync(bastionId, userId);
        if (row is null) return BastionRepository.NotFoundMessage;
        if (row.CampaignId is not null && row.CampaignId != campaignId) return "That Bastion is already tied to another campaign.";
        var result = await bastions.SetCampaignAsync(bastionId, campaignId, userId, row.Version);
        return result == LinkResult.Ok ? null : LinkMessage(result);
    }

    /// <summary>Unties a Bastion from its campaign; heroes, Stores and turns are kept. <paramref name="expectedVersion"/>
    /// is the version the page showed (stale pages are refused).</summary>
    public async Task<string?> DetachFromCampaignAsync(long bastionId, long userId, uint? expectedVersion = null)
    {
        var result = await bastions.SetCampaignAsync(bastionId, null, userId, expectedVersion);
        return result == LinkResult.Ok ? null : LinkMessage(result);
    }

    /// <summary>Creates a Bastion already tied to the user's 2024 campaign.</summary>
    public async Task<(Bastion? Bastion, string? Error)> CreateForCampaignAsync(long userId, string name, long campaignId)
    {
        if (ValidateName(name) is { } invalid) return (null, invalid);
        var campaign = await campaigns.GetByIdAsync(campaignId, userId);
        if (campaign is null) return (null, LinkMessage(LinkResult.NotFound));
        if (campaign.Edition != DndVersion.Edition2024) return (null, LinkMessage(LinkResult.WrongEdition));
        var created = await bastions.CreateAsync(userId, name.Trim(), MinFunLevel);
        var result = await bastions.SetCampaignAsync(created.Id, campaignId, userId);
        if (result != LinkResult.Ok)
        {
            await bastions.DeleteAsync(created.Id, userId);
            return (null, LinkMessage(result));
        }
        return (await bastions.GetAsync(created.Id, userId), null);
    }

    /// <summary>Creates a Bastion in fun mode at level 5 with nothing picked yet; null when the name is blank.</summary>
    public async Task<Bastion?> CreateAsync(long userId, string name)
    {
        if (ValidateName(name) is not null) return null;
        return await bastions.CreateAsync(userId, name.Trim(), MinFunLevel);
    }

    public const int MaxNameLength = 80;

    /// <summary>Why a Bastion name is refused (blank or over 80 characters), or null when it is fine.</summary>
    public static string? ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "The Bastion needs a name.";
        return name.Trim().Length > MaxNameLength ? $"The name can be at most {MaxNameLength} characters." : null;
    }

    /// <summary>The Bastion with its heroes, book data and plan; null when it is not the user's.</summary>
    public async Task<BastionContext?> LoadAsync(long id, long userId, CancellationToken ct = default)
    {
        var bastion = await bastions.GetAsync(id, userId);
        if (bastion is null) return null;
        return await BuildFreshAsync(bastion, userId, ct);
    }

    // Everything the context holds, read from the database now: the Bastion's links, the heroes' latest sheets, the
    // campaign's edition and "uses Bastions" tick.
    private async Task<BastionContext> BuildFreshAsync(Bastion bastion, long userId, CancellationToken ct)
    {
        var facilities = await data.GetFacilitiesAsync(ct);
        var rules = await data.GetRulesAsync(ct);
        // The Bastion's links and heroes are its owner's, even when a Co-DM or the Owner of the campaign loads it for a turn.
        var allHeroes = await heroes.GetAllByUserAsync(bastion.UserId);
        var campaignsById = await CampaignMapAsync(userId);
        if (bastion.CampaignId is { } cid && !campaignsById.ContainsKey(cid)
            && await campaigns.GetByIdAsync(cid, userId) is { } own)
            campaignsById[cid] = own;
        var ctx = Build(bastion, await bastions.ListHeroIdsAsync(bastion.Id, userId), allHeroes, campaignsById, facilities, rules);
        if (bonuses is not null) ctx.Bonuses = await bonuses.GetAsync(ct);
        return ctx;
    }

    /// <summary>The other active heroes a turn's bonus can go to, for the campaign's Owner and Co-DMs.</summary>
    public async Task<List<(long Id, string Name)>> PartyAsync(BastionContext ctx, long userId) =>
        ctx.Saved.CampaignId is { } campaign
            ? [.. (await heroes.GetPartyAsync(campaign, userId)).Select(h => (h.Id, h.Name))]
            : [];

    // The user's campaigns with their edition and "uses Bastions" tick.
    private async Task<Dictionary<long, Campaign>> CampaignMapAsync(long userId) =>
        (await campaigns.GetMineFullAsync(userId)).ToDictionary(c => c.Id);

    private static BastionContext Build(
        Bastion bastion, IReadOnlyList<long> linkedIds, IReadOnlyList<HeroWithCampaign> allHeroes,
        IReadOnlyDictionary<long, Campaign> campaignsById, IReadOnlyList<FacilityData> facilities, BastionRules rules)
    {
        var campaign = bastion.CampaignId is { } cid ? campaignsById.GetValueOrDefault(cid) : null;
        var ctx = new BastionContext(bastion, campaign?.Name, facilities, rules) { CampaignDay = campaign?.Day };
        ApplyHeroes(ctx, linkedIds, allHeroes, campaignsById);
        ApplyTurns(ctx, bastion.CampaignId is not null, campaign is { UsesBastions: true, Edition: DndVersion.Edition2024 });
        return ctx;
    }

    /// <summary>Turns need a 2024 campaign ticked "uses Bastions" and at least one linked hero that contributes.</summary>
    private static void ApplyTurns(BastionContext ctx, bool hasCampaign, bool campaignUses)
    {
        var contributing = ctx.Heroes.Any(h => h.Flag is null);
        ctx.TurnsEnabled = campaignUses && contributing;
        ctx.TurnsHint = !hasCampaign || ctx.TurnsEnabled ? null
            : !campaignUses ? "Tick 'uses Bastions' on the campaign (a 2024 campaign) to take turns."
            : "Link a hero to take turns.";
    }

    private static void ApplyHeroes(
        BastionContext ctx, IReadOnlyList<long> linkedIds, IReadOnlyList<HeroWithCampaign> allHeroes,
        IReadOnlyDictionary<long, Campaign> campaignsById)
    {
        var linked = new List<LinkedHero>();
        var facts = new List<ContributorFacts>();
        foreach (var id in linkedIds)
        {
            var hero = allHeroes.FirstOrDefault(h => h.Hero.Id == id)?.Hero;
            if (hero is null) continue;
            var sheet = hero.LatestSnapshot?.Sheet ?? new CharacterSheet();
            var edition = hero.CampaignId is { } c && campaignsById.TryGetValue(c, out var camp) ? camp.Edition : hero.PracticeEdition;
            var flag = edition == DndVersion.Edition2024 ? null : Old2014;
            linked.Add(new LinkedHero(hero.Id, hero.Name, sheet.Level, HeroSummary.ClassLine(sheet), hero.CampaignId, flag));
            var fact = ContributorFacts.FromSheet(hero.Id, hero.Name, sheet);
            facts.Add(flag is null ? fact : fact.Excluded(flag));
        }
        ctx.Heroes = linked;
        ctx.HeroFacts = facts;
        Prune(ctx.Draft, linked.Select(h => h.Id).ToHashSet());
        ctx.Replan();
    }

    private const string Old2014 = "2014 hero — Bastions are 2024 rules";

    /// <summary>Drops special picks of heroes that are not linked (null-hero fun picks stay; the engine flags them
    /// when heroes are linked).</summary>
    internal static void Prune(Bastion b, ISet<long> linkedIds) =>
        b.Layout = new BastionLayout
        {
            Special = b.Layout.Special.Where(p => p.HeroId is null || linkedIds.Contains(p.HeroId.Value)).ToList(),
            Basic = b.Layout.Basic,
            Pending = b.Layout.Pending,
        };

    // ----- linking ---------------------------------------------------------------------------------------------

    /// <summary>The user's heroes that can be linked now: 2024, level 5 or more, not yet linked, and in the Bastion's
    /// campaign when it has one.</summary>
    public async Task<List<LinkableHero>> LinkableHeroesAsync(BastionContext ctx, long userId)
    {
        var edition2024 = (await campaigns.GetMovableTargetsAsync(userId, DndVersion.Edition2024)).Select(c => c.Id).ToHashSet();
        var linked = ctx.Heroes.Select(h => h.Id).ToHashSet();
        var result = new List<LinkableHero>();
        foreach (var h in (await heroes.GetAllByUserAsync(userId)).Select(r => r.Hero))
        {
            if (linked.Contains(h.Id)) continue;
            var is2024 = h.CampaignId is { } c ? edition2024.Contains(c) : h.PracticeEdition == DndVersion.Edition2024;
            if (!is2024) continue;
            if (ctx.Draft.CampaignId is { } bc && h.CampaignId != bc) continue;
            var sheet = h.LatestSnapshot?.Sheet ?? new CharacterSheet();
            if (sheet.Level < MinHeroLevel) continue;
            result.Add(new LinkableHero(h.Id, h.Name, sheet.Level, HeroSummary.ClassLine(sheet)));
        }
        return result;
    }

    public async Task<string?> LinkHeroAsync(BastionContext ctx, long heroId, long userId)
    {
        if (!(await LinkableHeroesAsync(ctx, userId)).Any(h => h.Id == heroId))
            return "That hero can't be linked: it must be a 2024 hero of level 5 or more" +
                   (ctx.Draft.CampaignId is null ? "." : " in this Bastion's campaign.");
        var result = await bastions.LinkHeroAsync(ctx.Draft.Id, heroId, userId, ctx.Saved.Version);
        if (result != LinkResult.Ok) return LinkMessage(result);
        await RefreshAsync(ctx, userId);
        return null;
    }

    public async Task<string?> UnlinkHeroAsync(BastionContext ctx, long heroId, long userId)
    {
        if (ctx.Heroes.All(h => h.Id != heroId)) return "That hero is not linked to this Bastion.";
        var result = await bastions.UnlinkHeroAsync(ctx.Draft.Id, heroId, userId, ctx.Saved.Version);
        if (result != LinkResult.Ok) return LinkMessage(result);
        await RefreshAsync(ctx, userId);
        return null;
    }

    /// <summary>Ties the Bastion to one of the user's 2024 campaigns, or to none (null).</summary>
    public async Task<string?> SetCampaignAsync(BastionContext ctx, long? campaignId, long userId)
    {
        var result = await bastions.SetCampaignAsync(ctx.Draft.Id, campaignId, userId, ctx.Saved.Version);
        if (result != LinkResult.Ok) return LinkMessage(result);
        await RefreshAsync(ctx, userId);
        return null;
    }

    public async Task<List<CampaignChoice>> CampaignChoicesAsync(long userId) =>
        (await campaigns.GetMovableTargetsAsync(userId, DndVersion.Edition2024))
            .Select(c => new CampaignChoice(c.Id, c.Name)).OrderBy(c => c.Name).ToList();

    /// <summary>The user's Bastions tied to a campaign, for the campaign page's card.</summary>
    public async Task<List<BastionLink>> ListForCampaignAsync(long campaignId, long userId) =>
        (await bastions.ListForCampaignAsync(campaignId, userId)).Select(b => new BastionLink(b.Id, b.Name)).ToList();

    /// <summary>The user's Bastions a hero is linked to, for the hero page's links.</summary>
    public async Task<List<BastionLink>> ListForHeroAsync(long heroId, long userId) =>
        (await bastions.ListForHeroAsync(heroId, userId)).Select(b => new BastionLink(b.Id, b.Name)).ToList();

    private static string LinkMessage(LinkResult r) => r switch
    {
        LinkResult.NotFound => "Not found.",
        LinkResult.WrongEdition => "Bastions are 2024 only.",
        LinkResult.OtherCampaign => "That hero is in another campaign than this Bastion.",
        LinkResult.Stale => BastionRepository.StaleMessage,
        LinkResult.Frozen => "That campaign is archived.",
        LinkResult.NoBastions => "That campaign does not use Bastions.",
        _ => "",
    };

    // Re-reads links and the campaign after a database change, keeping the working copy's unsaved picks.
    private async Task RefreshAsync(BastionContext ctx, long userId)
    {
        var fresh = await bastions.GetAsync(ctx.Draft.Id, userId);
        if (fresh is null) return;
        ctx.Saved = fresh;
        ctx.Draft.CampaignId = fresh.CampaignId;
        ctx.Draft.Version = fresh.Version;
        ctx.Draft.LastTurnDay = fresh.LastTurnDay;
        ctx.Draft.History = [.. fresh.History];
        if (fresh.CampaignId is not null) ctx.Draft.TurnDays = fresh.TurnDays; // not part of the plan there
        var campaignsById = await CampaignMapAsync(userId);
        var campaign = fresh.CampaignId is { } cid ? campaignsById.GetValueOrDefault(cid) : null;
        ctx.CampaignName = campaign?.Name;
        ctx.CampaignDay = campaign?.Day;
        ApplyHeroes(ctx, await bastions.ListHeroIdsAsync(ctx.Draft.Id, userId), await heroes.GetAllByUserAsync(userId), campaignsById);
        ApplyTurns(ctx, fresh.CampaignId is not null, campaign is { UsesBastions: true, Edition: DndVersion.Edition2024 });
    }

    // ----- working-copy edits (nothing is saved until SaveAsync) -----------------------------------------------

    /// <summary>Adds a special facility for a contributor (null hero = fun mode). Refused with the engine's reason.</summary>
    public string? AddSpecial(BastionContext ctx, long? heroId, string facility, FacilitySpace? space)
    {
        var reason = BastionEngine.CanAdd(ctx.Draft.Layout, ctx.Contributors, ctx.Facilities, ctx.Rules, heroId, facility);
        if (reason is not null) return reason;
        var data = ctx.Facility(facility)!;
        var chosen = PickSpace(data, space, out var spaceError);
        if (spaceError is not null) return spaceError;
        ctx.Draft.Layout.Special.Add(new SpecialPick(data.Name, heroId, chosen));
        ctx.Replan();
        return null;
    }

    public string? RemoveSpecial(BastionContext ctx, long? heroId, string facility)
    {
        var i = ctx.Draft.Layout.Special.FindIndex(p => p.HeroId == heroId && p.Facility.Equals(facility, StringComparison.OrdinalIgnoreCase));
        if (i < 0) return "That facility is not in this Bastion.";
        ctx.Draft.Layout.Special.RemoveAt(i);
        ctx.Replan();
        return null;
    }

    /// <summary>Gives a special pick to a linked hero (for a pick whose contributor is gone): refused with the engine's reason
    /// when that hero does not qualify or has no free slot. The space and busy day of the pick are kept.</summary>
    public string? ReassignSpecial(BastionContext ctx, long? fromHeroId, string facility, long toHeroId)
    {
        var list = ctx.Draft.Layout.Special;
        var i = list.FindIndex(p => p.HeroId == fromHeroId && p.Facility.Equals(facility, StringComparison.OrdinalIgnoreCase));
        if (i < 0) return "That facility is not in this Bastion.";
        var pick = list[i];
        var without = new BastionLayout
        {
            Special = list.Where((_, k) => k != i).ToList(),
            Basic = ctx.Draft.Layout.Basic,
            Pending = ctx.Draft.Layout.Pending,
        };
        var reason = BastionEngine.CanAdd(without, ctx.Contributors, ctx.Facilities, ctx.Rules, toHeroId, facility);
        if (reason is not null) return reason;
        list[i] = pick with { HeroId = toHeroId };
        ctx.Replan();
        return null;
    }

    public string? SetSpecialSpace(BastionContext ctx, long? heroId, string facility, FacilitySpace space)
    {
        var i = ctx.Draft.Layout.Special.FindIndex(p => p.HeroId == heroId && p.Facility.Equals(facility, StringComparison.OrdinalIgnoreCase));
        if (i < 0) return "That facility is not in this Bastion.";
        var data = ctx.Facility(facility);
        if (data is null) return "Facility not found in the book data";
        var chosen = PickSpace(data, space, out var error);
        if (error is not null) return error;
        ctx.Draft.Layout.Special[i] = ctx.Draft.Layout.Special[i] with { Space = chosen };
        ctx.Replan();
        return null;
    }

    /// <summary>Adds a basic facility; <paramref name="free"/> marks it as one of the two free starting ones.</summary>
    public string? AddBasic(BastionContext ctx, string facility, FacilitySpace space, bool free)
    {
        var reason = BastionEngine.CanAddBasic(ctx.Draft.Layout, ctx.Facilities, facility, space, free);
        if (reason is not null) return reason;
        var data = ctx.Facility(facility)!;
        var chosen = PickSpace(data, space, out var spaceError);
        if (spaceError is not null) return spaceError;
        ctx.Draft.Layout.Basic.Add(new BasicPick(data.Name, chosen, free));
        ctx.Replan();
        return null;
    }

    public string? RemoveBasic(BastionContext ctx, string facility)
    {
        var i = ctx.Draft.Layout.Basic.FindIndex(b => b.Facility.Equals(facility, StringComparison.OrdinalIgnoreCase));
        if (i < 0) return "That facility is not in this Bastion.";
        ctx.Draft.Layout.Basic.RemoveAt(i);
        ctx.Replan();
        return null;
    }

    /// <summary>Enlarges a basic facility one step (Cramped to Roomy, Roomy to Vast) using the book's enlarge table.</summary>
    public string? EnlargeBasic(BastionContext ctx, string facility)
    {
        var i = ctx.Draft.Layout.Basic.FindIndex(b => b.Facility.Equals(facility, StringComparison.OrdinalIgnoreCase));
        if (i < 0) return "That facility is not in this Bastion.";
        var pick = ctx.Draft.Layout.Basic[i];
        var step = ctx.Rules.Enlarge.FirstOrDefault(e => e.From == pick.Space);
        if (step is null) return $"{pick.Facility} is already as large as it gets.";
        ctx.Draft.Layout.Basic[i] = pick with { Space = step.To, BuiltAs = pick.BuiltAs ?? pick.Space };
        ctx.Replan();
        return null;
    }

    /// <summary>Fun mode only: the level and the focus ticks that stand in for a hero.</summary>
    public string? SetFun(BastionContext ctx, int level, FocusTicks ticks)
    {
        if (!ctx.FunMode) return "Level and focus come from the linked heroes.";
        if (level is < MinFunLevel or > MaxFunLevel) return $"Level must be {MinFunLevel} to {MaxFunLevel}.";
        ctx.Draft.FunLevel = level;
        ctx.Draft.FunTicks = ticks;
        ctx.Replan();
        return null;
    }

    private static FacilitySpace PickSpace(FacilityData data, FacilitySpace? space, out string? error)
    {
        error = null;
        if (space is not { } wanted)
            return data.Spaces.Count > 0 ? data.Spaces[0] : FacilitySpace.Cramped;
        if (!data.Spaces.Contains(wanted))
            error = $"{data.Name} comes in {string.Join(", ", data.Spaces.Select(s => s.Label()))}, not {wanted.Label()}.";
        return wanted;
    }

    // ----- saving ----------------------------------------------------------------------------------------------

    /// <summary>Saves the working copy: picks of unlinked heroes are dropped, and one History entry lists what changed.
    /// Returns an error string, or null on success (the context is then in step with the database).</summary>
    public async Task<string?> SaveAsync(BastionContext ctx, long userId)
    {
        var draft = ctx.Draft;
        if (ValidateName(draft.Name) is { } nameError) return nameError;
        if (ValidateTurnDays(draft.TurnDays) is { } daysError) return daysError;
        draft.Name = draft.Name.Trim();
        Prune(draft, ctx.Heroes.Select(h => h.Id).ToHashSet());
        draft.Version = ctx.Saved.Version;
        var changes = Describe(ctx.Saved, draft, ctx.Facilities);
        var before = draft.History;
        if (changes.Count > 0)
            draft.History = [.. draft.History, new BastionChange(time.GetUtcNow().UtcDateTime, string.Join("; ", changes))];
        var error = await bastions.SaveAsync(draft, userId);
        if (error is not null)
        {
            draft.History = before;
            return error;
        }
        ctx.Saved = BastionContext.Clone(draft);
        ctx.Replan();
        return null;
    }

    public const int MinTurnDays = 1;
    public const int MaxTurnDays = 28;

    private static string? ValidateTurnDays(int days) =>
        days is < MinTurnDays or > MaxTurnDays ? $"Turn length must be {MinTurnDays} to {MaxTurnDays} days." : null;

    /// <summary>What History says about a new turn length.</summary>
    internal static string TurnDaysText(int from, int to) => $"Turn length {from} to {to} days";

    /// <summary>Sets the turn length in a campaign, for its Owner and Co-DMs; an error string, or null when saved.</summary>
    public async Task<string?> SetTurnDaysAsync(BastionContext ctx, int days, long userId)
    {
        if (ValidateTurnDays(days) is { } invalid) return invalid;
        var set = await bastions.SetTurnDaysAsync(ctx.Saved.Id, days, userId, ctx.Saved.Version);
        if (set.Error is not null) return set.Error;
        foreach (var copy in new[] { ctx.Saved, ctx.Draft })
        {
            copy.TurnDays = set.TurnDays;
            copy.History = [.. set.History];
            copy.Version = set.Version;
        }
        return null;
    }

    // ----- turns -----------------------------------------------------------------------------------------------

    /// <summary>Takes one turn on the saved Bastion: refused (error string, nothing saved) when the Bastion has no
    /// campaign or the campaign is not ticked "uses Bastions", when there are unsaved edits, or when the engine refuses
    /// an order. On success the turn and the new state (day, busy facilities, stores, gold) are saved together.</summary>
    public async Task<string?> TakeTurnAsync(BastionContext ctx, BastionTurnRequest request, long userId)
    {
        if (ctx.Dirty)
            return "Save your changes to the Bastion before taking a turn.";
        if (!request.Maintain)
            foreach (var o in request.Orders)
            {
                if (o.TypedGp < 0 || o.GoldIn < 0) return "Gold can't be negative.";
                if (o.ProduceQuantity < 1) return "Quantity must be at least 1.";
            }

        // Everything the turn depends on is read again now: the Bastion row, the campaign's tick and edition, the linked
        // heroes' latest sheets. The page's copy may be old.
        var row = await bastions.GetAsync(ctx.Saved.Id, userId);
        if (row is null) return BastionRepository.NotFoundMessage;
        if (row.Version != ctx.Saved.Version) return BastionRepository.StaleMessage;
        var fresh = await BuildFreshAsync(row, userId, CancellationToken.None);
        if (!fresh.TurnsEnabled)
            return fresh.TurnsHint ?? "Turns need a campaign that uses Bastions.";

        var plan = BastionEngine.Plan(fresh.Saved.Layout, fresh.Contributors, fresh.Facilities, fresh.Rules);
        var last = await bastions.LastTurnNumberAsync(row.Id, userId);
        var result = BastionTurns.Resolve(
            row, plan, request, fresh.Rules, fresh.Facilities, max => rng.Next(1, max + 1), last + 1);
        if (result.Error is not null) return result.Error;

        var record = result.Record!;
        var updated = result.Updated!;
        var gifts = new List<BoonGift>();
        if (request.Bonuses is { Count: > 0 } choices)
        {
            var turns = (await bastions.ListTurnsAsync(row.Id, userId)).Select(t => t.Record).ToList();
            var offers = BastionBonusOffers.For(
                row, plan, request.Orders, request.Maintain, fresh.Facilities, fresh.Rules, turns, fresh.Bonuses);
            if (Choose(offers, choices, gifts, record) is { } refused) return refused;
        }

        var turn = new BastionTurn { Number = record.Number, Day = record.Day, Record = record };
        var error = await bastions.SaveTurnAsync(updated, turn, userId, row.Day, gifts, r =>
            $"Turn {r.Number}: " + (r.Lines.Count > 0 ? string.Join("; ", r.Lines) : "nothing ordered"));
        if (error is not null) return error;

        ctx.Saved = BastionContext.Clone(updated);
        ctx.CampaignDay = fresh.CampaignDay;
        ctx.Draft.LastTurnDay = updated.LastTurnDay;
        ctx.Draft.Day = updated.Day;
        ctx.Draft.Version = updated.Version;
        ctx.Draft.Layout = BastionContext.CloneLayout(updated.Layout);
        ctx.Draft.Stores = [.. updated.Stores];
        ctx.Draft.StoreGold = updated.StoreGold;
        ctx.Draft.History = [.. updated.History];
        ctx.Replan();
        return null;
    }

    // The page sends only choices: what is offered is worked out here, and the dice are rolled here. Returns why a choice
    // is refused.
    private string? Choose(
        IReadOnlyList<BonusOffer> offers, IReadOnlyList<BonusChoice> choices, List<BoonGift> gifts,
        BastionTurnRecord record)
    {
        var taken = new HashSet<(BonusOffer Offer, long? Hero)>();
        foreach (var choice in choices)
        {
            var here = offers.Where(o => o.FacilityHeroId == choice.FacilityHeroId
                                         && o.Facility.Equals(choice.Facility, StringComparison.OrdinalIgnoreCase)).ToList();
            var offer = here.FirstOrDefault(o => o.Bonuses.Any(b => b.Key == choice.Key));
            if (offer is null)
                return choice.Key.Length == 0 && here.Count > 0
                    ? BastionBonusTexts.ChooseBonus(choice.Facility)
                    : BastionBonusTexts.NotOffered(choice.Facility);
            if (!taken.Add((offer, offer.EveryHero ? choice.HeroId : null))) return BastionBonusTexts.OnlyOne(offer.Facility);

            var bonus = offer.Bonuses.First(b => b.Key == choice.Key);
            var picks = choice.Picks;
            if (bonus.Effect.Kind == BonusEffectKind.Skill)
            {
                if (picks.Count != bonus.Effect.Count || picks.Distinct().Count() != picks.Count
                    || !picks.All(p => bonus.Effect.From?.Contains(p) == true))
                    return BastionBonusTexts.ChooseSkill(bonus);
            }
            else if (picks.Count > 0)
            {
                return BastionBonusTexts.NotOffered(offer.Facility);
            }

            int? rolled = bonus.OddRollOnly ? rng.Next(1, BonusDie + 1) : null;
            if (rolled is { } face && !BoonRules.Gives(bonus, face))
            {
                record.Lines.Add(BastionBonusTexts.Nothing(offer.Facility, face));
                continue;
            }

            if (bonus.Effect.Kind == BonusEffectKind.Saves)
                picks = BoonRules.RollPicks(bonus.Effect, size => rng.Next(1, size + 1));
            gifts.Add(new BoonGift(offer.Facility, choice.HeroId, bonus, offer.Level, picks, rolled));
        }

        return null;
    }

    /// <summary>The turn log, newest first.</summary>
    public async Task<List<BastionTurn>> TurnsAsync(BastionContext ctx, long userId) =>
        await bastions.ListTurnsAsync(ctx.Saved.Id, userId);

    /// <summary>Moves ONE unit of a stored item into a linked hero's Equipment (a new snapshot of the hero) and takes it
    /// out of the Stores. Refused (error string, nothing changed) when the hero is not linked to this Bastion or not the
    /// user's, or the item is not in the Stores.</summary>
    public async Task<string?> GiveToHeroAsync(BastionContext ctx, string itemName, long heroId, long userId)
    {
        // The link is checked in the database, not on the page's copy, which may be stale.
        if (!(await bastions.ListHeroIdsAsync(ctx.Saved.Id, userId)).Contains(heroId))
            return "That hero is not linked to this Bastion.";
        var hero = await heroes.GetForUserAsync(heroId, userId);
        if (hero is null) return "Hero not found.";
        if (hero.Value.Hero.LatestSnapshot is not { } latest) return "That hero has no character sheet yet.";
        if (latest.Sheet.Unreadable) return UnreadableSheetException.Text;

        var take = await bastions.TakeFromStoresAsync(ctx.Saved.Id, itemName, userId, ctx.Saved.Version);
        if (take.Error is not null) return take.Error;
        try
        {
            var sheet = latest.Sheet;
            EquipmentLines.Add(sheet.Equipment, itemName);
            var label = $"Bastion: received {itemName}";
            if (SaveSnapshot is { } save) await save(userId, heroId, latest.SessionNumber, label, sheet);
            else await heroes.SaveSnapshotAsync(userId, heroId, latest.SessionNumber, label, sheet, latest.Id);
        }
        catch (Exception e)
        {
            uint? version = null;
            try
            {
                version = await bastions.ReturnToStoresAsync(ctx.Saved.Id, itemName, userId);
            }
            catch (Exception undo)
            {
                log?.LogError(undo, "Could not put {Item} back into the Stores of Bastion {Bastion} after a failed give", itemName, ctx.Saved.Id);
            }
            if (version is not { } now || e is not (HeroChangedException or HeroInFightException)) throw;
            // The item is back in the Stores, which moved the version: the next press must not be refused as stale.
            ctx.Saved.Version = now;
            ctx.Draft.Version = now;
            return e.Message;
        }
        ctx.Saved.Stores = [.. take.Stores!];
        ctx.Draft.Stores = [.. take.Stores!];
        ctx.Saved.Version = take.Version;
        ctx.Draft.Version = take.Version;
        return null;
    }

    /// <summary>Takes <paramref name="amount"/> GP out of the Stores (a hero's sheet has no gold to move it to), recorded
    /// in History. Refused for a stale page, an amount below 1 or more than the Stores hold.</summary>
    public async Task<string?> SpendFromStoresAsync(BastionContext ctx, int amount, long userId)
    {
        var spend = await bastions.SpendGoldAsync(
            ctx.Saved.Id, amount, $"Spent {N(amount)} GP from the Stores", userId, ctx.Saved.Version);
        if (spend.Error is not null) return spend.Error;
        ctx.Saved.StoreGold = spend.StoreGold;
        ctx.Draft.StoreGold = spend.StoreGold;
        ctx.Saved.History = [.. spend.History];
        ctx.Draft.History = [.. spend.History];
        ctx.Saved.Version = spend.Version;
        ctx.Draft.Version = spend.Version;
        return null;
    }

    /// <summary>Test seam: replaces the hero snapshot save of <see cref="GiveToHeroAsync"/>.</summary>
    internal Func<long, long, int, string, CharacterSheet, Task>? SaveSnapshot { get; set; }

    public Task DeleteAsync(long id, long userId) => bastions.DeleteAsync(id, userId);

    /// <summary>What differs between two versions of a Bastion, in the words History shows.</summary>
    internal static List<string> Describe(Bastion before, Bastion after, IReadOnlyList<FacilityData> facilities)
    {
        var lines = new List<string>();
        if (!before.Name.Equals(after.Name, StringComparison.Ordinal))
            lines.Add($"Renamed to {after.Name}");
        if (before.FunLevel != after.FunLevel)
            lines.Add($"Level {before.FunLevel} to {after.FunLevel}");
        if (before.FunTicks != after.FunTicks)
            lines.Add("Focus ticks changed");
        if (before.TurnDays != after.TurnDays)
            lines.Add(TurnDaysText(before.TurnDays, after.TurnDays));

        foreach (var p in after.Layout.Special.Where(p => before.Layout.Special.All(q => !Same(q, p))))
            lines.Add($"Added {p.Facility} ({p.Space})");
        foreach (var p in before.Layout.Special.Where(p => after.Layout.Special.All(q => !Same(q, p))))
            lines.Add($"Removed {p.Facility}");
        foreach (var p in after.Layout.Special)
        {
            var old = before.Layout.Special.FirstOrDefault(q => Same(q, p));
            if (old is not null && old.Space != p.Space)
                lines.Add($"{p.Facility} {old.Space} to {p.Space}");
        }

        foreach (var b in after.Layout.Basic.Where(b => before.Layout.Basic.All(q => !q.Facility.Equals(b.Facility, StringComparison.OrdinalIgnoreCase))))
            lines.Add($"Added {b.Facility} ({b.Space}{(b.Free ? ", free" : "")})");
        foreach (var b in before.Layout.Basic.Where(b => after.Layout.Basic.All(q => !q.Facility.Equals(b.Facility, StringComparison.OrdinalIgnoreCase))))
            lines.Add($"Removed {b.Facility}");
        foreach (var b in after.Layout.Basic)
        {
            var old = before.Layout.Basic.FirstOrDefault(q => q.Facility.Equals(b.Facility, StringComparison.OrdinalIgnoreCase));
            if (old is not null && old.Space != b.Space)
                lines.Add($"Enlarged {b.Facility} {old.Space} to {b.Space}");
        }

        return lines;

        static bool Same(SpecialPick a, SpecialPick b) =>
            a.HeroId == b.HeroId && a.Facility.Equals(b.Facility, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>"1,234 GP"-style number for the pages.</summary>
    public static string N(int value) => value.ToString("N0", CultureInfo.InvariantCulture);
}