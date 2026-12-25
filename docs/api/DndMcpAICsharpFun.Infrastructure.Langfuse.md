# <a id="DndMcpAICsharpFun_Infrastructure_Langfuse"></a> Namespace DndMcpAICsharpFun.Infrastructure.Langfuse

### Classes

 [LangfuseApi](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseApi.md)

Langfuse API calls. Scores, datasets, dataset items and trace delete go through the zborek SDK client;
the SDK has no observation list, so only that one uses our own `HttpClient`
against the public REST API (Basic auth, public key and secret key).

 [LangfuseDatasetIds](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseDatasetIds.md)

Langfuse's id for a dataset name, cached. When the lookup finds nothing or fails, the name stands in for the id
(cached briefly), so an experiment is still recorded and the turn is never slowed or broken by Langfuse.

 [LangfuseOptions](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseOptions.md)

The <code>Langfuse</code> section: where the UI is, how to call its API, and how long traces are kept.

 [NoOpLangfuseApi](DndMcpAICsharpFun.Infrastructure.Langfuse.NoOpLangfuseApi.md)

Used when no API keys are set: every call does nothing.

### Interfaces

 [ILangfuseApi](DndMcpAICsharpFun.Infrastructure.Langfuse.ILangfuseApi.md)

The few Langfuse REST calls the app needs. Methods throw on HTTP failure; callers log.

