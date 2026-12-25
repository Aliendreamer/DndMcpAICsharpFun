# <a id="DndMcpAICsharpFun_Features_Encounters_BudgetBand"></a> Class BudgetBand

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

One band of the party's budget: its XP (2014: where it starts; 2024: the most it takes) and the strongest CR
that fits that as 1, 2 or 4 equal monsters.

```csharp
public sealed record BudgetBand : IEquatable<BudgetBand>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BudgetBand](DndMcpAICsharpFun.Features.Encounters.BudgetBand.md)

#### Implements

[IEquatable<BudgetBand\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_BudgetBand__ctor_DndMcpAICsharpFun_Features_Encounters_Difficulty_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_BudgetExample__"></a> BudgetBand\(Difficulty, int, IReadOnlyList<BudgetExample\>\)

One band of the party's budget: its XP (2014: where it starts; 2024: the most it takes) and the strongest CR
that fits that as 1, 2 or 4 equal monsters.

```csharp
public BudgetBand(Difficulty Band, int Xp, IReadOnlyList<BudgetExample> Examples)
```

#### Parameters

`Band` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`Xp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Examples` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BudgetExample](DndMcpAICsharpFun.Features.Encounters.BudgetExample.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_BudgetBand_Band"></a> Band

```csharp
public Difficulty Band { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_BudgetBand_Examples"></a> Examples

```csharp
public IReadOnlyList<BudgetExample> Examples { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BudgetExample](DndMcpAICsharpFun.Features.Encounters.BudgetExample.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_BudgetBand_Xp"></a> Xp

```csharp
public int Xp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

