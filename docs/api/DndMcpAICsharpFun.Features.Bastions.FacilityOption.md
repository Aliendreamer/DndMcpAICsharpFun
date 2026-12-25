# <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOption"></a> Class FacilityOption

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

Whether one contributor may take one special facility, and why not.

```csharp
public sealed record FacilityOption : IEquatable<FacilityOption>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FacilityOption](DndMcpAICsharpFun.Features.Bastions.FacilityOption.md)

#### Implements

[IEquatable<FacilityOption\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOption__ctor_System_Nullable_System_Int64__System_String_System_Boolean_System_String_"></a> FacilityOption\(long?, string, bool, string?\)

Whether one contributor may take one special facility, and why not.

```csharp
public FacilityOption(long? HeroId, string Facility, bool Qualifies, string? Reason)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Qualifies` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOption_Facility"></a> Facility

```csharp
public string Facility { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOption_HeroId"></a> HeroId

```csharp
public long? HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOption_Qualifies"></a> Qualifies

```csharp
public bool Qualifies { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOption_Reason"></a> Reason

```csharp
public string? Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

