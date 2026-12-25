# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Approval"></a> Class Approval

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

An admin's sign-off that an entity with failing checks is acceptable. <code class="paramref">WaivedChecks</code> names the
failed checks the admin saw and waived at approval time; a later run failing any other check sends the entity back
to review. A missing list (legacy approvals) waives nothing — such an approval must be re-done.

```csharp
public sealed record Approval : IEquatable<Approval>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Approval](DndMcpAICsharpFun.Features.Ingestion.Programmatic.Approval.md)

#### Implements

[IEquatable<Approval\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Approval__ctor_System_String_System_String_System_DateTimeOffset_System_Collections_Generic_IReadOnlyList_System_String__"></a> Approval\(string, string, DateTimeOffset, IReadOnlyList<string\>?\)

An admin's sign-off that an entity with failing checks is acceptable. <code class="paramref">WaivedChecks</code> names the
failed checks the admin saw and waived at approval time; a later run failing any other check sends the entity back
to review. A missing list (legacy approvals) waives nothing — such an approval must be re-done.

```csharp
public Approval(string EntityId, string Reason, DateTimeOffset At, IReadOnlyList<string>? WaivedChecks = null)
```

#### Parameters

`EntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

`At` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`WaivedChecks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Approval_At"></a> At

```csharp
public DateTimeOffset At { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Approval_EntityId"></a> EntityId

```csharp
public string EntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Approval_Reason"></a> Reason

```csharp
public string Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_Approval_WaivedChecks"></a> WaivedChecks

```csharp
public IReadOnlyList<string>? WaivedChecks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

