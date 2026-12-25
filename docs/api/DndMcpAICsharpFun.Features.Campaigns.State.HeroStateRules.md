# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRules"></a> Class HeroStateRules

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

The rules of a hero's state, pure. Maximums come from the sheet and are never stored; a stored value above its
maximum counts as the maximum.

```csharp
public static class HeroStateRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStateRules](DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRules_MaxAmount"></a> MaxAmount

The largest damage, healing or temporary hit points of one step.

```csharp
public const int MaxAmount = 9999
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRules_MaxExhaustion"></a> MaxExhaustion

```csharp
public const int MaxExhaustion = 6
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRules_Apply_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_HeroState_DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_"></a> Apply\(CharacterSheet, HeroState, HeroStep, HeroBooks\)

The state after one step, or why it was not taken (then the state is as it was). Only the value the step
touches is brought within its limit, so nothing else is lost while a maximum is lower.

```csharp
public static (HeroState Next, StepRefusal Refusal) Apply(CharacterSheet sheet, HeroState state, HeroStep step, HeroBooks books)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

`step` [HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md)

`books` [HeroBooks](DndMcpAICsharpFun.Features.Campaigns.State.HeroBooks.md)

#### Returns

 \([HeroState](DndMcpAICsharpFun.Domain.HeroState.md) [Next](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.herostate,dndmcpaicsharpfun.features.campaigns.state.steprefusal\-.next), [StepRefusal](DndMcpAICsharpFun.Features.Campaigns.State.StepRefusal.md) [Refusal](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.herostate,dndmcpaicsharpfun.features.campaigns.state.steprefusal\-.refusal)\)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRules_HpAfterNewMaximum_System_Int32_System_Int32_System_Int32_System_Boolean_"></a> HpAfterNewMaximum\(int, int, int, bool\)

The current hit points once the maximum changes: a hero that had all of them keeps all of them when it is
a practice hero or had no maximum before; otherwise they stay, at most the new maximum.

```csharp
public static int HpAfterNewMaximum(int current, int oldMax, int newMax, bool practice)
```

#### Parameters

`current` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`oldMax` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`newMax` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`practice` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRules_Read_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_HeroState_DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_"></a> Read\(CharacterSheet, HeroState, HeroBooks\)

```csharp
public static HeroNow Read(CharacterSheet sheet, HeroState state, HeroBooks books)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

`books` [HeroBooks](DndMcpAICsharpFun.Features.Campaigns.State.HeroBooks.md)

#### Returns

 [HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)

