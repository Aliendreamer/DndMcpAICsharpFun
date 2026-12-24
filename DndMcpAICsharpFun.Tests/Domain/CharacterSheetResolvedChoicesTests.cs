using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Tests.Domain;

public sealed class CharacterSheetResolvedChoicesTests
{
    [Fact]
    public void Old_snapshot_without_ResolvedChoices_deserializes_to_empty()
    {
        const string old = "{\"Race\":\"Dragonborn\",\"Level\":3}";
        var s = JsonSerializer.Deserialize<CharacterSheet>(old, (JsonSerializerOptions?)null)!;
        s.ResolvedChoices.Should().NotBeNull().And.BeEmpty();
    }
}