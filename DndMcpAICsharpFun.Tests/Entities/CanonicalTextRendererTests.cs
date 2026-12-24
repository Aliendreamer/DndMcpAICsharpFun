using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities;

public class CanonicalTextRendererTests
{
    [Fact]
    public void Spell_text_includes_at_higher_levels()
    {
        var mJson = JsonSerializer.Deserialize<JsonElement>("\"a tiny ball of bat guano and sulfur\"");
        var fields = new SpellFields(
            Level: 3,
            School: "V",
            Time: new[] { new SpellTime(1, "action") },
            Range: new SpellRange("point", new SpellDistance("feet", 150)),
            Components: new SpellComponents(V: true, S: true, M: mJson),
            Duration: new[] { new SpellDurationItem("instant") },
            Ritual: false,
            Concentration: false,
            Entries: new[] { JsonSerializer.Deserialize<JsonElement>("\"A bright streak.\"") },
            EntriesHigherLevel: new[] { JsonSerializer.Deserialize<JsonElement>("\"Damage increases.\"") },
            DamageInflict: new[] { "fire" },
            SavingThrow: null,
            Classes: new[] { "Wizard" },
            ConditionInflict: null);
        var text = new SpellCanonicalTextRenderer().Render("Fireball", fields);
        text.Should().Contain("3rd-level Evocation").And.Contain("Damage increases.");
    }

    [Fact]
    public void Object_renderer_includes_ac_hp_immunities_and_attack_action()
    {
        var fields = new ObjectFields(
            Ac: new[] { JsonSerializer.Deserialize<JsonElement>("15") },
            Hp: new ObjectHp(50, "unbroken"),
            Immune: new[]
            {
                JsonSerializer.Deserialize<JsonElement>("\"poison\""),
                JsonSerializer.Deserialize<JsonElement>("\"psychic\""),
            },
            Resist: null,
            Vulnerable: null,
            ConditionImmune: null,
            Action: new[]
            {
                new ObjectAttack("Bolt", new[]
                {
                    JsonSerializer.Deserialize<JsonElement>("\"Ranged Weapon Attack: +6 to hit. Hit: 3d10 piercing damage.\""),
                }),
            },
            Description: "A Large object.");
        var text = new ObjectCanonicalTextRenderer().Render("Ballista", fields);
        text.Should().Contain("AC 15")
            .And.Contain("HP 50 (unbroken)")
            .And.Contain("Damage Immunities: poison, psychic")
            .And.Contain("Bolt: Ranged Weapon Attack: +6 to hit. Hit: 3d10 piercing damage.");
    }

    [Fact]
    public void Class_renderer_includes_hitdie_proficiencies_and_features()
    {
        var features = new[]
        {
            JsonSerializer.Deserialize<JsonElement>("{\"classFeature\":\"Fighting Style|Fighter||1\",\"level\":1}"),
            JsonSerializer.Deserialize<JsonElement>("{\"classFeature\":\"Second Wind|Fighter||1\",\"level\":1}"),
            JsonSerializer.Deserialize<JsonElement>("{\"classFeature\":\"Action Surge|Fighter||2\",\"level\":2}"),
        };
        var fields = new ClassFields(
            Hd: new HitDice(1, 10),
            Proficiency: new[] { "str", "con" },
            StartingProficiencies: null,
            ClassFeatures: features,
            Multiclassing: null,
            Entries: null,
            SubclassTitle: "Martial Archetype");
        var text = new ClassCanonicalTextRenderer().Render("Fighter", fields);
        text.Should().Contain("d10")
            .And.Contain("STR, CON")
            .And.Contain("Fighting Style (1)")
            .And.Contain("Action Surge (2)");
    }

    [Fact]
    public void Subclass_renderer_includes_classname_and_features()
    {
        var features = new[]
        {
            JsonSerializer.Deserialize<JsonElement>("{\"subclassFeature\":\"Combat Superiority|Fighter|PHB|Battle Master|PHB|3\",\"level\":3}"),
            JsonSerializer.Deserialize<JsonElement>("{\"subclassFeature\":\"Know Your Enemy|Fighter|PHB|Battle Master|PHB|7\",\"level\":7}"),
        };
        var fields = new SubclassFields(
            ClassName: "Fighter",
            ClassSource: "PHB",
            ShortName: "Battle Master",
            SubclassFeatures: features,
            Entries: null);
        var text = new SubclassCanonicalTextRenderer().Render("Battle Master", fields);
        text.Should().Contain("Fighter subclass")
            .And.Contain("Combat Superiority (3)")
            .And.Contain("Know Your Enemy (7)");
    }

    [Fact]
    public void Monster_text_includes_name_cr_and_type()
    {
        JsonElement? typeEl = JsonSerializer.Deserialize<JsonElement>("{\"type\":\"humanoid\",\"tags\":[\"bullywug\"]}");
        JsonElement? crEl = JsonSerializer.Deserialize<JsonElement>("\"1/4\"");
        var fields = new MonsterFields(
            Size: new[] { "M" },
            Type: typeEl,
            Alignment: new[] { "N", "E" },
            Ac: new[] { JsonSerializer.Deserialize<JsonElement>("15") },
            Hp: new MonsterHp(11, "2d8+2"),
            Speed: null, Str: 12, Dex: 12, Con: 13, Int: 7, Wis: 10, Cha: 7,
            Save: null, Skill: null, Resist: null, Immune: null, Vulnerable: null,
            ConditionImmune: null, Senses: null, Passive: 12, Languages: new[] { "Bullywug" },
            Cr: crEl,
            Trait: new[] { new MonsterBlock("Amphibious", new[] { JsonSerializer.Deserialize<JsonElement>("\"The bullywug can breathe air and water.\"") }) },
            Action: null, Bonus: null, Reaction: null, Legendary: null, LegendaryHeader: null,
            Lair: null, LairHeader: null, Spellcasting: null, Environment: null);
        var text = new MonsterCanonicalTextRenderer().Render("Bullywug", fields);
        text.Should().Contain("Bullywug").And.Contain("CR 1/4").And.Contain("Medium").And.Contain("Amphibious");
    }

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;

    private static EntityEnvelope BuildEnvelope(EntityType type, string name, JsonElement fields) =>
        new(
            Id: $"test.{type}.{name}", Type: type, Name: name,
            SourceBook: "TEST", Edition: "Edition2014", Page: null,
            FirstAppearedIn: new FirstAppearance("TEST", "Edition2014", null),
            RevisedIn: Array.Empty<Revision>(), SettingTags: Array.Empty<string>(),
            CanonicalText: "", Fields: fields);

    // COR-Sacred-Statue: live corpus ingest observed mtf.monster.sacred-statue /
    // mpmm.monster.sacred-statue SKIPPED because MonsterCanonicalTextRenderer.Render threw.
    // Sacred Statue is a genuinely SPARSE monster record (no ac/hp/speed; cr/type present but
    // their shapes vary across 5etools-derived data). These two lock in the real corpus shapes
    // as a non-throwing regression; the tests below reproduce the *actual* wrong-kind accessor
    // bugs found while auditing the renderer (nested type/cr/ac sub-properties assumed to be a
    // specific ValueKind without checking first) that make such sparse/irregular records throw.

    [Fact]
    public void Monster_renderer_prints_formula_hp_and_ac_as_printed_for_a_steel_defender_shaped_block()
    {
        var fields = Parse("""
            { "size": ["M"], "type": "construct", "alignment": ["U"],
              "ac": [ { "special": "15 (natural armor)" } ],
              "hp": { "special": "2 + your Intelligence modifier + five times your artificer level (the defender has a number of Hit Dice [d8s] equal to your artificer level)" },
              "cr": {}, "str": 14 }
            """);
        var text = new EntityCanonicalTextDispatcher().Render(BuildEnvelope(EntityType.Monster, "Steel Defender", fields));
        text.Should().Contain("AC 15 (natural armor)");
        text.Should().Contain("HP 2 + your Intelligence modifier + five times your artificer level (the defender");
        text.Should().NotContain("HP 0").And.NotContain("AC ?");
    }

    // A renderer that throws gets its entity skipped out of dnd_entities: whatever the shape, the text
    // must come back and carry the name.
    [Fact]
    public void Renderers_never_throw_on_sparse_or_wrong_kind_fields()
    {
        using var _ = new AssertionScope();
        foreach (var (type, name, json) in new (EntityType, string, string)[]
        {
            // The real sparse corpus record (mtf.monster.sacred-statue).
            (EntityType.Monster, "Sacred Statue", """
                { "size": ["L"], "type": { "type": "object", "tags": ["construct"] }, "cr": "1/8",
                  "keywords": ["Construct"], "traitTags": ["False Appearance"], "senseTags": ["D"],
                  "languageTags": ["LF"], "_fivetoolsFilledFields": ["languageTags", "senseTags", "traitTags"] }
                """),
            (EntityType.Monster, "Blank Golem", "{}"),
            // 5etools monster.type is usually {"type": "<string>", "tags": [...]} or a plain string.
            (EntityType.Monster, "Odd Statue", """{ "size": ["L"], "type": { "type": 42, "tags": [] }, "cr": "1/8" }"""),
            // Nested cr shape {"cr": "1/2", "lair": "1"} is normal; a numeric nested "cr" is not.
            (EntityType.Monster, "Fractional Statue", """{ "size": ["L"], "type": "construct", "cr": { "cr": 0.125 } }"""),
            // ac[0] = {"ac": <int>, "from": [...]} is normal; a string "ac" sub-value is not.
            (EntityType.Monster, "Typo Statue", """{ "size": ["L"], "cr": "1/8", "ac": [ { "ac": "15 (natural armor)" } ] }"""),
            (EntityType.Object, "Typo Object", """{ "ac": [ { "ac": "15 (natural armor)" } ] }"""),
            (EntityType.Class, "Null Prof Class", """{ "hd": { "number": 1, "faces": 8 }, "proficiency": ["str", null] }"""),
            (EntityType.Class, "Odd Level Class", """
                { "hd": { "number": 1, "faces": 8 },
                  "classFeatures": [ { "classFeature": "Weird Feature|Test||1.5", "level": 1.5 } ] }
                """),
            // The typed fields cannot even be deserialised: the render degrades instead.
            (EntityType.Monster, "Wordy Statue", """{ "size": ["L"], "type": "construct", "cr": "1/8", "hp": { "average": "many" } }"""),
            (EntityType.Class, "Wordy Class", """{ "hd": { "number": "one", "faces": 8 } }"""),
        })
        {
            var text = new EntityCanonicalTextDispatcher().Render(BuildEnvelope(type, name, Parse(json)));
            text.Should().Contain(name, "{0}", name);
            if (name == "Null Prof Class") text.Should().Contain("STR", "{0}", name);
        }
    }

    private static string RenderMonster(string json) =>
        new EntityCanonicalTextDispatcher().Render(BuildEnvelope(EntityType.Monster, "Loup Garou", Parse(json)));

    [Fact]
    public void Monster_text_carries_bonus_actions_reactions_and_legendary_descriptions()
    {
        var text = RenderMonster("""
            { "size": ["M"], "cr": "13",
              "action": [ { "name": "Longsword", "entries": ["Melee Weapon Attack: +9 to hit."] } ],
              "bonus": [ { "name": "Change Shape", "entries": ["The loup garou polymorphs."] } ],
              "reaction": [ { "name": "Parry", "entries": ["It adds 3 to its AC."] } ],
              "legendaryHeader": ["It can take 3 legendary actions."],
              "legendary": [ { "name": "Swipe", "entries": ["It makes one Claws attack."] } ] }
            """);
        text.Should().Contain("Bonus Actions:").And.Contain("Change Shape: The loup garou polymorphs.")
            .And.Contain("Reactions:").And.Contain("Parry: It adds 3 to its AC.")
            .And.Contain("It can take 3 legendary actions.").And.Contain("Swipe: It makes one Claws attack.");
    }

    [Fact]
    public void Monster_text_carries_every_paragraph_and_nested_list_of_an_entry()
    {
        var text = RenderMonster("""
            { "size": ["M"], "cr": "1",
              "action": [ { "name": "Eye Rays", "entries": [ "The beholder shoots rays:",
                { "type": "list", "items": [ { "type": "item", "name": "1. Charm Ray", "entries": ["The target is {@condition charmed}."] }, "2. Plain item" ] },
                "A last paragraph." ] } ] }
            """);
        text.Should().Contain("Eye Rays: The beholder shoots rays: 1. Charm Ray. The target is charmed. 2. Plain item A last paragraph.");
    }

    [Fact]
    public void Monster_text_carries_spellcasting_defences_senses_and_languages()
    {
        var text = RenderMonster("""
            { "size": ["M"], "cr": "5", "passive": 14,
              "save": { "dex": "+5", "wis": "+4" }, "skill": { "perception": "+4" },
              "vulnerable": ["fire"], "immune": ["poison"], "conditionImmune": ["charmed"],
              "resist": [ "cold", { "immune": ["bludgeoning", "piercing"], "note": "from nonmagical attacks", "cond": true } ],
              "senses": ["darkvision 60 ft."], "languages": ["Common", "Giant"],
              "spellcasting": [ { "name": "Spellcasting", "type": "spellcasting", "headerEntries": ["It casts a spell:"],
                "will": ["{@spell light}"], "daily": { "1e": ["{@spell bless}", "{@spell aid}"], "2": ["{@spell fly}"] },
                "spells": { "0": { "spells": ["{@spell mending}"] }, "1": { "slots": 4, "spells": ["{@spell shield}"] } } } ] }
            """);
        text.Should().Contain("Saving Throws: dex +5, wis +4").And.Contain("Skills: perception +4")
            .And.Contain("Damage Vulnerabilities: fire").And.Contain("Damage Immunities: poison")
            .And.Contain("Damage Resistances: cold; bludgeoning, piercing from nonmagical attacks")
            .And.Contain("Condition Immunities: charmed")
            .And.Contain("Senses: darkvision 60 ft., passive Perception 14").And.Contain("Languages: Common, Giant")
            .And.Contain("Spellcasting: It casts a spell: At will: light. 1/day each: bless, aid. 2/day: fly. "
                + "Cantrips: mending. 1st level (4 slots): shield.");
    }

    [Fact]
    public void Monster_text_does_not_repeat_spellcasting_already_printed_as_an_action()
    {
        var text = RenderMonster("""
            { "size": ["M"], "cr": "5",
              "action": [ { "name": "Spellcasting", "entries": ["It casts light."] } ],
              "spellcasting": [ { "name": "Spellcasting", "headerEntries": ["It casts a spell:"], "will": ["{@spell light}"] } ] }
            """);
        text.Should().Contain("Spellcasting: It casts light.").And.NotContain("It casts a spell:");
    }

    [Fact]
    public void Monster_text_keeps_the_old_opening_so_the_embedded_head_is_stable()
    {
        var text = RenderMonster("""
            { "size": ["M"], "cr": "5", "senses": ["darkvision 60 ft."], "save": { "dex": "+5" },
              "trait": [ { "name": "Amphibious", "entries": ["It breathes water."] } ],
              "action": [ { "name": "Bite", "entries": ["It bites."] } ],
              "bonus": [ { "name": "Dash", "entries": ["It dashes."] } ] }
            """);
        var order = new[] { "CR 5", "Traits:", "Actions:", "Bonus Actions:", "Saving Throws:", "Senses:" }.Select(s => text.IndexOf(s, StringComparison.Ordinal));
        order.Should().BeInAscendingOrder().And.NotContain(-1);
    }

    [Fact]
    public void Monster_with_lair_text_lines_is_not_degraded_to_its_name()
    {
        // ggr.monster.golgari-shaman: the extractor writes "lair" as plain strings.
        var text = RenderMonster("""
            { "size": ["M"], "cr": "5", "lair": ["On initiative count 20 the lair acts."],
              "action": [ { "name": "Bite", "entries": ["It bites."] } ] }
            """);
        text.Should().Contain("CR 5").And.Contain("Bite: It bites.").And.Contain("On initiative count 20 the lair acts.");
    }

    [Fact]
    public void Monster_text_carries_variants_and_survives_wrong_kinds()
    {
        var text = RenderMonster("""
            { "size": ["M"], "cr": "5", "save": "none", "skill": [], "resist": [42, {}], "conditionImmune": [null],
              "spellcasting": [ 7, { "name": 3, "daily": [], "spells": { "1": 5 } } ],
              "variant": [ { "type": "variant", "name": "Coven", "entries": ["Three hags share a pool.", { "type": "entries", "name": "Pool", "entries": ["It has 10 points."] } ] } ] }
            """);
        text.Should().Contain("CR 5").And.Contain("Coven: Three hags share a pool. Pool. It has 10 points.");
    }

}
