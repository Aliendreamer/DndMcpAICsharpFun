# <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview"></a> Class FightEndReview

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The HP the DM approves at the end of a fight, per fighter. A fighter who joined after the review opened shows the current HP.

```csharp
public sealed class FightEndReview
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightEndReview](DndMcpAICsharpFun.CompanionUI.Live.FightEndReview.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_Approved"></a> Approved

```csharp
public IReadOnlyDictionary<long, int> Approved { get; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_Defeated"></a> Defeated

```csharp
public bool Defeated { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_ApprovedFor_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Combat_Combatant__"></a> ApprovedFor\(IEnumerable<Combatant\>\)

What is saved when the fight ends: every player with a hero that the review shows, late joiners at their current HP.

```csharp
public Dictionary<long, int> ApprovedFor(IEnumerable<Combatant> combatants)
```

#### Parameters

`combatants` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

#### Returns

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_Begin_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Combat_Combatant__"></a> Begin\(IEnumerable<Combatant\>\)

```csharp
public void Begin(IEnumerable<Combatant> combatants)
```

#### Parameters

`combatants` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_ChangedSinceOpened_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Combat_Combatant__"></a> ChangedSinceOpened\(IEnumerable<Combatant\>\)

True when a player's HP, stability or conditions differ from what the review opened with, or a player
joined or left the fight.

```csharp
public bool ChangedSinceOpened(IEnumerable<Combatant> now)
```

#### Parameters

`now` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_Clear"></a> Clear\(\)

Forgets every value: the fight the review belonged to is gone.

```csharp
public void Clear()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_ConditionsOf_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> ConditionsOf\(Combatant\)

The conditions left on a fighter, each once; exhaustion is a level on the hero, not one of them.

```csharp
public static IReadOnlyList<ConditionTimer> ConditionsOf(Combatant c)
```

#### Parameters

`c` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_DefeatedIsStale_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Combat_Combatant__"></a> DefeatedIsStale\(IEnumerable<Combatant\>\)

True when the monsters no longer fit a "defeated" box the DM has not touched.

```csharp
public bool DefeatedIsStale(IEnumerable<Combatant> now)
```

#### Parameters

`now` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_HpFor_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> HpFor\(Combatant\)

```csharp
public int HpFor(Combatant c)
```

#### Parameters

`c` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_IsKept_DndMcpAICsharpFun_Features_Combat_Combatant_DndMcpAICsharpFun_Features_Combat_ConditionTimer_"></a> IsKept\(Combatant, ConditionTimer\)

The DM's tick; untouched, a condition without a round count is kept.

```csharp
public bool IsKept(Combatant c, ConditionTimer timer)
```

#### Parameters

`c` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

`timer` [ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_KeptFor_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Combat_Combatant__"></a> KeptFor\(IEnumerable<Combatant\>\)

The conditions each hero keeps, by fighter id; a hero that will be marked dead has no ticks and keeps
none.

```csharp
public Dictionary<long, IReadOnlyList<Condition>> KeptFor(IEnumerable<Combatant> combatants)
```

#### Parameters

`combatants` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

#### Returns

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_OffersConditions_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> OffersConditions\(Combatant\)

Nothing is saved for a hero without a hit point maximum, unless the DM approves hit points for it, so
no condition is offered to keep.

```csharp
public bool OffersConditions(Combatant c)
```

#### Parameters

`c` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_Refresh_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Combat_Combatant__"></a> Refresh\(IEnumerable<Combatant\>\)

Starts from the fight as it is now: numbers the DM typed stay, every other player is set to the new HP, a player
who left is dropped, and the new HP becomes the value to compare with next time.

```csharp
public void Refresh(IEnumerable<Combatant> now)
```

#### Parameters

`now` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_Set_System_Int64_System_Int32_"></a> Set\(long, int\)

```csharp
public void Set(long combatantId, int hp)
```

#### Parameters

`combatantId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`hp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_SetDefeated_System_Boolean_"></a> SetDefeated\(bool\)

```csharp
public void SetDefeated(bool defeated)
```

#### Parameters

`defeated` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_SetKept_System_Int64_DndMcpAICsharpFun_Features_Combat_Condition_System_Boolean_"></a> SetKept\(long, Condition, bool\)

```csharp
public void SetKept(long combatantId, Condition condition, bool kept)
```

#### Parameters

`combatantId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`condition` [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

`kept` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_StaysAlive_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> StaysAlive\(Combatant\)

At 0 hit points and stable: said instead of the death note.

```csharp
public bool StaysAlive(Combatant c)
```

#### Parameters

`c` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightEndReview_WillDie_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> WillDie\(Combatant\)

Approving marks this hero dead; a stable one stays alive, and one whose hit points were never set does
not die.

```csharp
public bool WillDie(Combatant c)
```

#### Parameters

`c` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

