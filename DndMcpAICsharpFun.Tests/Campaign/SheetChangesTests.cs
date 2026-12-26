using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What a correction writes: every changed value, and never a word about a secret item to the others.</summary>
public sealed class SheetChangesTests
{
    private static CharacterSheet Sheet(Action<CharacterSheet>? change = null)
    {
        var sheet = new CharacterSheet
        {
            Race = "Elf", Strength = 15, Classes = [new ClassLevel { Class = "Fighter", Level = 3 }],
            Equipment = [new EquipmentLine("Rope")], Languages = ["Common"],
            Features = [new CharacterFeature { Name = "Darkvision", Description = "You see." }],
        };
        change?.Invoke(sheet);
        return sheet;
    }

    // One row per property a person can change; the guard below insists on every property of the sheet.
    private static readonly (string Property, Action<CharacterSheet> Change, string Line)[] Values =
    [
        ("Race", s => s.Race = "Human", "Race: Elf → Human"),
        ("Classes", s => s.Classes[0].Level = 4, "Class Fighter: 3 → 4"),
        ("Classes", s => s.Classes.Add(new ClassLevel { Class = "Rogue", Level = 1, Subclass = "Thief" }), "Class: + Rogue (Thief) 1"),
        ("Background", s => s.Background = "Sage", "Background: — → Sage"),
        ("Alignment", s => s.Alignment = "Neutral", "Alignment: — → Neutral"),
        ("ExperiencePoints", s => s.ExperiencePoints = 900, "Experience points: 0 → 900"),
        ("Strength", s => s.Strength = 16, "Strength: 15 → 16"),
        ("Dexterity", s => s.Dexterity = 2, "Dexterity: 0 → 2"),
        ("Constitution", s => s.Constitution = 3, "Constitution: 0 → 3"),
        ("Intelligence", s => s.Intelligence = 4, "Intelligence: 0 → 4"),
        ("Wisdom", s => s.Wisdom = 5, "Wisdom: 0 → 5"),
        ("Charisma", s => s.Charisma = 6, "Charisma: 0 → 6"),
        ("MaxHitPoints", s => s.MaxHitPoints = 30, "Maximum hit points: 0 → 30"),
        ("ArmorClass", s => s.ArmorClass = 16, "Armor class: 0 → 16"),
        ("Speed", s => s.Speed = 30, "Speed: 0 → 30"),
        ("Initiative", s => s.Initiative = 2, "Initiative: 0 → 2"),
        ("ItemProficiencyBonus", s => s.ItemProficiencyBonus = 1, "Item proficiency bonus: 0 → 1"),
        ("SpellcastingAbility", s => s.SpellcastingAbility = "Wisdom", "Spellcasting ability: — → Wisdom"),
        ("SpellSaveDC", s => s.SpellSaveDC = 13, "Spell save DC: 0 → 13"),
        ("SpellAttackBonus", s => s.SpellAttackBonus = 5, "Spell attack bonus: 0 → 5"),
        ("SpellSlots", s => s.SpellSlots = [0, 2, 0, 0, 0, 0, 0, 0, 0], "Level 2 spell slots: 0 → 2"),
        ("SpellsKnown", s => s.SpellsKnown.Add("Shield"), "Spells: + Shield"),
        ("ArmorProficiencies", s => s.ArmorProficiencies.Add("Light"), "Armor proficiencies: + Light"),
        ("WeaponProficiencies", s => s.WeaponProficiencies.Add("Dagger"), "Weapon proficiencies: + Dagger"),
        ("ToolProficiencies", s => s.ToolProficiencies.Add("Lute"), "Tool proficiencies: + Lute"),
        ("Languages", s => s.Languages.Clear(), "Languages: − Common"),
        ("SkillProficiencies", s => s.SkillProficiencies.Add("Arcana"), "Skill proficiencies: + Arcana"),
        ("Features", s => s.Features[0].Description = "Better.", "Feature Darkvision: \"You see.\" → \"Better.\""),
        ("Features", s => s.Features.Clear(), "Feature: − Darkvision"),
        ("Equipment", s => s.Equipment.Add("Shield"), "Equipment: + Shield"),
        ("Equipment", s => s.Equipment[0] = new EquipmentLine("Rope", 2, false, 5m), "Equipment Rope: 1 → 2, not carried, 5 lb"),
        ("AttunedItems", s => s.AttunedItems.Add("Rope"), "Attuned items: + Rope"),
        ("ResolvedChoices", s => s.ResolvedChoices["ancestry"] = "Red", "Choice ancestry: — → Red"),
        ("WornArmor", s => s.WornArmor.ArmorName = "Chain Mail", "Armor worn: — → Chain Mail"),
        ("WornArmor", s => s.WornArmor.Shield = true, "Shield: not worn → worn"),
        ("WornArmor", s => s.WornArmor.MagicBonus = 1, "Armor magic bonus: 0 → 1"),
    ];

    [Fact]
    public void Every_changed_value_gives_its_line_and_no_change_none()
    {
        using var _ = new AssertionScope();
        foreach (var (property, change, line) in Values)
            SheetChanges.Between(Sheet(), Sheet(change)).Should().Equal([line], property);
        SheetChanges.Between(Sheet(), Sheet()).Should().BeEmpty();
    }

    [Fact]
    public void Every_property_of_the_sheet_is_listed_or_named_as_left_out() =>
        typeof(CharacterSheet).GetProperties().Select(p => p.Name)
            .Except(Values.Select(v => v.Property)).Except(SheetChanges.LeftOut)
            .Should().BeEmpty("a new value of the sheet must show in a correction's entry");

    private static CharacterSheet WithRing(Action<CharacterSheet>? change = null) => Sheet(s =>
    {
        s.Equipment.Add(new EquipmentLine("Ring of Might", Secret: true));
        change?.Invoke(s);
    });

    [Fact]
    public void A_secret_item_and_the_reason_are_only_in_the_secret_entry()
    {
        // No item can move a language, so it is open; Strength is not, whatever moved it.
        var removed = CorrectionTexts.Of(
            WithRing(), Sheet(s => { s.Strength = 16; s.Languages.Add("Elvish"); }), new HpChange(9, 9, 0, 0),
            "the ring was Tom's");
        // No secret line changed, but the reason may still speak of the ring.
        var reasonNames = CorrectionTexts.Of(
            WithRing(), WithRing(s => s.Equipment.Add("Shield")), new HpChange(9, 9, 0, 0), "the Ring of Might adds it");
        var open = CorrectionTexts.Of(Sheet(), Sheet(s => s.Strength = 16), new HpChange(9, 14, 0, 0, HpTyped: true), "typo");

        using var _ = new AssertionScope();
        removed.Open.Should().Be("Languages: + Elvish");
        removed.Secret.Should().Contain("Ring of Might").And.Contain("Strength: 15 → 16")
            .And.Contain("Reason: the ring was Tom's").And.NotContain("Elvish");
        reasonNames.Should().Be(new CorrectionText("Equipment: + Shield", "Reason: the Ring of Might adds it"));
        open.Should().Be(new CorrectionText("Strength: 15 → 16\nCurrent hit points: 9 → 14\nReason: typo", null));
        CorrectionTexts.Of(Sheet(), Sheet(), new HpChange(9, 9, 2, 2), "nothing").Should().Be(new CorrectionText(null, null));
    }

    // With a secret item on the sheet, everyone reads a change only of what no item can move.
    [Fact]
    public void With_a_secret_item_only_what_no_item_can_move_is_open()
    {
        string[] open =
        [
            "Race", "Classes", "Background", "Alignment", "ExperiencePoints", "SpellcastingAbility", "SpellSlots",
            "SpellsKnown", "ArmorProficiencies", "WeaponProficiencies", "ToolProficiencies", "Languages",
            "SkillProficiencies", "Features", "Equipment", "ResolvedChoices",
        ];

        using var _ = new AssertionScope();
        foreach (var (property, change, line) in Values)
        {
            var text = CorrectionTexts.Of(WithRing(), WithRing(change), new HpChange(9, 9, 0, 0), "");
            var shown = open.Contains(property);
            (text.Open, text.Secret).Should().Be((shown ? line : null, shown ? null : line), property);
        }

        var points = CorrectionTexts.Of(WithRing(), WithRing(), new HpChange(9, 14, 0, 3, true, true), "");
        points.Open.Should().BeNull();
        points.Secret.Should().Contain("Current hit points: 9 → 14").And.Contain("Temporary hit points: 0 → 3");
    }

    // What a search for the item's name in the workings missed: the review's cases.
    [Fact]
    public void What_a_secret_item_moved_is_never_open()
    {
        var rows = new (string Item, Action<CharacterSheet> Before, Action<CharacterSheet> After)[]
        {
            ("Breastplate +1", s => (s.ArmorClass, s.Speed) = (12, 45), s => (s.ArmorClass, s.Speed) = (17, 30)),
            ("Plate Armor +2", s => s.ArmorClass = 12, s => (s.ArmorClass, s.WornArmor.ArmorName) = (20, "Plate +2")),
            ("Shield +1", s => s.ArmorClass = 12, s => (s.ArmorClass, s.WornArmor.Shield) = (15, true)),
            // A Barbarian's armour class follows Constitution.
            ("Amulet of Health", s => (s.ArmorClass, s.Constitution) = (16, 19), s => (s.ArmorClass, s.Constitution) = (13, 12)),
            // An addition capped at 20 has no working, and hand-typed sheets have none at all.
            ("Belt of Might", s => s.Strength = 20, s => s.Strength = 19),
            ("Ioun Stone", s => (s.Initiative, s.ItemProficiencyBonus) = (3, 1), s => (s.Initiative, s.ItemProficiencyBonus) = (2, 0)),
        };

        using var _ = new AssertionScope();
        foreach (var (item, before, after) in rows)
        {
            var had = Sheet(s => { before(s); s.Equipment.Add(new EquipmentLine(item, Secret: true)); });
            var has = Sheet(s => { after(s); s.Equipment.Add(new EquipmentLine(item, Secret: true)); });

            var text = CorrectionTexts.Of(had, has, new HpChange(30, 25, 0, 0), "");

            text.Open.Should().BeNull(item);
            text.Secret.Should().NotBeNull(item);
        }
    }
}
