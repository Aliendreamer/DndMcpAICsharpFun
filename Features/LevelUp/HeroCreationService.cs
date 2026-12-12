using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <param name="ScoreMethod">"pointbuy", "array" or "manual".</param>
/// <param name="Increases">Origin ability increases keyed "STR".."CHA" (any case; normalised here).</param>
/// <param name="Level1Choices">The answers to the level-1 <see cref="StepPlan"/> choices, keyed as in the plan.</param>
/// <param name="Subrace">A 2014 subrace of <paramref name="Species"/>; null when none.</param>
public sealed record NewHeroInput(
    string Name, DndVersion Edition, string Species, string Background, string Class, string ScoreMethod,
    AbilityScores Scores, Dictionary<string, int> Increases, bool CustomOrigin, Dictionary<string, string> Level1Choices,
    string? Subrace = null);

public sealed record CreateResult(long? HeroId, string? Error);

/// <summary>Builds a practice hero: validates the origin, applies level 1 through the engine, saves hero and snapshot.
/// Nothing is saved unless every check and the engine step pass.</summary>
public sealed class HeroCreationService(
    LevelUpEngine engine, IClassDataSource classes, IOriginData origins, HeroRepository heroes)
{
    public async Task<CreateResult> CreateAsync(long userId, NewHeroInput input, CancellationToken ct)
    {
        var name = input.Name?.Trim() ?? "";
        if (name.Length == 0) return Fail("Give the hero a name");
        if (string.IsNullOrWhiteSpace(input.Class)) return Fail("Pick a class");
        if (string.IsNullOrWhiteSpace(input.Species)) return Fail("Pick a species");
        if (string.IsNullOrWhiteSpace(input.Background)) return Fail("Pick a background");

        if (AbilityScoreRules.Validate(input.ScoreMethod, input.Scores) is { } scoreError) return Fail(scoreError);

        var increases = new Dictionary<string, int>();
        foreach (var (key, amount) in input.Increases ?? [])
            if (amount != 0) increases[key.Trim().ToUpperInvariant()] = increases.GetValueOrDefault(key.Trim().ToUpperInvariant()) + amount;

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

        var label = input.Edition == DndVersion.Edition2024 ? "2024" : "2014";
        if (await classes.GetClassAsync(input.Class, input.Edition, ct) is null)
            return Fail($"{input.Class} is not in the {label} books on file");

        if (!input.CustomOrigin)
            await FillGrantsAsync(origin, input, ct);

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

    // Species, subrace and background grants come from the corpus; an entry the corpus lacks simply grants nothing.
    private async Task FillGrantsAsync(HeroOrigin origin, NewHeroInput input, CancellationToken ct)
    {
        var parts = new List<SpeciesInfo>();
        if (await origins.GetSpeciesAsync(input.Species.Trim(), input.Edition, ct) is { } race) parts.Add(race);
        if (input.Edition == DndVersion.Edition2014 && !string.IsNullOrWhiteSpace(input.Subrace)
            && await origins.GetSubraceAsync(input.Subrace.Trim(), input.Species.Trim(), ct) is { } sub)
            parts.Add(sub);
        foreach (var p in parts)
        {
            origin.Languages.AddRange(p.Languages.Except(origin.Languages, StringComparer.OrdinalIgnoreCase));
            origin.Skills.AddRange(p.Skills.Except(origin.Skills, StringComparer.OrdinalIgnoreCase));
            foreach (var t in p.Traits)
                if (!origin.Features.Any(f => string.Equals(f.Name, t, StringComparison.OrdinalIgnoreCase)))
                    origin.Features.Add(new CharacterFeature { Name = t, Description = $"Species trait, {p.Name}" });
        }

        if (await origins.GetBackgroundAsync(input.Background.Trim(), input.Edition, ct) is { } bg)
        {
            origin.Skills.AddRange(bg.Skills.Except(origin.Skills, StringComparer.OrdinalIgnoreCase));
            origin.Tools.AddRange(bg.Tools.Except(origin.Tools, StringComparer.OrdinalIgnoreCase));
            origin.Languages.AddRange(bg.Languages.Except(origin.Languages, StringComparer.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(bg.FeatureName))
                origin.Features.Add(new CharacterFeature { Name = bg.FeatureName!, Description = $"Background feature, {bg.Name}" });
        }
    }
}
