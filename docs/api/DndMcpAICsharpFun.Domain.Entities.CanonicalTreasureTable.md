# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable"></a> Class CanonicalTreasureTable

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

One table of a book file's <code>treasureTables</code>.

```csharp
public sealed record CanonicalTreasureTable : IEquatable<CanonicalTreasureTable>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalTreasureTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTreasureTable.md)

#### Implements

[IEquatable<CanonicalTreasureTable\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_TreasureTableKind_System_String_System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_System_Nullable_DndMcpAICsharpFun_Domain_Entities_TreasureTheme__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_TreasureDice__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_TreasureTableRow__"></a> CanonicalTreasureTable\(string, TreasureTableKind, string, int?, int?, int?, string?, TreasureTheme?, IReadOnlyList<TreasureDice\>?, IReadOnlyList<TreasureTableRow\>\)

One table of a book file's <code>treasureTables</code>.

```csharp
public CanonicalTreasureTable(string EntityId, TreasureTableKind Kind, string Key, int? FromCr = null, int? ToCr = null, int? Worth = null, string? Rarity = null, TreasureTheme? Theme = null, IReadOnlyList<TreasureDice>? Coins = null, IReadOnlyList<TreasureTableRow> Rows = null)
```

#### Parameters

`EntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

The entry of the book that prints the table.

`Kind` [TreasureTableKind](DndMcpAICsharpFun.Domain.Entities.TreasureTableKind.md)

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

The name other tables draw from it by; unique in the file.

`FromCr` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`ToCr` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

Null: the band has no upper end.

`Worth` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

What each gemstone or art object of the table is worth, in gold pieces.

`Rarity` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Theme` [TreasureTheme](DndMcpAICsharpFun.Domain.Entities.TreasureTheme.md)?

`Coins` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TreasureDice](DndMcpAICsharpFun.Domain.Entities.TreasureDice.md)\>?

The coins every hoard of the band has.

`Rows` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TreasureTableRow](DndMcpAICsharpFun.Domain.Entities.TreasureTableRow.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable_Coins"></a> Coins

The coins every hoard of the band has.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyList<TreasureDice>? Coins { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TreasureDice](DndMcpAICsharpFun.Domain.Entities.TreasureDice.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable_EntityId"></a> EntityId

The entry of the book that prints the table.

```csharp
public string EntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable_FromCr"></a> FromCr

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? FromCr { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable_Key"></a> Key

The name other tables draw from it by; unique in the file.

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable_Kind"></a> Kind

```csharp
public TreasureTableKind Kind { get; init; }
```

#### Property Value

 [TreasureTableKind](DndMcpAICsharpFun.Domain.Entities.TreasureTableKind.md)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable_Rarity"></a> Rarity

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Rarity { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable_Rows"></a> Rows

```csharp
public IReadOnlyList<TreasureTableRow> Rows { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TreasureTableRow](DndMcpAICsharpFun.Domain.Entities.TreasureTableRow.md)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable_Theme"></a> Theme

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public TreasureTheme? Theme { get; init; }
```

#### Property Value

 [TreasureTheme](DndMcpAICsharpFun.Domain.Entities.TreasureTheme.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable_ToCr"></a> ToCr

Null: the band has no upper end.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? ToCr { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalTreasureTable_Worth"></a> Worth

What each gemstone or art object of the table is worth, in gold pieces.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? Worth { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

