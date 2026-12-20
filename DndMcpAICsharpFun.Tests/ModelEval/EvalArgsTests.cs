using AwesomeAssertions;

using DndMcpAICsharpFun.Tools.ModelEval;

namespace DndMcpAICsharpFun.Tests.ModelEval;

public class EvalArgsTests
{
    [Fact]
    public void Parse_TrendRebuildAsLastArg_SetsRebuild()
    {
        var a = EvalArgs.Parse(["--mode", "trend", "--set", "reference", "--rebuild"]);

        a.Error.Should().BeNull();
        a.Mode.Should().Be("trend");
        a.TrendSet.Should().Be("reference");
        a.TrendRebuild.Should().BeTrue();
        a.TrendReportPath.Should().BeNull();
    }

    [Fact]
    public void Full_mode_keeps_the_set_for_trace_tags()
    {
        var a = EvalArgs.Parse(["--mode", "full", "--set", "crosscheck"]);

        a.Error.Should().BeNull();
        a.TrendSet.Should().Be("crosscheck");
    }

    [Fact]
    public void Parse_ExistingValuedFlags_Unchanged()
    {
        var a = EvalArgs.Parse(["--mode", "full", "--runs", "3", "--set", "x", "--model", "m"]);

        a.Error.Should().BeNull();
        a.Mode.Should().Be("full");
        a.Runs.Should().Be(3);
        a.Model.Should().Be("m");
    }

    [Fact]
    public void Parse_TrendReport_SetsPath()
    {
        var a = EvalArgs.Parse(["--mode", "trend", "--set", "core", "--report", "x.json"]);

        a.Error.Should().BeNull();
        a.TrendReportPath.Should().Be("x.json");
        a.TrendRebuild.Should().BeFalse();
    }

    [Fact]
    public void Parse_TrendWithoutReportOrRebuild_Error() =>
        EvalArgs.Parse(["--mode", "trend", "--set", "core"]).Error.Should().NotBeNull();

    [Fact]
    public void Parse_TrendWithBothReportAndRebuild_Error() =>
        EvalArgs.Parse(["--mode", "trend", "--set", "core", "--rebuild", "--report", "x.json"]).Error.Should().NotBeNull();

    [Fact]
    public void Parse_TrendUnknownSet_Error() =>
        EvalArgs.Parse(["--mode", "trend", "--set", "nope", "--rebuild"]).Error.Should().Contain("nope");
}