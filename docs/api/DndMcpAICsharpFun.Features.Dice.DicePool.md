# <a id="DndMcpAICsharpFun_Features_Dice_DicePool"></a> Class DicePool

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

Several die sizes rolled together (1d20 + 2d6 + 1d8), plus a bonus. Built only through `TryCreate`,
so a pool that exists has passed every check and cannot change afterwards.

```csharp
public sealed class DicePool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DicePool](DndMcpAICsharpFun.Features.Dice.DicePool.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Dice_DicePool_D20"></a> D20

```csharp
public const int D20 = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_DicePool_MaxDice"></a> MaxDice

```csharp
public const int MaxDice = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_DicePool_MaxPerSize"></a> MaxPerSize

```csharp
public const int MaxPerSize = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_DicePool_Bonus"></a> Bonus

```csharp
public int Bonus { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_DicePool_Counts"></a> Counts

Count per die size; only sizes that are used, all counts above 0.

```csharp
public IReadOnlyDictionary<int, int> Counts { get; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Dice_DicePool_DiceCount"></a> DiceCount

```csharp
public int DiceCount { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_DicePool_Mode"></a> Mode

```csharp
public RollMode Mode { get; }
```

#### Property Value

 [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Dice_DicePool_TryCreate_System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_Int32__DndMcpAICsharpFun_Features_Dice_RollMode_System_Int32_DndMcpAICsharpFun_Features_Dice_DicePool__DndMcpAICsharpFun_Features_Dice_DicePoolError__"></a> TryCreate\(IReadOnlyDictionary<int, int\>, RollMode, int, out DicePool, out DicePoolError\)

Checks the counts, the mode and the bonus, and keeps a read-only copy of the sizes that are used.
Advantage or disadvantage needs exactly one d20.

```csharp
public static bool TryCreate(IReadOnlyDictionary<int, int> counts, RollMode mode, int bonus, out DicePool pool, out DicePoolError error)
```

#### Parameters

`counts` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`mode` [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

`bonus` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`pool` [DicePool](DndMcpAICsharpFun.Features.Dice.DicePool.md)

`error` [DicePoolError](DndMcpAICsharpFun.Features.Dice.DicePoolError.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

