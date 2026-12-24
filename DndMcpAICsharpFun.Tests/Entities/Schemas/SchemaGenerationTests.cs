using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;

using NJsonSchema;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.Schemas;

public class SchemaGenerationTests
{
    [Fact]
    public async Task Generated_schema_validates_fixture_entity()
    {
        var fixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "canonical", "test-book.json");
        var loader = new CanonicalJsonLoader();
        var file = await loader.LoadAsync(fixturePath, CancellationToken.None);

        using var _ = new AssertionScope();
        foreach (var (entityId, schemaName) in new (string, string)[]
        {
            ("test-book.class.fighter", "ClassFields"),
            ("test-book.monster.bullywug", "MonsterFields"),
            ("test-book.spell.fireball", "SpellFields"),
            ("test-book.lore.the-planes", "LoreFields"),
            ("test-book.rule.encounter-building", "RuleFields"),
            ("test-book.race.human", "RaceFields"),
            ("test-book.subrace.high-elf", "SubraceFields"),
            ("test-book.subclass.battle-master", "SubclassFields"),
            ("test-book.background.acolyte", "BackgroundFields"),
            ("test-book.feat.alert", "FeatFields"),
            ("test-book.weapon.longsword", "WeaponFields"),
            ("test-book.armor.chain-mail", "ArmorFields"),
            ("test-book.item.backpack", "ItemFields"),
            ("test-book.magic-item.cloak-of-protection", "MagicItemFields"),
            ("test-book.god.pelor", "GodFields"),
            ("test-book.trap.pit-trap", "TrapFields"),
            ("test-book.condition.blinded", "ConditionFields"),
            ("test-book.disease-poison.sewer-plague", "DiseasePoisonFields"),
            ("test-book.vehicle-mount.warhorse", "VehicleMountFields"),
            ("test-book.plane.nine-hells", "PlaneFields"),
            ("test-book.location.candlekeep", "LocationFields"),
            ("test-book.faction.harpers", "FactionFields"),
        })
        {
            var entity = file.Entities.Single(e => e.Id == entityId);

            var schemaPath = Path.Combine(AppContext.BaseDirectory, "Schemas", "canonical", $"{schemaName}.schema.json");
            File.Exists(schemaPath).Should().BeTrue("expected schema at {0}", schemaPath);

            var schema = await JsonSchema.FromFileAsync(schemaPath, TestContext.Current.CancellationToken);
            var errors = schema.Validate(entity.Fields.GetRawText());
            errors.Should().BeEmpty("{0}: {1}", entityId, string.Join(", ", errors.Select(e => e.ToString())));
        }
    }
}