using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities;

public sealed class EntityTagsTests
{
    [Fact]
    public void Damage_types_come_from_a_spells_list_or_a_weapons_letter()
    {
        (EntityType Type, string Fields, string[] Expected)[] rows =
        [
            (EntityType.Spell, """{"damageInflict":["fire","Radiant"]}""", ["fire", "radiant"]),
            (EntityType.Spell, """{"damageInflict":null}""", []),
            (EntityType.Spell, "{}", []),
            (EntityType.Weapon, """{"dmg1":"1d8","dmgType":"S"}""", ["slashing"]),
            (EntityType.Weapon, """{"dmg1":"1d4","dmgType":"p|XPHB"}""", ["piercing"]),
            (EntityType.Weapon, """{"dmgType":"?"}""", []),
            (EntityType.Weapon, """{"dmgType":null}""", []),
        ];

        using var _ = new AssertionScope();
        foreach (var (type, fields, expected) in rows)
            EntityTags.DamageTypes(type, JsonDocument.Parse(fields).RootElement).Should().Equal(expected, "{0} {1}", type, fields);
    }

    [Fact]
    public void An_extracted_spell_or_monster_takes_only_its_tags_from_5etools()
    {
        var data = JsonDocument.Parse("""
            { "level": 3, "damageInflict": ["fire"], "traitTags": ["Amphibious"], "environment": ["swamp"], "senseTags": ["D"] }
            """).RootElement;
        var extracted = JsonDocument.Parse("""{ "name": "X" }""").RootElement;

        string[] Filled(EntityType type) =>
            [.. FivetoolsFieldMerger.Merge(extracted, FieldFillAllowlist.ForProgrammatic(type)!, data).Fields
                .EnumerateObject().Select(p => p.Name).Where(n => n != "name" && !n.StartsWith('_')).Order()];

        Filled(EntityType.Spell).Should().Equal("damageInflict");
        Filled(EntityType.Monster).Should().Equal("environment", "traitTags");
    }

    [Fact]
    public async Task A_monsters_trait_tags_are_its_keywords_after_loading()
    {
        var path = Path.GetTempFileName();
        await File.WriteAllTextAsync(path, """
            {
              "schemaVersion": "1",
              "book": { "sourceBook": "MM", "edition": "Edition2014", "fileHash": "", "displayName": "MM" },
              "entities": [ { "id": "mm14.monster.kuo-toa", "type": "Monster", "name": "Kuo-toa", "sourceBook": "MM",
                "edition": "Edition2014", "page": 199,
                "firstAppearedIn": { "book": "MM", "edition": "Edition2014", "page": 199 },
                "revisedIn": [], "settingTags": [], "canonicalText": "",
                "fields": { "traitTags": ["Amphibious", "Sunlight Sensitivity"] }, "dataSource": "programmatic", "srd": false,
                "srd52": false, "basicRules2024": false, "needsReview": false, "disposition": "Accepted", "keywords": [] } ]
            }
            """, TestContext.Current.CancellationToken);
        try
        {
            var file = await new CanonicalJsonLoader().LoadAsync(path, TestContext.Current.CancellationToken);
            file.Entities.Single().Keywords.Should().Equal("Amphibious", "Sunlight Sensitivity");
        }
        finally { File.Delete(path); }
    }
}