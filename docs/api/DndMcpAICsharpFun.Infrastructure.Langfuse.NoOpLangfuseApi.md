# <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_NoOpLangfuseApi"></a> Class NoOpLangfuseApi

Namespace: [DndMcpAICsharpFun.Infrastructure.Langfuse](DndMcpAICsharpFun.Infrastructure.Langfuse.md)  
Assembly: DndMcpAICsharpFun.dll  

Used when no API keys are set: every call does nothing.

```csharp
public sealed class NoOpLangfuseApi : ILangfuseApi
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NoOpLangfuseApi](DndMcpAICsharpFun.Infrastructure.Langfuse.NoOpLangfuseApi.md)

#### Implements

[ILangfuseApi](DndMcpAICsharpFun.Infrastructure.Langfuse.ILangfuseApi.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_NoOpLangfuseApi_DeleteTracesOlderThanAsync_System_DateTimeOffset_System_Threading_CancellationToken_"></a> DeleteTracesOlderThanAsync\(DateTimeOffset, CancellationToken\)

Deletes every trace older than the cutoff, paging until none are left. Returns how many.

```csharp
public Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct)
```

#### Parameters

`cutoff` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_NoOpLangfuseApi_GetDatasetIdAsync_System_String_System_Threading_CancellationToken_"></a> GetDatasetIdAsync\(string, CancellationToken\)

The dataset's Langfuse id, or null when no dataset has that name. Other failures throw.

```csharp
public Task<string?> GetDatasetIdAsync(string name, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_NoOpLangfuseApi_ScoreAsync_System_String_System_String_System_Double_System_Threading_CancellationToken_System_String_"></a> ScoreAsync\(string, string, double, CancellationToken, string?\)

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

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_NoOpLangfuseApi_ScoreAsync_System_String_System_String_System_String_System_Threading_CancellationToken_System_String_"></a> ScoreAsync\(string, string, string, CancellationToken, string?\)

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

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_NoOpLangfuseApi_UpsertDatasetItemAsync_System_String_System_String_System_String_System_String_System_Threading_CancellationToken_"></a> UpsertDatasetItemAsync\(string, string, string, string?, CancellationToken\)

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

