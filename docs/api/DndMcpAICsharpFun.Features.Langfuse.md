# <a id="DndMcpAICsharpFun_Features_Langfuse"></a> Namespace DndMcpAICsharpFun.Features.Langfuse

### Classes

 [LangfuseCleanupWorker](DndMcpAICsharpFun.Features.Langfuse.LangfuseCleanupWorker.md)

Daily job: deletes Langfuse traces older than <code>Langfuse:RetentionDays</code>. A failure is logged and the schedule goes on.

 [TraceLinks](DndMcpAICsharpFun.Features.Langfuse.TraceLinks.md)

Decides the Langfuse trace link a page may show; null means show nothing.

