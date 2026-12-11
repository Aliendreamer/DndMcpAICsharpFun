using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Chat;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class EntryCardBuilderTests
{
    internal static EntityEnvelope Envelope(EntityType type, string name, string fieldsJson, string book = "PHB", int? page = 100)
    {
        using var doc = JsonDocument.Parse(fieldsJson);
        return new EntityEnvelope($"{book.ToLowerInvariant()}.{type}.{name}", type, name, book, "Edition2014", page,
            new FirstAppearance(book, "Edition2014", page), [], [], "", doc.RootElement.Clone());
    }

    private static EntryCard Build(EntityType type, string fieldsJson, string name = "Thing") =>
        EntryCardBuilder.Build(Envelope(type, name, fieldsJson))!;

    private static string Fact(EntryCard c, string label) => c.Facts.Single(f => f.Label == label).Value;

    private static string Detail(EntryCard c, string label) => c.Details.Single(f => f.Label == label).Value;

    private const string BrownBear = """
        {"size":["L"],"type":"beast","alignment":["U"],"ac":[{"ac":11,"from":["natural armor"]}],"hp":{"average":34,"formula":"4d10 + 12"},"speed":{"walk":40,"climb":30},"str":19,"dex":10,"con":16,"int":2,"wis":13,"cha":7,"skill":{"perception":"+3"},"passive":13,"cr":"1","trait":[{"name":"Keen Smell","entries":["The bear has advantage on Wisdom (Perception) checks that rely on smell."]}],"action":[{"name":"Multiattack","entries":["The bear makes two attacks: one with its bite and one with its claws."]},{"name":"Bite","entries":["Melee Weapon Attack: +5 to hit, reach 5 ft., one target. Hit: 8 (1d8 + 4) piercing damage."]}]}
        """;

    private const string Planetar = """
        {"size":["L"],"type":"celestial","alignment":["L","G"],"ac":[{"ac":19,"from":["natural armor"]}],"hp":{"average":200,"formula":"16d10 + 112"},"speed":{"walk":40,"fly":120},"str":24,"dex":20,"con":24,"int":19,"wis":22,"cha":25,"save":{"con":"+12","wis":"+11","cha":"+12"},"skill":{"perception":"+11"},"resist":["radiant",{"immune":["bludgeoning","piercing","slashing"],"note":"from nonmagical weapons","cond":true}],"conditionImmune":["charmed","exhaustion","frightened"],"senses":["truesight 120 ft."],"passive":21,"languages":["all","telepathy 120 ft."],"cr":"16","trait":[{"name":"Angelic Weapons","entries":["The planetar's weapon attacks are magical."]}],"action":[{"name":"Greatsword","entries":["Melee Weapon Attack: +12 to hit."]}]}
        """;

    [Fact]
    public void Brown_bear_card()
    {
        var c = EntryCardBuilder.Build(Envelope(EntityType.Monster, "Brown Bear", BrownBear, "MM", 319))!;
        c.Name.Should().Be("Brown Bear");
        c.Kind.Should().Be("Large beast");
        c.Facts.Should().Equal(new CardFact("AC", "11 (natural armor)"), new CardFact("HP", "34 (4d10 + 12)"),
            new CardFact("Speed", "40 ft., climb 30 ft."));
        c.Abilities.Should().Equal(new CardAbility("STR", 19, "+4"), new CardAbility("DEX", 10, "+0"),
            new CardAbility("CON", 16, "+3"), new CardAbility("INT", 2, "-4"), new CardAbility("WIS", 13, "+1"),
            new CardAbility("CHA", 7, "-2"));
        c.Details.Should().Equal(new CardFact("Alignment", "Unaligned"), new CardFact("Skills", "Perception +3"),
            new CardFact("Senses", "passive Perception 13"), new CardFact("CR", "1"));
        c.Sections.Select(s => s.Title).Should().Equal("Traits", "Actions");
        c.Sections[0].Blocks.Should().Equal(new CardBlock("Keen Smell",
            "The bear has advantage on Wisdom (Perception) checks that rely on smell."));
        c.Sections[1].Blocks.Select(b => b.Name).Should().Equal("Multiattack", "Bite");
        c.Source.Should().Be(new ChatSource("MM", 318));
    }

    [Fact]
    public void Planetar_card()
    {
        var c = Build(EntityType.Monster, Planetar, "Planetar");
        c.Kind.Should().Be("Large celestial");
        Fact(c, "Speed").Should().Be("40 ft., fly 120 ft.");
        Detail(c, "Alignment").Should().Be("Lawful Good");
        Detail(c, "Saving throws").Should().Be("Con +12, Wis +11, Cha +12");
        Detail(c, "Skills").Should().Be("Perception +11");
        Detail(c, "Resistances").Should().Be("Radiant; Bludgeoning, piercing, slashing from nonmagical weapons");
        Detail(c, "Condition immunities").Should().Be("Charmed, Exhaustion, Frightened");
        Detail(c, "Senses").Should().Be("truesight 120 ft., passive Perception 21");
        Detail(c, "Languages").Should().Be("all, telepathy 120 ft.");
        Detail(c, "CR").Should().Be("16");
        c.Details.Select(d => d.Label).Should().Equal("Alignment", "Saving throws", "Skills", "Resistances",
            "Condition immunities", "Senses", "Languages", "CR");
    }

    [Fact]
    public void Monster_lists_vulnerabilities_immunities_and_other_sections()
    {
        var c = Build(EntityType.Monster, """
            {"size":["M"],"type":"fiend","vulnerable":["cold"],"immune":["fire","poison"],
             "bonus":[{"name":"Hop","entries":["It hops."]}],"reaction":[{"name":"Parry","entries":["It parries."]}],
             "legendary":[{"name":"Tail","entries":["It swings."]}],"legendaryHeader":["It can take 3 legendary actions."],
             "lair":["The lair trembles."],"variant":[{"name":"Winged","entries":["It flies."]}],
             "spellcasting":[{"name":"Spellcasting","headerEntries":["It casts spells."],"will":["light"]}]}
            """);
        Detail(c, "Vulnerabilities").Should().Be("Cold");
        Detail(c, "Immunities").Should().Be("Fire; Poison");
        c.Sections.Select(s => s.Title).Should().Equal("Bonus actions", "Reactions", "Legendary actions",
            "Spellcasting", "Lair actions", "Variants");
        c.Sections[2].Blocks.Select(b => (b.Name, b.Text)).Should().Equal(
            ((string?)null, "It can take 3 legendary actions."), ("Tail", "It swings."));
        c.Sections[3].Blocks.Should().Equal(new CardBlock(null, "It casts spells. At will: light."));
        c.Sections[4].Blocks.Should().Equal(new CardBlock(null, "The lair trembles."));
        c.Sections[5].Blocks.Should().Equal(new CardBlock("Winged", "It flies."));
    }

    [Theory]
    [InlineData("""{"walk":30}""", "30 ft.")]
    [InlineData("""{"fly":60,"walk":30}""", "30 ft., fly 60 ft.")]
    [InlineData("""{"walk":30,"fly":{"number":60,"condition":"(hover)"}}""", "30 ft., fly 60 ft. (hover)")]
    [InlineData("""{"walk":30,"fly":60,"canHover":true}""", "30 ft., fly 60 ft. (hover)")]
    [InlineData("""{"walk":30,"swim":{"number":40}}""", "30 ft., swim 40 ft.")]
    [InlineData("""{"fly":60}""", "fly 60 ft.")]
    public void Speed_forms(string speed, string expected) =>
        Fact(Build(EntityType.Monster, $$"""{"speed":{{speed}}}"""), "Speed").Should().Be(expected);

    [Theory]
    [InlineData("""[12]""", "12")]
    [InlineData("""[{"ac":15,"from":["chain mail","shield"]}]""", "15 (chain mail, shield)")]
    [InlineData("""[{"ac":15,"condition":"with mage armor"}]""", "15 (with mage armor)")]
    [InlineData("""[{"special":"equal to 10 + the hero's level"}]""", "equal to 10 + the hero's level")]
    // Archmage (mm14): one item with a condition; Werewolf (SRD): two items
    [InlineData("""[{"ac":12,"condition":"15 with {@spell mage armor}"}]""", "12 (15 with mage armor)")]
    [InlineData("""[{"ac":11,"from":["armor"]},{"ac":12,"from":["natural armor"]}]""", "11 (armor), 12 (natural armor)")]
    [InlineData("""[11,{"ac":13,"condition":"in {@condition prone} form"}]""", "11, 13 (in prone form)")]
    public void Armor_class_forms(string ac, string expected) =>
        Fact(Build(EntityType.Monster, $$"""{"ac":{{ac}}}"""), "AC").Should().Be(expected);

    [Theory]
    [InlineData("\"1/2\"", "1/2")]
    [InlineData("3", "3")]
    [InlineData("""{"cr":"5","lair":"6"}""", "5")]
    public void Challenge_rating_forms(string cr, string expected) =>
        Detail(Build(EntityType.Monster, $$"""{"cr":{{cr}}}"""), "CR").Should().Be(expected);

    [Fact]
    public void Empty_challenge_rating_is_left_out() =>
        Build(EntityType.Monster, """{"cr":"","str":10}""").Details.Should().BeEmpty();

    [Theory]
    [InlineData("""{"type":"humanoid","tags":["elf"]}""", "Medium humanoid (elf)")]
    [InlineData("""{"type":"fiend","tags":["Demon","Devil",3,{"x":1}]}""", "Medium fiend (demon, devil)")]
    [InlineData("""{"type":"fiend","tags":[]}""", "Medium fiend")]
    [InlineData("\"undead\"", "Medium undead")]
    public void Monster_type_forms(string type, string expected) =>
        Build(EntityType.Monster, $$"""{"size":["M"],"type":{{type}},"str":10}""").Kind.Should().Be(expected);

    [Fact]
    public void Large_fiend_with_demon_tag() =>
        Build(EntityType.Monster, """{"size":["L"],"type":{"type":"fiend","tags":["demon"]},"str":10}""")
            .Kind.Should().Be("Large fiend (demon)");

    [Fact]
    public void Alignment_as_text_is_kept()
    {
        Detail(Build(EntityType.Monster, """{"alignment":["Typically Chaotic Evil"]}"""), "Alignment")
            .Should().Be("Typically Chaotic Evil");
    }

    [Fact]
    public void Alter_self()
    {
        var c = EntryCardBuilder.Build(Envelope(EntityType.Spell, "Alter Self", """
            {"level":2,"school":"T","time":[{"number":1,"unit":"action"}],"range":{"type":"point","distance":{"type":"self"}},
             "components":{"v":true,"s":true},"duration":[{"type":"timed","duration":{"type":"hour","amount":1},"concentration":true}],
             "ritual":false,"concentration":true,"classes":["Sorcerer","Wizard"],
             "entries":["You assume a different form.","Aquatic Adaptation. You grow gills."],
             "entriesHigherLevel":[{"type":"entries","name":"At Higher Levels","entries":["Use a higher slot."]}]}
            """, "PHB", 212))!;
        c.Kind.Should().Be("2nd-level Transmutation");
        c.Facts.Should().Equal(new CardFact("Casting time", "1 action"), new CardFact("Range", "Self"),
            new CardFact("Duration", "Concentration, up to 1 hour"));
        c.Details.Should().Equal(new CardFact("Components", "V, S"), new CardFact("Classes", "Sorcerer, Wizard"));
        c.Abilities.Should().BeEmpty();
        c.Sections.Should().HaveCount(2);
        c.Sections[0].Title.Should().BeNull();
        c.Sections[0].Blocks.Select(b => b.Text).Should().Equal("You assume a different form.",
            "Aquatic Adaptation. You grow gills.");
        c.Sections[1].Title.Should().Be("At higher levels");
        c.Sections[1].Blocks.Should().Equal(new CardBlock(null, "Use a higher slot."));
        c.Source.Should().Be(new ChatSource("PHB", 211));
    }

    [Theory]
    [InlineData(0, "V", false, "Evocation cantrip")]
    [InlineData(5, "E", false, "5th-level Enchantment")]
    [InlineData(1, "D", true, "1st-level Divination (ritual)")]
    [InlineData(3, "V", false, "3rd-level Evocation")]
    [InlineData(4, "A", false, "4th-level Abjuration")]
    public void Spell_kind(int level, string school, bool ritual, string expected) =>
        Build(EntityType.Spell, $$"""{"level":{{level}},"school":"{{school}}","ritual":{{ritual.ToString().ToLowerInvariant()}},"entries":["x"]}""")
            .Kind.Should().Be(expected);

    [Theory]
    [InlineData("""{"number":1,"unit":"action"}""", "1 action")]
    [InlineData("""{"number":1,"unit":"bonus"}""", "1 bonus action")]
    [InlineData("""{"number":1,"unit":"reaction","condition":"which you take when hit"}""", "1 reaction")]
    [InlineData("""{"number":10,"unit":"minute"}""", "10 minutes")]
    [InlineData("""{"number":1,"unit":"hour"}""", "1 hour")]
    [InlineData("""{"number":2,"unit":"action"}""", "2 actions")]
    public void Spell_casting_time_forms(string time, string expected) =>
        Fact(Build(EntityType.Spell, $$"""{"time":[{{time}}]}"""), "Casting time").Should().Be(expected);

    [Theory]
    [InlineData("""{"type":"point","distance":{"type":"feet","amount":60}}""", "60 feet")]
    [InlineData("""{"type":"point","distance":{"type":"miles","amount":1}}""", "1 mile")]
    [InlineData("""{"type":"point","distance":{"type":"miles","amount":5}}""", "5 miles")]
    [InlineData("""{"type":"point","distance":{"type":"self"}}""", "Self")]
    [InlineData("""{"type":"point","distance":{"type":"touch"}}""", "Touch")]
    [InlineData("""{"type":"point","distance":{"type":"sight"}}""", "Sight")]
    [InlineData("""{"type":"point","distance":{"type":"unlimited"}}""", "Unlimited")]
    [InlineData("""{"type":"self"}""", "Self")]
    [InlineData("""{"type":"touch"}""", "Touch")]
    [InlineData("""{"type":"cone","distance":{"type":"feet","amount":15}}""", "Self (15-foot cone)")]
    [InlineData("""{"type":"line","distance":{"type":"feet","amount":100}}""", "Self (100-foot line)")]
    [InlineData("""{"type":"radius","distance":{"type":"feet","amount":10}}""", "Self (10-foot radius)")]
    [InlineData("""{"type":"special"}""", "Special")]
    public void Spell_range_forms(string range, string expected) =>
        Fact(Build(EntityType.Spell, $$"""{"range":{{range}}}"""), "Range").Should().Be(expected);

    [Theory]
    [InlineData("""{"type":"instant"}""", "Instantaneous")]
    [InlineData("""{"type":"permanent"}""", "Until dispelled")]
    [InlineData("""{"type":"permanent","ends":["dispel","trigger"]}""", "Until dispelled or triggered")]
    [InlineData("""{"type":"permanent","ends":["dispel"]}""", "Until dispelled")]
    [InlineData("""{"type":"special"}""", "Special")]
    [InlineData("""{"type":"timed","duration":{"type":"minute","amount":10}}""", "10 minutes")]
    [InlineData("""{"type":"timed","duration":{"type":"round","amount":1}}""", "1 round")]
    [InlineData("""{"type":"timed","duration":{"type":"hour","amount":8,"upTo":true}}""", "Up to 8 hours")]
    [InlineData("""{"type":"timed","duration":{"type":"minute","amount":1},"concentration":true}""", "Concentration, up to 1 minute")]
    [InlineData("""{"type":"timed","duration":{"type":"hour","amount":2},"concentration":true}""", "Concentration, up to 2 hours")]
    [InlineData("""{"type":"concentration","duration":{"type":"minute","amount":10}}""", "Concentration, up to 10 minutes")]
    public void Spell_duration_forms(string duration, string expected) =>
        Fact(Build(EntityType.Spell, $$"""{"duration":[{{duration}}]}"""), "Duration").Should().Be(expected);

    [Theory]
    [InlineData("""{"v":true,"s":true,"m":"a bit of bat fur"}""", "V, S, M (a bit of bat fur)")]
    [InlineData("""{"v":true,"m":{"text":"a ruby worth 50 gp","cost":5000}}""", "V, M (a ruby worth 50 gp)")]
    [InlineData("""{"s":true,"m":true}""", "S, M")]
    [InlineData("""{"v":true,"s":false}""", "V")]
    public void Spell_component_forms(string components, string expected) =>
        Detail(Build(EntityType.Spell, $$"""{"components":{{components}}}"""), "Components").Should().Be(expected);

    [Fact]
    public void Amulet_of_health()
    {
        var c = EntryCardBuilder.Build(Envelope(EntityType.MagicItem, "Amulet of Health", """
            {"type":"wondrous item","rarity":"rare","reqAttune":true,"wondrous":true,
             "entries":["Your Constitution score is 19 while you wear this amulet."]}
            """, "DMG", 150))!;
        c.Kind.Should().Be("Wondrous item");
        c.Facts.Should().Equal(new CardFact("Rarity", "Rare"), new CardFact("Attunement", "Required"));
        c.Details.Should().BeEmpty();
        c.Sections.Should().HaveCount(1);
        c.Sections[0].Title.Should().BeNull();
        c.Sections[0].Blocks.Should().Equal(new CardBlock(null, "Your Constitution score is 19 while you wear this amulet."));
        c.Source.Should().Be(new ChatSource("DMG", 150));
    }

    [Fact]
    public void Magic_item_with_charges_and_variants()
    {
        var c = Build(EntityType.MagicItem, """
            {"type":"weapon","rarity":"very rare","reqAttune":"by a wizard","charges":3,"recharge":"dawn",
             "entries":["It glows."],"variants":[{"name":"+1","rarity":"uncommon","bonus":1},{"name":"+2","rarity":"rare"}]}
            """);
        c.Facts.Should().Equal(new CardFact("Rarity", "Very rare"), new CardFact("Attunement", "Required by a wizard"));
        c.Details.Should().Equal(new CardFact("Charges", "3"), new CardFact("Recharge", "dawn"));
        c.Sections.Select(s => s.Title).Should().Equal(null, "Variants");
        c.Sections[1].Blocks.Should().Equal(new CardBlock("+1", "Uncommon"), new CardBlock("+2", "Rare"));
    }

    [Theory]
    [InlineData("null")]
    [InlineData("false")]
    public void Magic_item_without_attunement_shows_none(string attune) =>
        Build(EntityType.MagicItem, $$"""{"rarity":"rare","reqAttune":{{attune}}}""").Facts.Should()
            .Equal(new CardFact("Rarity", "Rare"));

    [Fact]
    public void Handaxe()
    {
        var c = EntryCardBuilder.Build(Envelope(EntityType.Weapon, "Handaxe", """
            {"type":"M","weaponCategory":"simple","value":500,"weight":2,"dmg1":"1d6","dmgType":"S","range":"20/60","property":["L","T"]}
            """, "PHB", 150))!;
        c.Kind.Should().Be("Simple weapon");
        c.Facts.Should().Equal(new CardFact("Damage", "1d6 slashing"));
        c.Details.Should().Equal(new CardFact("Range", "20/60 ft."), new CardFact("Properties", "Light, Thrown"),
            new CardFact("Cost", "5 gp"), new CardFact("Weight", "2 lb."));
        c.Source.Should().Be(new ChatSource("PHB", 149));
    }

    [Fact]
    public void Martial_ranged_firearm_with_versatile_damage_and_reload()
    {
        var c = Build(EntityType.Weapon, """
            {"type":"R","weaponCategory":"martial","firearm":true,"weight":8,"dmg1":"2d10","dmg2":"3d10","dmgType":"P","range":"80/240","reload":5,"property":["AF|DMG","RLD","2H","V","BF","XX"]}
            """);
        c.Kind.Should().Be("Martial ranged weapon");
        Fact(c, "Damage").Should().Be("2d10 piercing");
        Detail(c, "Properties").Should().Be("Ammunition (firearm), Reload, Two-handed, Versatile, Burst fire");
        Detail(c, "Versatile").Should().Be("3d10");
        Detail(c, "Reload").Should().Be("5");
        Detail(c, "Weight").Should().Be("8 lb.");
    }

    [Theory]
    [InlineData("A", "acid")]
    [InlineData("B", "bludgeoning")]
    [InlineData("C", "cold")]
    [InlineData("F", "fire")]
    [InlineData("I", "poison")]
    [InlineData("L", "lightning")]
    [InlineData("N", "necrotic")]
    [InlineData("O", "force")]
    [InlineData("P", "piercing")]
    [InlineData("R", "radiant")]
    [InlineData("S", "slashing")]
    [InlineData("T", "thunder")]
    [InlineData("Y", "psychic")]
    public void Weapon_damage_codes(string code, string expected) =>
        Fact(Build(EntityType.Weapon, $$"""{"dmg1":"1d4","dmgType":"{{code}}|PHB"}"""), "Damage").Should().Be($"1d4 {expected}");

    [Fact]
    public void Weapon_unknown_damage_type_is_left_out() =>
        Fact(Build(EntityType.Weapon, """{"dmg1":"1d4","dmgType":"Q"}"""), "Damage").Should().Be("1d4");

    [Theory]
    [InlineData("A", "Ammunition")]
    [InlineData("AF", "Ammunition (firearm)")]
    [InlineData("BF", "Burst fire")]
    [InlineData("F", "Finesse")]
    [InlineData("H", "Heavy")]
    [InlineData("L", "Light")]
    [InlineData("LD", "Loading")]
    [InlineData("R", "Reach")]
    [InlineData("RLD", "Reload")]
    [InlineData("S", "Special")]
    [InlineData("T", "Thrown")]
    [InlineData("V", "Versatile")]
    [InlineData("2H", "Two-handed")]
    public void Weapon_property_codes(string code, string expected) =>
        Detail(Build(EntityType.Weapon, $$"""{"property":["{{code}}"]}"""), "Properties").Should().Be(expected);

    [Fact]
    public void Hide_armor()
    {
        var c = EntryCardBuilder.Build(Envelope(EntityType.Armor, "Hide", """{"type":"MA","ac":12,"value":1000,"weight":12}""", "PHB", 146))!;
        c.Kind.Should().Be("Medium armor");
        c.Facts.Should().Equal(new CardFact("AC", "12 + Dex (max 2)"));
        c.Details.Should().Equal(new CardFact("Cost", "10 gp"), new CardFact("Weight", "12 lb."));
    }

    [Fact]
    public void Heavy_armor_with_strength_and_stealth()
    {
        var c = Build(EntityType.Armor, """{"type":"HA","ac":16,"strength":"13","stealth":true,"value":7500,"weight":55}""");
        Fact(c, "AC").Should().Be("16");
        c.Details.Should().Equal(new CardFact("Strength", "13"), new CardFact("Stealth", "Disadvantage"),
            new CardFact("Cost", "75 gp"), new CardFact("Weight", "55 lb."));
    }

    [Theory]
    [InlineData("LA", 11, "Light armor", "11 + Dex")]
    [InlineData("MA", 14, "Medium armor", "14 + Dex (max 2)")]
    [InlineData("HA", 18, "Heavy armor", "18")]
    [InlineData("S", 2, "Shield", "+2")]
    public void Armor_class_by_type(string type, int ac, string kind, string expected)
    {
        var c = Build(EntityType.Armor, $$"""{"type":"{{type}}","ac":{{ac}}}""");
        c.Kind.Should().Be(kind);
        Fact(c, "AC").Should().Be(expected);
    }

    [Fact]
    public void Dynamite_stick()
    {
        var c = EntryCardBuilder.Build(Envelope(EntityType.Item, "Dynamite (stick)", """
            {"type":"EXP|DMG","weight":1,"entries":["As an action, a creature can light a stick of dynamite.",
             {"type":"list","items":["First","Second"]}]}
            """, "DMG", 268))!;
        c.Kind.Should().Be("Explosive");
        c.Facts.Should().Equal(new CardFact("Weight", "1 lb."));
        c.Details.Should().BeEmpty();
        c.Sections.Should().HaveCount(1);
        c.Sections[0].Blocks.Select(b => b.Text).Should().Equal("As an action, a creature can light a stick of dynamite.",
            "• First", "• Second");
    }

    [Theory]
    [InlineData("$A", "Art object")]
    [InlineData("$G", "Gemstone")]
    [InlineData("FD", "Food and drink")]
    [InlineData("TG", "Trade good")]
    [InlineData("INS", "Instrument")]
    [InlineData("AT", "Artisan's tools")]
    [InlineData("EXP", "Explosive")]
    [InlineData("SCF", "Spellcasting focus")]
    [InlineData("$C", "Coin")]
    [InlineData("TAH", "Tack and harness")]
    [InlineData("MNT", "Mount")]
    [InlineData("T", "Tools")]
    [InlineData("SHP", "Vehicle")]
    [InlineData("VEH", "Vehicle")]
    [InlineData("GS", "Gaming set")]
    [InlineData("A", "Ammunition")]
    [InlineData("AF|DMG", "Ammunition")]
    [InlineData("G", "Adventuring gear")]
    [InlineData("LA", "Armor")]
    [InlineData("MA|PHB", "Armor")]
    [InlineData("HA", "Armor")]
    [InlineData("S", "Shield")]
    [InlineData("ZZ", "Item")]
    public void Item_kinds(string code, string expected) =>
        Build(EntityType.Item, $$"""{"type":"{{code}}","entries":["x"]}""").Kind.Should().Be(expected);

    [Theory]
    [InlineData(500, "5 gp")]
    [InlineData(100, "1 gp")]
    [InlineData(50, "5 sp")]
    [InlineData(5, "5 cp")]
    [InlineData(1, "1 cp")]
    [InlineData(1550, "155 sp")]
    [InlineData(151, "151 cp")]
    public void Cost_forms(int copper, string expected) =>
        Fact(Build(EntityType.Item, $$"""{"value":{{copper}}}"""), "Cost").Should().Be(expected);

    [Theory]
    [InlineData("2", "2 lb.")]
    [InlineData("0.5", "0.5 lb.")]
    [InlineData("12.25", "12.25 lb.")]
    public void Weight_forms(string weight, string expected) =>
        Fact(Build(EntityType.Item, $$"""{"weight":{{weight}}}"""), "Weight").Should().Be(expected);

    [Fact]
    public void Text_blocks_take_named_objects_lists_and_tags()
    {
        var c = Build(EntityType.Item, """
            {"entries":["Use {@spell fireball} now.",
             {"type":"entries","name":"Fuse","entries":["Lit with a {@item torch|PHB}."]},
             {"type":"list","items":["One",{"type":"item","name":"Two","entry":"second"}]}]}
            """);
        c.Sections[0].Blocks.Should().Equal(new CardBlock(null, "Use fireball now."),
            new CardBlock("Fuse", "Lit with a torch."), new CardBlock(null, "• One"), new CardBlock(null, "• Two. second"));
    }

    [Theory]
    [InlineData(EntityType.Monster)]
    [InlineData(EntityType.Spell)]
    [InlineData(EntityType.MagicItem)]
    [InlineData(EntityType.Item)]
    [InlineData(EntityType.Weapon)]
    [InlineData(EntityType.Armor)]
    public void Entry_with_nothing_to_show_has_no_card(EntityType type) =>
        EntryCardBuilder.Build(Envelope(type, "Nothing", "{}", "Bogus", null)).Should().BeNull();

    [Theory]
    [InlineData(EntityType.Monster, """{"trait":[{"name":"Odd","entries":["Text."]}]}""")]
    [InlineData(EntityType.Spell, """{"entries":["Text."]}""")]
    [InlineData(EntityType.MagicItem, """{"entries":["Text."]}""")]
    [InlineData(EntityType.Item, """{"entries":["Text."]}""")]
    [InlineData(EntityType.Weapon, """{"entries":["Text."]}""")]
    [InlineData(EntityType.Armor, """{"entries":["Text."]}""")]
    public void Entry_with_only_text_still_has_a_card(EntityType type, string fields)
    {
        var c = EntryCardBuilder.Build(Envelope(type, "Texty", fields, "Bogus", null))!;
        c.Name.Should().Be("Texty");
        c.Kind.Should().NotBeNullOrWhiteSpace();
        c.Facts.Should().BeEmpty();
        c.Details.Should().BeEmpty();
        c.Sections.Should().HaveCount(1);
        c.Source.Should().BeNull();
    }

    [Fact]
    public void Shield_shows_its_trigger()
    {
        var c = Build(EntityType.Spell, """
            {"level":1,"school":"A","time":[{"number":1,"unit":"reaction","condition":"which you take when you are hit by an attack or targeted by the {@spell magic missile} spell"}]}
            """, "Shield");
        Fact(c, "Casting time").Should().Be("1 reaction");
        Detail(c, "Trigger").Should().Be("Which you take when you are hit by an attack or targeted by the magic missile spell");
    }

    [Fact]
    public void Damage_and_condition_lists_start_with_a_capital_and_skills_are_capitalised()
    {
        var c = Build(EntityType.Monster, """
            {"skill":{"perception":"+11","sleight of hand":"+5"},"conditionImmune":["charmed","exhaustion"],"vulnerable":["cold"]}
            """);
        Detail(c, "Skills").Should().Be("Perception +11, Sleight of hand +5");
        Detail(c, "Condition immunities").Should().Be("Charmed, Exhaustion");
        Detail(c, "Vulnerabilities").Should().Be("Cold");
    }

    [Fact]
    public void Source_is_null_without_a_printed_page()
    {
        const string text = """{"entries":["x"]}""";
        EntryCardBuilder.Build(Envelope(EntityType.Item, "X", text, "PHB", null))!.Source.Should().BeNull();
        EntryCardBuilder.Build(Envelope(EntityType.Item, "X", text, "Nope", 12))!.Source.Should().BeNull();
    }

    [Theory]
    [InlineData(EntityType.Class)]
    [InlineData(EntityType.Feat)]
    [InlineData(EntityType.Lore)]
    public void Other_type_has_no_card(EntityType type) =>
        EntryCardBuilder.Build(Envelope(type, "X", "{}")).Should().BeNull();

    [Theory]
    [InlineData(EntityType.Monster, "size,type,alignment,ac,hp,speed,str,dex,save,skill,resist,immune,vulnerable,conditionImmune,senses,passive,languages,cr,trait,action,bonus,reaction,legendary,legendaryHeader,lair,spellcasting,variant")]
    [InlineData(EntityType.Spell, "level,school,time,range,components,duration,ritual,concentration,entries,entriesHigherLevel,classes")]
    [InlineData(EntityType.MagicItem, "type,rarity,reqAttune,charges,recharge,entries,variants")]
    [InlineData(EntityType.Item, "type,value,weight,entries")]
    [InlineData(EntityType.Weapon, "type,weaponCategory,value,weight,dmg1,dmg2,dmgType,range,reload,property,entries")]
    [InlineData(EntityType.Armor, "type,ac,strength,stealth,value,weight,entries")]
    public void Wrong_shapes_do_not_throw(EntityType type, string keys)
    {
        foreach (var wrong in new[] { "7", "\"text\"", "{\"a\":1}", "[1,\"b\",{}]", "null", "true", "[]", "{}" })
        {
            foreach (var key in keys.Split(','))
            {
                var json = $"{{\"{key}\":{wrong}}}";
                var act = () => EntryCardBuilder.Build(Envelope(type, "Odd", json, "PHB", 12));
                act.Should().NotThrow($"{type} {json}");
            }
            // Every field wrong at once.
            var all = "{" + string.Join(",", keys.Split(',').Select(k => $"\"{k}\":{wrong}")) + "}";
            var actAll = () => EntryCardBuilder.Build(Envelope(type, "Odd", all, "PHB", 12));
            actAll.Should().NotThrow($"{type} {all}");
        }
    }

    [Fact]
    public void Fields_that_are_not_an_object_do_not_throw()
    {
        foreach (var json in new[] { "7", "\"x\"", "null", "[1]" })
        {
            var act = () => EntryCardBuilder.Build(Envelope(EntityType.Monster, "Odd", json));
            act.Should().NotThrow();
        }
    }
}