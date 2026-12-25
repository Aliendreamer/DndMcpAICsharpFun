# <a id="DndMcpAICsharpFun_Domain_BasicPick"></a> Class BasicPick

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A basic facility at its current `Space`; `BuiltAs` is the space it was first built at
(null = never enlarged), so the price is the add cost plus the enlarge steps.

```csharp
public sealed record BasicPick : IEquatable<BasicPick>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BasicPick](DndMcpAICsharpFun.Domain.BasicPick.md)

#### Implements

[IEquatable<BasicPick\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_BasicPick__ctor_System_String_DndMcpAICsharpFun_Features_Bastions_FacilitySpace_System_Boolean_System_Nullable_DndMcpAICsharpFun_Features_Bastions_FacilitySpace__"></a> BasicPick\(string, FacilitySpace, bool, FacilitySpace?\)

A basic facility at its current `Space`; `BuiltAs` is the space it was first built at
(null = never enlarged), so the price is the add cost plus the enlarge steps.

```csharp
public BasicPick(string Facility, FacilitySpace Space, bool Free, FacilitySpace? BuiltAs = null)
```

#### Parameters

`Facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Space` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

`Free` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`BuiltAs` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_BasicPick_BuiltAs"></a> BuiltAs

```csharp
public FacilitySpace? BuiltAs { get; init; }
```

#### Property Value

 [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)?

### <a id="DndMcpAICsharpFun_Domain_BasicPick_Facility"></a> Facility

```csharp
public string Facility { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_BasicPick_Free"></a> Free

```csharp
public bool Free { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_BasicPick_Space"></a> Space

```csharp
public FacilitySpace Space { get; init; }
```

#### Property Value

 [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

