using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Tools.ModelEval.Full;

namespace DndMcpAICsharpFun.Tests.ModelEval;

public class EvalReportTests
{
    internal static EvalReport Report(string model, DateTime ts, params CaseReport[] cases) =>
        new("full", model, ts, 42, new[] { "phb14" }, "hash", cases,
            cases.GroupBy(c => c.Category).ToDictionary(g => g.Key, g => g.Count(c => c.Passed)),
            cases.GroupBy(c => c.Category).ToDictionary(g => g.Key, g => g.Count()));

    [Fact]
    public void Reports_are_written_counted_and_the_last_clean_one_is_found()
    {
        SanitizeModel_MapsUnsafeChars("qwen3:8b", "qwen3_8b");
        SanitizeModel_MapsUnsafeChars("hf.co/A/b", "hf.co_a_b");
        Write_ThenLatestBefore_FindsPrevious();
        LatestBefore_MissingDir_ReturnsNull();
        LatestBefore_SkipsInfraTaintedAndCorruptReports();
        Build_CountsInfraErrorRuns();
    }

    private static void SanitizeModel_MapsUnsafeChars(string input, string expected) =>
        EvalReportStore.SanitizeModel(input).Should().Be(expected);

    private static void Write_ThenLatestBefore_FindsPrevious()
    {
        var dir = Path.Combine(Path.GetTempPath(), $"rep-{Guid.NewGuid():N}");
        try
        {
            var first = EvalReportStore.Write(Report("qwen3:8b", new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc)), dir);
            var second = EvalReportStore.Write(Report("qwen3:8b", new DateTime(2026, 1, 2, 10, 0, 0, DateTimeKind.Utc)), dir);

            Path.GetFileName(first).Should().Be("20260101-100000-qwen3_8b-full.json");
            var prev = EvalReportStore.LatestBefore(dir, second);
            prev.Should().NotBeNull();
            prev!.UtcTimestamp.Should().Be(new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    private static void LatestBefore_MissingDir_ReturnsNull() =>
        EvalReportStore.LatestBefore(Path.Combine(Path.GetTempPath(), $"nope-{Guid.NewGuid():N}"), "x").Should().BeNull();

    private static void LatestBefore_SkipsInfraTaintedAndCorruptReports()
    {
        var dir = Path.Combine(Path.GetTempPath(), $"rep-{Guid.NewGuid():N}");
        try
        {
            var good = EvalReportStore.Write(Report("m", new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc)), dir);
            EvalReportStore.Write(Report("m", new DateTime(2026, 1, 2, 10, 0, 0, DateTimeKind.Utc)) with { InfraErrors = 3 }, dir);
            File.WriteAllText(Path.Combine(dir, "20260103-100000-m-full.json"), "{ not json");
            var current = EvalReportStore.Write(Report("m", new DateTime(2026, 1, 4, 10, 0, 0, DateTimeKind.Utc)), dir);

            var prev = EvalReportStore.LatestBefore(dir, current);

            prev.Should().NotBeNull();
            prev!.UtcTimestamp.Should().Be(new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc));
            good.Should().NotBeNull();
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    private static void Build_CountsInfraErrorRuns()
    {
        var c = new EvalCase("a", "spell", "generated", "p", ["t"], null, [new Fact(["x"])]);
        var results = new List<CaseResult>
        {
            new(c, [new RunScore(RunOutcome.InfraError, "down", 1), new RunScore(RunOutcome.Pass, null, 1)]),
        };

        EvalReport.Build("m", DateTime.UtcNow, 1, ["phb14"], "h", results).InfraErrors.Should().Be(1);
    }
}