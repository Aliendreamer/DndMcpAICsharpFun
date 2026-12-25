# <a id="DndMcpAICsharpFun_Features_Dice_BuffRoll"></a> Class BuffRoll

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

One buff's die as rolled: the buff and its face.

```csharp
public sealed record BuffRoll : IEquatable<BuffRoll>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuffRoll](DndMcpAICsharpFun.Features.Dice.BuffRoll.md)

#### Implements

[IEquatable<BuffRoll\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_BuffRoll__ctor_DndMcpAICsharpFun_Features_Dice_RollBuff_System_Int32_"></a> BuffRoll\(RollBuff, int\)

One buff's die as rolled: the buff and its face.

```csharp
public BuffRoll(RollBuff Buff, int Face)
```

#### Parameters

`Buff` [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

`Face` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_BuffRoll_Buff"></a> Buff

```csharp
public RollBuff Buff { get; init; }
```

#### Property Value

 [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

### <a id="DndMcpAICsharpFun_Features_Dice_BuffRoll_Face"></a> Face

```csharp
public int Face { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

