# <a id="DndMcpAICsharpFun_Features_Dice_DiceRoller"></a> Class DiceRoller

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class DiceRoller
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DiceRoller](DndMcpAICsharpFun.Features.Dice.DiceRoller.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_DiceRoller__ctor_DndMcpAICsharpFun_Features_Dice_IRandomSource_"></a> DiceRoller\(IRandomSource\)

```csharp
public DiceRoller(IRandomSource rng)
```

#### Parameters

`rng` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Dice_DiceRoller_Roll_DndMcpAICsharpFun_Features_Dice_DiceExpression_"></a> Roll\(DiceExpression\)

```csharp
public RollResult Roll(DiceExpression e)
```

#### Parameters

`e` [DiceExpression](DndMcpAICsharpFun.Features.Dice.DiceExpression.md)

#### Returns

 [RollResult](DndMcpAICsharpFun.Features.Dice.RollResult.md)

### <a id="DndMcpAICsharpFun_Features_Dice_DiceRoller_Roll_DndMcpAICsharpFun_Features_Dice_DicePool_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Dice_RollBuff__"></a> Roll\(DicePool, IReadOnlyList<RollBuff\>?\)

```csharp
public PoolResult Roll(DicePool pool, IReadOnlyList<RollBuff>? buffs = null)
```

#### Parameters

`pool` [DicePool](DndMcpAICsharpFun.Features.Dice.DicePool.md)

`buffs` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)\>?

#### Returns

 [PoolResult](DndMcpAICsharpFun.Features.Dice.PoolResult.md)

