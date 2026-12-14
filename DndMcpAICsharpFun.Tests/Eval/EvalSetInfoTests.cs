using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval;

namespace DndMcpAICsharpFun.Tests.Eval;

public class EvalSetInfoTests
{
    [Fact]
    public void Cases_files_and_report_folders_are_pinned()
    {
        EvalSetInfo.CasesFile(EvalSet.Reference).Should().Be("reference.json");
        EvalSetInfo.ReportFolder(EvalSet.Reference).Should().Be("reference");
        EvalSetInfo.CasesFile(EvalSet.Crosscheck).Should().Be("crosscheck.json");
        EvalSetInfo.ReportFolder(EvalSet.Crosscheck).Should().Be("crosscheck");
        EvalSetInfo.CasesFile(EvalSet.Core).Should().Be("manual.json");
        EvalSetInfo.ReportFolder(EvalSet.Core).Should().BeNull();
    }
}