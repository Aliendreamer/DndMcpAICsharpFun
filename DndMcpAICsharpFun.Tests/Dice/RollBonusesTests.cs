using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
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

    private static RollPurpose Attack(string name) => new(RollPurposeKind.WeaponAttack, name);

    private static RollPurpose Damage(string name) => new(RollPurposeKind.WeaponDamage, name);

    private static RollPurpose Save(string ability) => new(RollPurposeKind.Save, ability);

    private static RollPurpose Check(string ability) => new(RollPurposeKind.Ability, ability);

    private static readonly RollPurpose Initiative = new(RollPurposeKind.Initiative, null);

    private static CharacterSheet With(CharacterSheet s, params string[] features)
    {
        foreach (var feature in features)
            s.Features.Add(new CharacterFeature { Name = feature });
        return s;
    }

    private static int? SaveOf(CharacterSheet s, string ability, DndVersion edition = DndVersion.Edition2014) =>
        RollBonuses.For(s, edition, Save(ability), null).Value;

    // The edition is unused for now (the rules here are mostly the same in both), so most cases run with one edition.
    [Fact]
    public void Skills_initiative_and_spell_attacks_come_from_the_sheet()
    {
        using var _ = new AssertionScope();
        var s = Sheet(); // Rogue 5, Dex 16
        s.SkillProficiencies.Add("Stealth");
        var proficient = RollBonuses.For(s, DndVersion.Edition2014, Skill("Stealth"), null);
        proficient.Value.Should().Be(6, "proficient Stealth");
        proficient.Parts.Should().NotBeEmpty();
        With(s, "Expertise: Stealth");
        RollBonuses.For(s, DndVersion.Edition2014, Skill("Stealth"), null).Value.Should().Be(9, "with expertise");

        var initiative = Sheet();
        initiative.Initiative = 4;
        RollBonuses.For(initiative, DndVersion.Edition2014, Initiative, null).Value.Should().Be(4, "initiative from the sheet");

        var caster = Sheet();
        caster.SpellAttackBonus = 5;
        var spell = new RollPurpose(RollPurposeKind.SpellAttack, null);
        RollBonuses.For(caster, DndVersion.Edition2014, spell, null).Value.Should().BeNull("spell attack without spellcasting");
        caster.SpellcastingAbility = "Intelligence";
        RollBonuses.For(caster, DndVersion.Edition2014, spell, null).Value.Should().Be(5, "spell attack with spellcasting");
    }

    [Fact]
    public void Jack_of_all_trades_adds_only_to_unproficient_checks()
    {
        using var _ = new AssertionScope();
        var s = With(Sheet(), "Jack of All Trades");
        RollBonuses.For(s, DndVersion.Edition2024, Skill("History"), null).Value.Should().Be(1, "unproficient skill");
        RollBonuses.For(s, DndVersion.Edition2014, Check("Intelligence"), null).Value.Should().Be(1, "2014 ability check");
        RollBonuses.For(s, DndVersion.Edition2024, Check("Intelligence"), null).Value.Should().Be(0, "2024 is for skill checks only");
        SaveOf(s, "Strength").Should().Be(0, "not added to saves");

        s.Initiative = 3;
        s.SkillProficiencies.Add("History");
        RollBonuses.For(s, DndVersion.Edition2024, Skill("History"), null).Value.Should().Be(3, "proficient skill");
        RollBonuses.For(s, DndVersion.Edition2024, Initiative, null).Value.Should().Be(3, "initiative");
    }

    // 2014 Champion: half the proficiency bonus, rounded up, on Strength, Dexterity and Constitution checks without proficiency.
    [Fact]
    public void Remarkable_athlete_adds_only_in_2014_and_never_on_top_of_jack_of_all_trades()
    {
        using var _ = new AssertionScope();
        const DndVersion e14 = DndVersion.Edition2014, e24 = DndVersion.Edition2024;
        static int? Of(CharacterSheet s, DndVersion edition, RollPurpose purpose) => RollBonuses.For(s, edition, purpose, null).Value;

        var s = With(Sheet(), "Remarkable Athlete"); // level 5: proficiency +3, Dexterity +3, the others 10
        s.SkillProficiencies.Add("Stealth");
        Of(s, e14, Check("Strength")).Should().Be(2, "half of 3, rounded up");
        Of(s, e14, Check("Constitution")).Should().Be(2, "Constitution");
        Of(s, e14, Skill("Athletics")).Should().Be(2, "a skill the hero lacks");
        Of(s, e14, Skill("Stealth")).Should().Be(6, "proficient already");
        Of(s, e14, Check("Wisdom")).Should().Be(0, "not a Wisdom check");
        SaveOf(s, "Strength").Should().Be(0, "not a save");
        Of(s, e24, Check("Strength")).Should().Be(0, "the 2024 feature gives Advantage, not a number");

        With(s, "Jack of All Trades");
        Of(s, e14, Check("Strength")).Should().Be(2, "the better of the two, once");
        Of(s, e14, Check("Wisdom")).Should().Be(1, "Jack of All Trades covers the rest");
    }

    [Fact]
    public void Save_proficiency_comes_from_the_starting_class()
    {
        using var _ = new AssertionScope();
        var rogue = Sheet();
        SaveOf(rogue, "Dexterity").Should().Be(6, "Rogue 5 Dexterity");
        SaveOf(rogue, "Strength").Should().Be(0, "Rogue 5 Strength");

        SaveOf(Sheet(@class: "Artificer Homebrew"), "Dexterity").Should().BeNull("unknown starting class");

        var multi = Sheet(level: 4, @class: "Rogue");
        multi.Classes.Add(new ClassLevel { Class = "Fighter", Level = 4 });
        // Level 8 total: proficiency +3. Rogue saves are Dex and Int; Fighter's Strength is not gained.
        SaveOf(multi, "Dexterity").Should().Be(3 + 3, "multiclass Dexterity");
        SaveOf(multi, "Intelligence").Should().Be(0 + 3, "multiclass Intelligence");
        SaveOf(multi, "Strength").Should().Be(0, "multiclass Strength");

        var paladin = With(Sheet(5, "Paladin"), "Aura of Protection");
        SaveOf(paladin, "Wisdom").Should().NotBeNull("a Paladin's save is known without aura input");
    }

    [Fact]
    public void Features_that_give_save_proficiency_count_once()
    {
        using var _ = new AssertionScope();
        var slippery = new (DndVersion Edition, string Ability, int Expected)[]
        {
            (DndVersion.Edition2014, "Wisdom", 5),
            (DndVersion.Edition2014, "Charisma", 0),
            (DndVersion.Edition2024, "Wisdom", 5),
            (DndVersion.Edition2024, "Charisma", 5),
        };
        foreach (var (edition, ability, expected) in slippery)
        {
            // Rogue 15: proficiency +5, Wisdom and Charisma 10
            SaveOf(With(Sheet(level: 15), "Slippery Mind"), ability, edition).Should().Be(expected, $"Slippery Mind {edition} {ability}");
        }

        foreach (var feature in new[] { "Diamond Soul", "Disciplined Survivor" })
        {
            var monk = With(Sheet(level: 14, @class: "Monk"), feature); // Monk saves Str, Dex; proficiency +5
            var wisdom = RollBonuses.For(monk, DndVersion.Edition2014, Save("Wisdom"), null);
            wisdom.Value.Should().Be(5, feature);
            wisdom.Parts.Should().Equal(["Wisdom +0", "Proficiency +5"], feature);
            SaveOf(monk, "Dexterity").Should().Be(8, $"{feature}: proficient already, counted once");
        }
    }

    [Fact]
    public void Resilient_counts_the_picked_save_and_makes_saves_unknown_when_the_pick_is_not_known()
    {
        using var _ = new AssertionScope();
        SaveOf(With(Sheet(), "Resilient"), "Wisdom").Should().BeNull("no pick to read");

        var picked = Sheet(); // Rogue 5: saves Dex, Int; proficiency +3
        picked.Features.Add(new CharacterFeature { Name = "Resilient", Description = "Feat, Rogue 4" });
        picked.LevelHistory.Add(new LevelStep { Level = 4, Class = "Rogue", ClassLevel = 4, Choices = new() { ["asi"] = "feat:Resilient|WIS+1" } });
        SaveOf(picked, "Wisdom").Should().Be(3, "picked in the level history");
        SaveOf(picked, "Strength").Should().Be(0, "not picked");

        var named = With(Sheet(), "Resilient (Constitution)");
        SaveOf(named, "Constitution").Should().Be(3, "named with its ability");
        SaveOf(named, "Wisdom").Should().Be(0, "not named");
    }

    [Fact]
    public void The_paladin_aura_adds_at_least_one_and_an_unreadable_one_makes_the_save_unknown()
    {
        using var _ = new AssertionScope();
        var wis = Save("Wisdom");
        // Rogue: no Wisdom save proficiency, Wisdom 10
        var b = RollBonuses.For(Sheet(), DndVersion.Edition2014, wis, null, aura: new AuraSource("Sir Pal", 3));
        b.Value.Should().Be(3);
        b.Parts.Should().Contain(p => p.StartsWith("Aura (Sir Pal)") && p.EndsWith("+3"));

        // Charisma 8 and 9 give a modifier of -1; the aura's minimum is +1.
        var low = RollBonuses.For(Sheet(), DndVersion.Edition2014, wis, null, aura: new AuraSource("Sir Pal", -1));
        low.Value.Should().Be(1);
        low.Parts.Should().Contain(p => p.StartsWith("Aura (Sir Pal)") && p.EndsWith("+1"));

        RollBonuses.For(Sheet(), DndVersion.Edition2014, wis, null, aura: new AuraSource("Sir Pal", null)).Value.Should().BeNull();
    }

    [Fact]
    public void Weapon_attacks_and_damage_use_the_right_ability_and_proficiency()
    {
        var dagger = new WeaponInfo("Dagger", "Simple", "1d4", true, false);
        var rapier = new WeaponInfo("Rapier", "Martial", "1d8", true, false);
        var handaxe = new WeaponInfo("Handaxe", "Simple", "1d6", false, false);
        var longbow = new WeaponInfo("Longbow", "Martial", "1d8", false, true);
        var rows = new (string Name, int Str, int Dex, string[] Proficiencies, RollPurpose Purpose, WeaponInfo? Weapon, int? Expected)[]
        {
            ("finesse uses the better ability", 10, 16, ["Rapiers"], Attack("Rapier"), rapier, 3 + 3),
            ("finesse damage", 10, 16, ["Rapiers"], Damage("Rapier"), rapier, 3),
            ("thrown melee uses strength", 18, 16, ["Simple weapons"], Attack("Handaxe"), handaxe, 4 + 3),
            ("ranged uses dex", 18, 16, [], Attack("Longbow"), longbow, 3),
            ("proficiency by category", 10, 16, ["Simple weapons"], Attack("Dagger"), dagger, 3 + 3),
            ("no proficiency is just the ability", 10, 16, ["Simple weapons", "Hand Crossbows"], Attack("Rapier"), rapier, 3),
            ("conditional proficiency makes the attack unknown", 10, 16,
                ["Simple weapons", "Martial weapons that have the light property"], Attack("Rapier"), rapier, null),
            ("but not the damage", 10, 16,
                ["Simple weapons", "Martial weapons that have the light property"], Damage("Rapier"), rapier, 3),
            ("weapon without data is unknown", 10, 16, [], Attack("Dagger"), null, null),
        };

        using var _ = new AssertionScope();
        foreach (var r in rows)
        {
            var s = Sheet();
            s.Strength = r.Str;
            s.Dexterity = r.Dex;
            s.WeaponProficiencies.AddRange(r.Proficiencies);
            RollBonuses.For(s, DndVersion.Edition2014, r.Purpose, r.Weapon).Value.Should().Be(r.Expected, r.Name);
        }

        var tie = Sheet();
        tie.Strength = 14;
        tie.Dexterity = 14;
        RollBonuses.For(tie, DndVersion.Edition2014, Damage("Dagger"), dagger).Parts.Should().Equal(["Strength +2"], "a finesse tie uses strength");
    }

    [Fact]
    public void WeaponProficiency_matches_real_stored_strings()
    {
        (string[] Stored, string Category, string Name, ProficiencyMatch Expected)[] rows =
        [
            (["Simple weapons"], "Simple", "Dagger", ProficiencyMatch.Proficient),
            (["Martial weapons"], "Martial", "Longsword", ProficiencyMatch.Proficient),
            (["Martial weapons"], "Simple", "Club", ProficiencyMatch.NotProficient),
            (["Rapiers"], "Martial", "Rapier", ProficiencyMatch.Proficient),
            (["Hand Crossbows"], "Martial", "Hand Crossbow", ProficiencyMatch.Proficient),
            (["Shortswords"], "Martial", "Shortsword", ProficiencyMatch.Proficient),
            (["Daggers"], "Simple", "Dagger", ProficiencyMatch.Proficient),
            (["Light Crossbows"], "Simple", "Light Crossbow", ProficiencyMatch.Proficient),
            (["simple"], "Simple", "Dagger", ProficiencyMatch.Proficient),
            (["Longswords"], "Martial", "Rapier", ProficiencyMatch.NotProficient),
            // A conditional phrase cannot be checked, but a plain entry wins over it.
            (["Martial weapons that have the light property"], "Martial", "Rapier", ProficiencyMatch.Unknown),
            (["Martial weapons that have the light property"], "Simple", "Rapier", ProficiencyMatch.NotProficient),
            (["Martial weapons that have the light property", "Rapiers"], "Martial", "Rapier", ProficiencyMatch.Proficient),
            // A phrase that names no category could cover any weapon.
            (["Any weapon with the reach property"], "Martial", "Rapier", ProficiencyMatch.Unknown),
            // Item tags as stored name their weapon.
            (["{@item Shortsword|phb|shortswords}"], "Martial", "Shortsword", ProficiencyMatch.Proficient),
            (["{@item Shortsword|phb|shortswords}"], "Martial", "Rapier", ProficiencyMatch.NotProficient),
            (["{@item shortsword|phb|shortswords}"], "Martial", "Shortsword", ProficiencyMatch.Proficient),
            (["{@item shortsword|phb|shortswords}"], "Martial", "Rapier", ProficiencyMatch.NotProficient),
            (["{@ITEM Shortsword|PHB}"], "Martial", "Shortsword", ProficiencyMatch.Proficient),
            (["{@ITEM Shortsword|PHB}"], "Martial", "Rapier", ProficiencyMatch.NotProficient),
            (["{@item Shortsword}"], "Martial", "Shortsword", ProficiencyMatch.Proficient),
            (["{@item Shortsword}"], "Martial", "Rapier", ProficiencyMatch.NotProficient),
            // Other markup is unreadable.
            (["{@filter martial weapons|items|type=martial weapon}"], "Martial", "Rapier", ProficiencyMatch.Unknown),
            (["{@item Shortsword|phb} {@spell fire}"], "Martial", "Rapier", ProficiencyMatch.Unknown),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
        {
            var w = new WeaponInfo(r.Name, r.Category, "1d6", r.Name is "Rapier" or "Shortsword", false);
            WeaponProficiency.Check(r.Stored, w).Should().Be(r.Expected, $"{string.Join(", ", r.Stored)} for {r.Category} {r.Name}");
        }

        WeaponProficiency.Normalise("Proficient with {@item Shortsword|phb|shortswords}").Should().Be("proficient with shortsword");
        WeaponProficiency.Normalise(" Martial Weapons ").Should().Be("martial");
        WeaponProficiency.Normalise("Hand Crossbows").Should().Be(WeaponProficiency.Normalise("Hand Crossbow"));
        WeaponProficiency.Normalise("Shortswords").Should().Be("shortsword");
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
        var damage = RollBonuses.For(s, DndVersion.Edition2014, Damage("Longsword +1"), w);
        damage.Value.Should().Be(3 + 1);
        damage.Parts.Should().Equal("Strength +3", "+1 weapon");
    }

    [Fact]
    public void Archery_adds_two_to_a_ranged_attack_but_not_a_melee_one()
    {
        var s = With(Sheet(), "Archery");
        s.WeaponProficiencies.Add("Martial weapons");
        s.WeaponProficiencies.Add("Simple weapons");
        var bow = new WeaponInfo("Longbow", "Martial", "1d8", false, true);
        var sword = new WeaponInfo("Longsword", "Martial", "1d8", false, false);

        var shot = RollBonuses.For(s, DndVersion.Edition2014, Attack("Longbow"), bow);
        shot.Value.Should().Be(8);
        shot.Parts.Should().Equal("Dexterity +3", "Proficiency +3", "Archery +2");
        RollBonuses.For(s, DndVersion.Edition2014, Attack("Longsword"), sword).Value.Should().Be(3);
    }

    [Fact]
    public void Dueling_adds_two_only_to_a_ticked_one_handed_melee_weapon()
    {
        var s = With(Sheet(), "Dueling");
        s.Strength = 16;
        var sword = new WeaponInfo("Longsword", "Martial", "1d8", false, false);
        var great = new WeaponInfo("Greatsword", "Martial", "2d6", false, false, TwoHanded: true);
        var bow = new WeaponInfo("Longbow", "Martial", "1d8", false, true, TwoHanded: true);
        var damage = Damage("Longsword");

        using var _ = new AssertionScope();
        var ticked = RollBonuses.For(s, DndVersion.Edition2014, damage, sword, oneWeaponInHand: true);
        ticked.Value.Should().Be(5);
        ticked.Parts.Should().Contain("+2 Dueling");
        var unticked = RollBonuses.For(s, DndVersion.Edition2014, damage, sword, oneWeaponInHand: false);
        unticked.Value.Should().Be(3);
        unticked.Parts.Should().NotContain("+2 Dueling");
        RollBonuses.For(s, DndVersion.Edition2014, damage, great).Value.Should().Be(3, "two-handed");
        RollBonuses.For(s, DndVersion.Edition2014, damage, great, oneWeaponInHand: true).Value.Should().Be(3, "two-handed, ticked");
        RollBonuses.For(s, DndVersion.Edition2014, damage, bow, oneWeaponInHand: true).Value.Should().Be(3, "ranged");

        // Without an answer melee damage is unknown, ranged damage is not.
        RollBonuses.For(s, DndVersion.Edition2014, damage, sword).Value.Should().BeNull();
        RollBonuses.For(s, DndVersion.Edition2014, Damage("Longbow"), new WeaponInfo("Longbow", "Martial", "1d8", false, true))
            .Value.Should().NotBeNull();

        RollBonuses.AsksDueling(s, sword).Should().BeTrue();
        RollBonuses.AsksDueling(s, sword with { TwoHanded = true }).Should().BeFalse();
        RollBonuses.AsksDueling(s, sword with { Ranged = true }).Should().BeFalse();
        RollBonuses.AsksDueling(s, null).Should().BeFalse();
        RollBonuses.AsksDueling(Sheet(), sword).Should().BeFalse();
    }

    private static readonly ItemBonus Luckstone = new("Stone of Good Luck (Luckstone)", Save: 1, Check: 1);

    private static readonly ItemBonus Cloak = new("Cloak of Protection", Save: 1, Check: 0);

    private static CharacterSheet Attuned(string item)
    {
        var s = Sheet();
        s.AttunedItems.Add(item);
        return s;
    }

    [Fact]
    public void Attuned_items_count_when_their_data_is_known_and_make_the_roll_unknown_when_not()
    {
        using var _ = new AssertionScope();
        SaveOf(Attuned("Cloak of Protection"), "Wisdom").Should().BeNull("save without the item data");

        var save = RollBonuses.For(Attuned("Cloak of Protection"), DndVersion.Edition2014, Save("Wisdom"), null, [Cloak]);
        save.Value.Should().Be(1);
        save.Parts.Should().Equal("Wisdom +0", "Cloak of Protection +1");
        RollBonuses.For(Attuned("Cloak of Protection"), DndVersion.Edition2014, Skill("Athletics"), null, [Cloak])
            .Parts.Should().Equal(["Strength +0"], "a save-only item does not touch a check");

        var s = Attuned(Luckstone.Name); // Rogue 5, Dex 16, proficiency +3
        s.SkillProficiencies.Add("Stealth");
        var stealth = RollBonuses.For(s, DndVersion.Edition2014, Skill("Stealth"), null, [Luckstone]);
        stealth.Value.Should().Be(7);
        stealth.Parts.Should().Equal("Dexterity +3", "Proficiency +3", "Stone of Good Luck (Luckstone) +1");
        RollBonuses.For(s, DndVersion.Edition2014, Check("Strength"), null, [Luckstone]).Value.Should().Be(1);

        var noData = Attuned(Luckstone.Name);
        RollBonuses.For(noData, DndVersion.Edition2014, Skill("Stealth"), null).Value.Should().BeNull("skill without the item data");
        RollBonuses.For(noData, DndVersion.Edition2014, Check("Strength"), null).Value.Should().BeNull("check without the item data");

        RollBonuses.For(Attuned("Flame Tongue"), DndVersion.Edition2014, Save("Wisdom"), null, [])
            .Value.Should().Be(0, "item data with no save items");
    }

    [Fact]
    public void A_death_save_takes_what_every_save_takes_and_nothing_of_an_ability()
    {
        var sheet = Sheet(); // Rogue 5: proficient in Dexterity and Intelligence saves
        sheet.AttunedItems.Add("Cloak of Protection");
        var cloak = new ItemBonus("Cloak of Protection", 1, 0);
        var death = new RollPurpose(RollPurposeKind.DeathSave, null);

        using var _ = new AssertionScope();
        RollBonuses.For(sheet, DndVersion.Edition2024, death, null, [cloak], new AuraSource("Pala", 3)).Value
            .Should().Be(4, "the cloak and the aura");
        RollBonuses.For(sheet, DndVersion.Edition2024, death, null).Value.Should().BeNull("an attuned item without its data");
        RollBonuses.For(Sheet(), DndVersion.Edition2024, death, null, [], new AuraSource("Pala", null)).Value
            .Should().BeNull("an aura that cannot be read");
        RollBuffs.Applicable(new HashSet<RollBuff>(Enum.GetValues<RollBuff>()), RollPurposeKind.DeathSave)
            .Should().Equal(RollBuff.Bless, RollBuff.Bane);
        ExhaustionRules.ForRoll(DndVersion.Edition2024, 1, RollPurposeKind.DeathSave)!.Penalty.Should().Be(2);
        ExhaustionRules.ForRoll(DndVersion.Edition2014, 2, RollPurposeKind.DeathSave).Should().BeNull();
        ExhaustionRules.ForRoll(DndVersion.Edition2014, 3, RollPurposeKind.DeathSave)!.Disadvantage.Should().BeTrue();
        RollBonuses.HasKnownName(death).Should().BeFalse("no page asks for one as an ordinary roll");
    }

    [Fact]
    public void The_ability_a_roll_uses_is_known_only_for_checks_saves_and_known_weapons()
    {
        var strong = Sheet();
        strong.Strength = 16;
        strong.Dexterity = 10;
        var nimble = Sheet();
        nimble.Strength = 10;
        nimble.Dexterity = 16;
        var rapier = new WeaponInfo("Rapier", "Martial", "1d8", true, false);
        var longbow = new WeaponInfo("Longbow", "Martial", "1d8", false, true);
        var club = new WeaponInfo("Club", "Simple", "1d4", false, false);

        using var _ = new AssertionScope();
        foreach (var (sheet, kind, name, weapon, expected) in new (CharacterSheet, RollPurposeKind, string?, WeaponInfo?, Ability?)[]
        {
            (strong, RollPurposeKind.Skill, "Stealth", null, Ability.Dexterity),
            (strong, RollPurposeKind.Skill, "Perception", null, Ability.Wisdom),
            (strong, RollPurposeKind.Skill, "Juggling", null, null),
            (strong, RollPurposeKind.Save, "Constitution", null, Ability.Constitution),
            (strong, RollPurposeKind.Ability, "strength", null, Ability.Strength),
            (strong, RollPurposeKind.Initiative, null, null, Ability.Dexterity),
            (strong, RollPurposeKind.WeaponAttack, "Rapier", rapier, Ability.Strength),
            (nimble, RollPurposeKind.WeaponAttack, "Rapier", rapier, Ability.Dexterity),
            (strong, RollPurposeKind.WeaponAttack, "Longbow", longbow, Ability.Dexterity),
            (nimble, RollPurposeKind.WeaponAttack, "Club", club, Ability.Strength),
            (strong, RollPurposeKind.WeaponAttack, "Moon Blade", null, null),
            (strong, RollPurposeKind.WeaponDamage, "Club", club, null),
            (strong, RollPurposeKind.SpellAttack, null, null, null),
            (strong, RollPurposeKind.DeathSave, null, null, null),
            (strong, RollPurposeKind.Free, null, null, null),
        })
            RollBonuses.AbilityUsed(sheet, new RollPurpose(kind, name), weapon).Should().Be(expected, $"{kind} {name}");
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
}