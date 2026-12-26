using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class AuraSwitchRulesTests
{
    private static CharacterSheet Paladin(int level = 5)
    {
        var s = new CharacterSheet { Charisma = 16 };
        s.SetSingleClass("Paladin", "", level);
        s.Features.Add(new CharacterFeature { Name = "Aura of Protection" });
        return s;
    }

    private static CharacterSheet Duelist()
    {
        var s = new CharacterSheet { Strength = 16 };
        s.Features.Add(new CharacterFeature { Name = "Dueling" });
        return s;
    }

    private static readonly IReadOnlyList<WeaponInfo> Weapons =
    [
        new("Longsword", "Martial", "1d8", false, false),
        new("Greatsword", "Martial", "2d6", false, false, TwoHanded: true),
        new("Longbow", "Martial", "1d8", false, true),
    ];

    private static RollPurpose Damage(string name) => new(RollPurposeKind.WeaponDamage, name);

    [Fact]
    public void Who_sees_a_switch()
    {
        (CampaignRole? Role, long HeroOwner, bool Expected)[] rows =
        [
            (CampaignRole.Owner, 2L, true), (CampaignRole.CoDm, 2L, true), (CampaignRole.Player, 1L, true),
            (CampaignRole.Player, 2L, false), (CampaignRole.Viewer, 1L, false), (null, 1L, false),
        ];

        using var _ = new AssertionScope();
        foreach (var (role, heroOwner, expected) in rows)
            AuraPanelRules.CanSwitch(role, heroOwner, userId: 1).Should().Be(expected, $"role {role}, hero of {heroOwner}");
    }

    [Fact]
    public void The_panel_is_shown_only_when_a_hero_of_the_party_has_the_aura()
    {
        using var _ = new AssertionScope();
        AuraPanelRules.ShowsPanel([Duelist(), null]).Should().BeFalse();
        AuraPanelRules.ShowsPanel([Duelist(), Paladin()]).Should().BeTrue();
        AuraPanelRules.ShowsPanel([]).Should().BeFalse();
    }

    [Fact]
    public void Paladin_row_shows_the_aura_with_its_range()
    {
        AuraPanelRules.PaladinText(Paladin(), AuraState.Default).Should().Be("Aura: on (10 ft)");
        AuraPanelRules.PaladinText(Paladin(18), AuraState.Default).Should().Be("Aura: on (30 ft)");
        AuraPanelRules.PaladinText(Paladin(), new AuraState(false, false)).Should().Be("Aura: off");
        AuraPanelRules.IsPaladin(Paladin()).Should().BeTrue();
        AuraPanelRules.IsPaladin(Duelist()).Should().BeFalse();
        AuraPanelRules.IsPaladin(null).Should().BeFalse();
        AuraPanelRules.InAuraText.Should().Be("In aura");
    }

    [Fact]
    public void One_weapon_is_asked_only_for_a_duelists_one_handed_melee_damage()
    {
        DiceBoxRules.AsksDueling(Duelist(), Weapons, Damage("Longsword")).Should().BeTrue();
        DiceBoxRules.AsksDueling(Duelist(), Weapons, Damage("Greatsword")).Should().BeFalse();
        DiceBoxRules.AsksDueling(Duelist(), Weapons, Damage("Longbow")).Should().BeFalse();
        DiceBoxRules.AsksDueling(Duelist(), Weapons, new(RollPurposeKind.WeaponAttack, "Longsword")).Should().BeFalse();
        DiceBoxRules.AsksDueling(new CharacterSheet(), Weapons, Damage("Longsword")).Should().BeFalse();
        DiceBoxRules.AsksDueling(null, Weapons, Damage("Longsword")).Should().BeFalse();
        DiceBoxRules.OneWeaponText.Should().Be("One weapon in hand");
    }

    [Fact]
    public void The_choice_is_ticked_by_default_and_kept_per_hero()
    {
        var picker = new DicePicker();
        picker.ChooseHero(1);
        picker.OneWeaponInHand.Should().BeTrue();
        picker.OneWeaponInHand = false;
        picker.ChooseHero(2);
        picker.OneWeaponInHand.Should().BeTrue();
        picker.ChooseHero(1);
        picker.OneWeaponInHand.Should().BeFalse();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_request_carries_the_answer_only_when_asked(bool ticked)
    {
        var picker = new DicePicker();
        picker.ChooseHero(1);
        picker.Add(8, 1);
        picker.Purpose = Damage("Longsword");
        picker.OneWeaponInHand = ticked;

        picker.ToRequest(isDm: false, asksDueling: true).OneWeaponInHand.Should().Be(ticked);
        picker.ToRequest(isDm: false, asksDueling: false).OneWeaponInHand.Should().BeNull();
        picker.ToRequest(isDm: true, asksDueling: true).OneWeaponInHand.Should().BeNull();
    }
}
