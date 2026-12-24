using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public sealed class RaceDamageDefenseParserTests
{
    private static JsonElement Fields(string json) => JsonDocument.Parse(json).RootElement;

    [Fact]
    public void DamageTypes_reads_fixed_and_choosable_entries_of_the_asked_key_and_never_throws()
    {
        using var _ = new AssertionScope();
        RaceDamageDefenseParser.DamageTypes(Fields("""{"resist":["necrotic","radiant"]}"""), "resist")
            .Should().BeEquivalentTo(["necrotic", "radiant"]);
        RaceDamageDefenseParser.DamageTypes(Fields("""{"resist":[{"choose":{"from":["acid","fire"]}}]}"""), "resist")
            .Should().Contain("acid").And.Contain("fire");
        RaceDamageDefenseParser.DamageTypes(Fields("""{"resist":["cold",{"choose":{"from":["fire"]}}]}"""), "resist")
            .Should().BeEquivalentTo(["cold", "fire"]);

        var f = Fields("""{"immune":["poison"]}""");
        RaceDamageDefenseParser.DamageTypes(f, "immune").Should().BeEquivalentTo(["poison"]);
        RaceDamageDefenseParser.DamageTypes(f, "resist").Should().BeEmpty(); // no resist key

        RaceDamageDefenseParser.DamageTypes(Fields("""{"Resist":["fire"]}"""), "resist").Should().Contain("fire"); // key case-tolerant
        RaceDamageDefenseParser.DamageTypes(Fields("""{"resist":"nonsense"}"""), "resist").Should().BeEmpty();     // wrong kind → no throw
        RaceDamageDefenseParser.DamageTypes(Fields("""[1,2,3]"""), "resist").Should().BeEmpty();                   // not an object → no throw
    }
}
