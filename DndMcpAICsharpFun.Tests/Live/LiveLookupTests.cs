using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>The two kinds of extra-id read: before a write (a cancelled request may stop it) and after a commit (never throws).</summary>
public sealed class LiveLookupTests
{
    private sealed class ListLogger<T> : ILogger<T>
    {
        public List<(LogLevel Level, string Text)> Lines { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Lines.Add((logLevel, formatter(state, exception)));
    }

    [Fact]
    public void The_announcer_logs_a_failed_lookup_as_a_warning_that_names_what_was_read()
    {
        var log = new ListLogger<LiveAnnouncer>();
        ILiveAnnouncer announcer = new LiveAnnouncer(log);

        announcer.LookupFailed("pending invitees", new InvalidOperationException("boom"));

        log.Lines.Should().ContainSingle(l => l.Level == LogLevel.Warning && l.Text.Contains("pending invitees"));
    }

    [Fact]
    public async Task After_a_commit_every_failure_including_cancellation_is_swallowed_and_logged()
    {
        var live = new RecordingAnnouncer();

        (await LiveLookup.AfterCommitAsync<int>(() => throw new InvalidOperationException("boom"), 7, live, "a")).Should().Be(7);
        (await LiveLookup.AfterCommitAsync<int>(() => throw new OperationCanceledException(), 8, live, "b")).Should().Be(8);
        (await LiveLookup.AfterCommitAsync(() => Task.FromResult(1), 9, live, "c")).Should().Be(1);

        live.LookupFailures.Should().Equal("a", "b");
    }

    [Fact]
    public async Task Before_a_write_a_failure_is_swallowed_and_logged_but_cancellation_passes_through()
    {
        var live = new RecordingAnnouncer();

        (await LiveLookup.BeforeWriteAsync<int>(() => throw new InvalidOperationException("boom"), 7, live, "a")).Should().Be(7);
        var cancelled = async () => await LiveLookup.BeforeWriteAsync<int>(() => throw new OperationCanceledException(), 8, live, "b");
        await cancelled.Should().ThrowAsync<OperationCanceledException>();

        live.LookupFailures.Should().Equal("a");
    }

    [Fact]
    public async Task Without_an_announcer_a_failed_lookup_still_answers_the_fallback()
    {
        (await LiveLookup.AfterCommitAsync<int>(() => throw new InvalidOperationException("boom"), 7, null, "a")).Should().Be(7);
    }
}
