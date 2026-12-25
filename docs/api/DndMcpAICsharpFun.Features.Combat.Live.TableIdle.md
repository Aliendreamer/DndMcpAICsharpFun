# <a id="DndMcpAICsharpFun_Features_Combat_Live_TableIdle"></a> Class TableIdle

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Sent by a table that has been idle; the parent answers `TableRetire` once it has forgotten it.

```csharp
public sealed record TableIdle : IEquatable<TableIdle>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TableIdle](DndMcpAICsharpFun.Features.Combat.Live.TableIdle.md)

#### Implements

[IEquatable<TableIdle\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_TableIdle__ctor_System_Int64_"></a> TableIdle\(long\)

Sent by a table that has been idle; the parent answers `TableRetire` once it has forgotten it.

```csharp
public TableIdle(long CampaignId)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_TableIdle_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

