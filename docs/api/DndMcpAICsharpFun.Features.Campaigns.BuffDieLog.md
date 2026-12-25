# <a id="DndMcpAICsharpFun_Features_Campaigns_BuffDieLog"></a> Class BuffDieLog

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

One buff die of a table roll (Bless, Bane, Hex, Hunter's Mark) with its face; a reroll reads it to know the buffs.

```csharp
public sealed record BuffDieLog : IEquatable<BuffDieLog>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuffDieLog](DndMcpAICsharpFun.Features.Campaigns.BuffDieLog.md)

#### Implements

[IEquatable<BuffDieLog\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_BuffDieLog__ctor_DndMcpAICsharpFun_Features_Dice_RollBuff_System_Int32_"></a> BuffDieLog\(RollBuff, int\)

One buff die of a table roll (Bless, Bane, Hex, Hunter's Mark) with its face; a reroll reads it to know the buffs.

```csharp
public BuffDieLog(RollBuff Buff, int Face)
```

#### Parameters

`Buff` [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

`Face` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_BuffDieLog_Buff"></a> Buff

```csharp
[JsonConverter(typeof(JsonStringEnumConverter))]
public RollBuff Buff { get; init; }
```

#### Property Value

 [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_BuffDieLog_Face"></a> Face

```csharp
public int Face { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

