using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Tests.Auth;

public sealed class ViewAsUiModelTests
{
    [Fact]
    public void Banner_text() =>
        ViewAsUi.BannerText("sam").Should().Be("Viewing as sam — look only");

    [Fact]
    public void Notice_text_formats_the_date() =>
        ViewAsUi.NoticeText(new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero))
            .Should().Be("An admin viewed your account (look only) on 19 Dec 2026");

    [Fact]
    public void Reason_texts()
    {
        ViewAsUi.ReasonText(ViewEndReason.Exit).Should().Be("Exit");
        ViewAsUi.ReasonText(ViewEndReason.TimeLimit).Should().Be("time limit");
        ViewAsUi.ReasonText(ViewEndReason.AdminInactive).Should().Be("admin signed out");
        ViewAsUi.ReasonText(ViewEndReason.Ended).Should().Be("ended");
        ViewAsUi.ReasonText(null).Should().Be("open");
    }

    [Fact]
    public void Boundary_handles_only_look_only_refusals()
    {
        LookOnlyBoundary.Handles(new LookOnlyException()).Should().BeTrue();
        LookOnlyBoundary.Handles(new InvalidOperationException("x", new LookOnlyException())).Should().BeTrue();
        LookOnlyBoundary.Handles(new InvalidOperationException("x")).Should().BeFalse();
    }
}
