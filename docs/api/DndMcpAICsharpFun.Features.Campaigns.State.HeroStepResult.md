# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStepResult"></a> Class HeroStepResult

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

The outcome of a step. `Now` is null only when the change is not allowed.

```csharp
public sealed record HeroStepResult : IEquatable<HeroStepResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStepResult](DndMcpAICsharpFun.Features.Campaigns.State.HeroStepResult.md)

#### Implements

[IEquatable<HeroStepResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStepResult__ctor_DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_DndMcpAICsharpFun_Features_Campaigns_State_StepRefusal_System_Boolean_"></a> HeroStepResult\(HeroNow?, StepRefusal, bool\)

The outcome of a step. `Now` is null only when the change is not allowed.

```csharp
public HeroStepResult(HeroNow? Now, StepRefusal Refusal, bool FightNotTold = false)
```

#### Parameters

`Now` [HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)?

`Refusal` [StepRefusal](DndMcpAICsharpFun.Features.Campaigns.State.StepRefusal.md)

`FightNotTold` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

The step is saved, but the running fight did not take the changed hit point maximum.

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStepResult_FightNotTold"></a> FightNotTold

The step is saved, but the running fight did not take the changed hit point maximum.

```csharp
public bool FightNotTold { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStepResult_Now"></a> Now

```csharp
public HeroNow? Now { get; init; }
```

#### Property Value

 [HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStepResult_Refusal"></a> Refusal

```csharp
public StepRefusal Refusal { get; init; }
```

#### Property Value

 [StepRefusal](DndMcpAICsharpFun.Features.Campaigns.State.StepRefusal.md)

