# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_ItemNames"></a> Class ItemNames

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

What the items of an edition are called, which `Item` reads: the names "Give magic item" offers,
the kinds a +N goes on, the armours and the names the treasure tables print. All are compared without case.

```csharp
public sealed record ItemNames : IEquatable<ItemNames>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ItemNames](DndMcpAICsharpFun.Features.Encounters.Treasure.ItemNames.md)

#### Implements

[IEquatable<ItemNames\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_ItemNames__ctor_System_Collections_Frozen_FrozenSet_System_String__System_Collections_Frozen_FrozenSet_System_String__System_Collections_Frozen_FrozenSet_System_String__System_Collections_Frozen_FrozenSet_System_String__"></a> ItemNames\(FrozenSet<string\>, FrozenSet<string\>, FrozenSet<string\>, FrozenSet<string\>\)

What the items of an edition are called, which `Item` reads: the names "Give magic item" offers,
the kinds a +N goes on, the armours and the names the treasure tables print. All are compared without case.

```csharp
public ItemNames(FrozenSet<string> Gifts, FrozenSet<string> Kinds, FrozenSet<string> Armours, FrozenSet<string> Printed)
```

#### Parameters

`Gifts` [FrozenSet](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozenset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Kinds` [FrozenSet](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozenset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Armours` [FrozenSet](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozenset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Printed` [FrozenSet](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozenset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_ItemNames_Armours"></a> Armours

```csharp
public FrozenSet<string> Armours { get; init; }
```

#### Property Value

 [FrozenSet](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozenset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_ItemNames_Gifts"></a> Gifts

```csharp
public FrozenSet<string> Gifts { get; init; }
```

#### Property Value

 [FrozenSet](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozenset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_ItemNames_Kinds"></a> Kinds

```csharp
public FrozenSet<string> Kinds { get; init; }
```

#### Property Value

 [FrozenSet](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozenset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_ItemNames_Printed"></a> Printed

```csharp
public FrozenSet<string> Printed { get; init; }
```

#### Property Value

 [FrozenSet](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozenset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_ItemNames_Of_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Equipment_CatalogItem__DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureBook_DndMcpAICsharpFun_Domain_DndVersion_"></a> Of\(IReadOnlyList<CatalogItem\>, TreasureBook, DndVersion\)

```csharp
public static ItemNames Of(IReadOnlyList<CatalogItem> catalog, TreasureBook book, DndVersion edition)
```

#### Parameters

`catalog` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

`book` [TreasureBook](DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureBook.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [ItemNames](DndMcpAICsharpFun.Features.Encounters.Treasure.ItemNames.md)

