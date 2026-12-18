using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Dice;

public sealed class RollBonusesTests
{
    private static CharacterSheet Sheet(int level = 5, string @class = "Rogue")
    {
        var s = new CharacterSheet { Strength = 10, Dexterity = 16, Constitution = 10, Intelligence = 10, Wisdom = 10, Charisma = 10 };
        s.SetSingleClass(@class, "", level);
        return s;
    }

    private static RollPurpose Skill(string name) => new(RollPurposeKind.Skill, name);

    [Theory]
    [InlineData(DndVersion.Edition2014)]
    [InlineData(DndVersion.Edition2024)]
    public void Stealth_proficient_dex16_level5(DndVersion edition)
    {
        var s = Sheet();
        s.SkillProficiencies.Add("Stealth");
        var b = RollBonuses.For(s, edition, Skill("Stealth"), null);
        b.Value.Should().Be(6);
        b.Parts.Should().NotBeEmpty();
    }

    [Fact]
    public void Stealth_with_expertise()
    {
        var s = Sheet();
        s.SkillProficiencies.Add("Stealth");
        s.Features.Add(new CharacterFeature { Name = "Expertise: Stealth" });
        RollBonuses.For(s, DndVersion.Edition2014, Skill("Stealth"), null).Value.Should().Be(9);
    }

    [Theory]
    [InlineData(DndVersion.Edition2014)]
    [InlineData(DndVersion.Edition2024)]
    public void Jack_of_all_trades_unproficient_check(DndVersion edition)
    {
        var s = Sheet();
        s.Features.Add(new CharacterFeature { Name = "Jack of All Trades" });
        RollBonuses.For(s, edition, Skill("History"), null).Value.Should().Be(1);
        RollBonuses.For(s, edition, new RollPurpose(RollPurposeKind.Ability, "Intelligence"), null).Value.Should().Be(1);
    }

    [Fact]
    public void Jack_of_all_trades_not_added_to_proficient_skill_or_initiative()
    {
        var s = Sheet();
        s.Initiative = 3;
        s.SkillProficiencies.Add("History");
        s.Features.Add(new CharacterFeature { Name = "Jack of All Trades" });
        RollBonuses.For(s, DndVersion.Edition2024, Skill("History"), null).Value.Should().Be(3);
        RollBonuses.For(s, DndVersion.Edition2024, new RollPurpose(RollPurposeKind.Initiative, null), null).Value.Should().Be(3);
    }

    [Fact]
    public void Save_proficient()
    {
        var s = Sheet();
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, "Dexterity"), null).Value.Should().Be(6);
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, "Strength"), null).Value.Should().Be(0);
    }

    [Fact]
    public void Initiative_from_sheet()
    {
        var s = Sheet();
        s.Initiative = 4;
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Initiative, null), null).Value.Should().Be(4);
    }

    [Fact]
    public void Spell_attack_without_spellcasting_is_unknown()
    {
        var s = Sheet();
        s.SpellAttackBonus = 5;
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.SpellAttack, null), null).Value.Should().BeNull();
        s.SpellcastingAbility = "Intelligence";
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.SpellAttack, null), null).Value.Should().Be(5);
    }

    private static RollPurpose Attack(string name) => new(RollPurposeKind.WeaponAttack, name);

    [Fact]
    public void Finesse_uses_the_better_ability()
    {
        var s = Sheet();
        s.Strength = 10;
        s.Dexterity = 16;
        s.WeaponProficiencies.Add("Rapier");
        var w = new WeaponInfo("Rapier", "Martial", "1d8", true, false);
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Rapier"), w).Value.Should().Be(3 + 3);
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.WeaponDamage, "Rapier"), w).Value.Should().Be(3);
    }

    [Fact]
    public void Ranged_uses_dex()
    {
        var s = Sheet();
        s.Strength = 18;
        var w = new WeaponInfo("Longbow", "Martial", "1d8", false, true);
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Longbow"), w).Value.Should().Be(3);
    }

    [Fact]
    public void Melee_uses_strength()
    {
        var s = Sheet();
        s.Strength = 18;
        var w = new WeaponInfo("Club", "Simple", "1d4", false, false);
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Club"), w).Value.Should().Be(4);
    }

    [Theory]
    [InlineData("simple")]
    [InlineData("Simple")]
    public void Proficiency_by_category(string listed)
    {
        var s = Sheet();
        s.WeaponProficiencies.Add(listed);
        var w = new WeaponInfo("Dagger", "Simple", "1d4", true, false);
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Dagger"), w).Value.Should().Be(3 + 3);
    }

    [Fact]
    public void Weapon_without_data_is_unknown()
    {
        var b = RollBonuses.For(Sheet(), DndVersion.Edition2014, Attack("Dagger"), null);
        b.Value.Should().BeNull();
    }

    [Fact]
    public void Every_skill_maps_to_an_ability()
    {
        RetrievalOriginData.AllSkills.Should().HaveCount(18);
        foreach (var skill in RetrievalOriginData.AllSkills)
            Enum.IsDefined(RollBonuses.AbilityOf(skill)).Should().BeTrue();
        RollBonuses.AbilityOf("Sleight of Hand").Should().Be(Ability.Dexterity);
        RollBonuses.AbilityOf("Athletics").Should().Be(Ability.Strength);
        RollBonuses.AbilityOf("Survival").Should().Be(Ability.Wisdom);
        RollBonuses.AbilityOf("Arcana").Should().Be(Ability.Intelligence);
        RollBonuses.AbilityOf("Persuasion").Should().Be(Ability.Charisma);
    }

    [Fact]
    public void Choices_offer_only_known_weapons()
    {
        var s = Sheet();
        s.Equipment.AddRange(["Rapier", "Rope"]);
        var known = new[]
        {
            new WeaponInfo("Rapier", "Martial", "1d8", true, false),
            new WeaponInfo("Longbow", "Martial", "1d8", false, true),
        };
        var c = RollBonuses.Choices(s, known);
        c.Count(p => p.Kind == RollPurposeKind.Skill).Should().Be(18);
        c.Count(p => p.Kind == RollPurposeKind.Save).Should().Be(6);
        c.Count(p => p.Kind == RollPurposeKind.Ability).Should().Be(6);
        c.Should().Contain(new RollPurpose(RollPurposeKind.Initiative, null));
        c.Should().Contain(new RollPurpose(RollPurposeKind.Free, null));
        c.Should().NotContain(p => p.Kind == RollPurposeKind.SpellAttack);
        c.Where(p => p.Kind == RollPurposeKind.WeaponAttack).Select(p => p.Name).Should().Equal("Rapier");
        c.Where(p => p.Kind == RollPurposeKind.WeaponDamage).Select(p => p.Name).Should().Equal("Rapier");
        s.SpellcastingAbility = "Wisdom";
        RollBonuses.Choices(s, known).Should().Contain(p => p.Kind == RollPurposeKind.SpellAttack);
    }
}