using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities;

public class EntityTypeTests
{
    [Fact]
    public void Has_All_Twenty_Four_Types()
    {
        var values = Enum.GetValues<EntityType>();
        values.Should().HaveCount(24);
        values.Should().Contain(new[]
        {
            EntityType.Class, EntityType.Subclass, EntityType.Race, EntityType.Subrace,
            EntityType.Background, EntityType.Feat, EntityType.Spell,
            EntityType.Weapon, EntityType.Armor, EntityType.Item, EntityType.MagicItem,
            EntityType.Monster, EntityType.Trap, EntityType.DiseasePoison, EntityType.VehicleMount,
            EntityType.God, EntityType.Plane, EntityType.Faction, EntityType.Location,
            EntityType.Condition, EntityType.Lore, EntityType.Rule, EntityType.Object,
            EntityType.BastionFacility,
        });
    }
}