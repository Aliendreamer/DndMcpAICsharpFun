using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval.Runner;

namespace DndMcpAICsharpFun.Tests.ModelEval;

public sealed class CosmereCasesTests
{
    [Fact]
    public void A_question_needs_its_facts_and_a_miss_is_explained_by_where_it_happened()
    {
        var path = Path.Combine(Path.GetTempPath(), "cosmere-cases-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            File.WriteAllText(path,
                """[{"id":"q1","category":"rules","prompt":"Made up?","answerFacts":[{"variants":["blue stone"]}]}]""");
            var c = CosmereCases.Load(path).Should().ContainSingle().Subject;
            c.ExpectedTools.Should().BeEquivalentTo("search_cosmere", "get_cosmere_entry", "list_cosmere_entries");

            static TurnDto Turn(string found) =>
                new("m", "no idea", [], [new ToolCallDto("search_cosmere", "{}", found, null)], 1);
            Attribution.Score(c, Turn("a blue stone")).Reason.Should().Be("facts-found");
            Attribution.Score(c, Turn("a red stone")).Reason.Should().Be("facts-not-found");
            // The D&D sets give no reason for a wrong answer.
            Attribution.Score(c with { ExplainMiss = false }, Turn("a blue stone")).Reason.Should().BeNull();

            File.WriteAllText(path, """[{"id":"q1","category":"rules","prompt":"Made up?","answerFacts":[]}]""");
            FluentActions.Invoking(() => CosmereCases.Load(path)).Should().Throw<InvalidDataException>();
        }
        finally
        {
            File.Delete(path);
        }
    }
}