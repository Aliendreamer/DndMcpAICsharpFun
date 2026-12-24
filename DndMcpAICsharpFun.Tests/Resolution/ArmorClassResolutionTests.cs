using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

public sealed class ArmorClassResolutionTests
{
    private static CharacterSheet Sheet(string @class, int level, int dex = 10, int con = 10, int wis = 10,
        string armor = "", bool shield = false, int magic = 0)
    {
        var s = new CharacterSheet { Dexterity = dex, Constitution = con, Wisdom = wis };
        s.Classes = [new ClassLevel { Class = @class, Level = level }];
        s.WornArmor = new WornArmor { ArmorName = armor, Shield = shield, MagicBonus = magic };
        return s;
    }

    [Fact]
    public void Armor_class_comes_from_the_worn_armor_the_abilities_and_the_class()
    {
        // Barbarian/Monk, no shield: max(10+Dex+Con, 10+Dex+Wis). Con 16(+3) > Wis 12(+1) → Barbarian.
        var both = new CharacterSheet
        {
            Dexterity = 14,
            Constitution = 16,
            Wisdom = 12,
            Classes = [new ClassLevel { Class = "Barbarian", Level = 2 }, new ClassLevel { Class = "Monk", Level = 2 }],
            WornArmor = new WornArmor(),
        };
        var rows = new (string Name, CharacterSheet Sheet, string Ac)[]
        {
            ("heavy armor ignores dex", Sheet("Fighter", 1, dex: 16, armor: "Plate"), "18"),
            ("medium armor caps dex at 2", Sheet("Cleric", 1, dex: 18, armor: "Half Plate"), "17"),
            ("light armor adds full dex", Sheet("Rogue", 1, dex: 16, armor: "Leather"), "14"),
            ("armor names ignore case", Sheet("Fighter", 1, armor: "chain mail"), "16"),
            ("barbarian unarmored with shield: 10+2+3+2", Sheet("Barbarian", 3, dex: 14, con: 16, shield: true), "17"),
            ("a shield suppresses the monk's unarmored defense", Sheet("Monk", 3, dex: 14, wis: 16, shield: true), "14"),
            ("multiclass takes the higher unarmored defense", both, "15"),
            ("default worn armor is unarmored", new CharacterSheet { Dexterity = 12, Classes = [new ClassLevel { Class = "Wizard", Level = 1 }] }, "11"),
        };

        using var _ = new AssertionScope();
        foreach (var (name, sheet, ac) in rows)
            CharacterResolutionService.ResolveArmorClass(sheet).Value.Should().Be(ac, name);

        var fact = CharacterResolutionService.ResolveArmorClass(Sheet("Fighter", 1, dex: 10, armor: "Chain Mail", shield: true, magic: 1));
        fact.Value.Should().Be("19"); // 16 + 2 + 1
        fact.Components.Should().Contain(c => c.Label == "shield").And.Contain(c => c.Label == "magic");

        var unarmored = CharacterResolutionService.ResolveArmorClass(Sheet("Barbarian", 3, dex: 14, con: 16));
        unarmored.Components.Should().Contain(c => c.Label == "unarmored defense");
        unarmored.Components.Should().NotContain(c => c.Label == "base");

        CharacterResolutionService.ResolveArmorClass(Sheet("Fighter", 1, armor: "Mithral Plate")).Confidence.Should().Be("needsReview");
    }
}