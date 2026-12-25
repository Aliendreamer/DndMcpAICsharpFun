# <a id="DndMcpAICsharpFun_Domain_SpecialPick"></a> Class SpecialPick

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A special facility picked by a contributor (`HeroId` null in fun mode).

```csharp
public sealed record SpecialPick : IEquatable<SpecialPick>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpecialPick](DndMcpAICsharpFun.Domain.SpecialPick.md)

#### Implements

[IEquatable<SpecialPick\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_SpecialPick__ctor_System_String_System_Nullable_System_Int64__DndMcpAICsharpFun_Features_Bastions_FacilitySpace_"></a> SpecialPick\(string, long?, FacilitySpace\)

A special facility picked by a contributor (`HeroId` null in fun mode).

```csharp
public SpecialPick(string Facility, long? HeroId, FacilitySpace Space)
```

#### Parameters

`Facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Space` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

## Properties

### <a id="DndMcpAICsharpFun_Domain_SpecialPick_BusyUntilDay"></a> BusyUntilDay

Day until which the facility is busy with an order; null when idle.

```csharp
public int? BusyUntilDay { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_SpecialPick_Facility"></a> Facility

```csharp
public string Facility { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_SpecialPick_HeroId"></a> HeroId

```csharp
public long? HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Domain_SpecialPick_Space"></a> Space

```csharp
public FacilitySpace Space { get; init; }
```

#### Property Value

 [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

