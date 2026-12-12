using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <param name="ScoreMethod">"pointbuy", "array" or "manual".</param>
/// <param name="Increases">Origin ability increases keyed "STR".."CHA" (any case; normalised here). For a 2014 species
/// that is not a custom origin these are only the player's picks from the species "choose" block: the fixed bonuses
/// come from the corpus, never from the client.</param>
/// <param name="Level1Choices">The answers to the level-1 <see cref="StepPlan"/> choices, keyed as in the plan.</param>
/// <param name="Subrace">A 2014 subrace of <paramref name="Species"/>; null when none.</param>
/// <param name="ExtraGrants">Typed picks for grants the books leave open, keyed "Language", "Tool" or "Skill"
/// (comma-separated names).</param>
public sealed record NewHeroInput(
    string Name, DndVersion Edition, string Species, string Background, string Class, string ScoreMethod,
    AbilityScores Scores, Dictionary<string, int> Increases, bool CustomOrigin, Dictionary<string, string> Level1Choices,
    string? Subrace = null, Dictionary<string, string>? ExtraGrants = null);

public sealed record CreateResult(long? HeroId, string? Error);

/// <summary>Builds a practice hero: validates the origin, applies level 1 through the engine, saves hero and snapshot.
/// Nothing is saved unless every check and the engine step pass.</summary>
public sealed class HeroCreationService(
    LevelUpEngine engine, IClassDataSource classes, IOriginData origins, HeroRepository heroes)
{
    private static readonly string[] GrantKinds = ["Language", "Tool", "Skill"];

    public async Task<CreateResult> CreateAsync(long userId, NewHeroInput input, CancellationToken ct)
    {
        var name = input.Name?.Trim() ?? "";
        if (name.Length == 0) return Fail("Give the hero a name");
        if (string.IsNullOrWhiteSpace(input.Class)) return Fail("Pick a class");
        if (string.IsNullOrWhiteSpace(input.Species)) return Fail("Pick a species");
        if (string.IsNullOrWhiteSpace(input.Background)) return Fail("Pick a background");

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
        if (await origins.GetSpeciesAsync(input.Species.Trim(), input.Edition, ct) is { } race) parts.Add(race);
        if (input.Edition == DndVersion.Edition2014 && !string.IsNullOrWhiteSpace(input.Subrace)
            && await origins.GetSubraceAsync(input.Subrace.Trim(), input.Species.Trim(), ct) is { } sub)
            parts.Add(sub);
        var bg = await origins.GetBackgroundAsync(input.Background.Trim(), input.Edition, ct);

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
        if (OriginRules.ValidateIncreases(input.Edition, origin) is { } increaseError) return Fail(increaseError);
        if (input.Edition == DndVersion.Edition2024)
            origin.OriginFeat = OriginRules.Background2024(origin.Background)?.OriginFeat;

        // A custom origin only replaces the increases; the species and background still grant their proficiencies.
        if (FillGrants(origin, parts, bg, input.ExtraGrants) is { } grantError) return Fail(grantError);

        var sheet = new CharacterSheet
        {
            Race = species,
            Background = origin.Background,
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

        ReplayResult result;
        try
        {
            result = await engine.ApplyStepAsync(sheet, step, input.Edition, ct);
        }
        catch (ArgumentException ex)
        {
            return Fail(ex.Message);
        }

        var created = result.Sheet;
        created.CurrentHitPoints = created.MaxHitPoints;
        var className = created.Classes.FirstOrDefault()?.Class ?? input.Class;
        var id = await heroes.CreatePracticeAsync(userId, name, input.Edition, created, $"Level 1 ({className} 1)");
        return new CreateResult(id, null);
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
    private static string? FillGrants(
        HeroOrigin origin, IReadOnlyList<SpeciesInfo> parts, BackgroundInfo? bg, Dictionary<string, string>? extra)
    {
        foreach (var p in parts)
        {
            AddNew(origin.Languages, p.Languages);
            AddNew(origin.Skills, p.Skills);
            foreach (var t in p.Traits)
                if (!origin.Features.Any(f => string.Equals(f.Name, t, StringComparison.OrdinalIgnoreCase)))
                    origin.Features.Add(new CharacterFeature { Name = t, Description = $"Species trait, {p.Name}" });
        }
        if (bg is not null)
        {
            AddNew(origin.Skills, bg.Skills);
            AddNew(origin.Tools, bg.Tools);
            AddNew(origin.Languages, bg.Languages);
            if (!string.IsNullOrWhiteSpace(bg.FeatureName))
                origin.Features.Add(new CharacterFeature { Name = bg.FeatureName!, Description = $"Background feature, {bg.Name}" });
        }

        var open = parts.SelectMany(p => p.OpenGrants).Concat(bg?.OpenGrants ?? []).ToList();
        foreach (var (kind, text) in extra ?? [])
        {
            if (!GrantKinds.Contains(kind)) return $"'{kind}' is not a grant kind";
            var items = text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (items.Length == 0) continue;
            var allowed = open.Where(g => g.Kind == kind).Sum(g => g.Count);
            if (items.Length > allowed)
                return allowed == 0
                    ? $"The books give no {kind.ToLowerInvariant()} picks here"
                    : $"At most {allowed} {kind.ToLowerInvariant()} pick(s) here";
            AddNew(kind switch { "Language" => origin.Languages, "Tool" => origin.Tools, _ => origin.Skills }, items);
        }
        return null;
    }

    private static void AddNew(List<string> list, IEnumerable<string> items)
    {
        foreach (var i in items)
            if (!list.Contains(i, StringComparer.OrdinalIgnoreCase)) list.Add(i);
    }
}
