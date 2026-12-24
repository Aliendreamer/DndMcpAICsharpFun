using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public class SpellSlotDiceTests
{
    // The served texts (get_entity, 2026-12-04).
    private const string Disintegrate =
        "Disintegrate — 6th-level Transmutation\nA creature targeted by this spell must make a Dexterity saving throw. " +
        "On a failed save, the target takes 10d6 + 40 force damage.\n\nAt Higher Levels: When you cast this spell using a " +
        "spell slot of 7th level or higher, the damage increases by 3d6 for each slot level above 6th.";

    [Fact]
    public void Disintegrate_gets_its_damage_per_slot_level()
    {
        SpellSlotDice.Line(Disintegrate).Should()
            .Be("Damage by slot level: 6th 10d6 + 40, 7th 13d6 + 40, 8th 16d6 + 40, 9th 19d6 + 40.");
    }

    [Fact]
    public void A_2024_spell_names_the_slot_by_its_number()
    {
        const string fireball = "Fireball\nEach creature in a 20-foot-radius Sphere makes a Dexterity saving throw, taking " +
            "8d6 Fire damage on a failed save.\nAt Higher Levels: The damage increases by 1d6 for each spell slot level above 3.";
        SpellSlotDice.Line(fireball).Should().Be(
            "Damage by slot level: 3rd 8d6, 4th 9d6, 5th 10d6, 6th 11d6, 7th 12d6, 8th 13d6, 9th 14d6.");
    }

    [Fact]
    public void Healing_takes_the_base_roll_of_the_same_die()
    {
        const string cure = "Cure Wounds\nA creature you touch regains a number of hit points equal to 1d8 + your " +
            "spellcasting ability modifier.\n\nAt Higher Levels: When you cast this spell using a spell slot of 2nd level " +
            "or higher, the healing increases by 1d8 for each slot level above 1st.";
        SpellSlotDice.Line(cure).Should().StartWith("Healing by slot level: 1st 1d8 + modifier, 2nd 2d8 + modifier,")
            .And.EndWith("9th 9d8 + modifier.");
    }

    [Fact]
    public void A_broken_line_and_the_scans_hyphen_still_read()
    {
        const string blight = "Blight\nThe target takes 8d8 Necrotic damage on a failed save. The damage in-\ncreases by 1d8 for each\nspell slot level above 4.";
        SpellSlotDice.Line(blight).Should().StartWith("Damage by slot level: 4th 8d8, 5th 9d8,");
    }

    [Fact]
    public void The_base_roll_is_the_first_of_the_increased_die()
    {
        const string iceStorm = "Ice Storm\nEach creature takes 2d8 bludgeoning damage and 4d6 cold damage.\n" +
            "At Higher Levels: the bludgeoning damage increases by 1d8 for each slot level above 4th.";
        SpellSlotDice.Line(iceStorm).Should().StartWith("Damage by slot level: 4th 2d8, 5th 3d8,");
    }

    [Fact]
    public void No_line_when_the_increase_or_its_base_is_not_clear()
    {
        using var _ = new AssertionScope();
        foreach (var text in new[]
        {
            "Magic Missile\nEach dart deals 1d4 + 1 force damage. At Higher Levels: the spell creates one more dart for each slot level above 1st.",
            "Spiritual Weapon\n1d8 force damage. At Higher Levels: the damage increases by 1d8 for every two slot levels above 2nd.",
            "Wish\nThe mightiest spell. It deals no rolled damage.",
            "Odd\nAt Higher Levels: the damage increases by 1d10 for each slot level above 2nd.",   // no base roll of that die
            "Bigby's Hand\nClenched Fist 5d8 force damage. Grasping Hand 4d6 bludgeoning damage. The damage of the Clenched Fist " +
                "increases by 2d8 and the damage of the Grasping Hand increases by 2d6 for each spell slot level above 5.",
        })
            SpellSlotDice.Line(text).Should().BeNull("{0}", text);
    }

    [Fact]
    public void The_line_is_worked_out_from_the_full_text_and_appended_to_the_served_piece()
    {
        SpellSlotDice.Append("A thin green ray springs from your pointing finger.", Disintegrate).Should().Be(
            "A thin green ray springs from your pointing finger.\nDamage by slot level: 6th 10d6 + 40, 7th 13d6 + 40, 8th 16d6 + 40, 9th 19d6 + 40.");
        SpellSlotDice.Append("Some text.", "No increase here.").Should().Be("Some text.");
    }
}