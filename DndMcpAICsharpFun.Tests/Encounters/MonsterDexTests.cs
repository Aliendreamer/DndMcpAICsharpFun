using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Tests.Encounters;

public sealed class MonsterDexTests
{
    private static JsonElement Fields(string json) => JsonDocument.Parse(json).RootElement;

    [Fact]
    public void Reads_dex_and_derives_the_initiative_modifier_or_false_and_zero()
    {
        // floor((dex - 10) / 2)
        foreach (var (json, expected) in new[] { ("{\"dex\":14}", 2), ("{\"dex\":8}", -1), ("{\"dex\":10}", 0), ("{\"dex\":15}", 2) })
        {
            MonsterDex.TryReadModifier(Fields(json), out var read).Should().BeTrue(json);
            read.Should().Be(expected, json);
        }

        MonsterDex.TryReadModifier(Fields("{\"cr\":\"1/4\"}"), out var mod).Should().BeFalse();
        mod.Should().Be(0);
    }
}