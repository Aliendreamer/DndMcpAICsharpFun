# <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionRules"></a> Class ConditionRules

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

What conditions do, from their text in both editions. Worked out when asked, never stored. Exhaustion is
`ExhaustionRules`'. What depends on something the app does not know is a reminder and changes nothing.

<p>Every method takes the marked conditions and adds the included ones itself; a set already widened by
`With` gives the same effects. Only the marked set lets `ForRoll` name the condition a
player sees (Unconscious, not the Prone that it brings).</p>

```csharp
public static class ConditionRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ConditionRules](DndMcpAICsharpFun.Features.Campaigns.State.ConditionRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionRules_AgainstReminders_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlySet_DndMcpAICsharpFun_Features_Combat_Condition__"></a> AgainstReminders\(DndVersion, IReadOnlySet<Condition\>\)

What attackers of this creature get.

```csharp
public static IReadOnlyList<string> AgainstReminders(DndVersion edition, IReadOnlySet<Condition> on)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`on` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionRules_CanChange_DndMcpAICsharpFun_Features_Dice_RollPurposeKind_System_Nullable_DndMcpAICsharpFun_Features_Dice_Ability__"></a> CanChange\(RollPurposeKind, Ability?\)

Whether any condition can change such a roll, so that asking for a hero's conditions is worth it.

```csharp
public static bool CanChange(RollPurposeKind kind, Ability? save)
```

#### Parameters

`kind` [RollPurposeKind](DndMcpAICsharpFun.Features.Dice.RollPurposeKind.md)

`save` [Ability](DndMcpAICsharpFun.Features.Dice.Ability.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionRules_ForRoll_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlySet_DndMcpAICsharpFun_Features_Combat_Condition__DndMcpAICsharpFun_Features_Dice_RollPurposeKind_System_Nullable_DndMcpAICsharpFun_Features_Dice_Ability__"></a> ForRoll\(DndVersion, IReadOnlySet<Condition\>, RollPurposeKind, Ability?\)

```csharp
public static ConditionsOnRoll ForRoll(DndVersion edition, IReadOnlySet<Condition> on, RollPurposeKind kind, Ability? save)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`on` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

`kind` [RollPurposeKind](DndMcpAICsharpFun.Features.Dice.RollPurposeKind.md)

`save` [Ability](DndMcpAICsharpFun.Features.Dice.Ability.md)?

#### Returns

 [ConditionsOnRoll](DndMcpAICsharpFun.Features.Campaigns.State.ConditionsOnRoll.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionRules_RollReminders_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlySet_DndMcpAICsharpFun_Features_Combat_Condition__DndMcpAICsharpFun_Features_Dice_RollPurposeKind_"></a> RollReminders\(DndVersion, IReadOnlySet<Condition\>, RollPurposeKind\)

Rules on the hero's own roll that depend on what the app does not know.

```csharp
public static IReadOnlyList<string> RollReminders(DndVersion edition, IReadOnlySet<Condition> on, RollPurposeKind kind)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`on` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

`kind` [RollPurposeKind](DndMcpAICsharpFun.Features.Dice.RollPurposeKind.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionRules_RollText_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__System_Boolean_System_Boolean_"></a> RollText\(IReadOnlyList<Condition\>?, IReadOnlyList<Condition\>?, IReadOnlyList<Condition\>?, bool, bool\)

How a roll names what conditions did: "disadvantage: Poisoned", "fails: Paralyzed", "conditions
unknown"; empty when they did nothing.

```csharp
public static string RollText(IReadOnlyList<Condition>? advantage, IReadOnlyList<Condition>? disadvantage, IReadOnlyList<Condition>? fails, bool unknown, bool heavyLoad = false)
```

#### Parameters

`advantage` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>?

`disadvantage` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>?

`fails` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>?

`unknown` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`heavyLoad` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionRules_Speed_System_Collections_Generic_IReadOnlySet_DndMcpAICsharpFun_Features_Combat_Condition__DndMcpAICsharpFun_Domain_DndVersion_System_Int32_"></a> Speed\(IReadOnlySet<Condition\>, DndVersion, int\)

```csharp
public static int Speed(IReadOnlySet<Condition> on, DndVersion edition, int speed)
```

#### Parameters

`on` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`speed` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionRules_SpeedStopper_System_Collections_Generic_IReadOnlySet_DndMcpAICsharpFun_Features_Combat_Condition__DndMcpAICsharpFun_Domain_DndVersion_"></a> SpeedStopper\(IReadOnlySet<Condition\>, DndVersion\)

The condition to name beside a speed of 0, or null.

```csharp
public static Condition? SpeedStopper(IReadOnlySet<Condition> on, DndVersion edition)
```

#### Parameters

`on` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ConditionRules_With_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Combat_Condition__System_Boolean_"></a> With\(IEnumerable<Condition\>, bool\)

The conditions in force: the marked ones, Unconscious at 0 hit points, and what those bring.

```csharp
public static IReadOnlySet<Condition> With(IEnumerable<Condition> marked, bool atZeroHp)
```

#### Parameters

`marked` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

`atZeroHp` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

