using System.ComponentModel.DataAnnotations;

namespace DndMcpAICsharpFun.Infrastructure.Http;

/// <summary>Shared retry and circuit-breaker values for every outgoing HTTP client (see <see cref="DndResilience"/>).</summary>
public sealed class ResilienceOptions
{
    public const string Section = "Resilience";

    /// <summary>Retries after the first try (2 means 3 tries in all).</summary>
    [Range(0, 5)]
    public int MaxRetryAttempts { get; set; } = 2;

    /// <summary>First retry delay in milliseconds; it doubles on each retry, with jitter.</summary>
    [Range(0, 10000)]
    public int BaseDelayMilliseconds { get; set; } = 200;

    /// <summary>Share of failed calls in the sampling window that opens the breaker.</summary>
    [Range(0.01, 1.0)]
    public double FailureRatio { get; set; } = 0.5;

    /// <summary>Calls needed in the sampling window before the breaker can open.</summary>
    [Range(2, 1000)]
    public int MinimumThroughput { get; set; } = 5;

    [Range(0.5, 3600)]
    public double SamplingSeconds { get; set; } = 30;

    [Range(0.5, 3600)]
    public double BreakSeconds { get; set; } = 30;
}
