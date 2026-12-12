namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>
/// Cantrip and spell counts of the two third-caster subclasses (Fighter: Eldritch Knight, Rogue: Arcane Trickster).
/// The class tables carry no spell columns, so these come from the PHB subclass tables (copied from 5etools:
/// <c>cantripProgression</c>, <c>spellsKnownProgression</c> for 2014, <c>preparedSpellsProgression</c> for 2024).
/// Cantrips are the picks beyond Mage Hand, which Arcane Trickster gets for free. Index 0 is class level 1.
/// </summary>
public static class ThirdCasterTables
{
    private static readonly int[] Cantrips = [0, 0, 2, 2, 2, 2, 2, 2, 2, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3];
    private static readonly int[] Spells = [0, 0, 3, 4, 4, 4, 5, 6, 6, 7, 8, 8, 9, 10, 10, 11, 11, 11, 12, 13];

    public static bool Applies(string subclass) =>
        subclass.Equals("Eldritch Knight", StringComparison.OrdinalIgnoreCase)
        || subclass.Equals("Arcane Trickster", StringComparison.OrdinalIgnoreCase);

    /// <summary>The citation for the table of an edition ("PHB 2014 subclass table").</summary>
    public static string Source(Domain.DndVersion edition) =>
        edition == Domain.DndVersion.Edition2024 ? "PHB 2024 subclass table" : "PHB 2014 subclass table";

    public static int CantripsKnown(int classLevel) => At(Cantrips, classLevel);

    public static int SpellsKnown(int classLevel) => At(Spells, classLevel);

    private static int At(int[] table, int classLevel) => classLevel < 1 ? 0 : table[Math.Min(classLevel, 20) - 1];

    /// <summary>The 2014 school limit note; null for 2024, which has no school limit.</summary>
    public static string? SchoolNote(string subclass, Domain.DndVersion edition)
    {
        if (edition == Domain.DndVersion.Edition2024) return null;
        var schools = subclass.Equals("Eldritch Knight", StringComparison.OrdinalIgnoreCase)
            ? "abjuration or evocation"
            : "enchantment or illusion";
        return $"{subclass}: {schools}, except at levels 3, 8, 14 and 20";
    }
}
