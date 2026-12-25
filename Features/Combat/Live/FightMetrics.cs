using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>The work of a fight that can fail behind the DM's back.</summary>
public enum FightWork { Load, JournalRead, JournalWrite, Sync, Compare, Add, End, Cleanup, Snapshot }

/// <summary>
/// The fight system's own measurements. Tags are only the kind of message or work and how it ended: never an id, a name
/// or anything a fight holds.
/// </summary>
public static class FightMetrics
{
    public const string MeterName = "DndMcpAICsharpFun.Fights";

    /// <summary>The outcome of a request that was answered with no refusal.</summary>
    internal const string Answered = "Answered";
    internal const string NoAnswer = "NoAnswer";
    internal const string Failed = "Failed";

    private static readonly Meter Meter = new(MeterName);

    private static readonly Counter<long> Failures = Meter.CreateCounter<long>(
        "dnd.fights.failures", description: "Work of the running fights that failed, by kind");

    private static readonly Histogram<double> Requests = Meter.CreateHistogram(
        "dnd.fights.request.duration", "s", "How long a page waited for the fight system, by message and outcome",
        advice: new InstrumentAdvice<double> { HistogramBucketBoundaries = [0.005, 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5] });

    static FightMetrics() => Meter.CreateObservableUpDownCounter(
        "dnd.fights.running", () => FightActorCensus.Count, description: "Fights that are live in this process");

    internal static void WorkFailed(FightWork work) => Failures.Add(1, new KeyValuePair<string, object?>("work", work.ToString()));

    internal static void Asked(ITableMessage message, string outcome, long startedAt) => Requests.Record(
        Stopwatch.GetElapsedTime(startedAt).TotalSeconds,
        new KeyValuePair<string, object?>("message", message.GetType().Name),
        new KeyValuePair<string, object?>("outcome", outcome));
}