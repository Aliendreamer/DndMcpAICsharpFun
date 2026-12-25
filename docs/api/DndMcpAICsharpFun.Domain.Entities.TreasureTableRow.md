# <a id="DndMcpAICsharpFun_Domain_Entities_TreasureTableRow"></a> Class TreasureTableRow

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

What a roll from <code class="paramref">From</code> to <code class="paramref">To</code> gives.

```csharp
public sealed record TreasureTableRow : IEquatable<TreasureTableRow>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TreasureTableRow](DndMcpAICsharpFun.Domain.Entities.TreasureTableRow.md)

#### Implements

[IEquatable<TreasureTableRow\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureTableRow__ctor_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_TreasureDice__DndMcpAICsharpFun_Domain_Entities_TreasureDraw_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_TreasureDraw__System_Collections_Generic_IReadOnlyList_System_String__System_String_"></a> TreasureTableRow\(int, int, IReadOnlyList<TreasureDice\>?, TreasureDraw?, IReadOnlyList<TreasureDraw\>?, IReadOnlyList<string\>?, string?\)

What a roll from <code class="paramref">From</code> to <code class="paramref">To</code> gives.

```csharp
public TreasureTableRow(int From, int To, IReadOnlyList<TreasureDice>? Coins = null, TreasureDraw? Valuables = null, IReadOnlyList<TreasureDraw>? Items = null, IReadOnlyList<string>? Names = null, string? Rarity = null)
```

#### Parameters

`From` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`To` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Coins` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TreasureDice](DndMcpAICsharpFun.Domain.Entities.TreasureDice.md)\>?

`Valuables` [TreasureDraw](DndMcpAICsharpFun.Domain.Entities.TreasureDraw.md)?

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TreasureDraw](DndMcpAICsharpFun.Domain.Entities.TreasureDraw.md)\>?

`Names` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

One name, or several of which one is picked evenly.

`Rarity` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The rarity of the item to roll next (2024).

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureTableRow_Coins"></a> Coins

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyList<TreasureDice>? Coins { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TreasureDice](DndMcpAICsharpFun.Domain.Entities.TreasureDice.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureTableRow_From"></a> From

```csharp
public int From { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureTableRow_Items"></a> Items

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyList<TreasureDraw>? Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TreasureDraw](DndMcpAICsharpFun.Domain.Entities.TreasureDraw.md)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureTableRow_Names"></a> Names

One name, or several of which one is picked evenly.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyList<string>? Names { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureTableRow_Rarity"></a> Rarity

The rarity of the item to roll next (2024).

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Rarity { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureTableRow_To"></a> To

```csharp
public int To { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureTableRow_Valuables"></a> Valuables

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public TreasureDraw? Valuables { get; init; }
```

#### Property Value

 [TreasureDraw](DndMcpAICsharpFun.Domain.Entities.TreasureDraw.md)?

