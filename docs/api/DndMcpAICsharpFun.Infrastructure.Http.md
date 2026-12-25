# <a id="DndMcpAICsharpFun_Infrastructure_Http"></a> Namespace DndMcpAICsharpFun.Infrastructure.Http

### Classes

 [DndResilience](DndMcpAICsharpFun.Infrastructure.Http.DndResilience.md)

The one retry and circuit-breaker setup for outgoing HTTP. Not <code>AddStandardResilienceHandler</code>: that adds a
30 s overall timeout, and Ollama calls run for minutes.

 [ErrorBodyLoggingHandler](DndMcpAICsharpFun.Infrastructure.Http.ErrorBodyLoggingHandler.md)

Logs the body of a failed response before the client throws without it: Ollama names the cause there
({"error":"tool 'search_entities' not found"}) and the exception only says "500 (Internal Server Error)".
The body is put back, so the caller reads the same response.

 [ResilienceOptions](DndMcpAICsharpFun.Infrastructure.Http.ResilienceOptions.md)

Shared retry and circuit-breaker values for every outgoing HTTP client (see `DndResilience`).

