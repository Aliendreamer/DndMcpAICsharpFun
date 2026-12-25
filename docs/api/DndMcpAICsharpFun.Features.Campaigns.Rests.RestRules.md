# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRules"></a> Class RestRules

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

The rules of short and long rests, pure. The page's preview and the rest itself are the same call.

```csharp
public static class RestRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RestRules](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRules_CanStart_DndMcpAICsharpFun_Features_Campaigns_Rests_RestKind_DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_DndMcpAICsharpFun_Domain_DndVersion_"></a> CanStart\(RestKind, HeroNow, DndVersion\)

A 2014 short rest is the only one a hero at 0 hit points may start.

```csharp
public static RestRefusal CanStart(RestKind kind, HeroNow now, DndVersion edition)
```

#### Parameters

`kind` [RestKind](DndMcpAICsharpFun.Features.Campaigns.Rests.RestKind.md)

`now` [HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRules_ExtraDie_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Domain_CharacterSheet__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Resolution_FeatureUse__"></a> ExtraDie\(IEnumerable<CharacterSheet\>, IReadOnlyList<FeatureUse\>\)

The largest die a feature of one of <code class="paramref">sheets</code> adds to a short rest; null without one.

```csharp
public static ExtraDieChoice? ExtraDie(IEnumerable<CharacterSheet> sheets, IReadOnlyList<FeatureUse> uses)
```

#### Parameters

`sheets` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)\>

`uses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureUse](DndMcpAICsharpFun.Features.Resolution.FeatureUse.md)\>

#### Returns

 [ExtraDieChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.ExtraDieChoice.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRules_FinishShort_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_HeroState_DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Campaigns_Rests_ShortRestOptions_System_Int32_System_Int32_"></a> FinishShort\(CharacterSheet, HeroState, HeroBooks, DndVersion, ShortRestOptions, int, int\)

Closes an open short rest. The hit points came with the rolls; Pact Magic slots, counters and what the
player chose come now. A choice that does not hold refuses the whole rest. <code class="paramref">extraFace</code> is what the
server rolled on the extra die.

```csharp
public static RestOutcome FinishShort(CharacterSheet sheet, HeroState state, HeroBooks books, DndVersion edition, ShortRestOptions options, int extraDieSize, int extraFace)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

`books` [HeroBooks](DndMcpAICsharpFun.Features.Campaigns.State.HeroBooks.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`options` [ShortRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.ShortRestOptions.md)

`extraDieSize` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`extraFace` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [RestOutcome](DndMcpAICsharpFun.Features.Campaigns.Rests.RestOutcome.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRules_HitDiceBack_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_HeroState_DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_DndMcpAICsharpFun_Domain_DndVersion_"></a> HitDiceBack\(CharacterSheet, HeroState, HeroBooks, DndVersion\)

How many spent Hit Dice a long rest gives back, all sizes together.

```csharp
public static int HitDiceBack(CharacterSheet sheet, HeroState state, HeroBooks books, DndVersion edition)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

`books` [HeroBooks](DndMcpAICsharpFun.Features.Campaigns.State.HeroBooks.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRules_HitDieModifier_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> HitDieModifier\(CharacterSheet\)

What a rolled Hit Die adds. A Constitution score of 0 is one nobody filled in.

```csharp
public static int HitDieModifier(CharacterSheet sheet)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRules_Long_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_HeroState_DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions_"></a> Long\(CharacterSheet, HeroState, HeroBooks, DndVersion, LongRestOptions\)

```csharp
public static RestOutcome Long(CharacterSheet sheet, HeroState state, HeroBooks books, DndVersion edition, LongRestOptions options)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

`books` [HeroBooks](DndMcpAICsharpFun.Features.Campaigns.State.HeroBooks.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`options` [LongRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.LongRestOptions.md)

#### Returns

 [RestOutcome](DndMcpAICsharpFun.Features.Campaigns.Rests.RestOutcome.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRules_PointChoices_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_HeroState_DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_"></a> PointChoices\(CharacterSheet, HeroState, HeroBooks\)

The counters that still have their use and whose target has something to get back, counted after what the
short rest itself gives it.

```csharp
public static IReadOnlyList<PointChoice> PointChoices(CharacterSheet sheet, HeroState state, HeroBooks books)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

`books` [HeroBooks](DndMcpAICsharpFun.Features.Campaigns.State.HeroBooks.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PointChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.PointChoice.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRules_RollHitDie_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_HeroState_DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_System_Int32_"></a> RollHitDie\(CharacterSheet, HeroState, HeroBooks, DndVersion, int, int\)

Spends one die of an open short rest; <code class="paramref">face</code> is what the server rolled.

```csharp
public static (HeroState Next, RolledHitDie? Roll, RestRefusal Refusal) RollHitDie(CharacterSheet sheet, HeroState state, HeroBooks books, DndVersion edition, int size, int face)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

`books` [HeroBooks](DndMcpAICsharpFun.Features.Campaigns.State.HeroBooks.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`face` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 \([HeroState](DndMcpAICsharpFun.Domain.HeroState.md) [Next](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.herostate,dndmcpaicsharpfun.domain.rolledhitdie,dndmcpaicsharpfun.features.campaigns.rests.restrefusal\-.next), [RolledHitDie](DndMcpAICsharpFun.Domain.RolledHitDie.md)? [Roll](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.herostate,dndmcpaicsharpfun.domain.rolledhitdie,dndmcpaicsharpfun.features.campaigns.rests.restrefusal\-.roll), [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md) [Refusal](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.herostate,dndmcpaicsharpfun.domain.rolledhitdie,dndmcpaicsharpfun.features.campaigns.rests.restrefusal\-.refusal)\)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRules_SlotChoices_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_HeroState_DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_"></a> SlotChoices\(CharacterSheet, HeroState, HeroBooks\)

The recoveries of slots that still have their use, for a hero with a used slot they reach.

```csharp
public static IReadOnlyList<SlotChoice> SlotChoices(CharacterSheet sheet, HeroState state, HeroBooks books)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

`books` [HeroBooks](DndMcpAICsharpFun.Features.Campaigns.State.HeroBooks.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SlotChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.SlotChoice.md)\>

