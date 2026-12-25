# <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules"></a> Class PlayerFightPanelRules

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the players' fight panel says and shows, and when a live reload has to wait. It works only on
`PlayerFightView`: nothing here can reach a value the view does not hold.

```csharp
public static class PlayerFightPanelRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PlayerFightPanelRules](DndMcpAICsharpFun.CompanionUI.Live.PlayerFightPanelRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_DmIsActingText"></a> DmIsActingText

```csharp
public const string DmIsActingText = "The DM is acting."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_NoFightText"></a> NoFightText

```csharp
public const string NoFightText = "No fight running."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_NotYourTurnText"></a> NotYourTurnText

```csharp
public const string NotYourTurnText = "It isn't your turn any more."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_AcText_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_"></a> AcText\(PlayerFighter\)

```csharp
public static string? AcText(PlayerFighter f)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_AmountFrom_System_String_"></a> AmountFrom\(string?\)

Whole numbers of 1 or more; anything else, also a number too big to read, is 1 (as in the tracker).

```csharp
public static int AmountFrom(string? raw)
```

#### Parameters

`raw` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_ConditionText_DndMcpAICsharpFun_Features_Combat_ConditionTimer_"></a> ConditionText\(ConditionTimer\)

```csharp
public static string ConditionText(ConditionTimer t)
```

#### Parameters

`t` [ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_CurrentWord_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_"></a> CurrentWord\(PlayerFighter\)

Said before the name of the fighter whose turn it is: the turn is never shown by colour alone.

```csharp
public static string CurrentWord(PlayerFighter f)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_Delta_System_Boolean_System_Int32_"></a> Delta\(bool, int\)

```csharp
public static int Delta(bool hit, int amount)
```

#### Parameters

`hit` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`amount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_EndTurn_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_System_Int32_"></a> EndTurn\(PlayerFighter, int\)

The command for "End my turn": the round that was on screen when the row was drawn, not when the press is handled.

```csharp
public static EndMyTurn EndTurn(PlayerFighter f, int drawnRound)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

`drawnRound` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [EndMyTurn](DndMcpAICsharpFun.Features.Combat.Live.EndMyTurn.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_ForgetOldFight__1_System_Collections_Generic_Dictionary_System_Int64___0__DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView_"></a> ForgetOldFight<T\>\(Dictionary<long, T\>, PlayerFightView?\)

Typed amounts belong to the fight they were typed in: fighters are new rows in a new fight.

```csharp
public static void ForgetOldFight<T>(Dictionary<long, T> amounts, PlayerFightView? view)
```

#### Parameters

`amounts` [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), T\>

`view` [PlayerFightView](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightView.md)?

#### Type Parameters

`T` 

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_HpColor_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_"></a> HpColor\(PlayerFighter\)

The same colours as the DM's tracker.

```csharp
public static string HpColor(PlayerFighter f)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_HpPercent_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_"></a> HpPercent\(PlayerFighter\)

```csharp
public static int HpPercent(PlayerFighter f)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_InitiativeCommand_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_System_String_"></a> InitiativeCommand\(PlayerFighter, string?\)

An empty field clears the initiative; a number sets it; text that is not a valid number (or does not fit) changes
nothing, and the read that follows shows the saved value.

```csharp
public static SetInitiative? InitiativeCommand(PlayerFighter f, string? raw)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

`raw` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [SetInitiative](DndMcpAICsharpFun.Features.Combat.Live.SetInitiative.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_InitiativeText_System_Nullable_System_Int32__"></a> InitiativeText\(int?\)

```csharp
public static string InitiativeText(int? initiative)
```

#### Parameters

`initiative` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_KeepsTyping_System_Nullable_DndMcpAICsharpFun_CompanionUI_Live_TypingIn__DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView_"></a> KeepsTyping\(TypingIn?, PlayerFightView?\)

A half-typed number is over when that very field (of that fighter) is no longer shown.

```csharp
public static bool KeepsTyping(TypingIn? typing, PlayerFightView? view)
```

#### Parameters

`typing` [TypingIn](DndMcpAICsharpFun.CompanionUI.Live.TypingIn.md)?

`view` [PlayerFightView](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightView.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_LiveBlocked_System_Boolean_System_Boolean_"></a> LiveBlocked\(bool, bool\)

A live reload waits while a change is running or a number is half typed.

```csharp
public static bool LiveBlocked(bool busy, bool typing)
```

#### Parameters

`busy` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`typing` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_NameText_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_"></a> NameText\(PlayerFighter\)

```csharp
public static string NameText(PlayerFighter f)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_RefusalText_DndMcpAICsharpFun_Features_Combat_Live_FightRefusal_"></a> RefusalText\(FightRefusal\)

One plain line after a refusal; nothing when it went through or the fight is simply gone (the panel reads again).

```csharp
public static string? RefusalText(FightRefusal refusal)
```

#### Parameters

`refusal` [FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_RowClass_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_"></a> RowClass\(PlayerFighter\)

```csharp
public static string RowClass(PlayerFighter f)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_ShowsBar_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_"></a> ShowsBar\(PlayerFighter\)

The bar needs both numbers and a maximum above zero.

```csharp
public static bool ShowsBar(PlayerFighter f)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_ShowsNoFight_DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView_System_String_"></a> ShowsNoFight\(PlayerFightView?, string?\)

"No fight running." only when the panel knows there is none: a first read that failed shows its error alone.

```csharp
public static bool ShowsNoFight(PlayerFightView? view, string? error)
```

#### Parameters

`view` [PlayerFightView](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightView.md)?

`error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_StatusText_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_"></a> StatusText\(PlayerFighter\)

"24/31" with numbers, "7 HP" without a maximum, else the state word; empty when the view holds neither.

```csharp
public static string StatusText(PlayerFighter f)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_StrikesName_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter_"></a> StrikesName\(PlayerFighter\)

As the DM's tracker: a hero (it has death save counts) at three failures, anyone else when it is down.

```csharp
public static bool StrikesName(PlayerFighter f)
```

#### Parameters

`f` [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_PlayerFightPanelRules_TurnMoved_DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView_DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView_"></a> TurnMoved\(PlayerFightView?, PlayerFightView?\)

True when the turn is now with someone else (or a fight just appeared), so the list scrolls to them.

```csharp
public static bool TurnMoved(PlayerFightView? before, PlayerFightView? after)
```

#### Parameters

`before` [PlayerFightView](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightView.md)?

`after` [PlayerFightView](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightView.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

