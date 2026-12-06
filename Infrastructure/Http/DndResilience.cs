using System.Net;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;

namespace DndMcpAICsharpFun.Infrastructure.Http;

/// <summary>
/// The one retry and circuit-breaker setup for outgoing HTTP. Not <c>AddStandardResilienceHandler</c>: that adds a
/// 30 s overall timeout, and Ollama calls run for minutes.
/// </summary>
public static class DndResilience
{
    /// <summary>
    /// Adds retry (outermost), circuit breaker and, when <paramref name="perTryTimeout"/> is set, a timeout per try
    /// (innermost). <c>HttpClient.Timeout</c> becomes infinite, so the per-try timeout is the only one.
    /// Transient means connection errors, 5xx, 408 and 429; caller cancellation is neither retried nor counted.
    /// </summary>
    public static IHttpClientBuilder AddDndResilience(this IHttpClientBuilder builder, TimeSpan? perTryTimeout) =>
        builder.AddDndResilienceWithTimeout(_ => perTryTimeout);

    /// <summary>
    /// Same as above, but the per-try timeout is read from the service provider when the pipeline is built
    /// (for a timeout that lives in an options class, such as <c>MinerU:ConversionTimeoutMinutes</c>).
    /// </summary>
    public static IHttpClientBuilder AddDndResilienceWithTimeout(this IHttpClientBuilder builder, Func<IServiceProvider, TimeSpan?> perTryTimeout)
    {
        builder.Services.AddOptions<ResilienceOptions>();
        var clientName = builder.Name;
        builder.ConfigureHttpClient(static c => c.Timeout = Timeout.InfiniteTimeSpan);
        // Must be registered BEFORE AddResilienceHandler so it stays outside it and sees the breaker's exception.
        builder.AddHttpMessageHandler(static () => new BrokenCircuitToServiceUnavailableHandler());
        builder.AddResilienceHandler("dnd", (pipeline, context) =>
        {
            var options = context.ServiceProvider.GetRequiredService<IOptions<ResilienceOptions>>().Value;
            var logger = context.ServiceProvider.GetRequiredService<ILoggerFactory>()
                .CreateLogger("DndMcpAICsharpFun.Infrastructure.Http.Resilience");

            // Polly rejects zero retries, so 0 means no retry strategy at all.
            if (options.MaxRetryAttempts > 0)
            {
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = options.MaxRetryAttempts,
                    Delay = TimeSpan.FromMilliseconds(options.BaseDelayMilliseconds),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    // A per-try timeout is not retried (the work would run again, up to 3x the timeout). The
                    // breaker below still counts it as a failure.
                    MaxDelay = TimeSpan.FromSeconds(5),
                    ShouldHandle = static args => ValueTask.FromResult(
                        HttpClientResiliencePredicates.IsTransient(args.Outcome) && args.Outcome.Exception is not TimeoutRejectedException),
                    OnRetry = args =>
                    {
                        logger.LogWarning("HTTP client {Client}: retry {Attempt} after {Failure}", clientName,
                            args.AttemptNumber + 1, Describe(args.Outcome));
                        return default;
                    },
                });
            }
            pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
            {
                FailureRatio = options.FailureRatio,
                MinimumThroughput = options.MinimumThroughput,
                SamplingDuration = TimeSpan.FromSeconds(options.SamplingSeconds),
                BreakDuration = TimeSpan.FromSeconds(options.BreakSeconds),
                ShouldHandle = static args => ValueTask.FromResult(HttpClientResiliencePredicates.IsTransient(args.Outcome)),
                OnOpened = args =>
                {
                    logger.LogWarning("HTTP client {Client}: circuit opened for {BreakSeconds}s after {Failure}", clientName,
                        args.BreakDuration.TotalSeconds, Describe(args.Outcome));
                    return default;
                },
            });
            if (perTryTimeout(context.ServiceProvider) is { } timeout)
                pipeline.AddTimeout(timeout);
        });
        return builder;
    }

    /// <summary>Callers handle HTTP failures as <see cref="HttpRequestException"/>; an open breaker looks like a 503.</summary>
    internal sealed class BrokenCircuitToServiceUnavailableHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                return await base.SendAsync(request, cancellationToken);
            }
            catch (BrokenCircuitException ex)
            {
                throw new HttpRequestException("The circuit breaker for this HTTP client is open.", ex, HttpStatusCode.ServiceUnavailable);
            }
        }
    }

    // Status code or exception type only: never the URL, its query, or a body.
    private static string Describe(Outcome<HttpResponseMessage> outcome) =>
        outcome.Exception is { } ex ? ex.GetType().Name : ((int)outcome.Result!.StatusCode).ToString();
}
