using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Tests.Equipment;

public sealed class EquipmentCatalogTests
{
    private static readonly Dictionary<string, string> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["M"] = "Melee Weapon", ["R"] = "Ranged Weapon", ["HA"] = "Heavy Armor", ["LA"] = "Light Armor", ["S"] = "Shield",
        ["G"] = "Adventuring Gear", ["AT"] = "Artisan's Tools", ["$A"] = "Treasure (Art Object)",
    };

    private static EntityEnvelope Item(string name, EntityType type, string fieldsJson, string book = "PHB", string? id = null)
    {
        using var doc = JsonDocument.Parse(fieldsJson);
        return new EntityEnvelope(id ?? $"{book.ToLowerInvariant()}.{type}.{name}".Replace(' ', '-'), type, name, book,
            "Edition2014", 1, new FirstAppearance(book, "Edition2014", 1), [], [], "", doc.RootElement.Clone());
    }

    [Fact]
    public void Build_names_the_category_and_rarity_and_drops_what_is_no_equipment()
    {
        Code_IsNamedThroughTheTable_AndSourceSuffixIsStripped();
        PlainWords_MapToWeaponArmorOrTitleCaseBeforeParenthesis();
        NoType_IsWondrousWhenFlagged_OtherwiseSkipped();
        MissingOrNoneRarity_IsMundane();
        SystemReferenceDocument_IsExcluded();
        SameNameAndCategory_IsDedupedIgnoringCase_ButSameNameInAnotherCategoryStays();
    }

    private static void Code_IsNamedThroughTheTable_AndSourceSuffixIsStripped()
    {
        var items = EquipmentCatalog.Build(
            [Item("Club", EntityType.Weapon, """{"type":"M","weaponCategory":"simple"}"""),
             Item("Gold Statue", EntityType.Item, """{"type":"$A|DMG","rarity":"none"}""", "DMG")], Codes);

        items.Should().ContainSingle(i => i.Name == "Club" && i.Category == "Melee Weapon" && i.WeaponCategory == "simple");
        items.Should().ContainSingle(i => i.Name == "Gold Statue" && i.Category == "Treasure (Art Object)");
    }

    private static void PlainWords_MapToWeaponArmorOrTitleCaseBeforeParenthesis()
    {
        var items = EquipmentCatalog.Build(
            [Item("Flame Tongue", EntityType.MagicItem, """{"type":"weapon (Greataxe)","rarity":"rare"}"""),
             Item("Plate of Ease", EntityType.MagicItem, """{"type":"armor (Heavy)","rarity":"very rare"}"""),
             Item("Healing Draught", EntityType.MagicItem, """{"type":"potion","rarity":"common"}"""),
             Item("Bag of Holding", EntityType.MagicItem, """{"type":"wondrous item","rarity":"uncommon"}""")], Codes);

        items.Single(i => i.Name == "Flame Tongue").Category.Should().Be("Weapon");
        items.Single(i => i.Name == "Plate of Ease").Should().Match<CatalogItem>(i => i.Category == "Armor" && i.Rarity == "Very Rare");
        items.Single(i => i.Name == "Healing Draught").Category.Should().Be("Potion");
        items.Single(i => i.Name == "Bag of Holding").Category.Should().Be("Wondrous Item");
    }

    private static void NoType_IsWondrousWhenFlagged_OtherwiseSkipped()
    {
        var items = EquipmentCatalog.Build(
            [Item("Cloak", EntityType.MagicItem, """{"wondrous":true,"rarity":"rare"}"""),
             Item("Rule Text", EntityType.Item, """{"rarity":"none"}""")], Codes);

        items.Should().ContainSingle().Which.Should().Match<CatalogItem>(i => i.Name == "Cloak" && i.Category == "Wondrous Item");
    }

    private static void MissingOrNoneRarity_IsMundane()
    {
        var items = EquipmentCatalog.Build(
            [Item("Rope", EntityType.Item, """{"type":"G"}"""), Item("Torch", EntityType.Item, """{"type":"G","rarity":"none"}""")], Codes);

        items.Should().OnlyContain(i => i.Rarity == "Mundane");
    }

    private static void SystemReferenceDocument_IsExcluded()
    {
        var items = EquipmentCatalog.Build(
            [Item("Rule", EntityType.Item, """{"type":"G"}""", "System Reference Document", "system-reference-document.item.rule"),
             Item("Rope", EntityType.Item, """{"type":"G"}""")], Codes);

        items.Should().ContainSingle().Which.Name.Should().Be("Rope");
    }

    private static void SameNameAndCategory_IsDedupedIgnoringCase_ButSameNameInAnotherCategoryStays()
    {
        var items = EquipmentCatalog.Build(
            [Item("Dagger", EntityType.Weapon, """{"type":"M"}"""),
             Item("dagger", EntityType.Item, """{"type":"M"}""", "XYZ", "xyz.item.dagger"),
             Item("Dagger", EntityType.MagicItem, """{"type":"weapon (Dagger)","rarity":"rare"}""", "DMG")], Codes);

        items.Should().HaveCount(2);
        items.Select(i => i.Category).Should().BeEquivalentTo("Melee Weapon", "Weapon");
    }

    [Fact]
    public void ProficiencyOptions_AreBuiltFromTheCatalog()
    {
        var items = EquipmentCatalog.Build(
            [Item("Club", EntityType.Weapon, """{"type":"M","weaponCategory":"simple"}"""),
             Item("Longsword", EntityType.Weapon, """{"type":"M","weaponCategory":"martial"}"""),
             Item("Longbow", EntityType.Weapon, """{"type":"R","weaponCategory":"martial"}"""),
             Item("Plate", EntityType.Armor, """{"type":"HA"}"""),
             Item("Leather", EntityType.Armor, """{"type":"LA"}"""),
             Item("Shield", EntityType.Armor, """{"type":"S"}"""),
             Item("Smith's Tools", EntityType.Item, """{"type":"AT"}"""),
             Item("Rope", EntityType.Item, """{"type":"G"}"""),
             Item("Plate of Ease", EntityType.MagicItem, """{"type":"armor (Heavy)","rarity":"rare"}"""),
             Item("Flame Tongue", EntityType.MagicItem, """{"type":"weapon (Greataxe)","rarity":"rare"}""")], Codes);

        ProficiencyOptions.Armor(items).Should().Equal("Heavy Armor", "Light Armor", "Shield");
        ProficiencyOptions.Weapons(items).Should().Equal("Martial weapons", "Simple weapons", "Club", "Longbow", "Longsword");
        ProficiencyOptions.Tools(items).Should().Equal("Smith's Tools");
    }
}
