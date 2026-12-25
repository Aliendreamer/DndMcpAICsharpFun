# <a id="DndMcpAICsharpFun_Domain_OpenShortRest"></a> Class OpenShortRest

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A short rest that is not finished yet, with what was rolled so far.

```csharp
public sealed record OpenShortRest : IEquatable<OpenShortRest>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OpenShortRest](DndMcpAICsharpFun.Domain.OpenShortRest.md)

#### Implements

[IEquatable<OpenShortRest\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_OpenShortRest__ctor_System_DateTime_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_RolledHitDie__System_Nullable_System_Int64__"></a> OpenShortRest\(DateTime, IReadOnlyList<RolledHitDie\>, long?\)

A short rest that is not finished yet, with what was rolled so far.

```csharp
public OpenShortRest(DateTime StartedAt, IReadOnlyList<RolledHitDie> Rolls, long? LogEntryId)
```

#### Parameters

`StartedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`Rolls` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RolledHitDie](DndMcpAICsharpFun.Domain.RolledHitDie.md)\>

`LogEntryId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_OpenShortRest_LogEntryId"></a> LogEntryId

```csharp
public long? LogEntryId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Domain_OpenShortRest_Rolls"></a> Rolls

```csharp
public IReadOnlyList<RolledHitDie> Rolls { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RolledHitDie](DndMcpAICsharpFun.Domain.RolledHitDie.md)\>

### <a id="DndMcpAICsharpFun_Domain_OpenShortRest_StartedAt"></a> StartedAt

```csharp
public DateTime StartedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

