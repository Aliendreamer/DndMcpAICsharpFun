using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>Runs the level-up wizard against a saved hero: plans the next step and commits one level at a time,
/// each as its own snapshot. Every call is scoped by the owner; another user's hero id behaves as unauthorized.
/// Nothing is saved unless the engine accepts the step.</summary>
public sealed class HeroLevelUpService(LevelUpEngine engine, HeroRepository heroes)
{
    /// <summary>The plan for the hero's next level in <paramref name="className"/> (default: the class last taken);
    /// null when the hero is already level 20.</summary>
    public async Task<StepPlan?> NextAsync(
        long heroId, long userId, CancellationToken ct, string? className = null, string? subclass = null)
    {
        var (sheet, edition) = await LoadAsync(heroId, userId);
        if (sheet.Level >= LevelUpEngine.MaxLevel) return null;
        var cls = string.IsNullOrWhiteSpace(className) ? sheet.Classes.LastOrDefault()?.Class ?? "" : className.Trim();
        return await engine.PlanStepAsync(WithBaseline(sheet), cls, edition, ct, subclass);
    }

    /// <summary>Applies one step through the engine, then saves one snapshot labelled "Level N (Class M)". The engine
    /// throws <see cref="ArgumentException"/> for a refused pick; in that case nothing is saved.</summary>
    public async Task<ReplayResult> CommitStepAsync(long heroId, long userId, LevelStep step, CancellationToken ct)
    {
        var (sheet, edition) = await LoadAsync(heroId, userId);
        if (sheet.Classes.Count == 0 && sheet.Origin is null && sheet.BaseScores is null)
            throw new ArgumentException("This hero has no class yet. Set its class on the Sheet tab first.");
        var result = await engine.ApplyStepAsync(WithBaseline(sheet), step, edition, ct);
        var taken = result.Sheet.LevelHistory.LastOrDefault();
        var classLevel = result.Sheet.Classes
            .FirstOrDefault(c => string.Equals(c.Class, taken?.Class, StringComparison.OrdinalIgnoreCase))?.Level ?? taken?.ClassLevel ?? 0;
        await heroes.SaveSnapshotAsync(heroId, 0, $"Level {result.Sheet.Level} ({taken?.Class} {classLevel})", result.Sheet);
        return result;
    }

    private async Task<(CharacterSheet Sheet, DndVersion Edition)> LoadAsync(long heroId, long userId)
    {
        var found = await heroes.GetForUserAsync(heroId, userId)
            ?? throw new UnauthorizedAccessException("Hero not found");
        return (found.Hero.LatestSnapshot?.Sheet ?? new CharacterSheet(), found.Edition);
    }

    /// <summary>A hero the engine did not build (no origin, no history) levels up from a copy of its current sheet,
    /// which the replay keeps as its starting point. A hero with no classes yet has nothing to keep.</summary>
    private static CharacterSheet WithBaseline(CharacterSheet sheet)
    {
        if (sheet.Baseline is not null || sheet.Origin is not null || sheet.BaseScores is not null
            || sheet.LevelHistory.Count > 0 || sheet.Classes.Count == 0)
            return sheet;
        var copy = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(sheet))!;
        var current = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(sheet))!;
        current.Baseline = copy;
        return current;
    }
}
