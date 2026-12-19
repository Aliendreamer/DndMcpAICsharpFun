using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>Magic item bonuses of a practice hero: read from the item records, counted only while attuned when the item
/// needs it, written into the ⓘ texts with the item's name.</summary>
public sealed class MagicItemBonusTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private const DndVersion Ed = DndVersion.Edition2014;

    private static MagicItemBonuses Item(string name, string fieldsJson)
    {
        using var doc = JsonDocument.Parse(fieldsJson);
        return MagicItemBonuses.From(name, doc.RootElement);
    }

    private static readonly (string Name, string Fields)[] Library =
    [
        ("Robe of the Archmagi", """{ "reqAttune": "by a sorcerer, warlock, or wizard", "bonusSpellAttack": "+2", "bonusSpellSaveDc": "+2", "type": "wondrous item", "reqAttuneTags": [ { "class": "sorcerer" }, { "class": "warlock" }, { "class": "wizard" } ] }"""),
        ("Wand of the War Mage", """{ "reqAttune": "by a spellcaster", "bonusSpellAttack": "+1", "reqAttuneTags": [ { "spellcasting": true } ] }"""),
        ("Cloak of Protection", """{ "reqAttune": true, "bonusAc": "+1", "bonusSavingThrow": "+1" }"""),
        ("Gauntlets of Ogre Power", """{ "reqAttune": true, "ability": { "static": { "str": 19 } } }"""),
        ("Boots of Speed", """{ "reqAttune": true, "modifySpeed": { "multiply": { "walk": 2 } } }"""),
        ("Amulet of Health", """{ "reqAttune": true, "ability": { "static": { "con": 19 } } }"""),
        ("Ring of Protection", """{ "reqAttune": true, "bonusAc": "+1" }"""),
        ("Bracers of Defense", """{ "reqAttune": true, "bonusAc": "+2" }"""),
        ("Ioun Stone of Mastery", """{ "reqAttune": true, "bonusProficiencyBonus": "+1" }"""),
        ("Winged Boots of Waking", """{ "bonusAc": "+1" }"""),
        ("Ring of Mind Shielding", """{ "reqAttune": true }"""),
        ("Belt of Might", """{ "reqAttune": true, "ability": { "str": 2 } }"""),
    ];

    private static LevelUpEngine Engine(DndVersion fileEdition = Ed)
    {
        var data = new MulticlassEngineTests.FakeClassData();
        foreach (var (name, fields) in Library) data.MagicItems[(fileEdition, name)] = Item(name, fields);
        return new LevelUpEngine(data, new LevelUpPlanner());
    }

    private static CharacterSheet Wizard(int str = 10, params string[] equipment)
    {
        var s = new CharacterSheet
        {
            BaseScores = new AbilityScores(str, 14, 12, 16, 10, 10),
            Origin = new HeroOrigin { Species = "Human", Background = "Sage" },
            Equipment = [.. equipment],
        };
        s.LevelHistory.Add(new LevelStep { Level = 1, Class = "Wizard" });
        return s;
    }

    private static async Task<CharacterSheet> ReplayAsync(CharacterSheet sheet, LevelUpEngine? engine = null) =>
        (await (engine ?? Engine()).ReplayAsync(sheet, Ed, Ct)).Sheet;

    private static CharacterSheet Fighter(params string[] equipment)
    {
        var s = Wizard(16, equipment);
        s.LevelHistory[0].Class = "Fighter";
        return s;
    }

    [Fact]
    public void The_saving_throw_bonus_is_read_from_the_item()
    {
        Item("Cloak of Protection", """{ "reqAttune": true, "bonusAc": "+1", "bonusSavingThrow": "+1" }""").SavingThrow.Should().Be(1);
        Item("Bracers of Defense", """{ "reqAttune": true, "bonusAc": "+2" }""").SavingThrow.Should().Be(0);
    }

    [Fact]
    public void The_ability_check_bonus_is_read_from_the_item()
    {
        var luckstone = Item("Stone of Good Luck (Luckstone)", """{ "reqAttune": true, "bonusSavingThrow": "+1", "bonusAbilityCheck": "+1" }""");
        luckstone.AbilityCheck.Should().Be(1);
        luckstone.SavingThrow.Should().Be(1);
    }

    [Fact]
    public async Task RobeOfTheArchmagi_AFighterCannotAttuneIt()
    {
        var engine = Engine();
        var sheet = await ReplayAsync(Fighter("Robe of the Archmagi"), engine);

        (await engine.AttuneErrorAsync(sheet, "Robe of the Archmagi", Ed, Ct))
            .Should().Be("Robe of the Archmagi can only be attuned by a sorcerer, warlock or wizard.");
    }

    [Fact]
    public async Task RobeOfTheArchmagi_AttunedOnAFighterSheet_IsDroppedAndAddsNothing()
    {
        var engine = Engine();
        var sheet = Fighter("Robe of the Archmagi");
        sheet.AttunedItems = ["Robe of the Archmagi"];

        var result = await engine.ReplayAsync(sheet, Ed, Ct);

        result.Sheet.AttunedItems.Should().BeEmpty();
        result.Sheet.SpellSaveDC.Should().Be(0);
    }

    [Fact]
    public async Task RobeOfTheArchmagi_AWizardCanAttuneIt()
    {
        var engine = Engine();
        var sheet = await ReplayAsync(Wizard(10, "Robe of the Archmagi"), engine);

        (await engine.AttuneErrorAsync(sheet, "Robe of the Archmagi", Ed, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task SpellcasterOnlyItem_RefusesAHeroWithoutSpellcasting()
    {
        var engine = Engine();
        var sheet = await ReplayAsync(Fighter("Wand of the War Mage"), engine);

        (await engine.AttuneErrorAsync(sheet, "Wand of the War Mage", Ed, Ct))
            .Should().Be("Wand of the War Mage can only be attuned by a spellcaster.");
    }

    [Fact]
    public async Task RobeOfTheArchmagi_Attuned_AddsTwoToTheSaveDcAndTheSpellAttack()
    {
        var sheet = Wizard(10, "Robe of the Archmagi");
        sheet.AttunedItems = ["Robe of the Archmagi"];

        var w = await ReplayAsync(sheet);

        w.SpellSaveDC.Should().Be(8 + 2 + 3 + 2);
        w.SpellAttackBonus.Should().Be(2 + 3 + 2);
        ValueBreakdown.SaveDc(w).Should().Be("Save DC 15 = 8 + proficiency 2 + Intelligence +3 + Robe of the Archmagi +2");
        ValueBreakdown.SpellAttack(w).Should().Be("Attack bonus +7 = proficiency 2 + Intelligence +3 + Robe of the Archmagi +2");
    }

    [Fact]
    public async Task RobeOfTheArchmagi_NotAttuned_AddsNothing()
    {
        var w = await ReplayAsync(Wizard(10, "Robe of the Archmagi"));

        w.SpellSaveDC.Should().Be(13);
        w.SpellAttackBonus.Should().Be(5);
        ValueBreakdown.SaveDc(w).Should().Be("Save DC 13 = 8 + proficiency 2 + Intelligence +3");
    }

    [Fact]
    public async Task CloakOfProtection_Attuned_AddsOneToTheArmourClass_AndTheTextNamesIt()
    {
        var plain = await ReplayAsync(Wizard(10, "Cloak of Protection"));
        var sheet = Wizard(10, "Cloak of Protection");
        sheet.AttunedItems = ["Cloak of Protection"];

        var w = await ReplayAsync(sheet);

        w.ArmorClass.Should().Be(plain.ArmorClass + 1);
        w.Derived!.ItemArmorClass.Should().Be(1);
        ValueBreakdown.ArmorClassText(w).Should().StartWith($"AC {w.ArmorClass} =").And.EndWith(" + Cloak of Protection +1");
    }

    [Fact]
    public async Task AnItemThatNeedsNoAttunement_CountsWhileCarried()
    {
        var plain = await ReplayAsync(Wizard(10));
        var w = await ReplayAsync(Wizard(10, "Winged Boots of Waking"));

        w.ArmorClass.Should().Be(plain.ArmorClass + 1);
    }

    [Fact]
    public async Task TwoCarriedCopiesOfAnItem_CountOnce()
    {
        var plain = await ReplayAsync(Wizard(10));
        var w = await ReplayAsync(Wizard(10, "Winged Boots of Waking", "winged boots of waking"));

        w.ArmorClass.Should().Be(plain.ArmorClass + 1);
    }

    [Fact]
    public async Task GauntletsOfOgrePower_SetStrengthTo19_ButNeverLowerAScoreOf20()
    {
        var low = Wizard(10, "Gauntlets of Ogre Power");
        low.AttunedItems = ["Gauntlets of Ogre Power"];
        var high = Wizard(20, "Gauntlets of Ogre Power");
        high.AttunedItems = ["Gauntlets of Ogre Power"];

        var lowResult = await ReplayAsync(low);
        var highResult = await ReplayAsync(high);

        lowResult.Strength.Should().Be(19);
        ValueBreakdown.AbilityScore(lowResult, "STR").Should().Be("Strength 19 = Gauntlets of Ogre Power (sets 19)");
        highResult.Strength.Should().Be(20);
        ValueBreakdown.AbilityScore(highResult, "STR").Should().NotContain("Gauntlets", "no item changed the score");
    }

    [Fact]
    public async Task AnAmuletOfHealth_RaisesConstitution_AndSoTheHitPoints()
    {
        var plain = await ReplayAsync(Wizard(10, "Amulet of Health"));
        var sheet = Wizard(10, "Amulet of Health");
        sheet.AttunedItems = ["Amulet of Health"];

        var w = await ReplayAsync(sheet);

        w.Constitution.Should().Be(19);
        w.MaxHitPoints.Should().Be(plain.MaxHitPoints + 4 - 1); // CON 12 (+1) became CON 19 (+4)
    }

    [Fact]
    public async Task APlainAbilityBonus_AddsToTheScore_AndTheTextReadsAsASum()
    {
        var sheet = Wizard(10, "Belt of Might");
        sheet.AttunedItems = ["Belt of Might"];

        var w = await ReplayAsync(sheet);

        w.Strength.Should().Be(12);
        ValueBreakdown.AbilityScore(w, "STR").Should().Be("Strength 12 = base 10 + Belt of Might +2");
    }

    [Fact]
    public async Task BootsOfSpeed_Attuned_DoubleTheWalkingSpeed()
    {
        var sheet = Wizard(10, "Boots of Speed");
        sheet.AttunedItems = ["Boots of Speed"];

        var w = await ReplayAsync(sheet);

        w.Speed.Should().Be(60);
        ValueBreakdown.SpeedText(w).Should().Be("Speed 60 ft = 30 × 2 Boots of Speed");
        (await ReplayAsync(Wizard(10, "Boots of Speed"))).Speed.Should().Be(30);
    }

    [Fact]
    public async Task AProficiencyBonusItem_RaisesTheProficiencyBonus_AndTheSpellStatsWithIt()
    {
        var sheet = Wizard(10, "Ioun Stone of Mastery");
        sheet.AttunedItems = ["Ioun Stone of Mastery"];

        var w = await ReplayAsync(sheet);

        w.ProficiencyBonus.Should().Be(3);
        w.SpellSaveDC.Should().Be(8 + 3 + 3);
    }

    [Fact]
    public async Task RemovingTheItem_DropsItsBonusOnTheNextReplay()
    {
        var sheet = Wizard(10, "Robe of the Archmagi", "Boots of Speed");
        sheet.AttunedItems = ["Robe of the Archmagi", "Boots of Speed"];
        var with = await ReplayAsync(sheet);
        with.SpellSaveDC.Should().Be(15);

        with.Equipment.Remove("Robe of the Archmagi");
        var without = await ReplayAsync(with);

        without.SpellSaveDC.Should().Be(13);
        without.AttunedItems.Should().Equal("Boots of Speed");
        without.Speed.Should().Be(60);
    }

    [Fact]
    public async Task ReleasingTheAttunement_DropsTheBonus()
    {
        var sheet = Wizard(10, "Robe of the Archmagi");
        var engine = Engine();
        var attuned = (await engine.AttuneAsync(sheet, "Robe of the Archmagi", true, Ed, Ct)).Sheet;
        attuned.SpellSaveDC.Should().Be(15);

        var released = (await engine.AttuneAsync(attuned, "robe of the archmagi", false, Ed, Ct)).Sheet;

        released.SpellSaveDC.Should().Be(13);
        released.AttunedItems.Should().BeEmpty();
    }

    [Fact]
    public async Task AFourthAttunement_IsRefusedWithAnError()
    {
        var sheet = Wizard(10, "Robe of the Archmagi", "Cloak of Protection", "Boots of Speed", "Ring of Protection");
        sheet.AttunedItems = ["Robe of the Archmagi", "Cloak of Protection", "Boots of Speed"];
        var engine = Engine();

        var attune = async () => await engine.AttuneAsync(sheet, "Ring of Protection", true, Ed, Ct);

        await attune.Should().ThrowAsync<ArgumentException>().WithMessage("*already attuned to 3 items*");
        (await engine.AttuneErrorAsync(sheet, "Ring of Protection", Ed, Ct)).Should().NotBeNull();
        (await engine.AttuneErrorAsync(sheet, "Boots of Speed", Ed, Ct)).Should().BeNull("an attuned item can stay attuned");
    }

    [Fact]
    public async Task Attuning_AnItemNotCarried_OrOneNeedingNoAttunement_IsRefused()
    {
        var sheet = Wizard(10, "Winged Boots of Waking");
        var engine = Engine();

        (await engine.AttuneErrorAsync(sheet, "Cloak of Protection", Ed, Ct)).Should().Contain("not in the equipment");
        (await engine.AttuneErrorAsync(sheet, "Winged Boots of Waking", Ed, Ct)).Should().Contain("does not need attunement");
        var attune = async () => await engine.AttuneAsync(sheet, "Winged Boots of Waking", true, Ed, Ct);
        await attune.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task AReplayOfASheetWithFourAttunements_KeepsTheFirstThree_AndWarns()
    {
        var sheet = Wizard(10, "Robe of the Archmagi", "Cloak of Protection", "Boots of Speed", "Ring of Protection");
        sheet.AttunedItems = ["Robe of the Archmagi", "Cloak of Protection", "Boots of Speed", "Ring of Protection"];

        var result = await Engine().ReplayAsync(sheet, Ed, Ct);

        result.Sheet.AttunedItems.Should().HaveCount(3).And.NotContain("Ring of Protection");
        result.Warnings.Should().Contain(x => x.Contains("Ring of Protection") && x.Contains("at most"));
    }

    [Fact]
    public async Task AnItemOnFileOnlyInTheOtherEdition_IsFoundByName()
    {
        var sheet = Wizard(10, "Robe of the Archmagi");
        sheet.AttunedItems = ["Robe of the Archmagi"];

        var w = await ReplayAsync(sheet, Engine(DndVersion.Edition2024));

        w.SpellSaveDC.Should().Be(15);
    }

    [Fact]
    public async Task ArmourThatIsAMagicItem_AddsNoItemArmourClass()
    {
        var data = new MulticlassEngineTests.FakeClassData();
        data.MagicItems[(Ed, "Shield of Faith Test")] = Item("Shield of Faith Test", """{ "type": "S", "bonusAc": "+2" }""");
        var sheet = Wizard(10, "Shield of Faith Test");

        var w = (await new LevelUpEngine(data, new LevelUpPlanner()).ReplayAsync(sheet, Ed, Ct)).Sheet;

        w.Derived!.ItemArmorClass.Should().Be(0);
    }

    [Fact]
    public async Task ACampaignHeroBaseline_IsNeverTouchedByItems()
    {
        var baseline = new CharacterSheet
        {
            Strength = 10, Dexterity = 14, Constitution = 12, Intelligence = 16, Wisdom = 10, Charisma = 10,
            Equipment = ["Gauntlets of Ogre Power"], AttunedItems = ["Gauntlets of Ogre Power"],
        };
        baseline.SetSingleClass("Wizard", "", 1);
        var imported = new CharacterSheet { Baseline = baseline, Equipment = ["Gauntlets of Ogre Power"], AttunedItems = ["Gauntlets of Ogre Power"] };

        var w = (await Engine().ReplayAsync(imported, Ed, Ct)).Sheet;

        w.Strength.Should().Be(10);
    }

    [Fact]
    public void TheBonusesAreReadFromTheItemRecord()
    {
        var robe = Item("Robe", Library.Single(l => l.Name == "Robe of the Archmagi").Fields);
        robe.RequiresAttunement.Should().BeTrue();
        robe.SpellSaveDc.Should().Be(2);
        robe.SpellAttack.Should().Be(2);

        var plain = Item("Rope", """{ "weight": 10 }""");
        plain.RequiresAttunement.Should().BeFalse();
        plain.HasEffect.Should().BeFalse();

        var speed = Item("Boots", """{ "modifySpeed": { "bonus": { "*": 10 } } }""");
        speed.WalkAdd.Should().Be(10);
    }
}
