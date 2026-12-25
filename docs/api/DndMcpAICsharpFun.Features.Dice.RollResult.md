# <a id="DndMcpAICsharpFun_Features_Dice_RollResult"></a> Class RollResult

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record RollResult : IEquatable<RollResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollResult](DndMcpAICsharpFun.Features.Dice.RollResult.md)

#### Implements

[IEquatable<RollResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_RollResult__ctor_DndMcpAICsharpFun_Features_Dice_DiceExpression_System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_System_Int32__System_Int32_System_Int32_System_String_"></a> RollResult\(DiceExpression, IReadOnlyList<int\>, IReadOnlyList<int\>, int, int, string\)

```csharp
public RollResult(DiceExpression Expression, IReadOnlyList<int> Dice, IReadOnlyList<int> Kept, int Modifier, int Total, string Breakdown)
```

#### Parameters

`Expression` [DiceExpression](DndMcpAICsharpFun.Features.Dice.DiceExpression.md)

`Dice` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Kept` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Modifier` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Breakdown` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_RollResult_Breakdown"></a> Breakdown

```csharp
public string Breakdown { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_RollResult_Dice"></a> Dice

```csharp
public IReadOnlyList<int> Dice { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollResult_Expression"></a> Expression

```csharp
public DiceExpression Expression { get; init; }
```

#### Property Value

 [DiceExpression](DndMcpAICsharpFun.Features.Dice.DiceExpression.md)

### <a id="DndMcpAICsharpFun_Features_Dice_RollResult_Kept"></a> Kept

```csharp
public IReadOnlyList<int> Kept { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollResult_Modifier"></a> Modifier

```csharp
public int Modifier { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_RollResult_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

