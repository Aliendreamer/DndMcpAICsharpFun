using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;

using NJsonSchema;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.Schemas;

public class SchemaGenerationTests
{
    [Theory]
    [InlineData("test-book.class.fighter", "ClassFields")]
    [InlineData("test-book.monster.bullywug", "MonsterFields")]
    [InlineData("test-book.spell.fireball", "SpellFields")]
    [InlineData("test-book.lore.the-planes", "LoreFields")]
    [InlineData("test-book.rule.encounter-building", "RuleFields")]
    [InlineData("test-book.race.human", "RaceFields")]
    [InlineData("test-book.subrace.high-elf", "SubraceFields")]
    [InlineData("test-book.subclass.battle-master", "SubclassFields")]
    [InlineData("test-book.background.acolyte", "BackgroundFields")]
    [InlineData("test-book.feat.alert", "FeatFields")]
    [InlineData("test-book.weapon.longsword", "WeaponFields")]
    [InlineData("test-book.armor.chain-mail", "ArmorFields")]
    [InlineData("test-book.item.backpack", "ItemFields")]
    [InlineData("test-book.magic-item.cloak-of-protection", "MagicItemFields")]
    [InlineData("test-book.god.pelor", "GodFields")]
    [InlineData("test-book.trap.pit-trap", "TrapFields")]
    [InlineData("test-book.condition.blinded", "ConditionFields")]
    [InlineData("test-book.disease-poison.sewer-plague", "DiseasePoisonFields")]
    [InlineData("test-book.vehicle-mount.warhorse", "VehicleMountFields")]
    [InlineData("test-book.plane.nine-hells", "PlaneFields")]
    [InlineData("test-book.location.candlekeep", "LocationFields")]
    [InlineData("test-book.faction.harpers", "FactionFields")]
    public async Task Generated_schema_validates_fixture_entity(string entityId, string schemaName)
    {
        var fixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "canonical", "test-book.json");
        var loader = new CanonicalJsonLoader();
        var file = await loader.LoadAsync(fixturePath, CancellationToken.None);
        var entity = file.Entities.Single(e => e.Id == entityId);

        var schemaPath = Path.Combine(AppContext.BaseDirectory, "Schemas", "canonical", $"{schemaName}.schema.json");
        File.Exists(schemaPath).Should().BeTrue($"expected schema at {schemaPath}");

        var schema = await JsonSchema.FromFileAsync(schemaPath, TestContext.Current.CancellationToken);
        var fieldsJson = entity.Fields.GetRawText();
        var errors = schema.Validate(fieldsJson);
        errors.Should().BeEmpty(string.Join(", ", errors.Select(e => e.ToString())));
    }
}