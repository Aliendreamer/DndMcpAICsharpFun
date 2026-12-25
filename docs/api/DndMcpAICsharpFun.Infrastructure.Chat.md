# <a id="DndMcpAICsharpFun_Infrastructure_Chat"></a> Namespace DndMcpAICsharpFun.Infrastructure.Chat

### Classes

 [ChatModelOptions](DndMcpAICsharpFun.Infrastructure.Chat.ChatModelOptions.md)

The chat model and where it runs. Section <code>ChatModel</code>; each value that is absent falls back to the older
<code>Ollama:*</code> keys, so existing configuration keeps working. Sampling stays in <code>Ollama:Chat*</code> and applies to both
providers where the provider supports it. Embeddings and ingestion always stay on Ollama.

 [ChatModelOptionsValidator](DndMcpAICsharpFun.Infrastructure.Chat.ChatModelOptionsValidator.md)

### Enums

 [ChatProvider](DndMcpAICsharpFun.Infrastructure.Chat.ChatProvider.md)

Which kind of server the chat model runs on.

