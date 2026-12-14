namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>What the wizard does with a planned level.</summary>
public enum FlowAction
{
    /// <summary>Nothing planned: the hero is at level 20.</summary>
    Finished,
    /// <summary>The planned level is past the target the player asked for.</summary>
    TargetReached,
    /// <summary>The class is not in the books on file: nothing can be taken.</summary>
    ClassMissing,
    /// <summary>The level asks for at least one decision: show it.</summary>
    NeedsInput,
    /// <summary>The level asks nothing: take it and move on.</summary>
    AutoTake,
}

/// <summary>The wizard's walk-to-target decision, kept pure so it can be tested without a browser.</summary>
public static class LevelUpFlow
{
    /// <param name="plan">The planned next level, or null at level 20.</param>
    /// <param name="targetLevel">The level the player wants the hero taken to.</param>
    public static FlowAction Decide(StepPlan? plan, int targetLevel)
    {
        if (plan is null) return FlowAction.Finished;
        if (plan.Level > targetLevel) return FlowAction.TargetReached;
        if (plan.HpGain <= 0 && plan.Features.Count == 0 && plan.Choices.Count == 0) return FlowAction.ClassMissing;
        return plan.Choices.Count > 0 ? FlowAction.NeedsInput : FlowAction.AutoTake;
    }

    /// <summary>The target must lie after the current level and not past level 20.</summary>
    public static bool TargetValid(int currentLevel, int targetLevel) =>
        targetLevel > currentLevel && targetLevel <= LevelUpEngine.MaxLevel;


    /// <summary>The target to show after a level is saved: a target the hero reached or passed moves on to
    /// the next level (capped at the maximum); a higher target the player set is kept.</summary>
    public static int NextTarget(int currentLevel, int targetLevel) =>
        Math.Max(targetLevel, Math.Min(currentLevel + 1, LevelUpEngine.MaxLevel));

    /// <summary>Warnings the engine raised for the level just taken ("Level 6: STR is capped at 20.").</summary>
    public static IReadOnlyList<string> WarningsForLevel(IEnumerable<string> warnings, int level) =>
        [.. warnings.Where(w => w.StartsWith($"Level {level}:", StringComparison.Ordinal))];
}
