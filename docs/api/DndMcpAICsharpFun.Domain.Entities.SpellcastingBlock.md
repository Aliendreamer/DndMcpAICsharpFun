# <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock"></a> Class SpellcastingBlock

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SpellcastingBlock : IEquatable<SpellcastingBlock>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellcastingBlock](DndMcpAICsharpFun.Domain.Entities.SpellcastingBlock.md)

#### Implements

[IEquatable<SpellcastingBlock\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock__ctor_DndMcpAICsharpFun_Domain_Entities_SpellcastingType_System_String_System_Boolean_System_Nullable_DndMcpAICsharpFun_Domain_Entities_SpellPreparation__System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_System_Int32__System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_SpellSlotsRow__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_PactSlotRow__"></a> SpellcastingBlock\(SpellcastingType, string?, bool, SpellPreparation?, IReadOnlyList<int\>?, IReadOnlyList<int\>?, string?, IReadOnlyList<SpellSlotsRow\>?, IReadOnlyList<PactSlotRow\>?\)

```csharp
public SpellcastingBlock(SpellcastingType Type, string? Ability, bool RitualCasting = false, SpellPreparation? Preparation = null, IReadOnlyList<int>? CantripsKnownByLevel = null, IReadOnlyList<int>? SpellsKnownByLevel = null, string? SpellList = null, IReadOnlyList<SpellSlotsRow>? SpellSlotsByLevel = null, IReadOnlyList<PactSlotRow>? PactSlotsByLevel = null)
```

#### Parameters

`Type` [SpellcastingType](DndMcpAICsharpFun.Domain.Entities.SpellcastingType.md)

`Ability` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`RitualCasting` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Preparation` [SpellPreparation](DndMcpAICsharpFun.Domain.Entities.SpellPreparation.md)?

`CantripsKnownByLevel` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

`SpellsKnownByLevel` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

`SpellList` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`SpellSlotsByLevel` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SpellSlotsRow](DndMcpAICsharpFun.Domain.Entities.SpellSlotsRow.md)\>?

`PactSlotsByLevel` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PactSlotRow](DndMcpAICsharpFun.Domain.Entities.PactSlotRow.md)\>?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock_Ability"></a> Ability

```csharp
public string? Ability { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock_CantripsKnownByLevel"></a> CantripsKnownByLevel

```csharp
public IReadOnlyList<int>? CantripsKnownByLevel { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock_PactSlotsByLevel"></a> PactSlotsByLevel

```csharp
public IReadOnlyList<PactSlotRow>? PactSlotsByLevel { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PactSlotRow](DndMcpAICsharpFun.Domain.Entities.PactSlotRow.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock_Preparation"></a> Preparation

```csharp
public SpellPreparation? Preparation { get; init; }
```

#### Property Value

 [SpellPreparation](DndMcpAICsharpFun.Domain.Entities.SpellPreparation.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock_RitualCasting"></a> RitualCasting

```csharp
public bool RitualCasting { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock_SpellList"></a> SpellList

```csharp
public string? SpellList { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock_SpellSlotsByLevel"></a> SpellSlotsByLevel

```csharp
public IReadOnlyList<SpellSlotsRow>? SpellSlotsByLevel { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SpellSlotsRow](DndMcpAICsharpFun.Domain.Entities.SpellSlotsRow.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock_SpellsKnownByLevel"></a> SpellsKnownByLevel

```csharp
public IReadOnlyList<int>? SpellsKnownByLevel { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_SpellcastingBlock_Type"></a> Type

```csharp
public SpellcastingType Type { get; init; }
```

#### Property Value

 [SpellcastingType](DndMcpAICsharpFun.Domain.Entities.SpellcastingType.md)

