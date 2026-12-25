# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules"></a> Class FightRules

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The fight's rules as pure functions: `Decide` says whether a command is allowed and what it changes,
`Apply` makes the change. Same behavior as the tracker's repository writes, plus what a Player may do.

```csharp
public static class FightRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightRules](DndMcpAICsharpFun.Features.Combat.Live.FightRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_DeathSaveLimit"></a> DeathSaveLimit

Three successes are stable, three failures dead.

```csharp
public const int DeathSaveLimit = 3
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_MaxConcentrationLength"></a> MaxConcentrationLength

```csharp
public const int MaxConcentrationLength = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_MaxPlayerNameLength"></a> MaxPlayerNameLength

```csharp
public const int MaxPlayerNameLength = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_Apply_DndMcpAICsharpFun_Features_Combat_Live_FightState_DndMcpAICsharpFun_Features_Combat_Live_FightChanged_"></a> Apply\(FightState, FightChanged\)

```csharp
public static FightState Apply(FightState state, FightChanged change)
```

#### Parameters

`state` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

`change` [FightChanged](DndMcpAICsharpFun.Features.Combat.Live.FightChanged.md)

#### Returns

 [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_ConcentrationSaveDc_System_Int32_DndMcpAICsharpFun_Domain_DndVersion_"></a> ConcentrationSaveDc\(int, DndVersion\)

The Constitution save DC after damage: half the damage rounded down, at least 10; 2024 caps it at 30.

```csharp
public static int ConcentrationSaveDc(int damage, DndVersion edition)
```

#### Parameters

`damage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_CurrentId_DndMcpAICsharpFun_Features_Combat_Live_FightState_"></a> CurrentId\(FightState\)

The tracked fighter, or the top of the order before the turn was ever passed.

```csharp
public static long? CurrentId(FightState state)
```

#### Parameters

`state` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_Decide_DndMcpAICsharpFun_Features_Combat_Live_FightState_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_DndMcpAICsharpFun_Features_Combat_Live_FightCommand_"></a> Decide\(FightState, FightCaller, FightCommand\)

```csharp
public static (FightRefusal Refusal, FightChanged? Change) Decide(FightState state, FightCaller caller, FightCommand command)
```

#### Parameters

`state` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

`caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`command` [FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md)

#### Returns

 \([FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md) [Refusal](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.combat.live.fightrefusal,dndmcpaicsharpfun.features.combat.live.fightchanged\-.refusal), [FightChanged](DndMcpAICsharpFun.Features.Combat.Live.FightChanged.md)? [Change](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.combat.live.fightrefusal,dndmcpaicsharpfun.features.combat.live.fightchanged\-.change)\)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_EndsConcentration_DndMcpAICsharpFun_Features_Combat_Condition_"></a> EndsConcentration\(Condition\)

A condition that breaks concentration the moment a fighter gains it.

```csharp
public static bool EndsConcentration(Condition condition)
```

#### Parameters

`condition` [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_FollowMaxHp_DndMcpAICsharpFun_Features_Combat_Live_FightState_System_Int64_System_Boolean_"></a> FollowMaxHp\(FightState, long, bool\)

Exhaustion halves the maximum of the hero's fighter, or stops doing so; its HP is at most that. Null when
nothing changes. Worked out from the maximum the hero joined with, never from the sheet: only the DM sets another one,
and a player who edits the sheet during the fight must not get it into the fight this way.

```csharp
public static FightChanged? FollowMaxHp(FightState state, long heroId, bool halved)
```

#### Parameters

`state` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`halved` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [FightChanged](DndMcpAICsharpFun.Features.Combat.Live.FightChanged.md)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_HasDeathSaves_DndMcpAICsharpFun_Features_Combat_Live_Fighter_"></a> HasDeathSaves\(Fighter\)

Only a hero's fighter with a maximum makes death saves.

```csharp
public static bool HasDeathSaves(Fighter f)
```

#### Parameters

`f` [Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_IsDm_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_"></a> IsDm\(FightCaller\)

The Owner and Co-DM run the fight.

```csharp
public static bool IsDm(FightCaller caller)
```

#### Parameters

`caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_MayChangeHp_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_DndMcpAICsharpFun_Features_Combat_Live_Fighter_"></a> MayChangeHp\(FightCaller, Fighter\)

The DM always; a Player on their own fighter.

```csharp
public static bool MayChangeHp(FightCaller caller, Fighter fighter)
```

#### Parameters

`caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`fighter` [Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_MayEndTurn_DndMcpAICsharpFun_Features_Combat_Live_FightState_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_DndMcpAICsharpFun_Features_Combat_Live_Fighter_"></a> MayEndTurn\(FightState, FightCaller, Fighter\)

Only a Player, on their own fighter, while it is that fighter's turn (the DM uses next turn).

```csharp
public static bool MayEndTurn(FightState state, FightCaller caller, Fighter fighter)
```

#### Parameters

`state` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

`caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`fighter` [Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_MaySetConcentration_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_DndMcpAICsharpFun_Features_Combat_Live_Fighter_"></a> MaySetConcentration\(FightCaller, Fighter\)

The DM always; a Player on their own fighter (whenever, not only before the first turn: concentration starts mid-fight).

```csharp
public static bool MaySetConcentration(FightCaller caller, Fighter fighter)
```

#### Parameters

`caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`fighter` [Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_MaySetInitiative_DndMcpAICsharpFun_Features_Combat_Live_FightState_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_DndMcpAICsharpFun_Features_Combat_Live_Fighter_"></a> MaySetInitiative\(FightState, FightCaller, Fighter\)

The DM always; a Player on their own fighter while its initiative is empty or the first turn is not yet passed.

```csharp
public static bool MaySetInitiative(FightState state, FightCaller caller, Fighter fighter)
```

#### Parameters

`state` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

`caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`fighter` [Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_MayTakeDeathSave_DndMcpAICsharpFun_Features_Combat_Live_FightState_DndMcpAICsharpFun_Features_Combat_Live_Fighter_"></a> MayTakeDeathSave\(FightState, Fighter\)

Whether this turn's death save of the fighter can still be taken (who may is `MayChangeHp`).

```csharp
public static bool MayTakeDeathSave(FightState state, Fighter fighter)
```

#### Parameters

`state` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

`fighter` [Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_OwnsFighter_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_DndMcpAICsharpFun_Features_Combat_Live_Fighter_"></a> OwnsFighter\(FightCaller, Fighter\)

A Player acting on the fighter that is linked to a hero they own.

```csharp
public static bool OwnsFighter(FightCaller caller, Fighter fighter)
```

#### Parameters

`caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`fighter` [Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRules_StepOf_DndMcpAICsharpFun_Features_Combat_Live_FightState_DndMcpAICsharpFun_Features_Combat_Live_AdjustHp_DndMcpAICsharpFun_Features_Combat_Live_FightChanged_"></a> StepOf\(FightState, AdjustHp, FightChanged\)

What a hit or heal changed, from the fight before it and its change.

```csharp
public static HpStep StepOf(FightState before, AdjustHp command, FightChanged change)
```

#### Parameters

`before` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

`command` [AdjustHp](DndMcpAICsharpFun.Features.Combat.Live.AdjustHp.md)

`change` [FightChanged](DndMcpAICsharpFun.Features.Combat.Live.FightChanged.md)

#### Returns

 [HpStep](DndMcpAICsharpFun.Features.Combat.Live.HpStep.md)

