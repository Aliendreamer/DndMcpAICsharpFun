using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Equipment;

public sealed class MagicVariantNameTests
{
    private static readonly Dictionary<string, string> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["HA"] = "Heavy Armor", ["S"] = "Shield", ["M"] = "Melee Weapon",
    };

    private static EntityEnvelope Item(string name, EntityType type, string fieldsJson)
    {
        using var doc = JsonDocument.Parse(fieldsJson);
        return new EntityEnvelope($"dmg14.{type}.{name}".Replace(' ', '-'), type, name, "DMG",
            "Edition2014", 1, new FirstAppearance("DMG", "Edition2014", 1), [], [], "", doc.RootElement.Clone());
    }

    [Fact]
    public void Split_reads_a_known_bonus_and_leaves_anything_else_whole()
    {
        (string Name, string Base, int Bonus)[] rows =
        [
            ("Plate Armor +2", "Plate Armor", 2), ("Shield +1", "Shield", 1), ("Longsword +3", "Longsword", 3),
            ("Plate Armor", "Plate Armor", 0), ("Plate Armor +4", "Plate Armor +4", 0), ("Plate Armor +0", "Plate Armor +0", 0),
            ("+1", "+1", 0),
        ];

        using var _ = new AssertionScope();
        foreach (var (name, baseName, bonus) in rows)
            MagicVariantName.Split(name).Should().Be((baseName, bonus), $"name '{name}'");

        // Composing: a zero bonus is the plain name.
        MagicVariantName.Compose("Plate Armor", 1).Should().Be("Plate Armor +1");
        MagicVariantName.Compose("Plate Armor", 0).Should().Be("Plate Armor");
    }

    private static CharacterSheet Sheet(string armor, bool shield, params string[] equipment)
    {
        var s = new CharacterSheet { Dexterity = 10 };
        s.Classes = [new ClassLevel { Class = "Fighter", Level = 1 }];
        s.WornArmor = new WornArmor { ArmorName = armor, Shield = shield };
        s.Equipment = [.. equipment];
        return s;
    }

    [Fact]
    public void Armour_class_counts_the_known_magic_bonuses()
    {
        using var _ = new AssertionScope();
        Magic_armour_adds_its_bonus_to_the_base_armour();
        Magic_shield_in_the_equipment_adds_to_the_shield();
        Armour_and_shield_bonuses_add_together();
        An_unknown_variant_is_not_a_bonus();
        The_typed_bonus_of_a_hand_typed_hero_still_counts();
        ArmorOptions_keep_the_bonus_of_the_carried_armour();
    }

    private static void Magic_armour_adds_its_bonus_to_the_base_armour()
    {
        var s = Sheet("Plate +2", false, "Plate Armor +2");
        var fact = CharacterResolutionService.ResolveArmorClass(s);
        fact.Value.Should().Be("20");
        ValueBreakdown.ArmorClassText(s).Should().Be("AC 20 = Plate 18 + magic +2");
    }

    private static void Magic_shield_in_the_equipment_adds_to_the_shield()
    {
        var s = Sheet("Plate", true, "Plate Armor", "Shield +1");
        CharacterResolutionService.ResolveArmorClass(s).Value.Should().Be("21"); // 18 + 2 + 1
        ValueBreakdown.ArmorClassText(s).Should().Be("AC 21 = Plate 18 + Shield 2 + magic +1");
        // the shield is not ticked: its bonus does not count
        CharacterResolutionService.ResolveArmorClass(Sheet("Plate", false, "Shield +1")).Value.Should().Be("18");
    }

    private static void Armour_and_shield_bonuses_add_together()
    {
        var s = Sheet("Plate +1", true, "Plate Armor +1", "Shield +2");
        CharacterResolutionService.ResolveArmorClass(s).Value.Should().Be("23"); // 18 + 2 + 1 + 2
    }

    private static void An_unknown_variant_is_not_a_bonus()
    {
        CharacterResolutionService.ResolveArmorClass(Sheet("Plate +4", false)).Confidence.Should().Be("needsReview");
        CharacterResolutionService.ResolveArmorClass(Sheet("Plate", true, "Shield +4")).Value.Should().Be("20"); // 18 + 2
    }

    private static void The_typed_bonus_of_a_hand_typed_hero_still_counts()
    {
        var s = Sheet("Plate", false);
        s.WornArmor.MagicBonus = 1;
        CharacterResolutionService.ResolveArmorClass(s).Value.Should().Be("19");
    }

    private static void ArmorOptions_keep_the_bonus_of_the_carried_armour()
    {
        ValueBreakdown.ArmorOptions(["Plate Armor +2", "Leather Armor"], "Plate +2").Should().Equal("Leather", "Plate +2");
        ValueBreakdown.HasShield(["Shield +1"]).Should().BeTrue();
    }

    [Fact]
    public void Catalog_reads_the_offered_bonuses_from_the_variants_of_the_generic_items()
    {
        var items = EquipmentCatalog.Build(
        [
            Item("Armor, +1, +2, or +3", EntityType.MagicItem,
                """{"type":"armor (liht, medium, or heavy)","rarity":"varies","variants":[{"name":"+2","bonus":2},{"name":"+3","bonus":3}]}"""),
            Item("Shield, +1, +2, or +3", EntityType.MagicItem,
                """{"type":"armor (shield)","rarity":"varies","variants":[{"name":"+1","bonus":1},{"name":"+2","bonus":2},{"name":"+3","bonus":3}]}"""),
            Item("Plate Armor", EntityType.Armor, """{"type":"HA","rarity":"none"}"""),
            Item("Longsword", EntityType.Weapon, """{"type":"M","rarity":"none"}"""),
        ], Codes);

        EquipmentCatalog.BonusesFor(items, "Armor").Should().Equal(2, 3);
        EquipmentCatalog.BonusesFor(items, "Shield").Should().Equal(1, 2, 3);
        EquipmentCatalog.BonusesFor(items, "Weapon").Should().BeEmpty();
        items.Single(i => i.Name == "Plate Armor").PlusKind.Should().Be("Armor");
        items.Single(i => i.Name == "Longsword").PlusKind.Should().Be("Weapon");
        items.Single(i => i.Name.StartsWith("Armor,")).PlusKind.Should().BeNull();
    }
}
