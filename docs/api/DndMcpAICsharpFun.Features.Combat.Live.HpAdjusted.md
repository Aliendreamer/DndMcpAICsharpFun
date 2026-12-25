# <a id="DndMcpAICsharpFun_Features_Combat_Live_HpAdjusted"></a> Class HpAdjusted

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The outcome of a hit or heal; `Step` is null when nothing changed.

```csharp
public sealed record HpAdjusted : IEquatable<HpAdjusted>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HpAdjusted](DndMcpAICsharpFun.Features.Combat.Live.HpAdjusted.md)

#### Implements

[IEquatable<HpAdjusted\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpAdjusted__ctor_DndMcpAICsharpFun_Features_Combat_Live_FightRefusal_DndMcpAICsharpFun_Features_Combat_Live_HpStep_"></a> HpAdjusted\(FightRefusal, HpStep?\)

The outcome of a hit or heal; `Step` is null when nothing changed.

```csharp
public HpAdjusted(FightRefusal Refusal, HpStep? Step)
```

#### Parameters

`Refusal` [FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)

`Step` [HpStep](DndMcpAICsharpFun.Features.Combat.Live.HpStep.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpAdjusted_Refusal"></a> Refusal

```csharp
public FightRefusal Refusal { get; init; }
```

#### Property Value

 [FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpAdjusted_Step"></a> Step

```csharp
public HpStep? Step { get; init; }
```

#### Property Value

 [HpStep](DndMcpAICsharpFun.Features.Combat.Live.HpStep.md)?

