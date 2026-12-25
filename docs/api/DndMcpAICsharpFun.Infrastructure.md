# <a id="DndMcpAICsharpFun_Infrastructure"></a> Namespace DndMcpAICsharpFun.Infrastructure

### Namespaces

 [DndMcpAICsharpFun.Infrastructure.Chat](DndMcpAICsharpFun.Infrastructure.Chat.md)

 [DndMcpAICsharpFun.Infrastructure.Health](DndMcpAICsharpFun.Infrastructure.Health.md)

 [DndMcpAICsharpFun.Infrastructure.Http](DndMcpAICsharpFun.Infrastructure.Http.md)

 [DndMcpAICsharpFun.Infrastructure.Ingestion](DndMcpAICsharpFun.Infrastructure.Ingestion.md)

 [DndMcpAICsharpFun.Infrastructure.Langfuse](DndMcpAICsharpFun.Infrastructure.Langfuse.md)

 [DndMcpAICsharpFun.Infrastructure.Logging](DndMcpAICsharpFun.Infrastructure.Logging.md)

 [DndMcpAICsharpFun.Infrastructure.Ollama](DndMcpAICsharpFun.Infrastructure.Ollama.md)

 [DndMcpAICsharpFun.Infrastructure.Persistence](DndMcpAICsharpFun.Infrastructure.Persistence.md)

 [DndMcpAICsharpFun.Infrastructure.Postgres](DndMcpAICsharpFun.Infrastructure.Postgres.md)

 [DndMcpAICsharpFun.Infrastructure.Qdrant](DndMcpAICsharpFun.Infrastructure.Qdrant.md)

 [DndMcpAICsharpFun.Infrastructure.Search](DndMcpAICsharpFun.Infrastructure.Search.md)

 [DndMcpAICsharpFun.Infrastructure.Telemetry](DndMcpAICsharpFun.Infrastructure.Telemetry.md)

### Classes

 [AiTelemetry](DndMcpAICsharpFun.Infrastructure.AiTelemetry.md)

Telemetry for model calls: one source/meter name, and the standard pipeline pieces. MEAI's
<code>FunctionInvokingChatClient</code> takes its `ActivitySource` from the client it wraps
(<code>GetService&lt;ActivitySource&gt;()</code>), so the OpenTelemetry client must sit INSIDE function invocation;
otherwise there are no per-tool spans.

 [UuidV5](DndMcpAICsharpFun.Infrastructure.UuidV5.md)

Generates RFC 4122 version-5 (SHA-1 name-based) UUIDs.

