# <a id="DndMcpAICsharpFun_Features_Crafting_MagicItemCraft"></a> Class MagicItemCraft

Namespace: [DndMcpAICsharpFun.Features.Crafting](DndMcpAICsharpFun.Features.Crafting.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic magic-item crafting result (XGE rarity table).

```csharp
public record MagicItemCraft : IEquatable<MagicItemCraft>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MagicItemCraft](DndMcpAICsharpFun.Features.Crafting.MagicItemCraft.md)

#### Implements

[IEquatable<MagicItemCraft\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Crafting_MagicItemCraft__ctor_DndMcpAICsharpFun_Features_Crafting_Rarity_System_Int32_System_Int32_"></a> MagicItemCraft\(Rarity, int, int\)

Deterministic magic-item crafting result (XGE rarity table).

```csharp
public MagicItemCraft(Rarity Rarity, int Workweeks, int GoldCostGp)
```

#### Parameters

`Rarity` [Rarity](DndMcpAICsharpFun.Features.Crafting.Rarity.md)

`Workweeks` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`GoldCostGp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Crafting_MagicItemCraft_GoldCostGp"></a> GoldCostGp

```csharp
public int GoldCostGp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Crafting_MagicItemCraft_Rarity"></a> Rarity

```csharp
public Rarity Rarity { get; init; }
```

#### Property Value

 [Rarity](DndMcpAICsharpFun.Features.Crafting.Rarity.md)

### <a id="DndMcpAICsharpFun_Features_Crafting_MagicItemCraft_Workweeks"></a> Workweeks

```csharp
public int Workweeks { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

