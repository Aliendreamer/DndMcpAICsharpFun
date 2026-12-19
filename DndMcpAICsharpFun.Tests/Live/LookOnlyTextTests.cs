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
    }

    [Fact]
    public void A_wrapped_look_only_error_is_found_too()
    {
        LookOnlyText.For(new InvalidOperationException("outer", new LookOnlyException()), Fallback).Should().Be(LookOnlyException.Text);
        LookOnlyText.For(new DbUpdateException("save failed", new LookOnlyException()), Fallback).Should().Be(LookOnlyException.Text);
    }

    [Fact]
    public void Any_other_error_gets_the_fallback()
    {
        LookOnlyText.For(new InvalidOperationException("secret detail"), Fallback).Should().Be(Fallback);
        LookOnlyText.For(new DbUpdateException("x", new InvalidOperationException("y")), Fallback).Should().Be(Fallback);
    }
}
