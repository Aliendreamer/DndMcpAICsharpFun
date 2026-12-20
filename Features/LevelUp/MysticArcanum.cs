namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>The Warlock's Mystic Arcanum: one spell of level 6 to 9, gained at class levels 11, 13, 15 and 17.</summary>
public static class MysticArcanum
{
    public const string ChoiceKey = "mysticArcanum";

    /// <summary>The arcanum spell level gained at this class level, or null when the class gains none there.</summary>
    public static int? SpellLevelAt(string className, int classLevel) =>
        string.Equals(className, "Warlock", StringComparison.OrdinalIgnoreCase)
            ? classLevel switch { 11 => 6, 13 => 7, 15 => 8, 17 => 9, _ => null }
            : null;
}
