using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval;

namespace DndMcpAICsharpFun.Tests.Eval;

public class EvalOptionsTests
{
    [Fact]
    public void Defaults_are_the_repo_relative_dev_paths()
    {
        var o = new EvalOptions();

        EvalOptions.Section.Should().Be("Eval");
        o.CasesDir.Should().Be("Tools/ModelEval/cases");
        o.ReportsDir.Should().Be("Tools/ModelEval/reports");
    }
}