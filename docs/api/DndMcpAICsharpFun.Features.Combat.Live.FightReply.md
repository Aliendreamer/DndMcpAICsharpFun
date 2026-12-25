# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightReply"></a> Class FightReply

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record FightReply : IEquatable<FightReply>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightReply](DndMcpAICsharpFun.Features.Combat.Live.FightReply.md)

#### Implements

[IEquatable<FightReply\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightReply__ctor_DndMcpAICsharpFun_Features_Combat_Live_FightRefusal_DndMcpAICsharpFun_Features_Combat_Live_FightState_DndMcpAICsharpFun_Features_Combat_Live_HpStep_"></a> FightReply\(FightRefusal, FightState?, HpStep?\)

```csharp
public FightReply(FightRefusal Refusal, FightState? State, HpStep? Step = null)
```

#### Parameters

`Refusal` [FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)

`State` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)?

`Step` [HpStep](DndMcpAICsharpFun.Features.Combat.Live.HpStep.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightReply_Refusal"></a> Refusal

```csharp
public FightRefusal Refusal { get; init; }
```

#### Property Value

 [FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightReply_State"></a> State

```csharp
public FightState? State { get; init; }
```

#### Property Value

 [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightReply_Step"></a> Step

```csharp
public HpStep? Step { get; init; }
```

#### Property Value

 [HpStep](DndMcpAICsharpFun.Features.Combat.Live.HpStep.md)?

