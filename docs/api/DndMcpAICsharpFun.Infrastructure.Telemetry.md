# <a id="DndMcpAICsharpFun_Infrastructure_Telemetry"></a> Namespace DndMcpAICsharpFun.Infrastructure.Telemetry

### Classes

 [ExperimentContext](DndMcpAICsharpFun.Infrastructure.Telemetry.ExperimentContext.md)

The Langfuse v4 experiment an eval turn belongs to: the run, its dataset and the dataset item (the case).

 [TraceGrouping](DndMcpAICsharpFun.Infrastructure.Telemetry.TraceGrouping.md)

How Langfuse groups a trace: the session, the user and the tags.

 [TraceGroupingProcessor](DndMcpAICsharpFun.Infrastructure.Telemetry.TraceGroupingProcessor.md)

Copies the running turn's Langfuse grouping onto every span started inside it. A database query gets none, and one
that belongs to no request or turn (a health check, a background save) is not recorded at all: it would be a trace of
its own, thousands a day.

 [TurnScope](DndMcpAICsharpFun.Infrastructure.Telemetry.TurnScope.md)

A running turn's root span. Disposing stops it and restores the `Current` from before the turn.

 [TurnTracing](DndMcpAICsharpFun.Infrastructure.Telemetry.TurnTracing.md)

One trace per question. `StartTurn` opens a new root span on the AI source and keeps its grouping in an
`AsyncLocal` until it is disposed, so `TraceGroupingProcessor` can stamp it on every child span.

