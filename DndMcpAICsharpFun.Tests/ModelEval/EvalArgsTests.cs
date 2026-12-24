using AwesomeAssertions;

using DndMcpAICsharpFun.Tools.ModelEval;

namespace DndMcpAICsharpFun.Tests.ModelEval;

public class EvalArgsTests
{
    [Fact]
    public void The_eval_tools_arguments_are_read_or_refused()
    {
        Parse_TrendRebuildAsLastArg_SetsRebuild();
        Full_mode_keeps_the_set_for_trace_tags();
        Parse_TrendReport_SetsPath();
        Parse_TrendWithoutReportOrRebuild_Error();
        Parse_TrendWithBothReportAndRebuild_Error();
        Parse_TrendUnknownSet_Error();
    }

    private static void Parse_TrendRebuildAsLastArg_SetsRebuild()
    {
        var a = EvalArgs.Parse(["--mode", "trend", "--set", "reference", "--rebuild"]);

        a.Error.Should().BeNull();
        a.Mode.Should().Be("trend");
        a.TrendSet.Should().Be("reference");
        a.TrendRebuild.Should().BeTrue();
        a.TrendReportPath.Should().BeNull();
    }

    private static void Full_mode_keeps_the_set_for_trace_tags()
    {
        var a = EvalArgs.Parse(["--mode", "full", "--set", "crosscheck"]);

        a.Error.Should().BeNull();
        a.TrendSet.Should().Be("crosscheck");
    }

    private static void Parse_TrendReport_SetsPath()
    {
        var a = EvalArgs.Parse(["--mode", "trend", "--set", "core", "--report", "x.json"]);

        a.Error.Should().BeNull();
        a.TrendReportPath.Should().Be("x.json");
        a.TrendRebuild.Should().BeFalse();
    }

    private static void Parse_TrendWithoutReportOrRebuild_Error() =>
        EvalArgs.Parse(["--mode", "trend", "--set", "core"]).Error.Should().NotBeNull();

    private static void Parse_TrendWithBothReportAndRebuild_Error() =>
        EvalArgs.Parse(["--mode", "trend", "--set", "core", "--rebuild", "--report", "x.json"]).Error.Should().NotBeNull();

    private static void Parse_TrendUnknownSet_Error() =>
        EvalArgs.Parse(["--mode", "trend", "--set", "nope", "--rebuild"]).Error.Should().Contain("nope");
}