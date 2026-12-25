using System.Diagnostics;

using OpenTelemetry;

namespace DndMcpAICsharpFun.Infrastructure.Telemetry;

/// <summary>
/// Copies the running turn's Langfuse grouping onto every span started inside it. A database query gets none, and one
/// that belongs to no request or turn (a health check, a background save) is not recorded at all: it would be a trace of
/// its own, thousands a day.
/// </summary>
public sealed class TraceGroupingProcessor : BaseProcessor<Activity>
{
    /// <summary>The name Npgsql gives its spans.</summary>
    public const string QuerySource = "Npgsql";

    public override void OnStart(Activity data)
    {
        if (data.Source.Name == QuerySource)
        {
            if (data.ParentSpanId != default) return;
            data.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
            data.IsAllDataRequested = false;
            return;
        }

        if (TurnTracing.Current is { } grouping) TurnTracing.Stamp(data, grouping, TurnTracing.CurrentTraceName);
    }
}