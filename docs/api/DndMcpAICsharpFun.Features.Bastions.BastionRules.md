# <a id="DndMcpAICsharpFun_Features_Bastions_BastionRules"></a> Class BastionRules

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

The Bastion tables of the book. Empty (`IsEmpty`) when the tables are not in the store.

```csharp
public sealed record BastionRules : IEquatable<BastionRules>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionRules](DndMcpAICsharpFun.Features.Bastions.BastionRules.md)

#### Implements

[IEquatable<BastionRules\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRules__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_SlotRow__System_Collections_Generic_IReadOnlyDictionary_DndMcpAICsharpFun_Features_Bastions_FacilitySpace_DndMcpAICsharpFun_Features_Bastions_GpDays__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_EnlargeRow__System_Collections_Generic_IReadOnlyDictionary_System_String_DndMcpAICsharpFun_Features_Bastions_GpDays__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_BastionEvent__"></a> BastionRules\(IReadOnlyList<SlotRow\>, IReadOnlyDictionary<FacilitySpace, GpDays\>, IReadOnlyList<EnlargeRow\>, IReadOnlyDictionary<string, GpDays\>, IReadOnlyList<BastionEvent\>\)

The Bastion tables of the book. Empty (`IsEmpty`) when the tables are not in the store.

```csharp
public BastionRules(IReadOnlyList<SlotRow> SlotsByLevel, IReadOnlyDictionary<FacilitySpace, GpDays> AddCost, IReadOnlyList<EnlargeRow> Enlarge, IReadOnlyDictionary<string, GpDays> Crafting, IReadOnlyList<BastionEvent> Events)
```

#### Parameters

`SlotsByLevel` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SlotRow](DndMcpAICsharpFun.Features.Bastions.SlotRow.md)\>

`AddCost` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md), [GpDays](DndMcpAICsharpFun.Features.Bastions.GpDays.md)\>

`Enlarge` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EnlargeRow](DndMcpAICsharpFun.Features.Bastions.EnlargeRow.md)\>

`Crafting` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [GpDays](DndMcpAICsharpFun.Features.Bastions.GpDays.md)\>

`Events` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BastionEvent](DndMcpAICsharpFun.Features.Bastions.BastionEvent.md)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRules_Empty"></a> Empty

```csharp
public static readonly BastionRules Empty
```

#### Field Value

 [BastionRules](DndMcpAICsharpFun.Features.Bastions.BastionRules.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRules_AddCost"></a> AddCost

```csharp
public IReadOnlyDictionary<FacilitySpace, GpDays> AddCost { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md), [GpDays](DndMcpAICsharpFun.Features.Bastions.GpDays.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRules_Crafting"></a> Crafting

```csharp
public IReadOnlyDictionary<string, GpDays> Crafting { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [GpDays](DndMcpAICsharpFun.Features.Bastions.GpDays.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRules_Enlarge"></a> Enlarge

```csharp
public IReadOnlyList<EnlargeRow> Enlarge { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EnlargeRow](DndMcpAICsharpFun.Features.Bastions.EnlargeRow.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRules_Events"></a> Events

```csharp
public IReadOnlyList<BastionEvent> Events { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BastionEvent](DndMcpAICsharpFun.Features.Bastions.BastionEvent.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRules_IsEmpty"></a> IsEmpty

True when none of the tables was found.

```csharp
public bool IsEmpty { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRules_SlotsByLevel"></a> SlotsByLevel

```csharp
public IReadOnlyList<SlotRow> SlotsByLevel { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SlotRow](DndMcpAICsharpFun.Features.Bastions.SlotRow.md)\>

