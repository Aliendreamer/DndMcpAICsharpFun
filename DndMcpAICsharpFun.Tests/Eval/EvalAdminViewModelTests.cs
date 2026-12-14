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
    public void ProgressText_shows_the_next_question_number_and_passes() =>
        EvalAdminViewModel.ProgressText(Snap(10, 50, 7)).Should().Be("Question 11 of 50, 7 passed so far");

    [Fact]
    public void ProgressText_never_exceeds_total() =>
        EvalAdminViewModel.ProgressText(Snap(50, 50, 40)).Should().Be("Question 50 of 50, 40 passed so far");

    [Fact]
    public void ProgressPercent_is_done_over_total_and_zero_when_empty()
    {
        EvalAdminViewModel.ProgressPercent(Snap(10, 50, 0)).Should().Be(20);
        EvalAdminViewModel.ProgressPercent(Snap(0, 0, 0)).Should().Be(0);
    }

    [Fact]
    public void EstimateText_rounds_up_to_minutes_and_singularises()
    {
        EvalAdminViewModel.EstimateText(Preview(50)).Should().Be("about 15 minutes for 50 questions");
        EvalAdminViewModel.EstimateText(Preview(3)).Should().Be("about 1 minute for 3 questions");
        EvalAdminViewModel.EstimateText(Preview(1)).Should().Be("about 1 minute for 1 question");
    }

    [Fact]
    public void WarningText_mentions_GPU_and_the_estimate()
    {
        var text = EvalAdminViewModel.WarningText(EvalSet.Reference, Preview(50));
        text.Should().Contain("GPU").And.Contain("about 15 minutes for 50 questions").And.Contain("one run");
    }

    [Fact]
    public void ImportText_lists_the_three_counts() =>
        EvalAdminViewModel.ImportText(new EvalImportResult(2, 3, 1)).Should().Be("Imported 2, skipped 3, unreadable 1.");
}
