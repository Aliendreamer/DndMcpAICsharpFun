# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureBook"></a> Class TreasureBook

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

Every treasure table of the books on file.

```csharp
public sealed class TreasureBook
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TreasureBook](DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureBook.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureBook__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_TreasureTableDbRow__"></a> TreasureBook\(IReadOnlyList<TreasureTableDbRow\>\)

Every treasure table of the books on file.

```csharp
public TreasureBook(IReadOnlyList<TreasureTableDbRow> rows)
```

#### Parameters

`rows` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TreasureTableDbRow](DndMcpAICsharpFun.Domain.TreasureTableDbRow.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureBook_For_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Domain_Entities_TreasureTableKind_System_Double_"></a> For\(DndVersion, TreasureTableKind, double\)

The table of the band the challenge rating is in; only individual treasure and hoards have bands.

```csharp
public CanonicalTreasureTable? For(DndVersion edition, TreasureTableKind kind, double cr)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`kind` [TreasureTableKind](DndMcpAICsharpFun.Domain.Entities.TreasureTableKind.md)

`cr` [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Returns

 [CanonicalTreasureTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTreasureTable.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureBook_Has_DndMcpAICsharpFun_Domain_DndVersion_"></a> Has\(DndVersion\)

The books of the edition have treasure tables at all.

```csharp
public bool Has(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureBook_Items_DndMcpAICsharpFun_Domain_DndVersion_System_String_System_Nullable_DndMcpAICsharpFun_Domain_Entities_TreasureTheme__"></a> Items\(DndVersion, string, TreasureTheme?\)

The magic item tables of a rarity, of one theme or of every theme.

```csharp
public IReadOnlyList<CanonicalTreasureTable> Items(DndVersion edition, string rarity, TreasureTheme? theme)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`rarity` [string](https://learn.microsoft.com/dotnet/api/system.string)

`theme` [TreasureTheme](DndMcpAICsharpFun.Domain.Entities.TreasureTheme.md)?

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTreasureTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTreasureTable.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureBook_PrintedItems_DndMcpAICsharpFun_Domain_DndVersion_"></a> PrintedItems\(DndVersion\)

Every name the edition's magic item tables print.

```csharp
public IEnumerable<string> PrintedItems(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureBook_Table_DndMcpAICsharpFun_Domain_DndVersion_System_String_"></a> Table\(DndVersion, string\)

```csharp
public CanonicalTreasureTable? Table(DndVersion edition, string key)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [CanonicalTreasureTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTreasureTable.md)?

