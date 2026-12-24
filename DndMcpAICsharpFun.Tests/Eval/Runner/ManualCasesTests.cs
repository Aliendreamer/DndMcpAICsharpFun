using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval.Runner;

namespace DndMcpAICsharpFun.Tests.ModelEval;

public class ManualCasesTests
{
    private static string WriteTemp(string json)
    {
        var path = Path.Combine(Path.GetTempPath(), $"manual-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, json);
        return path;
    }

    [Fact]
    public void A_case_file_is_loaded_or_refused_naming_the_case_and_the_field()
    {
        Load_MissingFile_ReturnsEmpty();
        Load_ForcesManualTag();
        Load_MissingPrompt_ThrowsWithId();
        Load_EmptyAnswerFacts_Throws();
        Load_BadToolDataFacts_Throws();
        Load_MissingExpectedTools_Throws();
        Load_MalformedJson_Throws();
    }

    [Fact]
    public void The_shipped_case_files_load_and_reference_and_crosscheck_are_comparable()
    {
        ShippedManualFile_LoadsAllCategories();
        Reference_and_crosscheck_sets_are_alike_and_share_no_question();
    }

    private static void Load_MissingFile_ReturnsEmpty()
    {
        ManualCases.Load(Path.Combine(Path.GetTempPath(), $"nope-{Guid.NewGuid():N}.json")).Should().BeEmpty();
    }

    private static void Load_ForcesManualTag()
    {
        var path = WriteTemp("""
            [{"id":"m.1","category":"x","tag":"generated","prompt":"p","expectedTools":["get_entity"],
              "answerFacts":[{"variants":["d6"]}]}]
            """);
        try
        {
            var cases = ManualCases.Load(path);
            cases.Should().ContainSingle();
            cases[0].Tag.Should().Be("manual");
            cases[0].AnswerFacts[0].Variants.Should().Equal("d6");
            cases[0].ToolDataFacts.Should().BeNull();
        }
        finally { File.Delete(path); }
    }

    private static void Load_MissingPrompt_ThrowsWithId()
    {
        var path = WriteTemp("""
            [{"id":"m.bad","category":"x","expectedTools":["get_entity"],"answerFacts":[{"variants":["d6"]}]}]
            """);
        try
        {
            var act = () => ManualCases.Load(path);
            act.Should().Throw<InvalidDataException>().WithMessage("*m.bad*prompt*");
        }
        finally { File.Delete(path); }
    }

    private static void ShippedManualFile_LoadsAllCategories()
    {
        var cases = ManualCases.Load(TestPaths.RepoFile("Tools/ModelEval/cases/manual.json"));
        cases.Select(c => c.Id).Should().OnlyHaveUniqueItems();
        var counts = cases.GroupBy(c => c.Category).ToDictionary(g => g.Key, g => g.Count());
        counts["rules"].Should().Be(5);
        counts["lore"].Should().Be(4);
        counts["npc"].Should().Be(2);
        counts["not-found"].Should().Be(2);
    }

    private static void Reference_and_crosscheck_sets_are_alike_and_share_no_question()
    {
        var reference = ManualCases.Load(TestPaths.RepoFile("Tools/ModelEval/cases/reference.json"));
        var crosscheck = ManualCases.Load(TestPaths.RepoFile("Tools/ModelEval/cases/crosscheck.json"));
        static Dictionary<string, int> Counts(IReadOnlyList<EvalCase> cases) =>
            cases.GroupBy(c => c.Category).ToDictionary(g => g.Key, g => g.Count());

        // Cross-check questions that were opened move to reference (and new unseen ones are written), so the sets
        // differ in size; scores compare as percentages over the same categories.
        reference.Should().HaveCountGreaterThanOrEqualTo(50);
        crosscheck.Should().HaveCountGreaterThanOrEqualTo(50);
        Counts(reference).Keys.Should().BeEquivalentTo(Counts(crosscheck).Keys, "a score on one set must be comparable with the other");
        reference.Concat(crosscheck).Select(c => c.Id).Should().OnlyHaveUniqueItems();
        reference.Concat(crosscheck).Select(c => c.Prompt).Should().OnlyHaveUniqueItems();
    }

    private static void AssertThrows(string json, string messagePattern)
    {
        var path = WriteTemp(json);
        try
        {
            var act = () => ManualCases.Load(path);
            act.Should().Throw<InvalidDataException>().WithMessage(messagePattern);
        }
        finally { File.Delete(path); }
    }

    private static void Load_EmptyAnswerFacts_Throws() =>
        AssertThrows("""[{"id":"m.e","prompt":"p","expectedTools":["t"],"answerFacts":[]}]""", "*m.e*answerFacts*");

    private static void Load_BadToolDataFacts_Throws() =>
        AssertThrows("""[{"id":"m.t","prompt":"p","expectedTools":["t"],"toolDataFacts":[{"variants":[]}],"answerFacts":[{"variants":["a"]}]}]""", "*m.t*toolDataFacts*");

    private static void Load_MissingExpectedTools_Throws() =>
        AssertThrows("""[{"id":"m.x","prompt":"p","answerFacts":[{"variants":["a"]}]}]""", "*m.x*expectedTools*");

    private static void Load_MalformedJson_Throws()
    {
        var path = WriteTemp("[{ not json");
        try
        {
            var act = () => ManualCases.Load(path);
            act.Should().Throw<Exception>();
        }
        finally { File.Delete(path); }
    }
}