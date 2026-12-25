# <a id="DndMcpAICsharpFun_Infrastructure_AiTelemetry"></a> Class AiTelemetry

Namespace: [DndMcpAICsharpFun.Infrastructure](DndMcpAICsharpFun.Infrastructure.md)  
Assembly: DndMcpAICsharpFun.dll  

Telemetry for model calls: one source/meter name, and the standard pipeline pieces. MEAI's
<code>FunctionInvokingChatClient</code> takes its `ActivitySource` from the client it wraps
(<code>GetService&lt;ActivitySource&gt;()</code>), so the OpenTelemetry client must sit INSIDE function invocation;
otherwise there are no per-tool spans.

```csharp
public static class AiTelemetry
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AiTelemetry](DndMcpAICsharpFun.Infrastructure.AiTelemetry.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_AiTelemetry_SourceName"></a> SourceName

```csharp
public const string SourceName = "DndMcpAICsharpFun.AI"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_AiTelemetry_UseAiTelemetry_Microsoft_Extensions_AI_ChatClientBuilder_Microsoft_Extensions_Logging_ILoggerFactory_System_Boolean_"></a> UseAiTelemetry\(ChatClientBuilder, ILoggerFactory?, bool\)

Adds the trace/metric client and Debug-level call logging. Call it after UseFunctionInvocation (or with no
function invocation at all) so it is the inner client; prompt and completion text is only recorded when
<code class="paramref">sensitiveData</code> is on.

```csharp
public static ChatClientBuilder UseAiTelemetry(this ChatClientBuilder builder, ILoggerFactory? loggerFactory, bool sensitiveData)
```

#### Parameters

`builder` ChatClientBuilder

`loggerFactory` [ILoggerFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerfactory)?

`sensitiveData` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 ChatClientBuilder

