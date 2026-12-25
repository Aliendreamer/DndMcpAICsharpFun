# <a id="DndMcpAICsharpFun_Features_Dice_PoolResult"></a> Class PoolResult

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

A pool roll: every die rolled (d20 first, then sizes ascending) and the total of the kept ones plus the bonus.

```csharp
public sealed record PoolResult : IEquatable<PoolResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PoolResult](DndMcpAICsharpFun.Features.Dice.PoolResult.md)

#### Implements

[IEquatable<PoolResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_PoolResult__ctor_DndMcpAICsharpFun_Features_Dice_DicePool_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Dice_RolledDie__System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Dice_BuffRoll__"></a> PoolResult\(DicePool, IReadOnlyList<RolledDie\>, int, int, IReadOnlyList<BuffRoll\>?\)

A pool roll: every die rolled (d20 first, then sizes ascending) and the total of the kept ones plus the bonus.

```csharp
public PoolResult(DicePool Pool, IReadOnlyList<RolledDie> Dice, int Bonus, int Total, IReadOnlyList<BuffRoll>? Buffs = null)
```

#### Parameters

`Pool` [DicePool](DndMcpAICsharpFun.Features.Dice.DicePool.md)

`Dice` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RolledDie](DndMcpAICsharpFun.Features.Dice.RolledDie.md)\>

`Bonus` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Buffs` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BuffRoll](DndMcpAICsharpFun.Features.Dice.BuffRoll.md)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_PoolResult_Bonus"></a> Bonus

```csharp
public int Bonus { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_PoolResult_Buffs"></a> Buffs

```csharp
public IReadOnlyList<BuffRoll>? Buffs { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BuffRoll](DndMcpAICsharpFun.Features.Dice.BuffRoll.md)\>?

### <a id="DndMcpAICsharpFun_Features_Dice_PoolResult_Dice"></a> Dice

```csharp
public IReadOnlyList<RolledDie> Dice { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RolledDie](DndMcpAICsharpFun.Features.Dice.RolledDie.md)\>

### <a id="DndMcpAICsharpFun_Features_Dice_PoolResult_Pool"></a> Pool

```csharp
public DicePool Pool { get; init; }
```

#### Property Value

 [DicePool](DndMcpAICsharpFun.Features.Dice.DicePool.md)

### <a id="DndMcpAICsharpFun_Features_Dice_PoolResult_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

