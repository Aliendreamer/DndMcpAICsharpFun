# <a id="DndMcpAICsharpFun_Features_Bastions_BastionPlan"></a> Class BastionPlan

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

The engine's answer for a layout: slots, options, pick flags, build totals and how they add up.

```csharp
public sealed record BastionPlan : IEquatable<BastionPlan>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionPlan](DndMcpAICsharpFun.Features.Bastions.BastionPlan.md)

#### Implements

[IEquatable<BastionPlan\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionPlan__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_ContributorSlots__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_FacilityOption__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_PickStatus__System_Int32_System_Int32_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_String__"></a> BastionPlan\(IReadOnlyList<ContributorSlots\>, IReadOnlyList<FacilityOption\>, IReadOnlyList<PickStatus\>, int, int, string, string, IReadOnlyList<string\>\)

The engine's answer for a layout: slots, options, pick flags, build totals and how they add up.

```csharp
public BastionPlan(IReadOnlyList<ContributorSlots> Slots, IReadOnlyList<FacilityOption> Options, IReadOnlyList<PickStatus> Picks, int TotalGp, int TotalDays, string GpBreakdown, string DaysBreakdown, IReadOnlyList<string> Warnings)
```

#### Parameters

`Slots` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ContributorSlots](DndMcpAICsharpFun.Features.Bastions.ContributorSlots.md)\>

`Options` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityOption](DndMcpAICsharpFun.Features.Bastions.FacilityOption.md)\>

`Picks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PickStatus](DndMcpAICsharpFun.Features.Bastions.PickStatus.md)\>

`TotalGp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TotalDays` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`GpBreakdown` [string](https://learn.microsoft.com/dotnet/api/system.string)

`DaysBreakdown` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Warnings` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionPlan_DaysBreakdown"></a> DaysBreakdown

```csharp
public string DaysBreakdown { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionPlan_GpBreakdown"></a> GpBreakdown

```csharp
public string GpBreakdown { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionPlan_Options"></a> Options

```csharp
public IReadOnlyList<FacilityOption> Options { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityOption](DndMcpAICsharpFun.Features.Bastions.FacilityOption.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionPlan_Picks"></a> Picks

```csharp
public IReadOnlyList<PickStatus> Picks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PickStatus](DndMcpAICsharpFun.Features.Bastions.PickStatus.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionPlan_Slots"></a> Slots

```csharp
public IReadOnlyList<ContributorSlots> Slots { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ContributorSlots](DndMcpAICsharpFun.Features.Bastions.ContributorSlots.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionPlan_TotalDays"></a> TotalDays

```csharp
public int TotalDays { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionPlan_TotalGp"></a> TotalGp

```csharp
public int TotalGp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionPlan_Warnings"></a> Warnings

```csharp
public IReadOnlyList<string> Warnings { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

