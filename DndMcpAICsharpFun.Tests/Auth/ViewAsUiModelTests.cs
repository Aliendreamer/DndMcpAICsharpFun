using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Tests.Auth;

public sealed class ViewAsUiModelTests
{
    [Fact]
    public void Only_look_only_refusals_count_as_look_only()
    {
        LookOnlyText.IsLookOnly(new LookOnlyException()).Should().BeTrue();
        LookOnlyText.IsLookOnly(new InvalidOperationException("x", new LookOnlyException())).Should().BeTrue();
        LookOnlyText.IsLookOnly(new InvalidOperationException("x")).Should().BeFalse();
    }
}
