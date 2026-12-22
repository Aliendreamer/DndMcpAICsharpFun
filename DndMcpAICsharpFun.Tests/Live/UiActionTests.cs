using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.JSInterop;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>The steps of a button that saves: the lock, the message, refusal, look-only, failure and the reload after it.</summary>
public sealed class UiActionTests
{
    private const string FailedText = "That did not work.";

    private readonly UiAction _action = new();
    private readonly List<Exception> _logged = [];

    private UiActionOptions Options() => new(FailedText, _logged.Add);

    private static Func<Task<string?>> Saves() => () => Task.FromResult<string?>(null);

    private static Func<Task<string?>> Refuses(string why) => () => Task.FromResult<string?>(why);

    private static Func<Task<string?>> Throws(Exception ex) => () => Task.FromException<string?>(ex);

    [Fact]
    public async Task SecondPress_WhileRunning_DoesNothing()
    {
        var gate = new TaskCompletionSource<string?>();
        var after = 0;
        var options = Options() with { After = () => { after++; return Task.CompletedTask; } };
        var first = _action.RunAsync(() => gate.Task, options);
        _action.Busy.Should().BeTrue();
        var second = false;

        var saved = await _action.RunAsync(() => { second = true; return Task.FromResult<string?>("again"); }, options);

        saved.Should().BeFalse();
        second.Should().BeFalse();
        after.Should().Be(0);
        _action.Message.Should().BeNull();
        _action.Busy.Should().BeTrue();
        gate.SetResult(null);
        (await first).Should().BeTrue();
        _action.Busy.Should().BeFalse();
        after.Should().Be(1);
    }

    [Fact]
    public async Task Start_ClearsTheLastMessage()
    {
        await _action.RunAsync(Refuses("Name taken."), Options());
        var gate = new TaskCompletionSource<string?>();

        var running = _action.RunAsync(() => gate.Task, Options());

        _action.Message.Should().BeNull();
        _action.Failed.Should().BeFalse();
        gate.SetResult(null);
        await running;
    }

    [Fact]
    public async Task Refusal_ShowsTheSentence_AndReturnsFalse()
    {
        var saved = await _action.RunAsync(Refuses("Name taken."), Options() with { Done = "Saved." });

        saved.Should().BeFalse();
        _action.Message.Should().Be("Name taken.");
        _action.Failed.Should().BeTrue();
        _action.Busy.Should().BeFalse();
        _logged.Should().BeEmpty();
    }

    [Fact]
    public async Task Success_ReturnsTrue_ShowsDone()
    {
        var saved = await _action.RunAsync(Saves(), Options() with { Done = "Saved." });

        saved.Should().BeTrue();
        _action.Message.Should().Be("Saved.");
        _action.Failed.Should().BeFalse();
    }

    [Fact]
    public async Task Clear_RemovesTheMessage_NotTheLock()
    {
        await _action.RunAsync(Refuses("Name taken."), Options());
        _action.Clear();
        _action.Message.Should().BeNull();
        _action.Failed.Should().BeFalse();

        var gate = new TaskCompletionSource<string?>();
        var running = _action.RunAsync(() => gate.Task, Options());
        _action.Clear();

        _action.Busy.Should().BeTrue();
        gate.SetResult(null);
        await running;
    }

    [Fact]
    public async Task RefusalInReadOnlySession_IsLookOnly()
    {
        var called = 0;
        var options = Options() with { IsReadOnly = () => true, OnLookOnly = () => { called++; return Task.CompletedTask; } };

        var saved = await _action.RunAsync(Refuses("Not yours."), options);

        saved.Should().BeFalse();
        called.Should().Be(1);
        _action.Message.Should().BeNull();
        _logged.Should().BeEmpty();
    }

    [Fact]
    public async Task LookOnlyException_CallsOnLookOnly_AndIsNotLogged()
    {
        var called = 0;
        var options = Options() with { OnLookOnly = () => { called++; return Task.CompletedTask; } };

        var saved = await _action.RunAsync(Throws(new LookOnlyException()), options);

        saved.Should().BeFalse();
        called.Should().Be(1);
        _action.Message.Should().BeNull();
        _logged.Should().BeEmpty();
    }

    [Fact]
    public async Task LookOnlyException_WithoutHandler_ShowsTheLookOnlyText()
    {
        var saved = await _action.RunAsync(Throws(new LookOnlyException()), Options());

        saved.Should().BeFalse();
        _action.Message.Should().Be(LookOnlyException.Text);
        _action.Failed.Should().BeTrue();
        _logged.Should().BeEmpty();
    }

    [Fact]
    public async Task Failure_IsLoggedOnce_AndShowsFailureText()
    {
        var failure = new TimeoutException();
        var options = new UiActionOptions(ex => ex is TimeoutException ? "Too slow." : FailedText, _logged.Add);

        var saved = await _action.RunAsync(Throws(failure), options);

        saved.Should().BeFalse();
        _logged.Should().ContainSingle().Which.Should().BeSameAs(failure);
        _action.Message.Should().Be("Too slow.");
        _action.Failed.Should().BeTrue();
        _action.Busy.Should().BeFalse();
    }

    [Fact]
    public async Task Cancellation_PassesThrough_AndUnlocks()
    {
        var act = () => _action.RunAsync(Throws(new OperationCanceledException()), Options());

        await act.Should().ThrowAsync<OperationCanceledException>();
        _action.Busy.Should().BeFalse();
        _action.Message.Should().BeNull();
        _logged.Should().BeEmpty();
    }

    [Fact]
    public async Task ClosedBrowser_PassesThrough_AndUnlocks()
    {
        var act = () => _action.RunAsync(Throws(new JSDisconnectedException("gone")), Options());

        await act.Should().ThrowAsync<JSDisconnectedException>();
        _action.Busy.Should().BeFalse();
        _logged.Should().BeEmpty();
    }

    [Theory]
    [InlineData("success")]
    [InlineData("refusal")]
    [InlineData("failure")]
    public async Task After_RunsLocked_AfterSuccessRefusalAndFailure(string outcome)
    {
        var work = outcome switch
        {
            "success" => Saves(),
            "refusal" => Refuses("Name taken."),
            _ => Throws(new TimeoutException()),
        };
        var locked = new List<bool>();
        var options = Options() with { After = () => { locked.Add(_action.Busy); return Task.CompletedTask; } };

        await _action.RunAsync(work, options);

        locked.Should().Equal(true);
        _action.Busy.Should().BeFalse();
    }

    [Fact]
    public async Task FailingAfter_IsLogged_KeepsTheRefusal()
    {
        var failure = new TimeoutException();

        var saved = await _action.RunAsync(Refuses("Name taken."), Options() with { After = () => Task.FromException(failure) });

        saved.Should().BeFalse();
        _logged.Should().ContainSingle().Which.Should().BeSameAs(failure);
        _action.Message.Should().Be("Name taken.");
        _action.Busy.Should().BeFalse();
    }

    [Fact]
    public async Task FailingAfter_AfterSuccess_ShowsFailureText()
    {
        var saved = await _action.RunAsync(Saves(), Options() with { After = () => Task.FromException(new TimeoutException()) });

        saved.Should().BeTrue(); // it was saved; only the read after it failed
        _logged.Should().ContainSingle();
        _action.Message.Should().Be(FailedText);
        _action.Failed.Should().BeTrue();
        _action.Busy.Should().BeFalse();
    }

    [Fact]
    public async Task FailingAfter_AfterSuccessWithDone_KeepsDone()
    {
        var saved = await _action.RunAsync(Saves(),
            Options() with { Done = "Saved.", After = () => Task.FromException(new TimeoutException()) });

        saved.Should().BeTrue();
        _logged.Should().ContainSingle();
        _action.Message.Should().Be("Saved.");
        _action.Failed.Should().BeFalse();
    }
}
