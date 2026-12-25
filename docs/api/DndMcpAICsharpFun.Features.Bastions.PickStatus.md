# <a id="DndMcpAICsharpFun_Features_Bastions_PickStatus"></a> Class PickStatus

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

State of one pick in the layout; an unqualified pick is kept and flagged.

```csharp
public sealed record PickStatus : IEquatable<PickStatus>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PickStatus](DndMcpAICsharpFun.Features.Bastions.PickStatus.md)

#### Implements

[IEquatable<PickStatus\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_PickStatus__ctor_System_String_System_Nullable_System_Int64__System_Boolean_System_Boolean_System_String_"></a> PickStatus\(string, long?, bool, bool, string?\)

State of one pick in the layout; an unqualified pick is kept and flagged.

```csharp
public PickStatus(string Facility, long? HeroId, bool Special, bool Unqualified, string? Reason)
```

#### Parameters

`Facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Special` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Unqualified` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_PickStatus_Facility"></a> Facility

```csharp
public string Facility { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_PickStatus_HeroId"></a> HeroId

```csharp
public long? HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Bastions_PickStatus_Reason"></a> Reason

```csharp
public string? Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_PickStatus_Special"></a> Special

```csharp
public bool Special { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_PickStatus_Unqualified"></a> Unqualified

```csharp
public bool Unqualified { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

