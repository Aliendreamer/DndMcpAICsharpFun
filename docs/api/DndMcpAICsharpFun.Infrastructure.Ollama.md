# <a id="DndMcpAICsharpFun_Infrastructure_Ollama"></a> Namespace DndMcpAICsharpFun.Infrastructure.Ollama

### Classes

 [GpuTurn](DndMcpAICsharpFun.Infrastructure.Ollama.GpuTurn.md)

One per app. Many requests share the graphics card; a drawing has it alone.

 [GpuTurnHandler](DndMcpAICsharpFun.Infrastructure.Ollama.GpuTurnHandler.md)

Makes a request that loads a model wait for its turn on the graphics card. Register it before the resilience
handler, so the wait is outside the retry, the breaker and the per-try timeout.

 [OllamaClientKeys](DndMcpAICsharpFun.Infrastructure.Ollama.OllamaClientKeys.md)

Name of the HTTP client (and key of the <code>OllamaApiClient</code>) used only by ingestion and extraction. It has its
own circuit breaker, so a bulk-ingest failure storm cannot cut off the player-facing "ollama" client.

 [OllamaHealthCheck](DndMcpAICsharpFun.Infrastructure.Ollama.OllamaHealthCheck.md)

 [OllamaModels](DndMcpAICsharpFun.Infrastructure.Ollama.OllamaModels.md)

 [OllamaOptions](DndMcpAICsharpFun.Infrastructure.Ollama.OllamaOptions.md)

### Interfaces

 [IOllamaModels](DndMcpAICsharpFun.Infrastructure.Ollama.IOllamaModels.md)

The models Ollama holds on the graphics card.

