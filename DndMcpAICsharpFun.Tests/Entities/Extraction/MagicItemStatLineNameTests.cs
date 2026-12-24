using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.Extraction;

/// <summary>
/// Every "bad" string here was observed as an entity NAME in a live run: EGW produced 7 Item and
/// most of 12 Rule entities named by their magic-item stat line, and SCC the same shape. See
/// openspec/changes/extraction-statline-name-repair.
/// </summary>
public sealed class MagicItemStatLineNameTests
{
    // ---- Strip: a real name with a TRAILING stat line is repaired --------------------------

    [Fact]
    public void Strip_removes_a_trailing_statline()
    {
        using var _ = new AssertionScope();
        foreach (var (name, expected) in new (string, string)[]
        {
            ("AMULET OF THE DRUNKARD Wondrous item, uncommon", "AMULET OF THE DRUNKARD"),
            ("Sun Blade Weapon (longsword), rare (requires attunement)", "Sun Blade"),
            ("Elven Chain Armor (chain shirt), rare", "Elven Chain"),
        })
            MagicItemStatLineName.Strip(name).Should().Be(expected, "{0}", name);
    }

    // ---- Strip: the whole input IS the stat line -> unchanged (so the name gate rejects it) --

    [Fact]
    public void Strip_leaves_a_bare_statline_and_a_clean_name_unchanged()
    {
        using var _ = new AssertionScope();
        foreach (var name in new[]
        {
            "Wondrous item, uncommon",
            "Wondrous item, very rare",
            "Weapon (greataxe), very rare (requires attunement)",
            "Armor (studded leather), legendary (requires attunement)",
            "Ring, rare (requires attunement)",
        })
            MagicItemStatLineName.Strip(name).Should().Be(name);

        // names with no stat line are untouched
        foreach (var name in new[]
        {
            "Moorbounder",
            "Path of the Battlerager",
            "Ring of Spell Storing",
            "Potion of Healing",
            "Acheron Blade",
        })
            MagicItemStatLineName.Strip(name).Should().Be(name);
    }

    // ---- IsWholeStatLine: drives the name-gate reject ---------------------------------------

    [Fact]
    public void IsWholeStatLine_is_true_only_for_a_bare_statline()
    {
        using var _ = new AssertionScope();
        foreach (var name in new[]
        {
            "Wondrous item, very rare",
            "Wondrous item, common",
            "Wondrous item, uncommon",
            "Wondrous item, legendary",
            "Wondrous Item, Uncommon (Requires Attunement by a Spellcaster)",
            "Potion, very rare",
            "Potion, rare",
            "Weapon (greataxe), very rare (requires attunement)",
            "Weapon (whip), artifact (requires attunement)",
            "Weapon (mace), artifact (requires attunement)",
            "Armor (studded leather), legendary (requires attunement)",
            "Ring, rare (requires attunement)",
        })
            MagicItemStatLineName.IsWholeStatLine(name).Should().BeTrue("{0}", name);

        foreach (var name in new[]
        {
            "Ring of Spell Storing",
            "Potion of Healing",
            "Acheron Blade",
            "Battering Shield",
            "Brooch of Living Essence",
            "Moorbounder",
            "Path of the Battlerager",
            "AMULET OF THE DRUNKARD Wondrous item, uncommon",
    // A real item name that merely ENDS in a rarity must not read as a bare stat line: the gap
    // between the category token and the comma may only be empty or a parenthesised sub-type.
            "Wand of Fireballs, rare",
            "Staff of the Woodlands, very rare",
        })
            MagicItemStatLineName.IsWholeStatLine(name).Should().BeFalse("{0}", name);

        foreach (var name in new[] { "", "   " })
            MagicItemStatLineName.IsWholeStatLine(name).Should().BeFalse("'{0}' is blank", name);
    }
}