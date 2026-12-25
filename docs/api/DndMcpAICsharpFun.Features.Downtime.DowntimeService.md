# <a id="DndMcpAICsharpFun_Features_Downtime_DowntimeService"></a> Class DowntimeService

Namespace: [DndMcpAICsharpFun.Features.Downtime](DndMcpAICsharpFun.Features.Downtime.md)  
Assembly: DndMcpAICsharpFun.dll  

Retrieves downtime/crafting rule prose for a universal (non-campaign, non-user) activity, scoped to
the downtime source books so unrelated prose is excluded, and returns cited passages for the chat
persona to compose into a plan. Not ownership-gated. Does NOT call an LLM.

```csharp
public sealed class DowntimeService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DowntimeService](DndMcpAICsharpFun.Features.Downtime.DowntimeService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Downtime_DowntimeService__ctor_DndMcpAICsharpFun_Features_Retrieval_IRagRetrievalService_"></a> DowntimeService\(IRagRetrievalService\)

Retrieves downtime/crafting rule prose for a universal (non-campaign, non-user) activity, scoped to
the downtime source books so unrelated prose is excluded, and returns cited passages for the chat
persona to compose into a plan. Not ownership-gated. Does NOT call an LLM.

```csharp
public DowntimeService(IRagRetrievalService rag)
```

#### Parameters

`rag` [IRagRetrievalService](DndMcpAICsharpFun.Features.Retrieval.IRagRetrievalService.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Downtime_DowntimeService_PlanAsync_System_String_System_Nullable_DndMcpAICsharpFun_Domain_DndVersion__System_Threading_CancellationToken_"></a> PlanAsync\(string, DndVersion?, CancellationToken\)

```csharp
public Task<DowntimePlanResult> PlanAsync(string activity, DndVersion? edition, CancellationToken ct)
```

#### Parameters

`activity` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DowntimePlanResult](DndMcpAICsharpFun.Features.Downtime.DowntimePlanResult.md)\>

