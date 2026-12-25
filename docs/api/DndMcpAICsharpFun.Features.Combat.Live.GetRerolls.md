# <a id="DndMcpAICsharpFun_Features_Combat_Live_GetRerolls"></a> Class GetRerolls

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Which rolls have an unused allowance right now. Answers `RerollsReply`.

```csharp
public sealed record GetRerolls : IRollMessage, ITableMessage, IEquatable<GetRerolls>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GetRerolls](DndMcpAICsharpFun.Features.Combat.Live.GetRerolls.md)

#### Implements

[IRollMessage](DndMcpAICsharpFun.Features.Combat.Live.IRollMessage.md), 
[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<GetRerolls\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_GetRerolls__ctor_System_Int64_"></a> GetRerolls\(long\)

Which rolls have an unused allowance right now. Answers `RerollsReply`.

```csharp
public GetRerolls(long CampaignId)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_GetRerolls_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

