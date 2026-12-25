# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_SetCondition"></a> Class HeroStep.SetCondition

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

One condition on or off; only the campaign's Owner and Co-DMs may (the database refuses anyone else).
Exhaustion is not one of them.

```csharp
public sealed record HeroStep.SetCondition : HeroStep, IEquatable<HeroStep>, IEquatable<HeroStep.SetCondition>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md) ← 
[HeroStep.SetCondition](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.SetCondition.md)

#### Implements

[IEquatable<HeroStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<HeroStep.SetCondition\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[HeroStep.WaitsForFight](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md\#DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroStep\_WaitsForFight), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_SetCondition__ctor_DndMcpAICsharpFun_Features_Combat_Condition_System_Boolean_"></a> SetCondition\(Condition, bool\)

One condition on or off; only the campaign's Owner and Co-DMs may (the database refuses anyone else).
Exhaustion is not one of them.

```csharp
public SetCondition(Condition Condition, bool On)
```

#### Parameters

`Condition` [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

`On` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_SetCondition_Condition"></a> Condition

```csharp
public Condition Condition { get; init; }
```

#### Property Value

 [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_SetCondition_On"></a> On

```csharp
public bool On { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

