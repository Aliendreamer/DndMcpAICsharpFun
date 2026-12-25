# <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression"></a> Struct DiceExpression

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public readonly record struct DiceExpression : IEquatable<DiceExpression>
```

#### Implements

[IEquatable<DiceExpression\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression__ctor_System_Int32_System_Int32_System_Int32_DndMcpAICsharpFun_Features_Dice_RollMode_"></a> DiceExpression\(int, int, int, RollMode\)

```csharp
public DiceExpression(int Count, int Die, int Modifier, RollMode Mode)
```

#### Parameters

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Die` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Modifier` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Mode` [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression_Dice"></a> Dice

```csharp
public static readonly int[] Dice
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

### <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression_MaxCount"></a> MaxCount

```csharp
public const int MaxCount = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression_MaxModifier"></a> MaxModifier

```csharp
public const int MaxModifier = 1000
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression_Count"></a> Count

```csharp
public int Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression_Die"></a> Die

```csharp
public int Die { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression_Mode"></a> Mode

```csharp
public RollMode Mode { get; init; }
```

#### Property Value

 [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

### <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression_Modifier"></a> Modifier

```csharp
public int Modifier { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression_Parse_System_String_"></a> Parse\(string\)

```csharp
public static DiceExpression Parse(string input)
```

#### Parameters

`input` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [DiceExpression](DndMcpAICsharpFun.Features.Dice.DiceExpression.md)

### <a id="DndMcpAICsharpFun_Features_Dice_DiceExpression_TryParse_System_String_DndMcpAICsharpFun_Features_Dice_DiceExpression__System_String__"></a> TryParse\(string, out DiceExpression, out string?\)

```csharp
public static bool TryParse(string input, out DiceExpression expr, out string? error)
```

#### Parameters

`input` [string](https://learn.microsoft.com/dotnet/api/system.string)

`expr` [DiceExpression](DndMcpAICsharpFun.Features.Dice.DiceExpression.md)

`error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

