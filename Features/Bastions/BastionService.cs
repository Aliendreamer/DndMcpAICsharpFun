using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>A hero linked to a Bastion, as the pages show it.</summary>
public sealed record LinkedHero(long Id, string Name, int Level, string ClassLine, long? CampaignId);

/// <summary>A hero that can still be linked (2024, level 5 or more, in the Bastion's campaign when it has one).</summary>
public sealed record LinkableHero(long Id, string Name, int Level, string ClassLine);

/// <summary>A 2024 campaign a Bastion can be tied to.</summary>
public sealed record CampaignChoice(long Id, string Name);

/// <summary>A Bastion as a link on a campaign or hero page.</summary>
public sealed record BastionLink(long Id, string Name);

/// <summary>One row of the Bastions list.</summary>
public sealed record BastionSummary(
    long Id, string Name, IReadOnlyList<string> HeroNames, string? CampaignName, int SpecialUsed, int SpecialTotal);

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
    public IReadOnlyList<LinkedHero> Heroes { get; internal set; } = [];

    /// <summary>True only when the Bastion has a campaign that is ticked "uses Bastions" (the Turns tab needs it).</summary>
    public bool TurnsEnabled { get; internal set; }
    public IReadOnlyList<FacilityData> Facilities { get; }
    public BastionRules Rules { get; }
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
        Id = b.Id, UserId = b.UserId, Name = b.Name, CampaignId = b.CampaignId, FunLevel = b.FunLevel,
        FunTicks = b.FunTicks, TurnDays = b.TurnDays, Day = b.Day, Layout = CloneLayout(b.Layout),
        Stores = [.. b.Stores], StoreGold = b.StoreGold, History = [.. b.History], CreatedAt = b.CreatedAt,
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
    ILogger<BastionService>? log = null)
{
    public const int MinFunLevel = 5;
    public const int MaxFunLevel = 20;
    public const int MinHeroLevel = 5;

    public async Task<List<BastionSummary>> ListAsync(long userId, CancellationToken ct = default)
    {
        var list = await bastions.ListAsync(userId);
        if (list.Count == 0) return [];
        var facilities = await data.GetFacilitiesAsync(ct);
        var rules = await data.GetRulesAsync(ct);
        var allHeroes = await heroes.GetAllByUserAsync(userId);
        var campaignNames = (await campaigns.GetAllAsync(userId)).ToDictionary(c => c.Id, c => c.Name);
        var rows = new List<BastionSummary>();
        foreach (var b in list)
        {
            var ctx = Build(b, await bastions.ListHeroIdsAsync(b.Id, userId), allHeroes, campaignNames, facilities, rules);
            rows.Add(new BastionSummary(
                b.Id, b.Name, ctx.Heroes.Select(h => h.Name).ToList(), ctx.CampaignName,
                ctx.Plan.Slots.Sum(s => s.Used), ctx.Plan.Slots.Sum(s => s.Total)));
        }
        return rows;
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
        var facilities = await data.GetFacilitiesAsync(ct);
        var rules = await data.GetRulesAsync(ct);
        var allHeroes = await heroes.GetAllByUserAsync(userId);
        var campaignNames = (await campaigns.GetAllAsync(userId)).ToDictionary(c => c.Id, c => c.Name);
        var ctx = Build(bastion, await bastions.ListHeroIdsAsync(id, userId), allHeroes, campaignNames, facilities, rules);
        ctx.TurnsEnabled = await UsesBastionsAsync(bastion.CampaignId, userId);
        return ctx;
    }

    private async Task<bool> UsesBastionsAsync(long? campaignId, long userId) =>
        campaignId is { } cid && (await campaigns.GetByIdAsync(cid, userId)) is { UsesBastions: true, Edition: DndVersion.Edition2024 };

    private static BastionContext Build(
        Bastion bastion, IReadOnlyList<long> linkedIds, IReadOnlyList<HeroWithCampaign> allHeroes,
        IReadOnlyDictionary<long, string> campaignNames, IReadOnlyList<FacilityData> facilities, BastionRules rules)
    {
        var ctx = new BastionContext(
            bastion, bastion.CampaignId is { } cid ? campaignNames.GetValueOrDefault(cid) : null, facilities, rules);
        ApplyHeroes(ctx, linkedIds, allHeroes);
        return ctx;
    }

    private static void ApplyHeroes(BastionContext ctx, IReadOnlyList<long> linkedIds, IReadOnlyList<HeroWithCampaign> allHeroes)
    {
        var linked = new List<LinkedHero>();
        var facts = new List<ContributorFacts>();
        foreach (var id in linkedIds)
        {
            var hero = allHeroes.FirstOrDefault(h => h.Hero.Id == id)?.Hero;
            if (hero is null) continue;
            var sheet = hero.LatestSnapshot?.Sheet ?? new CharacterSheet();
            linked.Add(new LinkedHero(hero.Id, hero.Name, sheet.Level, HeroSummary.ClassLine(sheet), hero.CampaignId));
            facts.Add(ContributorFacts.FromSheet(hero.Id, hero.Name, sheet));
        }
        ctx.Heroes = linked;
        ctx.HeroFacts = facts;
        Prune(ctx.Draft, linked.Select(h => h.Id).ToHashSet());
        ctx.Replan();
    }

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
        var edition2024 = (await campaigns.GetByEditionAsync(userId, DndVersion.Edition2024)).Select(c => c.Id).ToHashSet();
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
        var result = await bastions.LinkHeroAsync(ctx.Draft.Id, heroId, userId);
        if (result != LinkResult.Ok) return LinkMessage(result);
        await RefreshAsync(ctx, userId);
        return null;
    }

    public async Task<string?> UnlinkHeroAsync(BastionContext ctx, long heroId, long userId)
    {
        if (ctx.Heroes.All(h => h.Id != heroId)) return "That hero is not linked to this Bastion.";
        await bastions.UnlinkHeroAsync(ctx.Draft.Id, heroId, userId);
        await RefreshAsync(ctx, userId);
        return null;
    }

    /// <summary>Ties the Bastion to one of the user's 2024 campaigns, or to none (null).</summary>
    public async Task<string?> SetCampaignAsync(BastionContext ctx, long? campaignId, long userId)
    {
        var result = await bastions.SetCampaignAsync(ctx.Draft.Id, campaignId, userId);
        if (result != LinkResult.Ok) return LinkMessage(result);
        await RefreshAsync(ctx, userId);
        return null;
    }

    public async Task<List<CampaignChoice>> CampaignChoicesAsync(long userId) =>
        (await campaigns.GetByEditionAsync(userId, DndVersion.Edition2024))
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
        _ => "",
    };

    // Re-reads links and the campaign after a database change, keeping the working copy's unsaved picks.
    private async Task RefreshAsync(BastionContext ctx, long userId)
    {
        var fresh = await bastions.GetAsync(ctx.Draft.Id, userId);
        if (fresh is null) return;
        ctx.Saved = fresh;
        ctx.Draft.CampaignId = fresh.CampaignId;
        var campaignNames = (await campaigns.GetAllAsync(userId)).ToDictionary(c => c.Id, c => c.Name);
        ctx.CampaignName = fresh.CampaignId is { } cid ? campaignNames.GetValueOrDefault(cid) : null;
        ctx.TurnsEnabled = await UsesBastionsAsync(fresh.CampaignId, userId);
        ApplyHeroes(ctx, await bastions.ListHeroIdsAsync(ctx.Draft.Id, userId), await heroes.GetAllByUserAsync(userId));
    }

    // ----- working-copy edits (nothing is saved until SaveAsync) -----------------------------------------------

    /// <summary>Adds a special facility for a contributor (null hero = fun mode). Refused with the engine's reason.</summary>
    public string? AddSpecial(BastionContext ctx, long? heroId, string facility, string? space)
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
            Special = list.Where((_, k) => k != i).ToList(), Basic = ctx.Draft.Layout.Basic, Pending = ctx.Draft.Layout.Pending,
        };
        var reason = BastionEngine.CanAdd(without, ctx.Contributors, ctx.Facilities, ctx.Rules, toHeroId, facility);
        if (reason is not null) return reason;
        list[i] = pick with { HeroId = toHeroId };
        ctx.Replan();
        return null;
    }

    public string? SetSpecialSpace(BastionContext ctx, long? heroId, string facility, string space)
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
    public string? AddBasic(BastionContext ctx, string facility, string space, bool free)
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
        var step = ctx.Rules.Enlarge.FirstOrDefault(e => e.From.Equals(pick.Space, StringComparison.OrdinalIgnoreCase));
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

    private static string PickSpace(FacilityData data, string? space, out string? error)
    {
        error = null;
        if (string.IsNullOrWhiteSpace(space))
            return data.Spaces.FirstOrDefault() ?? "Cramped";
        var match = data.Spaces.FirstOrDefault(s => s.Equals(space, StringComparison.OrdinalIgnoreCase));
        if (match is null)
        {
            error = $"{data.Name} comes in {string.Join(", ", data.Spaces)}, not {space}.";
            return space;
        }
        return match;
    }

    // ----- saving ----------------------------------------------------------------------------------------------

    /// <summary>Saves the working copy: picks of unlinked heroes are dropped, and one History entry lists what changed.
    /// Returns an error string, or null on success (the context is then in step with the database).</summary>
    public async Task<string?> SaveAsync(BastionContext ctx, long userId)
    {
        var draft = ctx.Draft;
        if (ValidateName(draft.Name) is { } nameError) return nameError;
        draft.Name = draft.Name.Trim();
        Prune(draft, ctx.Heroes.Select(h => h.Id).ToHashSet());
        var changes = Describe(ctx.Saved, draft, ctx.Facilities);
        if (changes.Count > 0)
            draft.History = [.. draft.History, new BastionChange(time.GetUtcNow().UtcDateTime, string.Join("; ", changes))];
        if (!await bastions.SaveAsync(draft, userId)) return "Bastion not found.";
        ctx.Saved = BastionContext.Clone(draft);
        ctx.Replan();
        return null;
    }

    // ----- turns -----------------------------------------------------------------------------------------------

    /// <summary>Takes one turn on the saved Bastion: refused (error string, nothing saved) when the Bastion has no
    /// campaign or the campaign is not ticked "uses Bastions", when there are unsaved edits, or when the engine refuses
    /// an order. On success the turn and the new state (day, busy facilities, stores, gold) are saved together.</summary>
    public async Task<string?> TakeTurnAsync(BastionContext ctx, BastionTurnRequest request, long userId)
    {
        if (!ctx.TurnsEnabled)
            return "Turns need a campaign that uses Bastions.";
        if (ctx.Dirty)
            return "Save your changes to the Bastion before taking a turn.";

        if (!request.Maintain)
            foreach (var o in request.Orders)
            {
                if (o.TypedGp < 0 || o.GoldIn < 0) return "Gold can't be negative.";
                if (o.ProduceQuantity < 1) return "Quantity must be at least 1.";
            }

        var plan = BastionEngine.Plan(ctx.Saved.Layout, ctx.Contributors, ctx.Facilities, ctx.Rules);
        var last = await bastions.LastTurnNumberAsync(ctx.Saved.Id, userId);
        var result = BastionTurns.Resolve(
            ctx.Saved, plan, request, ctx.Rules, ctx.Facilities, max => Random.Shared.Next(1, max + 1), last + 1);
        if (result.Error is not null) return result.Error;

        var record = result.Record!;
        var updated = result.Updated!;
        updated.History = [.. updated.History, new BastionChange(
            time.GetUtcNow().UtcDateTime, $"Turn {record.Number}: " + (record.Lines.Count > 0 ? string.Join("; ", record.Lines) : "nothing ordered"))];
        var turn = new BastionTurn { Number = record.Number, Day = record.Day, Record = record };
        var error = await bastions.SaveTurnAsync(updated, turn, userId, ctx.Saved.Day);
        if (error is not null) return error;

        ctx.Saved = BastionContext.Clone(updated);
        ctx.Draft.Day = updated.Day;
        ctx.Draft.Layout = BastionContext.CloneLayout(updated.Layout);
        ctx.Draft.Stores = [.. updated.Stores];
        ctx.Draft.StoreGold = updated.StoreGold;
        ctx.Draft.History = [.. updated.History];
        ctx.Replan();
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

        var stores = await bastions.TakeFromStoresAsync(ctx.Saved.Id, itemName, userId);
        if (stores is null) return "Not in the Stores any more.";
        try
        {
            var sheet = latest.Sheet;
            sheet.Equipment = [.. sheet.Equipment, itemName];
            var label = $"Bastion: received {itemName}";
            if (SaveSnapshot is { } save) await save(userId, heroId, latest.SessionNumber, label, sheet);
            else await heroes.SaveSnapshotAsync(userId, heroId, latest.SessionNumber, label, sheet);
        }
        catch
        {
            try
            {
                await bastions.ReturnToStoresAsync(ctx.Saved.Id, itemName, userId);
            }
            catch (Exception undo)
            {
                log?.LogError(undo, "Could not put {Item} back into the Stores of Bastion {Bastion} after a failed give", itemName, ctx.Saved.Id);
            }
            throw;
        }
        ctx.Saved.Stores = [.. stores];
        ctx.Draft.Stores = [.. stores];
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

        foreach (var p in after.Layout.Special.Where(p => before.Layout.Special.All(q => !Same(q, p))))
            lines.Add($"Added {p.Facility} ({p.Space})");
        foreach (var p in before.Layout.Special.Where(p => after.Layout.Special.All(q => !Same(q, p))))
            lines.Add($"Removed {p.Facility}");
        foreach (var p in after.Layout.Special)
        {
            var old = before.Layout.Special.FirstOrDefault(q => Same(q, p));
            if (old is not null && !old.Space.Equals(p.Space, StringComparison.OrdinalIgnoreCase))
                lines.Add($"{p.Facility} {old.Space} to {p.Space}");
        }

        foreach (var b in after.Layout.Basic.Where(b => before.Layout.Basic.All(q => !q.Facility.Equals(b.Facility, StringComparison.OrdinalIgnoreCase))))
            lines.Add($"Added {b.Facility} ({b.Space}{(b.Free ? ", free" : "")})");
        foreach (var b in before.Layout.Basic.Where(b => after.Layout.Basic.All(q => !q.Facility.Equals(b.Facility, StringComparison.OrdinalIgnoreCase))))
            lines.Add($"Removed {b.Facility}");
        foreach (var b in after.Layout.Basic)
        {
            var old = before.Layout.Basic.FirstOrDefault(q => q.Facility.Equals(b.Facility, StringComparison.OrdinalIgnoreCase));
            if (old is not null && !old.Space.Equals(b.Space, StringComparison.OrdinalIgnoreCase))
                lines.Add($"Enlarged {b.Facility} {old.Space} to {b.Space}");
        }

        return lines;

        static bool Same(SpecialPick a, SpecialPick b) =>
            a.HeroId == b.HeroId && a.Facility.Equals(b.Facility, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>"1,234 GP"-style number for the pages.</summary>
    public static string N(int value) => value.ToString("N0", CultureInfo.InvariantCulture);
}
