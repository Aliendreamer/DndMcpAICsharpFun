# <a id="DndMcpAICsharpFun_Features_Combat_CombatantOrder"></a> Class CombatantOrder

Namespace: [DndMcpAICsharpFun.Features.Combat](DndMcpAICsharpFun.Features.Combat.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic initiative ordering shared by the repository (turn advancement) and the UI, so the
displayed order and the turn marker never disagree. Order: highest `InitiativeRoll`
first (an unset roll sorts last), then highest `InitiativeModifier`, then
players before monsters, then lowest `AddedOrder` (stable insertion).

```csharp
public static class CombatantOrder
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CombatantOrder](DndMcpAICsharpFun.Features.Combat.CombatantOrder.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_CombatantOrder_AreTied_DndMcpAICsharpFun_Features_Combat_Combatant_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> AreTied\(Combatant, Combatant\)

True when the sort cannot distinguish <code class="paramref">a</code> and <code class="paramref">b</code> by anything
above `AddedOrder` — equal initiative roll (both unset counts as equal),
modifier, and side. This is exactly the condition under which swapping their AddedOrder reorders
them, so it gates both the manual-reorder swap and the UI's ▲/▼ enable state.

```csharp
public static bool AreTied(Combatant a, Combatant b)
```

#### Parameters

`a` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

`b` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_CombatantOrder_AreTied_DndMcpAICsharpFun_Features_Combat_Live_Fighter_DndMcpAICsharpFun_Features_Combat_Live_Fighter_"></a> AreTied\(Fighter, Fighter\)

The same tie rule for the live fight's fighters.

```csharp
public static bool AreTied(Fighter a, Fighter b)
```

#### Parameters

`a` [Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

`b` [Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_CombatantOrder_Sort_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Combat_Combatant__"></a> Sort\(IEnumerable<Combatant\>\)

```csharp
public static IReadOnlyList<Combatant> Sort(IEnumerable<Combatant> combatants)
```

#### Parameters

`combatants` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatantOrder_Sort_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Combat_Live_Fighter__"></a> Sort\(IEnumerable<Fighter\>\)

The same order for the live fight's fighters.

```csharp
public static IReadOnlyList<Fighter> Sort(IEnumerable<Fighter> fighters)
```

#### Parameters

`fighters` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)\>

