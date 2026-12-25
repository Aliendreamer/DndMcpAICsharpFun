# <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules"></a> Class DiceBoxRules

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Everything the dice box decides, as pure functions: who may roll, allow or reroll, the texts, and what is drawn.
Never logs a purpose, a name or a face.

```csharp
public static class DiceBoxRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DiceBoxRules](DndMcpAICsharpFun.CompanionUI.Live.DiceBoxRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_AllowRerollText"></a> AllowRerollText

```csharp
public const string AllowRerollText = "Allow reroll"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_AnonymousRoller"></a> AnonymousRoller

```csharp
public const string AnonymousRoller = "A player"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_BonusUnknownText"></a> BonusUnknownText

```csharp
public const string BonusUnknownText = "bonus unknown"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_ClearText"></a> ClearText

```csharp
public const string ClearText = "Clear"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_MaxDrawn"></a> MaxDrawn

```csharp
public const int MaxDrawn = 40
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_OneWeaponText"></a> OneWeaponText

```csharp
public const string OneWeaponText = "One weapon in hand"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_RerollText"></a> RerollText

```csharp
public const string RerollText = "Reroll"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_RerolledText"></a> RerolledText

```csharp
public const string RerolledText = "rerolled"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_RollText"></a> RollText

```csharp
public const string RollText = "Roll"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_RollsTitle"></a> RollsTitle

```csharp
public const string RollsTitle = "Rolls"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_TimeoutText"></a> TimeoutText

```csharp
public const string TimeoutText = "No answer yet. Check the rolls before trying again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_AddDieLabel_System_Int32_System_Int32_"></a> AddDieLabel\(int, int\)

```csharp
public static string AddDieLabel(int size, int picked)
```

#### Parameters

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`picked` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_AsksDueling_DndMcpAICsharpFun_Domain_CharacterSheet_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Dice_WeaponInfo__DndMcpAICsharpFun_Features_Dice_RollPurpose_"></a> AsksDueling\(CharacterSheet?, IReadOnlyList<WeaponInfo\>, RollPurpose\)

Whether the picked roll is a Dueling hero's damage with a melee weapon that is not two-handed: the box then
asks "One weapon in hand" and the request always carries the answer.

```csharp
public static bool AsksDueling(CharacterSheet? sheet, IReadOnlyList<WeaponInfo> weapons, RollPurpose purpose)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

`weapons` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[WeaponInfo](DndMcpAICsharpFun.Features.Dice.WeaponInfo.md)\>

`purpose` [RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_CanAllow_System_Nullable_DndMcpAICsharpFun_Domain_CampaignRole__DndMcpAICsharpFun_Domain_CampaignLogEntry_System_Collections_Generic_IReadOnlySet_System_Int64__System_Collections_Generic_IReadOnlySet_System_Int64__"></a> CanAllow\(CampaignRole?, CampaignLogEntry, IReadOnlySet<long\>, IReadOnlySet<long\>\)

The DM may allow a reroll on the entries the table's rolls actor still tracks (<code class="paramref">allowableIds</code>)
that have no allowance yet; a roll the actor forgot (restart, idle stop) can no longer be allowed.

```csharp
public static bool CanAllow(CampaignRole? role, CampaignLogEntry entry, IReadOnlySet<long> allowableIds, IReadOnlySet<long> allowedIds)
```

#### Parameters

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

`allowableIds` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`allowedIds` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_CanReroll_System_Int64_DndMcpAICsharpFun_Domain_CampaignLogEntry_System_Collections_Generic_IReadOnlySet_System_Int64__"></a> CanReroll\(long, CampaignLogEntry, IReadOnlySet<long\>\)

```csharp
public static bool CanReroll(long userId, CampaignLogEntry entry, IReadOnlySet<long> allowedIds)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

`allowedIds` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_CanRoll_System_Nullable_DndMcpAICsharpFun_Domain_CampaignRole__"></a> CanRoll\(CampaignRole?\)

```csharp
public static bool CanRoll(CampaignRole? role)
```

#### Parameters

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_ConditionLines_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__System_Int32_System_Int32_DndMcpAICsharpFun_CompanionUI_Live_DicePicker_"></a> ConditionLines\(DndVersion, IReadOnlyList<Condition\>, int, int, DicePicker\)

What the picker says before the roll about the chosen hero's conditions: what they do to it, and the
rules that depend on what the app does not know. Empty once the picked dice hold other than one d20.

```csharp
public static IReadOnlyList<string> ConditionLines(DndVersion edition, IReadOnlyList<Condition> marked, int currentHp, int maxHp, DicePicker picker)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`marked` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

`currentHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`maxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`picker` [DicePicker](DndMcpAICsharpFun.CompanionUI.Live.DicePicker.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_DrawnDice_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> DrawnDice\(CampaignLogEntry\)

The dice to draw, at most 40, in the stored order. An old entry has none to draw.

```csharp
public static IReadOnlyList<DrawnDie> DrawnDice(CampaignLogEntry entry)
```

#### Parameters

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[DrawnDie](DndMcpAICsharpFun.CompanionUI.Live.DrawnDie.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_ExhaustionLine_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_DndMcpAICsharpFun_CompanionUI_Live_DicePicker_"></a> ExhaustionLine\(DndVersion, int, DicePicker\)

What the picker says before the roll: what the chosen hero's exhaustion will do to it; null when nothing,
also once the picked dice hold other than one d20.

```csharp
public static string? ExhaustionLine(DndVersion edition, int level, DicePicker picker)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`picker` [DicePicker](DndMcpAICsharpFun.CompanionUI.Live.DicePicker.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_HeavyLine_DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_System_Nullable_DndMcpAICsharpFun_Features_Dice_Ability__DndMcpAICsharpFun_CompanionUI_Live_DicePicker_"></a> HeavyLine\(CarriedLoad?, Ability?, DicePicker\)

What the picker says before the roll when the chosen hero's load will hinder it; null when not, also
once the picked dice hold other than one d20. <code class="paramref">ability</code> is the one the roll uses.

```csharp
public static string? HeavyLine(CarriedLoad? load, Ability? ability, DicePicker picker)
```

#### Parameters

`load` [CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)?

`ability` [Ability](DndMcpAICsharpFun.Features.Dice.Ability.md)?

`picker` [DicePicker](DndMcpAICsharpFun.CompanionUI.Live.DicePicker.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_HistoryLine_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> HistoryLine\(CampaignLogEntry\)

"Mira · Stealth · d20 12 + 5 = 17, rerolled".

```csharp
public static string HistoryLine(CampaignLogEntry entry)
```

#### Parameters

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_IsDm_System_Nullable_DndMcpAICsharpFun_Domain_CampaignRole__"></a> IsDm\(CampaignRole?\)

```csharp
public static bool IsDm(CampaignRole? role)
```

#### Parameters

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_IsDmRoll_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> IsDmRoll\(CampaignLogEntry\)

A roll the DM made: no hero, rolled as "DM". The DM cannot reroll it.

```csharp
public static bool IsDmRoll(CampaignLogEntry entry)
```

#### Parameters

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_MoreText_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> MoreText\(CampaignLogEntry\)

"+N more" for the dice the box does not draw; null when all are drawn.

```csharp
public static string? MoreText(CampaignLogEntry entry)
```

#### Parameters

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_PayloadOf_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> PayloadOf\(CampaignLogEntry\)

```csharp
public static RollLogPayload? PayloadOf(CampaignLogEntry entry)
```

#### Parameters

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [RollLogPayload](DndMcpAICsharpFun.Features.Campaigns.RollLogPayload.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_PickedText_System_Int32_System_Int32_"></a> PickedText\(int, int\)

```csharp
public static string PickedText(int size, int count)
```

#### Parameters

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_PurposeLabel_DndMcpAICsharpFun_Features_Dice_RollPurpose_"></a> PurposeLabel\(RollPurpose\)

The "For" choice as the picker shows it.

```csharp
public static string PurposeLabel(RollPurpose purpose)
```

#### Parameters

`purpose` [RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_RollLabel_DndMcpAICsharpFun_CompanionUI_Live_DicePicker_"></a> RollLabel\(DicePicker\)

"Roll 2d6 + 1d8", small dice first; just "Roll" with nothing picked.

```csharp
public static string RollLabel(DicePicker picker)
```

#### Parameters

`picker` [DicePicker](DndMcpAICsharpFun.CompanionUI.Live.DicePicker.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_ShouldAnimate_System_String_System_String_"></a> ShouldAnimate\(string?, string?\)

Only a roll that differs from the one on show is played; the first one a page sees is shown landed.

```csharp
public static bool ShouldAnimate(string? shown, string? newest)
```

#### Parameters

`shown` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`newest` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_ShowsBadge_System_String_System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> ShowsBadge\(string, long?, long?\)

The Dice tab shows a badge with the newest total while another tab is open and the roll is not yet seen.

```csharp
public static bool ShowsBadge(string activeTab, long? newestId, long? seenId)
```

#### Parameters

`activeTab` [string](https://learn.microsoft.com/dotnet/api/system.string)

`newestId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`seenId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_Signature_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> Signature\(CampaignLogEntry\)

What a page has shown of a roll: its id and faces, so a reroll of the same entry counts as new.

```csharp
public static string Signature(CampaignLogEntry entry)
```

#### Parameters

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_Summary_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> Summary\(CampaignLogEntry\)

"d20 12 + 5 = 17"; sizes grouped, a dropped die named, the bonus as its own part. An old entry shows its stored breakdown.

```csharp
public static string Summary(CampaignLogEntry entry)
```

#### Parameters

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_TakeOffLabel_System_Int32_"></a> TakeOffLabel\(int\)

```csharp
public static string TakeOffLabel(int size)
```

#### Parameters

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_Text_DndMcpAICsharpFun_Features_Dice_RollRefusal_"></a> Text\(RollRefusal\)

```csharp
public static string Text(RollRefusal refusal)
```

#### Parameters

`refusal` [RollRefusal](DndMcpAICsharpFun.Features.Dice.RollRefusal.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_TotalOf_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> TotalOf\(CampaignLogEntry\)

```csharp
public static int TotalOf(CampaignLogEntry entry)
```

#### Parameters

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_TotalShown_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> TotalShown\(CampaignLogEntry\)

The total to show large (the box, the tab's badge); null for an automatic failure, which has none.

```csharp
public static int? TotalShown(CampaignLogEntry entry)
```

#### Parameters

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxRules_Who_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> Who\(CampaignLogEntry\)

```csharp
public static string Who(CampaignLogEntry entry)
```

#### Parameters

`entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

