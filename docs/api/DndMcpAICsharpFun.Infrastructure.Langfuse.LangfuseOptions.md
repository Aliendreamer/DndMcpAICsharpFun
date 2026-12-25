# <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions"></a> Class LangfuseOptions

Namespace: [DndMcpAICsharpFun.Infrastructure.Langfuse](DndMcpAICsharpFun.Infrastructure.Langfuse.md)  
Assembly: DndMcpAICsharpFun.dll  

The <code>Langfuse</code> section: where the UI is, how to call its API, and how long traces are kept.

```csharp
public sealed class LangfuseOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LangfuseOptions](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_Section"></a> Section

```csharp
public const string Section = "Langfuse"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_ApiConfigured"></a> ApiConfigured

Both keys and the API address are set: the real API client is used.

```csharp
public bool ApiConfigured { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_ApiUrl"></a> ApiUrl

The address the app uses to call the API (inside the compose network).

```csharp
public string? ApiUrl { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_Enabled"></a> Enabled

```csharp
public bool Enabled { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_HasApiKeys"></a> HasApiKeys

```csharp
public bool HasApiKeys { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_ProjectId"></a> ProjectId

```csharp
public string ProjectId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_PublicKey"></a> PublicKey

```csharp
public string? PublicKey { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_PublicUrl"></a> PublicUrl

The address a browser uses (for trace links).

```csharp
public string? PublicUrl { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_RetentionDays"></a> RetentionDays

```csharp
public int RetentionDays { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_SecretKey"></a> SecretKey

```csharp
public string? SecretKey { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_TraceUrl_System_String_"></a> TraceUrl\(string?\)

Link to a trace in the Langfuse UI; null when there is no public address or no trace id.

```csharp
public string? TraceUrl(string? traceId)
```

#### Parameters

`traceId` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

