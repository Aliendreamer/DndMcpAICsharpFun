using System.Diagnostics;

using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using FluentAssertions;

namespace DndMcpAICsharpFun.Tests.Ingestion.EntityExtraction;

// Task 4.4 (audit P3): every existing caller (orchestrator, candidate extractor, runner, decline-recovery
// tests) hardcodes MaxAttempts = 1, which only ever exercises the loop's single-iteration path — the
// retry branch (attempt < MaxAttempts), the exponential-backoff delay, and mid-delay cancellation were
// never exercised anywhere. These tests target ExtractionRetryPolicy directly, independent of the
// orchestrator, using a small real BaseDelay (no injectable clock/delay seam exists on the class) and
// elapsed-time tolerances instead of a fake clock.
public sealed class ExtractionRetryPolicyTests
{
    private sealed class CapturingLogger : Microsoft.Extensions.Logging.ILogger<ExtractionRetryPolicy>
    {
        public List<(Microsoft.Extensions.Logging.LogLevel Level, string Message)> Entries { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel) => true;
        public void Log<TState>(Microsoft.Extensions.Logging.LogLevel logLevel, Microsoft.Extensions.Logging.EventId eventId,
            TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, formatter(state, exception)));
    }

    [Fact]
    public async Task ExecuteAsync_LogsOneWarningPerRetry_WithAttemptAndReason_NeverTheContent()
    {
        var logger = new CapturingLogger();
        var policy = new ExtractionRetryPolicy(logger) { MaxAttempts = 3, BaseDelay = TimeSpan.FromMilliseconds(1) };

        await policy.ExecuteAsync<string>(
            (attempt, ct) => attempt == 1
                ? throw new InvalidOperationException("secret-content")
                : Task.FromResult("secret-bad-result"),
            isSuccess: r => false,
            CancellationToken.None);

        logger.Entries.Should().HaveCount(2).And.OnlyContain(e => e.Level == Microsoft.Extensions.Logging.LogLevel.Warning);
        logger.Entries[0].Message.Should().Be("Extraction retry 1 after InvalidOperationException");
        logger.Entries[1].Message.Should().Be("Extraction retry 2 after failed result");
        logger.Entries.Should().OnlyContain(e => !e.Message.Contains("secret"));
    }

    [Fact]
    public async Task ExecuteAsync_SecondAttemptSucceeds_ReturnsSuccessAndStopsRetrying()
    {
        var policy = new ExtractionRetryPolicy { MaxAttempts = 3, BaseDelay = TimeSpan.FromMilliseconds(5) };
        var attempts = new List<int>();

        var result = await policy.ExecuteAsync(
            (attempt, ct) =>
            {
                attempts.Add(attempt);
                return Task.FromResult(attempt == 2);
            },
            isSuccess: r => r,
            CancellationToken.None);

        result.Should().BeTrue();
        // A successful 2nd attempt must stop the loop before a 3rd is ever tried.
        attempts.Should().Equal(1, 2);
    }

    [Fact]
    public async Task ExecuteAsync_ObservesExponentialBackoffBetweenAttempts_AndDoesNotDelayAfterTheFinalAttempt()
    {
        var policy = new ExtractionRetryPolicy { MaxAttempts = 3, BaseDelay = TimeSpan.FromMilliseconds(40) };
        var attempts = new List<int>();

        var sw = Stopwatch.StartNew();
        var result = await policy.ExecuteAsync(
            (attempt, ct) =>
            {
                attempts.Add(attempt);
                return Task.FromResult(false);
            },
            isSuccess: r => r,
            CancellationToken.None);
        sw.Stop();

        attempts.Should().Equal(1, 2, 3);
        result.Should().BeFalse();

        // Two backoff delays are expected between the 3 attempts: 40ms * 2^0 + 40ms * 2^1 = 120ms.
        // Lower bound tolerates scheduler jitter; the upper bound guards against a regression that adds
        // a trailing delay after the final (3rd) attempt, which would push this well past 100ms.
        sw.ElapsedMilliseconds.Should().BeGreaterThanOrEqualTo(100);
        sw.ElapsedMilliseconds.Should().BeLessThan(1000);
    }

    [Fact]
    public async Task ExecuteAsync_CancelledDuringTheBackoffDelay_ThrowsOperationCanceledException_WithNoFurtherAttempts()
    {
        var policy = new ExtractionRetryPolicy { MaxAttempts = 3, BaseDelay = TimeSpan.FromMilliseconds(500) };
        var attempts = new List<int>();
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromMilliseconds(30)); // fires mid-delay (delay is 500ms)

        var act = async () => await policy.ExecuteAsync(
            (attempt, ct) =>
            {
                attempts.Add(attempt);
                return Task.FromResult(false); // never succeeds, so the loop proceeds into the delay
            },
            isSuccess: r => r,
            cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
        // Cancellation during the post-attempt-1 delay must prevent attempt 2.
        attempts.Should().Equal(1);
    }

    [Fact]
    public async Task Retries_when_operation_throws_then_succeeds()
    {
        var policy = new ExtractionRetryPolicy { MaxAttempts = 3, BaseDelay = TimeSpan.FromMilliseconds(5) };
        var attempts = new List<int>();

        var result = await policy.ExecuteAsync(
            (attempt, ct) =>
            {
                attempts.Add(attempt);
                if (attempt < 3) throw new InvalidOperationException("boom");
                return Task.FromResult(true);
            },
            isSuccess: r => r,
            CancellationToken.None);

        result.Should().BeTrue();
        attempts.Should().Equal(1, 2, 3);
    }

    [Fact]
    public async Task Rethrows_after_three_throwing_attempts()
    {
        var policy = new ExtractionRetryPolicy { MaxAttempts = 3, BaseDelay = TimeSpan.FromMilliseconds(5) };
        var attempts = new List<int>();

        var act = async () => await policy.ExecuteAsync<bool>(
            (attempt, ct) =>
            {
                attempts.Add(attempt);
                throw new InvalidOperationException($"boom {attempt}");
            },
            isSuccess: r => r,
            CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("boom 3");
        attempts.Should().Equal(1, 2, 3);
    }

    [Fact]
    public async Task Caller_cancellation_is_not_retried()
    {
        var policy = new ExtractionRetryPolicy { MaxAttempts = 3, BaseDelay = TimeSpan.FromMilliseconds(5) };
        var attempts = new List<int>();
        using var cts = new CancellationTokenSource();

        var act = async () => await policy.ExecuteAsync<bool>(
            (attempt, ct) =>
            {
                attempts.Add(attempt);
                cts.Cancel();
                ct.ThrowIfCancellationRequested();
                return Task.FromResult(true);
            },
            isSuccess: r => r,
            cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
        attempts.Should().Equal(1);
    }
}