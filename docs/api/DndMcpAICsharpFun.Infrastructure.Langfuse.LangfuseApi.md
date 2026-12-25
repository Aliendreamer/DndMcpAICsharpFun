# <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseApi"></a> Class LangfuseApi

Namespace: [DndMcpAICsharpFun.Infrastructure.Langfuse](DndMcpAICsharpFun.Infrastructure.Langfuse.md)  
Assembly: DndMcpAICsharpFun.dll  

Langfuse API calls. Scores, datasets, dataset items and trace delete go through the zborek SDK client;
the SDK has no observation list, so only that one uses our own `HttpClient`
against the public REST API (Basic auth, public key and secret key).

```csharp
public sealed class LangfuseApi : ILangfuseApi
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LangfuseApi](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseApi.md)

#### Implements

[ILangfuseApi](DndMcpAICsharpFun.Infrastructure.Langfuse.ILangfuseApi.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseApi__ctor_zborek_Langfuse_Client_ILangfuseClient_System_Net_Http_HttpClient_"></a> LangfuseApi\(ILangfuseClient, HttpClient\)

Langfuse API calls. Scores, datasets, dataset items and trace delete go through the zborek SDK client;
the SDK has no observation list, so only that one uses our own `HttpClient`
against the public REST API (Basic auth, public key and secret key).

```csharp
public LangfuseApi(ILangfuseClient sdk, HttpClient http)
```

#### Parameters

`sdk` ILangfuseClient

`http` [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseApi_ClientName"></a> ClientName

```csharp
public const string ClientName = "langfuse-rest"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseApi_Configure_System_Net_Http_HttpClient_DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions_"></a> Configure\(HttpClient, LangfuseOptions\)

Sets the base address and Basic auth header on the REST client.

```csharp
public static void Configure(HttpClient client, LangfuseOptions options)
```

#### Parameters

`client` [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

`options` [LangfuseOptions](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseOptions.md)

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseApi_DeleteTracesOlderThanAsync_System_DateTimeOffset_System_Threading_CancellationToken_"></a> DeleteTracesOlderThanAsync\(DateTimeOffset, CancellationToken\)

Deletes every trace older than the cutoff, paging until none are left. Returns how many.

```csharp
public Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct)
```

#### Parameters

`cutoff` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseApi_GetDatasetIdAsync_System_String_System_Threading_CancellationToken_"></a> GetDatasetIdAsync\(string, CancellationToken\)

The dataset's Langfuse id, or null when no dataset has that name. Other failures throw.

```csharp
public Task<string?> GetDatasetIdAsync(string name, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseApi_ScoreAsync_System_String_System_String_System_Double_System_Threading_CancellationToken_System_String_"></a> ScoreAsync\(string, string, double, CancellationToken, string?\)

```csharp
public Task ScoreAsync(string traceId, string name, double value, CancellationToken ct, string? observationId = null)
```

#### Parameters

`traceId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` [double](https://learn.microsoft.com/dotnet/api/system.double)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`observationId` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseApi_ScoreAsync_System_String_System_String_System_String_System_Threading_CancellationToken_System_String_"></a> ScoreAsync\(string, string, string, CancellationToken, string?\)

```csharp
public Task ScoreAsync(string traceId, string name, string category, CancellationToken ct, string? observationId = null)
```

#### Parameters

`traceId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`category` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`observationId` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseApi_UpsertDatasetItemAsync_System_String_System_String_System_String_System_String_System_Threading_CancellationToken_"></a> UpsertDatasetItemAsync\(string, string, string, string?, CancellationToken\)

Creates the dataset when needed, then upserts the item by id.

```csharp
public Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct)
```

#### Parameters

`dataset` [string](https://learn.microsoft.com/dotnet/api/system.string)

`itemId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`input` [string](https://learn.microsoft.com/dotnet/api/system.string)

`expected` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

