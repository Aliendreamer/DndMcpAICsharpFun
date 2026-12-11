using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Tests.Encounters;

public sealed class MonsterAcTests
{
    private static JsonElement Fields(string json) => JsonDocument.Parse(json).RootElement;

    [Fact]
    public void Reads_a_plain_number()
    {
        MonsterAc.TryRead(Fields("{\"ac\":[15]}"), out var ac).Should().BeTrue();
        ac.Should().Be(15);
    }

    [Fact]
    public void Reads_an_object_entry()
    {
        MonsterAc.TryRead(Fields("{\"ac\":[{\"ac\":17,\"from\":[\"plate\"]}]}"), out var ac).Should().BeTrue();
        ac.Should().Be(17);
    }

    [Theory]
    [InlineData("{\"ac\":[{\"special\":\"x\"}]}")]
    [InlineData("{\"ac\":[]}")]
    [InlineData("{}")]
    public void Unusable_shapes_are_false(string json)
    {
        MonsterAc.TryRead(Fields(json), out _).Should().BeFalse();
    }

    [Fact]
    public void Ac_is_not_serialized()
    {
        var json = JsonSerializer.Serialize(new MonsterRef("x", "Ogre", 2, 450, Ac: 15));
        json.Should().NotContain("\"Ac\"");
    }
}