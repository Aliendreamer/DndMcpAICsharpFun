using Polly;
using Polly.Retry;

namespace DndMcpAICsharpFun.Infrastructure.Qdrant;

/// <summary>The "qdrant-startup" resilience pipeline: Qdrant may still be booting when the host starts.</summary>
public static class QdrantStartupResilience
{
    public const string PipelineKey = "qdrant-startup";
    public const int MaxAttempts = 10;
    public static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(3);

    public static void Configure(ResiliencePipelineBuilder builder, TimeSpan delay) =>
        builder.AddRetry(new RetryStrategyOptions
        {
            MaxRetryAttempts = MaxAttempts - 1,
            Delay = delay,
            BackoffType = DelayBackoffType.Constant,
            UseJitter = false,
            // Any failure is retried except the caller cancelling.
            ShouldHandle = args => ValueTask.FromResult(
                args.Outcome.Exception is not null
                && !(args.Outcome.Exception is OperationCanceledException && args.Context.CancellationToken.IsCancellationRequested)),
        });
}
