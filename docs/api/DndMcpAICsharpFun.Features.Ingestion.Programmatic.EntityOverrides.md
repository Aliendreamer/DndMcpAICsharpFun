# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides"></a> Class EntityOverrides

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record EntityOverrides : IEquatable<EntityOverrides>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

#### Implements

[IEquatable<EntityOverrides\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Programmatic_Approval__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Programmatic_Decline__"></a> EntityOverrides\(IReadOnlyList<FieldOverride\>, IReadOnlyList<Approval\>, IReadOnlyList<Decline\>\)

```csharp
public EntityOverrides(IReadOnlyList<FieldOverride> Overrides, IReadOnlyList<Approval> Approvals, IReadOnlyList<Decline> Declines = null)
```

#### Parameters

`Overrides` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FieldOverride](DndMcpAICsharpFun.Features.Ingestion.Programmatic.FieldOverride.md)\>

`Approvals` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Approval](DndMcpAICsharpFun.Features.Ingestion.Programmatic.Approval.md)\>

`Declines` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Decline](DndMcpAICsharpFun.Features.Ingestion.Programmatic.Decline.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_Approvals"></a> Approvals

```csharp
public IReadOnlyList<Approval> Approvals { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Approval](DndMcpAICsharpFun.Features.Ingestion.Programmatic.Approval.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_Declines"></a> Declines

Entities declared junk by record; never null (an old file without the key loads as empty).

```csharp
public IReadOnlyList<Decline> Declines { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Decline](DndMcpAICsharpFun.Features.Ingestion.Programmatic.Decline.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_Empty"></a> Empty

```csharp
public static EntityOverrides Empty { get; }
```

#### Property Value

 [EntityOverrides](DndMcpAICsharpFun.Features.Ingestion.Programmatic.EntityOverrides.md)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_EntityOverrides_Overrides"></a> Overrides

```csharp
public IReadOnlyList<FieldOverride> Overrides { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FieldOverride](DndMcpAICsharpFun.Features.Ingestion.Programmatic.FieldOverride.md)\>

