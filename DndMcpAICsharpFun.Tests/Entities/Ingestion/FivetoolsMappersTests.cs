using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers;
using DndMcpAICsharpFun.Features.Retrieval;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.Ingestion;

public class FivetoolsMappersTests
{
    private static JsonElement J(string json) => JsonSerializer.Deserialize<JsonElement>(json);

    [Fact]
    public void Each_mapper_takes_its_own_records_and_refuses_the_rest()
    {
        using var _ = new AssertionScope();
        var kept = new Dictionary<string, EntityEnvelope>();
        foreach (var (mapper, json, type) in new (FivetoolsMapperBase, string, EntityType?)[]
        {
            (new FivetoolsClassMapper(), "{\"name\":\"Fighter\",\"source\":\"PHB\",\"page\":70,\"hd\":{\"number\":1,\"faces\":10},\"proficiency\":[\"str\",\"con\"],\"classFeatures\":[\"Fighting Style|Fighter||1\"]}", EntityType.Class),
            (new FivetoolsClassMapper(), "{\"source\":\"PHB\",\"hd\":{\"number\":1,\"faces\":10}}", null), // no name
            (new FivetoolsSubclassMapper(), "{\"name\":\"Battle Master\",\"source\":\"PHB\",\"className\":\"Fighter\",\"classSource\":\"PHB\",\"shortName\":\"Battle Master\",\"subclassFeatures\":[\"Combat Superiority|Fighter|PHB|Battle Master|PHB|3\"]}", EntityType.Subclass),
            (new FivetoolsSpellMapper(), "{\"name\":\"Fireball\",\"source\":\"PHB\",\"level\":3,\"school\":\"V\",\"time\":[{\"number\":1,\"unit\":\"action\"}],\"range\":{\"type\":\"point\",\"distance\":{\"type\":\"feet\",\"amount\":150}},\"components\":{\"v\":true,\"s\":true,\"m\":\"a tiny ball of bat guano and sulfur\"},\"duration\":[{\"type\":\"instant\"}],\"entries\":[\"A bright streak flashes.\"]}", EntityType.Spell),
            (new FivetoolsMonsterMapper(), "{\"name\":\"Aboleth\",\"source\":\"MM\",\"size\":[\"L\"],\"type\":\"aberration\",\"alignment\":[\"L\",\"E\"],\"ac\":[16],\"hp\":{\"average\":135,\"formula\":\"18d10+36\"},\"speed\":{\"walk\":10,\"swim\":40},\"str\":21,\"dex\":9,\"con\":15,\"int\":18,\"wis\":15,\"cha\":18,\"cr\":\"10\",\"entries\":[\"A grotesque fish-like creature.\"]}", EntityType.Monster),
            (new FivetoolsRaceMapper(), "{\"name\":\"Elf\",\"source\":\"PHB\",\"size\":[\"M\"],\"speed\":30,\"entries\":[\"Elves are a magical people.\"]}", EntityType.Race),
            (new FivetoolsSubraceMapper(), "{\"name\":\"High Elf\",\"source\":\"PHB\",\"raceName\":\"Elf\",\"entries\":[\"High elves have a keen mind.\"]}", EntityType.Subrace),
            (new FivetoolsBackgroundMapper(), "{\"name\":\"Sage\",\"source\":\"PHB\",\"skillProficiencies\":[{\"arcana\":true,\"history\":true}],\"entries\":[\"Scholars study.\"]}", EntityType.Background),
            (new FivetoolsFeatMapper(), "{\"name\":\"Alert\",\"source\":\"PHB\",\"entries\":[\"Always on the lookout for danger.\"]}", EntityType.Feat),
            (new FivetoolsItemMapper(), "{\"name\":\"Sword +1\",\"source\":\"DMG\",\"rarity\":\"uncommon\",\"type\":\"S\"}", null), // magic items are MagicItemMapper's
            (new FivetoolsMagicItemMapper(), "{\"name\":\"Sword +1\",\"source\":\"DMG\",\"rarity\":\"uncommon\",\"type\":\"S\",\"entries\":[\"A finely crafted blade.\"]}", EntityType.MagicItem),
            (new FivetoolsMagicItemMapper(), "{\"name\":\"Rope\",\"source\":\"PHB\",\"type\":\"G\"}", null), // non-magic items are ItemMapper's
            (new FivetoolsWeaponMapper(), "{\"name\":\"Longsword\",\"source\":\"PHB\",\"weaponCategory\":\"martial\",\"type\":\"M\"}", EntityType.Weapon),
            (new FivetoolsWeaponMapper(), "{\"name\":\"Rope\",\"source\":\"PHB\",\"type\":\"G\"}", null), // no weaponCategory
            (new FivetoolsArmorMapper(), "{\"name\":\"Leather Armor\",\"source\":\"PHB\",\"type\":\"LA\",\"ac\":11}", EntityType.Armor),
            (new FivetoolsArmorMapper(), "{\"name\":\"Handaxe\",\"source\":\"PHB\",\"type\":\"W\"}", null), // type W is not armor
            (new FivetoolsGodMapper(), "{\"name\":\"Tyr\",\"source\":\"MTF\",\"pantheon\":\"Forgotten Realms\",\"alignment\":[\"L\",\"G\"],\"domains\":[\"War\"],\"symbol\":\"Balanced scales\",\"entries\":[\"God of justice.\"]}", EntityType.God),
            (new FivetoolsTrapMapper(), "{\"name\":\"Pit Trap\",\"source\":\"DMG\",\"trapHazType\":\"MECH\",\"entries\":[\"A covered pit.\"]}", EntityType.Trap),
            (new FivetoolsConditionMapper(), "{\"name\":\"Blinded\",\"source\":\"PHB\",\"entries\":[\"A blinded creature cannot see.\"]}", EntityType.Condition),
            (new FivetoolsRuleMapper(), "{\"name\":\"Flanking\",\"source\":\"DMG\",\"ruleType\":\"O\",\"entries\":[\"When a creature and its ally are on opposite sides of an enemy.\"]}", EntityType.Rule),
            (new FivetoolsDiseasePoisonMapper(), "{\"name\":\"Cackle Fever\",\"source\":\"DMG\",\"entries\":[\"A disease that causes uncontrollable laughter.\"]}", EntityType.DiseasePoison),
            (new FivetoolsVehicleMapper(), "{\"name\":\"Warhorse\",\"source\":\"PHB\",\"entries\":[\"A powerful horse bred for war.\"]}", EntityType.VehicleMount),
        })
        {
            var row = $"{mapper.GetType().Name}: {json}";
            var envelope = mapper.Map(J(json));
            (envelope?.Type).Should().Be(type, "{0}", row);
            if (envelope is null) continue;
            envelope.DataSource.Should().Be("5etools", "{0}", row);
            kept[envelope.Name] = envelope;
        }

        kept.Keys.Should().Contain(["Fighter", "Battle Master", "Fireball", "Aboleth"]);
        kept["Fighter"].SourceBook.Should().Be("PHB");
        kept["Fighter"].Fields.TryGetProperty("hd", out var hd).Should().BeTrue();
        kept["Fireball"].Fields.GetProperty("school").GetString().Should().Be("V");
        kept["Aboleth"].Fields.GetProperty("str").GetInt32().Should().Be(21);
    }

    [Fact]
    public void MapSpell_WithSrd52Flag_SetsSrd52True()
    {
        var mapper = new FivetoolsSpellMapper();
        var json = """{"name":"Fireball","source":"XPHB","page":274,"srd52":true}""";
        var element = JsonDocument.Parse(json).RootElement;
        var envelope = mapper.Map(element);
        envelope.Should().NotBeNull();
        envelope!.Srd52.Should().BeTrue();
        envelope.Srd.Should().BeFalse();
    }

    // Regression guard for the second time the Edition2024Sources/BookCatalog pair drifted (the
    // first was EntityIdSlug's now-corrected "MM25" -> "XMM" override): an XMM-sourced entity must
    // agree with BookCatalog's own Edition2024 registration for the XMM key, or a 2024 campaign's
    // MechanicsScope would silently exclude the 2024 Monster Manual's own monsters.
    [Fact]
    public void MonsterMapper_maps_XMM_source_to_Edition2024_agreeing_with_BookCatalog()
    {
        var mapper = new FivetoolsMonsterMapper();
        var json = """{"name":"Aboleth","source":"XMM","page":13,"cr":"10"}""";
        var element = JsonDocument.Parse(json).RootElement;
        var envelope = mapper.Map(element);

        envelope!.Edition.Should().Be("Edition2024");
        BookCatalog.All.Single(b => b.Key == "XMM").Version.Should().Be(DndVersion.Edition2024);
    }
}