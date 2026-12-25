# <a id="DndMcpAICsharpFun_Features_Crafting_MagicItemCraft2024"></a> Class MagicItemCraft2024

Namespace: [DndMcpAICsharpFun.Features.Crafting](DndMcpAICsharpFun.Features.Crafting.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic 2024 magic-item crafting result (DMG 2024 "Magic Item Crafting Time and Cost").

```csharp
public record MagicItemCraft2024 : IEquatable<MagicItemCraft2024>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MagicItemCraft2024](DndMcpAICsharpFun.Features.Crafting.MagicItemCraft2024.md)

#### Implements

[IEquatable<MagicItemCraft2024\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Crafting_MagicItemCraft2024__ctor_DndMcpAICsharpFun_Features_Crafting_Rarity_System_Int32_System_Int32_"></a> MagicItemCraft2024\(Rarity, int, int\)

Deterministic 2024 magic-item crafting result (DMG 2024 "Magic Item Crafting Time and Cost").

```csharp
public MagicItemCraft2024(Rarity Rarity, int Days, int GoldCostGp)
```

#### Parameters

`Rarity` [Rarity](DndMcpAICsharpFun.Features.Crafting.Rarity.md)

`Days` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`GoldCostGp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Crafting_MagicItemCraft2024_Days"></a> Days

```csharp
public int Days { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Crafting_MagicItemCraft2024_GoldCostGp"></a> GoldCostGp

```csharp
public int GoldCostGp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Crafting_MagicItemCraft2024_Rarity"></a> Rarity

```csharp
public Rarity Rarity { get; init; }
```

#### Property Value

 [Rarity](DndMcpAICsharpFun.Features.Crafting.Rarity.md)

