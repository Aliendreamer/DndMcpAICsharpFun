# <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem"></a> Class CatalogItem

Namespace: [DndMcpAICsharpFun.Features.Equipment](DndMcpAICsharpFun.Features.Equipment.md)  
Assembly: DndMcpAICsharpFun.dll  

One pickable item: its type group, rarity ("Mundane" when it has none) and book. <code>WeaponCategory</code> is the
book's "simple" / "martial" value of a weapon; <code>Magic</code> is true for a magic item; <code>Price</code> is in copper pieces,
null when the book gives none.

```csharp
public sealed record CatalogItem : IEquatable<CatalogItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)

#### Implements

[IEquatable<CatalogItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem__ctor_System_String_System_String_System_String_System_String_System_String_System_Boolean_System_Boolean_System_Collections_Generic_IReadOnlyList_System_Int32__System_Boolean_System_Collections_Generic_IReadOnlyList_System_String__System_Nullable_System_Decimal__"></a> CatalogItem\(string, string, string, string, string?, bool, bool, IReadOnlyList<int\>?, bool, IReadOnlyList<string\>?, decimal?\)

One pickable item: its type group, rarity ("Mundane" when it has none) and book. <code>WeaponCategory</code> is the
book's "simple" / "martial" value of a weapon; <code>Magic</code> is true for a magic item; <code>Price</code> is in copper pieces,
null when the book gives none.

```csharp
public CatalogItem(string Name, string Category, string Rarity, string Source, string? WeaponCategory = null, bool Magic = false, bool RequiresAttunement = false, IReadOnlyList<int>? Bonuses = null, bool HasMastery = false, IReadOnlyList<string>? Properties = null, decimal? Price = null)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Category` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Rarity` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Source` [string](https://learn.microsoft.com/dotnet/api/system.string)

`WeaponCategory` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Magic` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`RequiresAttunement` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Bonuses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

`HasMastery` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Properties` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Price` [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_Bonuses"></a> Bonuses

```csharp
public IReadOnlyList<int>? Bonuses { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_Category"></a> Category

```csharp
public string Category { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_HasMastery"></a> HasMastery

```csharp
public bool HasMastery { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_IsMelee"></a> IsMelee

A melee weapon (the books' "Melee Weapon" item group).

```csharp
public bool IsMelee { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_Magic"></a> Magic

```csharp
public bool Magic { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_PlusKind"></a> PlusKind

The kind ("Armor", "Shield" or "Weapon") of a mundane armour, shield or weapon the picker may add a +N to;
null for anything else (magic items, tools, gear).

```csharp
public string? PlusKind { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_Price"></a> Price

```csharp
public decimal? Price { get; init; }
```

#### Property Value

 [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)?

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_Properties"></a> Properties

```csharp
public IReadOnlyList<string>? Properties { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_Rarity"></a> Rarity

```csharp
public string Rarity { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_RequiresAttunement"></a> RequiresAttunement

```csharp
public bool RequiresAttunement { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_Source"></a> Source

```csharp
public string Source { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Equipment_CatalogItem_WeaponCategory"></a> WeaponCategory

```csharp
public string? WeaponCategory { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

