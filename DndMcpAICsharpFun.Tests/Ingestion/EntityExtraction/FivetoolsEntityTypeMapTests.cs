using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
namespace DndMcpAICsharpFun.Tests.Ingestion.EntityExtraction;

public sealed class FivetoolsEntityTypeMapTests
{
    [Fact]
    public void ForItem_maps_rarity()
    {
        using var _ = new AssertionScope();
        foreach (var (rarity, expected) in new (string?, EntityType)[]
        {
            ("uncommon", EntityType.MagicItem),
            ("legendary", EntityType.MagicItem),
            ("rare", EntityType.MagicItem),
            ("none", EntityType.Item),
            (null, EntityType.Item),
            ("unknown", EntityType.Item),
        })
            FivetoolsEntityTypeMap.ForItem(rarity).Should().Be(expected, "{0}", rarity);
    }
}