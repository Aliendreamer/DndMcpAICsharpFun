# <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions"></a> Class ChatModelOptions

Namespace: [DndMcpAICsharpFun.Infrastructure.Chat](DndMcpAICsharpFun.Infrastructure.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

The chat model and where it runs. Section <code>ChatModel</code>; each value that is absent falls back to the older
<code>Ollama:*</code> keys, so existing configuration keeps working. Sampling stays in <code>Ollama:Chat*</code> and applies to both
providers where the provider supports it. Embeddings and ingestion always stay on Ollama.

```csharp
public sealed class ChatModelOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatModelOptions](DndMcpAICsharpFun.Infrastructure.Chat.ChatModelOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions_ReasoningEfforts"></a> ReasoningEfforts

```csharp
public static readonly string[] ReasoningEfforts
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

### <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions_SectionName"></a> SectionName

```csharp
public const string SectionName = "ChatModel"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions_ApiKey"></a> ApiKey

OpenAI provider only; may be empty. Never logged.

```csharp
public string? ApiKey { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions_BaseUrl"></a> BaseUrl

```csharp
public string BaseUrl { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions_ContextTokens"></a> ContextTokens

```csharp
public int ContextTokens { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions_Model"></a> Model

```csharp
public string Model { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions_Provider"></a> Provider

```csharp
public ChatProvider Provider { get; set; }
```

#### Property Value

 [ChatProvider](DndMcpAICsharpFun.Infrastructure.Chat.ChatProvider.md)

### <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions_ReasoningEffort"></a> ReasoningEffort

OpenAI provider only: sent as <code>reasoning_effort</code> on every chat request. Empty sends nothing.

```csharp
public string? ReasoningEffort { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions_FromConfiguration_Microsoft_Extensions_Configuration_IConfiguration_"></a> FromConfiguration\(IConfiguration\)

Reads the section with the <code>Ollama:*</code> keys as fallback. The provider is parsed once, here.

```csharp
public static ChatModelOptions FromConfiguration(IConfiguration config)
```

#### Parameters

`config` [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration)

#### Returns

 [ChatModelOptions](DndMcpAICsharpFun.Infrastructure.Chat.ChatModelOptions.md)

