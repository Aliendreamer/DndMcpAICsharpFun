using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Features.StartingGear;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <param name="ScoreMethod">"pointbuy", "array" or "manual".</param>
/// <param name="Increases">Origin ability increases keyed "STR".."CHA" (any case; normalised here). For a 2014 species
/// that is not a custom origin these are only the player's picks from the species "choose" block: the fixed bonuses
/// come from the corpus, never from the client.</param>
/// <param name="Level1Choices">The answers to the level-1 <see cref="StepPlan"/> choices, keyed as in the plan.</param>
/// <param name="Subrace">A 2014 subrace of <paramref name="Species"/>; null when none.</param>
/// <param name="ExtraGrants">Typed picks for grants the books leave open, keyed "Language", "Tool" or "Skill"
/// (comma-separated names).</param>
/// <param name="SpeciesSource">The book of the species the player picked (same-named entries exist); null takes the first.</param>
/// <param name="BackgroundSource">The same for the background.</param>
/// <param name="Gear">The starting equipment; null decides it later.</param>
public sealed record NewHeroInput(
    string Name, DndVersion Edition, string Species, string Background, string Class, string ScoreMethod,
    AbilityScores Scores, Dictionary<string, int> Increases, bool CustomOrigin, Dictionary<string, string> Level1Choices,
    string? Subrace = null, Dictionary<string, string>? ExtraGrants = null, string Alignment = "", int? BuildId = null,
    string? SpeciesSource = null, string? BackgroundSource = null, GearChoice? Gear = null);

public sealed record CreateResult(long? HeroId, string? Error);

/// <summary>Builds a practice hero: validates the origin, applies level 1 through the engine, saves hero and snapshot.
/// Nothing is saved unless every check and the engine step pass.</summary>
public sealed class HeroCreationService(
    LevelUpEngine engine, IClassDataSource classes, IOriginData origins, HeroRepository heroes, PopularBuildRepository builds,
    BuildRequirementService requirements, ILanguageCatalog languages, IStartingGearSource gearBooks, IEquipmentCatalog equipment)
{
    private static readonly string[] GrantKinds = ["Language", "Tool", "Skill", "Feat"];

    /// <summary>How the description of a species trait or a background feature starts; such a feature is no feat.</summary>
    internal const string SpeciesTraitMark = "Species trait", BackgroundFeatureMark = "Background feature";

    public async Task<CreateResult> CreateAsync(long userId, NewHeroInput input, CancellationToken ct)
    {
        var name = input.Name?.Trim() ?? "";
        if (name.Length == 0) return Fail("Give the hero a name");
        if (string.IsNullOrWhiteSpace(input.Class)) return Fail("Pick a class");
        if (string.IsNullOrWhiteSpace(input.Species)) return Fail("Pick a species");
        if (string.IsNullOrWhiteSpace(input.Background)) return Fail("Pick a background");
        if (Alignments.Normalize(input.Alignment) is not { } alignment) return Fail("Pick an alignment");

        PopularBuild? chosenBuild = null;
        if (input.BuildId is { } buildId)
        {
            if (await builds.GetAsync(buildId, ct) is not { } build) return Fail("That build no longer exists");
            if (!BuildEdition.Matches(build, input.Edition)) return Fail($"That build is for {build.Edition}");
            chosenBuild = build;
        }

        if (AbilityScoreRules.Validate(input.ScoreMethod, input.Scores) is { } scoreError) return Fail(scoreError);

        var sent = new Dictionary<string, int>();
        foreach (var (key, amount) in input.Increases ?? [])
        {
            var k = key.Trim().ToUpperInvariant();
            if (amount != 0) sent[k] = sent.GetValueOrDefault(k) + amount;
        }

        var label = input.Edition == DndVersion.Edition2024 ? "2024" : "2014";
        if (await classes.GetClassAsync(input.Class, input.Edition, ct) is null)
            return Fail($"{input.Class} is not in the {label} books on file");

        var parts = new List<SpeciesInfo>();
        if (await origins.GetSpeciesAsync(input.Species.Trim(), input.Edition, ct, input.SpeciesSource) is not { } race)
            return Fail($"{input.Species.Trim()} is not a {label} species in the books on file");
        parts.Add(race);
        if (input.Edition == DndVersion.Edition2014 && !string.IsNullOrWhiteSpace(input.Subrace))
        {
            if (await origins.GetSubraceAsync(input.Subrace.Trim(), input.Species.Trim(), ct) is not { } sub)
                return Fail($"{input.Subrace.Trim()} is not a {input.Species.Trim()} subrace in the books on file");
            parts.Add(sub);
        }
        var bg = await origins.GetBackgroundAsync(input.Background.Trim(), input.Edition, ct, input.BackgroundSource);
        if (bg is null) return Fail($"{input.Background.Trim()} is not a {label} background in the books on file");

        var increases = sent;
        if (input.Edition == DndVersion.Edition2014 && !input.CustomOrigin)
        {
            var (merged, error) = SpeciesIncreases(parts, sent);
            if (error is not null) return Fail(error);
            increases = merged;
        }

        var species = string.IsNullOrWhiteSpace(input.Subrace) ? input.Species.Trim() : $"{input.Species.Trim()} ({input.Subrace.Trim()})";
        var origin = new HeroOrigin
        {
            Species = species,
            Background = input.Background.Trim(),
            ScoreMethod = input.ScoreMethod,
            Increases = increases,
            CustomOrigin = input.CustomOrigin,
        };
        if (OriginRules.ValidateIncreases(input.Edition, origin, bg) is { } increaseError) return Fail(increaseError);
        if (input.Edition == DndVersion.Edition2024)
            origin.OriginFeat = bg?.OriginFeat;

        // A custom origin only replaces the increases; the species and background still grant their proficiencies.
        origin.Speed = parts.LastOrDefault(p => p.Speed is > 0)?.Speed ?? 0;
        if (await FillGrantsAsync(origin, parts, bg, input.ExtraGrants, input.Edition, ct) is { } grantError) return Fail(grantError);
        NormaliseLanguages(origin, input.Edition);

        var sheet = new CharacterSheet
        {
            Race = species,
            Background = origin.Background,
            Alignment = alignment,
            BaseScores = input.Scores,
            Origin = origin,
        };
        var step = new LevelStep
        {
            Level = 1,
            Class = input.Class,
            ClassLevel = 1,
            Choices = new Dictionary<string, string>(input.Level1Choices ?? []),
        };

        // The page showed the same sum; it is worked out again here, so a changed request can't buy more than it may.
        var gear = await GearAsync(input, ct);
        if (gear.Problem is { } gearError) return Fail(gearError);

        ReplayResult result;
        try
        {
            result = await engine.ApplyStepAsync(sheet, step, input.Edition, ct);
            if (gear.Items.Count > 0)
            {
                // What the hero is trained to wear is known only after its first level, so that is taken again, dressed.
                result.Sheet.Equipment = [.. gear.Items];
                sheet.WornArmor = StartingEquipmentRules.Dress(result.Sheet);
                sheet.Equipment = [.. gear.Items];
                result = await engine.ApplyStepAsync(sheet, step, input.Edition, ct);
            }
        }
        catch (ArgumentException ex)
        {
            return Fail(ex.Message);
        }

        var created = result.Sheet;
        if (chosenBuild is not null)
        {
            // The level-1 sheet the hero is about to get: base scores plus the origin increases.
            var needs = await requirements.NeedsAsync(chosenBuild, ct);
            if (BuildRequirements.Missing(chosenBuild, needs, created).FirstOrDefault() is { } unmet) return Fail(unmet);
        }
        created.CurrentHitPoints = created.MaxHitPoints;
        var className = created.Classes.FirstOrDefault()?.Class ?? input.Class;
        var id = await heroes.CreatePracticeAsync(
            userId, name, input.Edition, created, $"Level 1 ({className} 1)", input.BuildId,
            new HeroState { CurrentHp = created.MaxHitPoints, Coins = gear.Coins });
        return new CreateResult(id, null);
    }

    private async Task<StartingGearResult> GearAsync(NewHeroInput input, CancellationToken ct)
    {
        if (input.Gear is not { } choice) return StartingEquipmentRules.Work(StartingPackages.None, GearChoice.Later, _ => null);
        var books = (await gearBooks.GetAsync(ct)).Of(input.Edition, input.Class, input.Background, input.BackgroundSource);
        var prices = choice.Basket.Count == 0 ? [] : StartingEquipmentRules.Shop(await equipment.GetAsync(input.Edition, ct), input.Edition)
            .ToDictionary(i => i.Name, i => i.Price, StringComparer.OrdinalIgnoreCase);
        return StartingEquipmentRules.Work(books, choice, name => prices.GetValueOrDefault(name));
    }

    private static CreateResult Fail(string error) => new(null, error);

    /// <summary>Fixed race and subrace bonuses from the corpus plus the player's picks, which must fill the species'
    /// "choose" block exactly: right count, from its list, all different, with its amounts.</summary>
    private static (Dictionary<string, int> Merged, string? Error) SpeciesIncreases(
        IReadOnlyList<SpeciesInfo> parts, Dictionary<string, int> picks)
    {
        var merged = new Dictionary<string, int>();
        foreach (var p in parts)
            foreach (var (k, v) in p.FixedIncreases) merged[k] = merged.GetValueOrDefault(k) + v;

        var chooser = parts.LastOrDefault(p => p.ChooseCount > 0);
        if (chooser is null)
            return picks.Count == 0 ? (merged, null) : (merged, "This species has no ability increases to choose");

        var amounts = chooser.ChooseAmounts.OrderByDescending(a => a).ToList();
        var given = picks.Values.OrderByDescending(a => a).ToList();
        if (picks.Count != amounts.Count || !given.SequenceEqual(amounts)
            || picks.Keys.Any(k => !chooser.ChooseFrom.Contains(k, StringComparer.OrdinalIgnoreCase)))
            return (merged, $"Choose {amounts.Count} different abilities for the species increases "
                + $"({string.Join(", ", chooser.ChooseFrom)}), {string.Join(", ", amounts.Select(a => $"+{a}"))}");
        foreach (var (k, v) in picks) merged[k] = merged.GetValueOrDefault(k) + v;
        return (merged, null);
    }

    // Species, subrace and background grants come from the corpus; an entry the corpus lacks simply grants nothing.
    // Typed picks fill the grants the books leave open; more picks than the books allow are refused.
    private async Task<string?> FillGrantsAsync(
        HeroOrigin origin, IReadOnlyList<SpeciesInfo> parts, BackgroundInfo? bg, Dictionary<string, string>? extra,
        DndVersion edition, CancellationToken ct)
    {
        foreach (var p in parts)
        {
            AddNew(origin.Languages, p.Languages);
            AddNew(origin.Skills, p.Skills);
            foreach (var t in p.Traits)
                if (!origin.Features.Any(f => string.Equals(f.Name, t, StringComparison.OrdinalIgnoreCase)))
                    origin.Features.Add(new CharacterFeature { Name = t, Description = $"{SpeciesTraitMark}, {p.Name}" });
        }
        if (bg is not null)
        {
            AddNew(origin.Skills, bg.Skills);
            AddNew(origin.Tools, bg.Tools);
            AddNew(origin.Languages, bg.Languages);
            if (!string.IsNullOrWhiteSpace(bg.FeatureName))
                origin.Features.Add(new CharacterFeature { Name = bg.FeatureName!, Description = $"{BackgroundFeatureMark}, {bg.Name}" });
        }

        var open = parts.SelectMany(p => p.OpenGrants).Concat(bg?.OpenGrants ?? []).ToList();
        foreach (var (kind, text) in extra ?? [])
        {
            if (!GrantKinds.Contains(kind)) return $"'{kind}' is not a grant kind";
            var items = text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (items.Length == 0) continue;
            var grants = open.Where(g => g.Kind == kind).ToList();
            var allowed = grants.Sum(g => g.Count);
            if (items.Length > allowed)
                return allowed == 0
                    ? $"The books give no {kind.ToLowerInvariant()} picks here"
                    : $"At most {allowed} {kind.ToLowerInvariant()} pick(s) here";
            if (items.Distinct(StringComparer.OrdinalIgnoreCase).Count() != items.Length)
                return $"Pick different {kind.ToLowerInvariant()}s";

            // A pick must come from the list the books (or the 18 skills) fix, when the grants have one.
            if (grants.All(g => g.From is not null))
            {
                var pool = grants.SelectMany(g => g.From!).ToList();
                if (items.FirstOrDefault(i => !pool.Contains(i, StringComparer.OrdinalIgnoreCase)) is { } bad)
                    return $"'{bad}' is not one of the {kind.ToLowerInvariant()}s on offer";
            }
            switch (kind)
            {
                case "Skill":
                    if (items.FirstOrDefault(i => origin.Skills.Contains(i, StringComparer.OrdinalIgnoreCase)) is { } dup)
                        return $"{dup} is already granted; pick another skill";
                    AddNew(origin.Skills, items);
                    break;
                case "Feat":
                    foreach (var feat in items)
                    {
                        // A listed category narrows the pick to the corpus' feats of that category, when it has any.
                        foreach (var g in grants.Where(g => g.Category is not null).Take(1))
                        {
                            var listed = await classes.OptionsAsync(ChoiceListKind.FeatCategory, g.Category!, 0, edition, ct);
                            if (listed.Count > 0 && !listed.Any(o => string.Equals(o.Name, feat, StringComparison.OrdinalIgnoreCase)))
                                return $"{feat} is not a {g.Hint} feat on file";
                        }
                        if (!origin.Features.Any(f => string.Equals(f.Name, feat, StringComparison.OrdinalIgnoreCase)))
                            origin.Features.Add(new CharacterFeature { Name = feat, Description = "Origin feat" });
                    }
                    break;
                case "Tool": AddNew(origin.Tools, items); break;
                default: AddNew(origin.Languages, items); break;
            }
        }
        return null;
    }

    // Granted names are written as the book list shows them; a name that is not a book language (the data's "other"
    // for a pick of choice) is not a language. Without a list on file the names stay as granted.
    private void NormaliseLanguages(HeroOrigin origin, DndVersion edition)
    {
        if (languages.Names(edition).Count == 0) return;
        var named = new List<string>();
        AddNew(named, origin.Languages.Select(l => languages.Canonical(edition, l)).OfType<string>());
        origin.Languages = named;
    }

    private static void AddNew(List<string> list, IEnumerable<string> items)
    {
        foreach (var i in items)
            if (!list.Contains(i, StringComparer.OrdinalIgnoreCase)) list.Add(i);
    }
}