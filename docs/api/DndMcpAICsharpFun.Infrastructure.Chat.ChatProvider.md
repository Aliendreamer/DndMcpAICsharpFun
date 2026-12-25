# <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatProvider"></a> Enum ChatProvider

Namespace: [DndMcpAICsharpFun.Infrastructure.Chat](DndMcpAICsharpFun.Infrastructure.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Which kind of server the chat model runs on.

```csharp
public enum ChatProvider
```

## Fields

`Ollama = 0` 

Ollama's own API (today's behaviour, the default).



`OpenAI = 1` 

Any OpenAI-compatible server (<code>/v1/chat/completions</code> with tools), e.g. Strata.



