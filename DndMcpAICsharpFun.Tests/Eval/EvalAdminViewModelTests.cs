using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval;

namespace DndMcpAICsharpFun.Tests.Eval;

public class EvalAdminViewModelTests
{
    private static EvalProgressSnapshot Snap(int done, int total, int passed) =>
        new(1, EvalSet.Reference, done, total, passed, DateTimeOffset.UnixEpoch);

    private static EvalStartPreview Preview(int cases) =>
        new(cases, TimeSpan.FromSeconds(cases * EvalStartPreview.SecondsPerCase), null);

    [Fact]
    public void ProgressPercent_is_done_over_total_and_zero_when_empty()
    {
        EvalAdminViewModel.ProgressPercent(Snap(10, 50, 0)).Should().Be(20);
        EvalAdminViewModel.ProgressPercent(Snap(0, 0, 0)).Should().Be(0);
    }

    [Fact]
    public void WarningText_mentions_GPU_and_the_estimate()
    {
        var text = EvalAdminViewModel.WarningText(EvalSet.Reference, Preview(50));
        text.Should().Contain("GPU").And.Contain("about 15 minutes for 50 questions").And.Contain("one run");
    }
}