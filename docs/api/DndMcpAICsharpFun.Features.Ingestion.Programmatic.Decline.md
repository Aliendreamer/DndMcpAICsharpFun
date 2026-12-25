# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Decline"></a> Class Decline

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

A recorded verdict that an entity is junk (e.g. an art credit parsed as lore). A declined entity stays in the canonical
file with disposition <code>Declined</code> and is never ingested.

```csharp
public sealed record Decline : IEquatable<Decline>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Decline](DndMcpAICsharpFun.Features.Ingestion.Programmatic.Decline.md)

#### Implements

[IEquatable<Decline\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Decline__ctor_System_String_System_String_System_DateTimeOffset_"></a> Decline\(string, string, DateTimeOffset\)

A recorded verdict that an entity is junk (e.g. an art credit parsed as lore). A declined entity stays in the canonical
file with disposition <code>Declined</code> and is never ingested.

```csharp
public Decline(string EntityId, string Reason, DateTimeOffset At)
```

#### Parameters

`EntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

`At` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Decline_At"></a> At

```csharp
public DateTimeOffset At { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Decline_EntityId"></a> EntityId

```csharp
public string EntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Decline_Reason"></a> Reason

```csharp
public string Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

