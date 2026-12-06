using Microsoft.Extensions.Logging;

using Polly;
using Polly.Retry;

namespace DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

public sealed class ExtractionRetryPolicy(ILogger<ExtractionRetryPolicy>? logger = null)
{
    public int MaxAttempts { get; init; } = 3;
    public TimeSpan BaseDelay { get; init; } = TimeSpan.FromSeconds(2);

    public async Task<T> ExecuteAsync<T>(
        Func<int, CancellationToken, Task<T>> operation,
        Func<T, bool> isSuccess,
        CancellationToken ct)
    {
        var builder = new ResiliencePipelineBuilder<T>();
        if (MaxAttempts > 1)
        {
            builder.AddRetry(new RetryStrategyOptions<T>
            {
                MaxRetryAttempts = MaxAttempts - 1,
                Delay = BaseDelay,
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = false,
                // Retries a failing result or a thrown exception, except the caller cancelling.
                // When every attempt fails: the last result is returned / the last exception rethrown.
                ShouldHandle = args => ValueTask.FromResult(
                    args.Outcome.Exception is { } ex
                        ? !(ex is OperationCanceledException && args.Context.CancellationToken.IsCancellationRequested)
                        : !isSuccess(args.Outcome.Result!)),
                // The reason is the exception type or "failed result": never the content.
                OnRetry = args =>
                {
                    logger?.LogWarning("Extraction retry {Attempt} after {Reason}", args.AttemptNumber + 1,
                        args.Outcome.Exception is { } ex ? ex.GetType().Name : "failed result");
                    return default;
                },
            });
        }

        var pipeline = builder.Build();
        var attempt = 0;
        return await pipeline.ExecuteAsync(
            async token => await operation(++attempt, token),
            ct);
    }
}
