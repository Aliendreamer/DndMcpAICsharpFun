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
    public void Strip_amulet_with_trailing_statline_removes_suffix() =>
        MagicItemStatLineName.Strip("AMULET OF THE DRUNKARD Wondrous item, uncommon")
            .Should().Be("AMULET OF THE DRUNKARD");

    [Fact]
    public void Strip_weapon_statline_with_subtype_and_attunement_removes_suffix() =>
        MagicItemStatLineName.Strip("Sun Blade Weapon (longsword), rare (requires attunement)")
            .Should().Be("Sun Blade");

    [Fact]
    public void Strip_armor_statline_removes_suffix() =>
        MagicItemStatLineName.Strip("Elven Chain Armor (chain shirt), rare")
            .Should().Be("Elven Chain");

    // ---- Strip: the whole input IS the stat line -> unchanged (so the name gate rejects it) --

    [Fact]
    public void Strip_whole_input_is_statline_returns_unchanged()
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
    }

    // ---- Strip: names with no stat line are untouched ---------------------------------------

    [Fact]
    public void Strip_clean_name_returns_unchanged()
    {
        using var _ = new AssertionScope();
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
    public void IsWholeStatLine_true_for_observed_junk_names()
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
    }

    [Fact]
    public void IsWholeStatLine_false_for_real_entity_names()
    {
        using var _ = new AssertionScope();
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
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void IsWholeStatLine_false_for_blank(string name) =>
        MagicItemStatLineName.IsWholeStatLine(name).Should().BeFalse();
}