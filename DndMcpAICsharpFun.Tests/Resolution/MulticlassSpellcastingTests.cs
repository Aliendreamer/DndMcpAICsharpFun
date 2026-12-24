using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

public sealed class MulticlassSpellcastingTests
{
    private static ClassLevel C(string cls, int lvl, string sub = "") =>
        new() { Class = cls, Level = lvl, Subclass = sub };

    [Fact]
    public void Combined_caster_level_by_class_and_edition()
    {
        const DndVersion E14 = DndVersion.Edition2014;
        const DndVersion E24 = DndVersion.Edition2024;
        var rows = new (string Name, ClassLevel[] Classes, DndVersion Edition, int Level)[]
        {
            ("full casters sum", [C("Wizard", 5), C("Cleric", 3)], E14, 8),
            ("Paladin 6 -> floor(6/2)=3, + Sorcerer 2", [C("Paladin", 6), C("Sorcerer", 2)], E14, 5),
            ("Artificer 3 -> ceil(3/2)=2", [C("Artificer", 3)], E14, 2),
            ("Eldritch Knight 7 -> floor(7/3)=2", [C("Fighter", 7, "Eldritch Knight")], E14, 2),
            ("plain Fighter contributes 0", [C("Fighter", 7, "Champion")], E14, 0),
            ("Warlock is excluded", [C("Warlock", 3), C("Sorcerer", 2)], E14, 2),
            ("non-casters", [C("Rogue", 3), C("Fighter", 2)], E14, 0),
            ("EK subclass on the wrong parent class", [C("Barbarian", 6, "Eldritch Knight")], E14, 0),
            // phb24 Multiclassing: "Half your levels (round up) in the Paladin and Ranger classes".
            ("2024 rounds half casters up: 2 + ceil(5/2)", [C("Paladin", 5), C("Wizard", 2)], E24, 5),
            ("2014 rounds them down", [C("Paladin", 5), C("Wizard", 2)], E14, 4),
        };

        using var _ = new AssertionScope();
        foreach (var r in rows)
            MulticlassSpellcasting.CombinedCasterLevel(r.Classes, r.Edition).Should().Be(r.Level, r.Name);
        MulticlassSpellcasting.Classify(C("Barbarian", 6, "Eldritch Knight")).Should().Be(CasterType.None);
    }

    [Fact]
    public void Warlock_pact_slots_and_spellcasting_abilities()
    {
        // Warlock 2: two 1st-level slots (the slot level advances at 3); Warlock 3: 2nd; Warlock 5: 3rd.
        foreach (var (level, count, slot) in new[] { (2, 2, 1), (3, 2, 2), (5, 2, 3) })
        {
            var pact = MulticlassSpellcasting.WarlockPact([C("Warlock", level)])!;
            (pact.SlotCount, pact.SlotLevel).Should().Be((count, slot), $"Warlock {level}");
        }
        MulticlassSpellcasting.WarlockPact([C("Rogue", 3)]).Should().BeNull();

        MulticlassSpellcasting.SpellcastingAbility("Cleric").Should().Be("Wisdom");
        MulticlassSpellcasting.SpellcastingAbility("Wizard").Should().Be("Intelligence");
        MulticlassSpellcasting.SpellcastingAbility("Rogue").Should().BeNull();
    }

    [Fact]
    public void Slot_table_and_level_to_read()
    {
        var rows = new (string Name, ClassLevel[] Classes, MulticlassSpellcasting.SlotKind Kind, int Level)[]
        {
            ("single Paladin at class level", [C("Paladin", 5)], MulticlassSpellcasting.SlotKind.Half, 5),
            ("single Eldritch Knight at class level", [C("Fighter", 7, "Eldritch Knight")], MulticlassSpellcasting.SlotKind.Third, 7),
            ("single Wizard", [C("Wizard", 5)], MulticlassSpellcasting.SlotKind.Multiclass, 5),
            ("two casting classes combine", [C("Paladin", 6), C("Sorcerer", 2)], MulticlassSpellcasting.SlotKind.Multiclass, 5),
            ("one casting class plus Warlock", [C("Warlock", 3), C("Paladin", 2)], MulticlassSpellcasting.SlotKind.Half, 2),
            ("Warlock and non-casters", [C("Warlock", 5), C("Fighter", 3)], MulticlassSpellcasting.SlotKind.None, 0),
        };

        using var _ = new AssertionScope();
        foreach (var r in rows)
        {
            var s = MulticlassSpellcasting.ResolveSlotSource(r.Classes, DndVersion.Edition2014);
            (s.Kind, s.Level).Should().Be((r.Kind, r.Level), r.Name);
        }
    }

    [Fact]
    public void TableIdFor_maps_each_kind_and_edition()
    {
        (MulticlassSpellcasting.SlotKind Kind, DndVersion Edition, string Expected)[] rows =
        [
            (MulticlassSpellcasting.SlotKind.Half, DndVersion.Edition2014, MulticlassSlotTableSeeder.HalfCasterTableId),
            (MulticlassSpellcasting.SlotKind.Third, DndVersion.Edition2014, MulticlassSlotTableSeeder.ThirdCasterTableId),
            (MulticlassSpellcasting.SlotKind.Multiclass, DndVersion.Edition2014, MulticlassSlotTableSeeder.TableId),
            (MulticlassSpellcasting.SlotKind.Half, DndVersion.Edition2024, MulticlassSlotTableSeeder.HalfCasterTableId2024),
            (MulticlassSpellcasting.SlotKind.Third, DndVersion.Edition2024, MulticlassSlotTableSeeder.ThirdCasterTableId2024),
            (MulticlassSpellcasting.SlotKind.Multiclass, DndVersion.Edition2024, MulticlassSlotTableSeeder.TableId2024),
        ];

        using var _ = new AssertionScope();
        foreach (var (kind, edition, expected) in rows)
            MulticlassSlotTableSeeder.TableIdFor(kind, edition).Should().Be(expected, $"{kind} in {edition}");
    }

    [Fact]
    public void SlotsForCasterLevel_none_is_all_zero_and_multiclass_reads_the_table()
    {
        MulticlassSlotTableSeeder.SlotsForCasterLevel(
            new MulticlassSpellcasting.SlotSource(MulticlassSpellcasting.SlotKind.None, 0), DndVersion.Edition2014)
            .Should().Equal(new int[9]);
        MulticlassSlotTableSeeder.SlotsForCasterLevel(
            new MulticlassSpellcasting.SlotSource(MulticlassSpellcasting.SlotKind.Multiclass, 1), DndVersion.Edition2014)
            .Should().Equal(2, 0, 0, 0, 0, 0, 0, 0, 0);
    }
}