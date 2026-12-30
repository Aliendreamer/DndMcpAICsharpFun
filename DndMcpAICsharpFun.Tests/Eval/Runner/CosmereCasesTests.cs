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

            static TurnDto Turn(string found, string tool = "search_cosmere") =>
                new("m", "no idea", [], [new ToolCallDto(tool, "{}", found, null)], 1);
            var both = c with { AnswerFacts = [new(["blue stone"]), new(["7"])] };
            // One entry has to hold every fact: not two entries together, and not an entry's page or id.
            foreach (var (result, reason) in new[]
                     {
                         ("""[{"id":"x.7","page":7,"text":"a blue stone of 7"}]""", "facts-found"),
                         ("""[{"page":7,"text":"a blue stone"},{"page":2,"text":"7 of them"}]""", "facts-not-found"),
                         ("""[{"id":"x.7","page":7,"text":"a blue stone"}]""", "facts-not-found"),
                         ("""{"total":2,"entries":[{"name":"Blue stone","page":1,"field":"7"}]}""", "facts-found"),
                         ("""{"total":7,"entries":[{"name":"Blue stone","page":7},{"name":"Red","field":"7"}]}""", "facts-not-found"),
                         ("a blue stone, 7", "facts-found"),
                         ("a red stone, 7", "facts-not-found"),
                     })
                Attribution.Score(both, Turn(result)).Reason.Should().Be(reason, result);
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