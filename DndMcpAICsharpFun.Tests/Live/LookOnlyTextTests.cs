using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class LookOnlyTextTests
{
    private const string Fallback = "That did not work.";

    [Fact]
    public void LookOnlyText_uses_the_look_only_message()
    {
        LookOnlyText.For(new LookOnlyException(), Fallback).Should().Be(LookOnlyException.Text);
        LookOnlyText.For(new InvalidOperationException("outer", new LookOnlyException()), Fallback).Should().Be(LookOnlyException.Text);
        LookOnlyText.For(new DbUpdateException("save failed", new LookOnlyException()), Fallback).Should().Be(LookOnlyException.Text);
        LookOnlyText.For(new InvalidOperationException("secret detail"), Fallback).Should().Be(Fallback);
        LookOnlyText.For(new DbUpdateException("x", new InvalidOperationException("y")), Fallback).Should().Be(Fallback);
    }
}
