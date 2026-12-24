using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public sealed class RaceAbilityParserTests
{
    private static JsonElement Fields(string json) => JsonDocument.Parse(json).RootElement;

    [Fact]
    public void BoostedAbilities_reads_fixed_and_choosable_bonuses_and_never_throws()
    {
        using var _ = new AssertionScope();
        RaceAbilityParser.BoostedAbilities(Fields("""{"ability":[{"str":2,"con":1}]}"""))
            .Should().BeEquivalentTo(["str", "con"]);
        RaceAbilityParser.BoostedAbilities(Fields("""{"ability":[{"choose":{"from":["str","dex","con"],"count":1}}]}"""))
            .Should().Contain("str").And.Contain("dex").And.Contain("con");
        RaceAbilityParser.BoostedAbilities(Fields("""{"ability":[{"cha":2,"choose":{"from":["str","wis"],"count":1}}]}"""))
            .Should().BeEquivalentTo(["cha", "str", "wis"]);
        RaceAbilityParser.BoostedAbilities(Fields("""{"size":["M"]}""")).Should().BeEmpty();
        RaceAbilityParser.BoostedAbilities(Fields("""{"Ability":[{"str":2}]}""")).Should().Contain("str"); // case-tolerant key
        RaceAbilityParser.BoostedAbilities(Fields("""{"ability":"nonsense"}""")).Should().BeEmpty();        // wrong kind → no throw
        RaceAbilityParser.BoostedAbilities(Fields("""[1,2,3]""")).Should().BeEmpty();                       // not an object → no throw
    }
}
