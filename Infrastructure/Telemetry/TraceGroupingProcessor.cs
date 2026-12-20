using System.Diagnostics;

using OpenTelemetry;

namespace DndMcpAICsharpFun.Infrastructure.Telemetry;

/// <summary>Copies the running turn's Langfuse grouping onto every span started inside it.</summary>
public sealed class TraceGroupingProcessor : BaseProcessor<Activity>
{
    public override void OnStart(Activity data)
    {
        if (TurnTracing.Current is { } grouping) TurnTracing.Stamp(data, grouping, TurnTracing.CurrentTraceName);
    }
}
