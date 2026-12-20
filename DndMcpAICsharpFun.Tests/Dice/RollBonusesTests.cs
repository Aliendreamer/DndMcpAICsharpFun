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

    // The edition is unused for now (the rules here are the same in both), so each case runs with one edition.
    [Fact]
    public void Stealth_proficient_dex16_level5()
    {
        var s = Sheet();
        s.SkillProficiencies.Add("Stealth");
        var b = RollBonuses.For(s, DndVersion.Edition2014, Skill("Stealth"), null);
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

    [Fact]
    public void Jack_of_all_trades_unproficient_check()
    {
        var s = Sheet();
        s.Features.Add(new CharacterFeature { Name = "Jack of All Trades" });
        RollBonuses.For(s, DndVersion.Edition2024, Skill("History"), null).Value.Should().Be(1);
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Ability, "Intelligence"), null).Value.Should().Be(1);
    }

    [Fact]
    public void Jack_of_all_trades_2024_is_for_skill_checks_only()
    {
        var s = Sheet();
        s.Features.Add(new CharacterFeature { Name = "Jack of All Trades" });
        RollBonuses.For(s, DndVersion.Edition2024, new RollPurpose(RollPurposeKind.Ability, "Intelligence"), null).Value.Should().Be(0);
    }

    [Fact]
    public void Jack_of_all_trades_is_not_added_to_saves()
    {
        var s = Sheet();
        s.Features.Add(new CharacterFeature { Name = "Jack of All Trades" });
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, "Strength"), null).Value.Should().Be(0);
    }

    [Fact]
    public void Unknown_starting_class_makes_the_save_unknown()
    {
        var s = Sheet(@class: "Artificer Homebrew");
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, "Dexterity"), null).Value.Should().BeNull();
    }

    [Fact]
    public void Multiclass_saves_come_from_the_starting_class()
    {
        var s = Sheet(level: 4, @class: "Rogue");
        s.Classes.Add(new ClassLevel { Class = "Fighter", Level = 4 });
        // Level 8 total: proficiency +3. Rogue saves are Dex and Int; Fighter's Strength is not gained.
        var save = (string a) => RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, a), null).Value;
        save("Dexterity").Should().Be(3 + 3);
        save("Intelligence").Should().Be(0 + 3);
        save("Strength").Should().Be(0);
    }

    [Fact]
    public void AbilityOf_with_a_bad_name_throws()
    {
        var act = () => RollBonuses.AbilityOf("Basket Weaving");
        act.Should().Throw<KeyNotFoundException>();
    }

    [Fact]
    public void Finesse_tie_uses_strength()
    {
        var s = Sheet();
        s.Strength = 14;
        s.Dexterity = 14;
        var w = new WeaponInfo("Dagger", "Simple", "1d4", true, false);
        var damage = RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.WeaponDamage, "Dagger"), w);
        damage.Parts.Should().Equal("Strength +2");
    }

    [Fact]
    public void Thrown_melee_weapon_uses_strength()
    {
        var s = Sheet();
        s.Strength = 18;
        s.WeaponProficiencies.Add("Simple weapons");
        var w = new WeaponInfo("Handaxe", "Simple", "1d6", false, false);
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Handaxe"), w).Value.Should().Be(4 + 3);
    }

    [Theory]
    [InlineData("Simple weapons", "Simple", "Dagger", true)]
    [InlineData("Martial weapons", "Martial", "Longsword", true)]
    [InlineData("Martial weapons", "Simple", "Club", false)]
    [InlineData("Rapiers", "Martial", "Rapier", true)]
    [InlineData("Hand Crossbows", "Martial", "Hand Crossbow", true)]
    [InlineData("Shortswords", "Martial", "Shortsword", true)]
    [InlineData("Daggers", "Simple", "Dagger", true)]
    [InlineData("Light Crossbows", "Simple", "Light Crossbow", true)]
    [InlineData("simple", "Simple", "Dagger", true)]
    [InlineData("Longswords", "Martial", "Rapier", false)]
    public void WeaponProficiency_matches_real_stored_strings(string stored, string category, string name, bool expected)
    {
        var w = new WeaponInfo(name, category, "1d6", false, false);
        WeaponProficiency.Check([stored], w).Should().Be(expected ? ProficiencyMatch.Proficient : ProficiencyMatch.NotProficient);
    }

    [Theory]
    [InlineData("Martial", ProficiencyMatch.Unknown)]
    [InlineData("Simple", ProficiencyMatch.NotProficient)]
    public void Conditional_phrase_cannot_be_checked(string category, ProficiencyMatch expected)
    {
        var w = new WeaponInfo("Rapier", category, "1d8", true, false);
        WeaponProficiency.Check(["Martial weapons that have the light property"], w).Should().Be(expected);
    }

    [Fact]
    public void A_plain_entry_wins_over_a_conditional_phrase()
    {
        var w = new WeaponInfo("Rapier", "Martial", "1d8", true, false);
        WeaponProficiency.Check(["Martial weapons that have the light property", "Rapiers"], w).Should().Be(ProficiencyMatch.Proficient);
    }

    [Fact]
    public void Unreadable_phrase_that_names_no_category_could_cover_any_weapon()
    {
        var w = new WeaponInfo("Rapier", "Martial", "1d8", true, false);
        WeaponProficiency.Check(["Any weapon with the reach property"], w).Should().Be(ProficiencyMatch.Unknown);
    }

    [Theory]
    [InlineData("{@item Shortsword|phb|shortswords}")]
    [InlineData("{@item shortsword|phb|shortswords}")]
    [InlineData("{@ITEM Shortsword|PHB}")]
    [InlineData("{@item Shortsword}")]
    public void Item_tag_as_stored_names_its_weapon(string stored)
    {
        var w = new WeaponInfo("Shortsword", "Martial", "1d6", true, false);
        WeaponProficiency.Check([stored], w).Should().Be(ProficiencyMatch.Proficient);
        WeaponProficiency.Check([stored], new WeaponInfo("Rapier", "Martial", "1d8", true, false)).Should().Be(ProficiencyMatch.NotProficient);
    }

    [Fact]
    public void Item_tag_inside_a_longer_phrase_is_read()
    {
        WeaponProficiency.Normalise("Proficient with {@item Shortsword|phb|shortswords}").Should().Be("proficient with shortsword");
    }

    [Fact]
    public void Other_markup_is_unreadable_so_unknown()
    {
        var w = new WeaponInfo("Rapier", "Martial", "1d8", true, false);
        WeaponProficiency.Check(["{@filter martial weapons|items|type=martial weapon}"], w).Should().Be(ProficiencyMatch.Unknown);
        WeaponProficiency.Check(["{@item Shortsword|phb} {@spell fire}"], w).Should().Be(ProficiencyMatch.Unknown);
    }

    [Fact]
    public void Normalise_strips_case_weapon_word_and_plural()
    {
        WeaponProficiency.Normalise(" Martial Weapons ").Should().Be("martial");
        WeaponProficiency.Normalise("Hand Crossbows").Should().Be(WeaponProficiency.Normalise("Hand Crossbow"));
        WeaponProficiency.Normalise("Shortswords").Should().Be("shortsword");
    }

    [Fact]
    public void Rapier_attack_without_proficiency_is_just_the_ability()
    {
        var s = Sheet();
        s.WeaponProficiencies.AddRange(["Simple weapons", "Hand Crossbows"]);
        var w = new WeaponInfo("Rapier", "Martial", "1d8", true, false);
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Rapier"), w).Value.Should().Be(3);
    }

    [Fact]
    public void Conditional_proficiency_makes_the_attack_unknown()
    {
        var s = Sheet();
        s.WeaponProficiencies.AddRange(["Simple weapons", "Martial weapons that have the light property"]);
        var w = new WeaponInfo("Rapier", "Martial", "1d8", true, false);
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Rapier"), w).Value.Should().BeNull();
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.WeaponDamage, "Rapier"), w).Value.Should().Be(3);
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
        s.WeaponProficiencies.Add("Rapiers");
        var w = new WeaponInfo("Rapier", "Martial", "1d8", true, false);
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Rapier"), w).Value.Should().Be(3 + 3);
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.WeaponDamage, "Rapier"), w).Value.Should().Be(3);
    }

    [Fact]
    public void Choices_offer_a_renamed_weapon_that_is_not_in_the_equipment_text()
    {
        var s = Sheet();
        s.Equipment.Add("Crossbow, hand");
        var c = RollBonuses.Choices(s, [new WeaponInfo("Hand Crossbow", "Martial", "1d6", false, true)]);
        c.Where(p => p.Kind == RollPurposeKind.WeaponAttack).Select(p => p.Name).Should().Equal("Hand Crossbow");
        c.Where(p => p.Kind == RollPurposeKind.WeaponDamage).Select(p => p.Name).Should().Equal("Hand Crossbow");
    }

    [Fact]
    public void Magic_bonus_is_added_to_attack_and_damage_as_its_own_part()
    {
        var s = Sheet();
        s.Strength = 16;
        s.WeaponProficiencies.Add("Martial weapons");
        var w = new WeaponInfo("Longsword +1", "Martial", "1d8", false, false, 1);
        var attack = RollBonuses.For(s, DndVersion.Edition2014, Attack("Longsword +1"), w);
        attack.Value.Should().Be(3 + 3 + 1);
        attack.Parts.Should().Equal("Strength +3", "Proficiency +3", "+1 weapon");
        var damage = RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.WeaponDamage, "Longsword +1"), w);
        damage.Value.Should().Be(3 + 1);
        damage.Parts.Should().Equal("Strength +3", "+1 weapon");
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
    public void A_save_feature_the_app_does_not_count_makes_saves_unknown()
    {
        var s = Sheet();
        s.Features.Add(new CharacterFeature { Name = "Resilient" });
        var save = RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, "Wisdom"), null);
        save.Value.Should().BeNull();
    }

    private static readonly RollPurpose WisSave = new(RollPurposeKind.Save, "Wisdom");

    [Fact]
    public void Save_adds_aura_part()
    {
        var s = Sheet(); // Rogue: no Wisdom save proficiency, Wisdom 10
        var b = RollBonuses.For(s, DndVersion.Edition2014, WisSave, null, aura: new AuraSource("Sir Pal", 3));
        b.Value.Should().Be(3);
        b.Parts.Should().Contain(p => p.StartsWith("Aura (Sir Pal)") && p.EndsWith("+3"));
    }

    [Fact]
    public void Aura_of_a_low_charisma_paladin_is_plus_one_not_negative()
    {
        // Charisma 8 and 9 give a modifier of -1; the aura's minimum is +1.
        var b = RollBonuses.For(Sheet(), DndVersion.Edition2014, WisSave, null, aura: new AuraSource("Sir Pal", -1));
        b.Value.Should().Be(1);
        b.Parts.Should().Contain(p => p.StartsWith("Aura (Sir Pal)") && p.EndsWith("+1"));
    }

    [Fact]
    public void Paladin_save_is_known_without_aura_input()
    {
        var s = Sheet(5, "Paladin");
        s.Features.Add(new CharacterFeature { Name = "Aura of Protection" });
        RollBonuses.For(s, DndVersion.Edition2014, WisSave, null).Value.Should().NotBeNull();
    }

    [Fact]
    public void Save_with_unreadable_aura_is_unknown() =>
        RollBonuses.For(Sheet(), DndVersion.Edition2014, WisSave, null, aura: new AuraSource("Sir Pal", null)).Value.Should().BeNull();

    private static readonly RollPurpose LongswordDamage = new(RollPurposeKind.WeaponDamage, "Longsword");

    private static CharacterSheet Duelist()
    {
        var s = Sheet();
        s.Strength = 16;
        s.Features.Add(new CharacterFeature { Name = "Dueling" });
        return s;
    }

    [Fact]
    public void Dueling_ticked_adds_two()
    {
        var sword = new WeaponInfo("Longsword", "Martial", "1d8", false, false);
        var b = RollBonuses.For(Duelist(), DndVersion.Edition2014, LongswordDamage, sword, oneWeaponInHand: true);
        b.Value.Should().Be(5);
        b.Parts.Should().Contain("+2 Dueling");
    }

    [Fact]
    public void Dueling_unticked_adds_nothing_and_is_known()
    {
        var sword = new WeaponInfo("Longsword", "Martial", "1d8", false, false);
        var b = RollBonuses.For(Duelist(), DndVersion.Edition2014, LongswordDamage, sword, oneWeaponInHand: false);
        b.Value.Should().Be(3);
        b.Parts.Should().NotContain("+2 Dueling");
    }

    [Fact]
    public void Dueling_flag_is_ignored_for_two_handed_and_ranged()
    {
        var great = new WeaponInfo("Greatsword", "Martial", "2d6", false, false, TwoHanded: true);
        var bow = new WeaponInfo("Longbow", "Martial", "1d8", false, true, TwoHanded: true);
        RollBonuses.For(Duelist(), DndVersion.Edition2014, LongswordDamage, great).Value.Should().Be(3);
        RollBonuses.For(Duelist(), DndVersion.Edition2014, LongswordDamage, great, oneWeaponInHand: true).Value.Should().Be(3);
        RollBonuses.For(Duelist(), DndVersion.Edition2014, LongswordDamage, bow, oneWeaponInHand: true).Value.Should().Be(3);
    }

    [Fact]
    public void AsksDueling_only_for_one_handed_melee()
    {
        var sword = new WeaponInfo("Longsword", "Martial", "1d8", false, false);
        RollBonuses.AsksDueling(Duelist(), sword).Should().BeTrue();
        RollBonuses.AsksDueling(Duelist(), sword with { TwoHanded = true }).Should().BeFalse();
        RollBonuses.AsksDueling(Duelist(), sword with { Ranged = true }).Should().BeFalse();
        RollBonuses.AsksDueling(Duelist(), null).Should().BeFalse();
        RollBonuses.AsksDueling(Sheet(), sword).Should().BeFalse();
    }

    [Fact]
    public void Without_the_item_data_an_attuned_item_makes_saves_unknown()
    {
        var s = Sheet();
        s.AttunedItems.Add("Cloak of Protection");
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, "Wisdom"), null).Value.Should().BeNull();
    }

    [Fact]
    public void A_save_items_bonus_counts_and_is_named()
    {
        var s = Sheet();
        s.AttunedItems.Add("Cloak of Protection");
        var save = RollBonuses.For(
            s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, "Wisdom"), null, [new ItemBonus("Cloak of Protection", Save: 1, Check: 0)]);

        save.Value.Should().Be(1);
        save.Parts.Should().Equal("Wisdom +0", "Cloak of Protection +1");
    }

    private static readonly ItemBonus Luckstone = new("Stone of Good Luck (Luckstone)", Save: 1, Check: 1);

    [Fact]
    public void A_check_items_bonus_counts_on_skills_and_ability_checks()
    {
        var s = Sheet(); // Rogue 5, Dex 16, proficiency +3
        s.SkillProficiencies.Add("Stealth");
        s.AttunedItems.Add(Luckstone.Name);

        var stealth = RollBonuses.For(s, DndVersion.Edition2014, Skill("Stealth"), null, [Luckstone]);
        stealth.Value.Should().Be(7);
        stealth.Parts.Should().Equal("Dexterity +3", "Proficiency +3", "Stone of Good Luck (Luckstone) +1");
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Ability, "Strength"), null, [Luckstone])
            .Value.Should().Be(1);
    }

    [Fact]
    public void A_save_only_item_does_not_touch_a_check()
    {
        var s = Sheet();
        s.AttunedItems.Add("Cloak of Protection");
        RollBonuses.For(s, DndVersion.Edition2014, Skill("Athletics"), null, [new ItemBonus("Cloak of Protection", Save: 1, Check: 0)])
            .Parts.Should().Equal("Strength +0");
    }

    [Fact]
    public void Without_the_item_data_an_attuned_item_makes_checks_unknown()
    {
        var s = Sheet();
        s.AttunedItems.Add(Luckstone.Name);
        RollBonuses.For(s, DndVersion.Edition2014, Skill("Stealth"), null).Value.Should().BeNull();
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Ability, "Strength"), null).Value.Should().BeNull();
    }

    [Fact]
    public void Item_data_with_no_save_items_leaves_the_save_as_it_is()
    {
        var s = Sheet();
        s.AttunedItems.Add("Flame Tongue");
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, "Wisdom"), null, []).Value.Should().Be(0);
    }

    [Theory]
    [InlineData(DndVersion.Edition2014, "Wisdom", 5)]
    [InlineData(DndVersion.Edition2014, "Charisma", 0)]
    [InlineData(DndVersion.Edition2024, "Wisdom", 5)]
    [InlineData(DndVersion.Edition2024, "Charisma", 5)]
    public void Slippery_mind_gives_wisdom_saves_and_in_2024_charisma_too(DndVersion edition, string ability, int expected)
    {
        var s = Sheet(level: 15); // Rogue 15: proficiency +5, Wisdom and Charisma 10
        s.Features.Add(new CharacterFeature { Name = "Slippery Mind" });
        RollBonuses.For(s, edition, new RollPurpose(RollPurposeKind.Save, ability), null).Value.Should().Be(expected);
    }

    private static int? SaveOf(CharacterSheet s, string ability) =>
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, ability), null).Value;

    [Theory]
    [InlineData("Diamond Soul")]
    [InlineData("Disciplined Survivor")]
    public void Proficiency_in_every_save_counts(string feature)
    {
        var s = Sheet(level: 14, @class: "Monk"); // Monk saves Str, Dex; proficiency +5
        s.Features.Add(new CharacterFeature { Name = feature });

        var wisdom = RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, "Wisdom"), null);
        wisdom.Value.Should().Be(5);
        wisdom.Parts.Should().Equal("Wisdom +0", "Proficiency +5");
        SaveOf(s, "Dexterity").Should().Be(8); // proficient already: counted once
    }

    [Fact]
    public void Resilient_counts_the_save_the_level_history_picked()
    {
        var s = Sheet(); // Rogue 5: saves Dex, Int; proficiency +3
        s.Features.Add(new CharacterFeature { Name = "Resilient", Description = "Feat, Rogue 4" });
        s.LevelHistory.Add(new LevelStep { Level = 4, Class = "Rogue", ClassLevel = 4, Choices = new() { ["asi"] = "feat:Resilient|WIS+1" } });

        SaveOf(s, "Wisdom").Should().Be(3);
        SaveOf(s, "Strength").Should().Be(0);
    }

    [Fact]
    public void Resilient_named_with_its_ability_counts_that_save()
    {
        var s = Sheet();
        s.Features.Add(new CharacterFeature { Name = "Resilient (Constitution)" });

        SaveOf(s, "Constitution").Should().Be(3);
        SaveOf(s, "Wisdom").Should().Be(0);
    }

    [Fact]
    public void Archery_adds_two_to_a_ranged_attack_but_not_a_melee_one()
    {
        var s = Sheet();
        s.WeaponProficiencies.Add("Martial weapons");
        s.WeaponProficiencies.Add("Simple weapons");
        s.Features.Add(new CharacterFeature { Name = "Archery" });
        var bow = new WeaponInfo("Longbow", "Martial", "1d8", false, true);
        var sword = new WeaponInfo("Longsword", "Martial", "1d8", false, false);

        var shot = RollBonuses.For(s, DndVersion.Edition2014, Attack("Longbow"), bow);
        shot.Value.Should().Be(8);
        shot.Parts.Should().Equal("Dexterity +3", "Proficiency +3", "Archery +2");
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Longsword"), sword).Value.Should().Be(3);
    }

    [Fact]
    public void Dueling_without_an_answer_makes_melee_damage_unknown_but_not_ranged_damage()
    {
        var s = Sheet();
        s.Features.Add(new CharacterFeature { Name = "Dueling" });
        var sword = new WeaponInfo("Longsword", "Martial", "1d8", false, false);
        var bow = new WeaponInfo("Longbow", "Martial", "1d8", false, true);
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.WeaponDamage, "Longsword"), sword).Value.Should().BeNull();
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.WeaponDamage, "Longbow"), bow).Value.Should().NotBeNull();
    }

    [Fact]
    public void A_plain_save_still_has_a_bonus()
    {
        var s = Sheet();
        s.Features.Add(new CharacterFeature { Name = "Sneak Attack" });
        RollBonuses.For(s, DndVersion.Edition2014, new RollPurpose(RollPurposeKind.Save, "Dexterity"), null).Value.Should().NotBeNull();
    }

    [Fact]
    public void Melee_uses_strength()
    {
        var s = Sheet();
        s.Strength = 18;
        var w = new WeaponInfo("Club", "Simple", "1d4", false, false);
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Club"), w).Value.Should().Be(4);
    }

    [Fact]
    public void Proficiency_by_category()
    {
        var s = Sheet();
        s.WeaponProficiencies.Add("Simple weapons");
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
    public void Choices_offer_every_weapon_they_are_given()
    {
        var s = Sheet();
        s.Equipment.AddRange(["Rapier and a rope"]);
        var known = new[]
        {
            new WeaponInfo("Rapier", "Martial", "1d8", true, false),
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