# <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules"></a> Class FightTrackerRules

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Plain sentences and the one rule of the fight tracker's live reloads.

```csharp
public static class FightTrackerRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightTrackerRules](DndMcpAICsharpFun.CompanionUI.Live.FightTrackerRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_AlreadyRunningText"></a> AlreadyRunningText

```csharp
public const string AlreadyRunningText = "A fight is already running for this campaign."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ApproveAndEndText"></a> ApproveAndEndText

```csharp
public const string ApproveAndEndText = "Approve & end"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ConcentrationLabel"></a> ConcentrationLabel

```csharp
public const string ConcentrationLabel = "Concentration"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ConcentrationPlaceholder"></a> ConcentrationPlaceholder

```csharp
public const string ConcentrationPlaceholder = "Concentrating on…"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ConfirmNo"></a> ConfirmNo

```csharp
public const string ConfirmNo = "No"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ConfirmYes"></a> ConfirmYes

```csharp
public const string ConfirmYes = "Yes"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_DeadAtEndText"></a> DeadAtEndText

```csharp
public const string DeadAtEndText = "3 failures: dead at the end of the fight"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_DeathSaveText"></a> DeathSaveText

```csharp
public const string DeathSaveText = "Death save"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_DefeatedText"></a> DefeatedText

```csharp
public const string DefeatedText = "Encounter defeated"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_EncounterGoneText"></a> EncounterGoneText

```csharp
public const string EncounterGoneText = "That encounter is no longer in this campaign."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_EndQuestionText"></a> EndQuestionText

Asked instead of the review when no hero is in the fight: there is no HP to approve.

```csharp
public const string EndQuestionText = "End this fight?"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_EndText"></a> EndText

```csharp
public const string EndText = "End fight"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_HealText"></a> HealText

```csharp
public const string HealText = "Heal"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_HitText"></a> HitText

```csharp
public const string HitText = "Hit"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_HpChangedDuringReviewText"></a> HpChangedDuringReviewText

```csharp
public const string HpChangedDuringReviewText = "Someone changed HP or conditions while you were reviewing. Check them and approve again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_HpChangedSinceText"></a> HpChangedSinceText

```csharp
public const string HpChangedSinceText = "Someone changed these hit points since. Nothing was undone."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_KeepConditionsText"></a> KeepConditionsText

```csharp
public const string KeepConditionsText = "Keep conditions"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_NoAnswerText"></a> NoAnswerText

```csharp
public const string NoAnswerText = "No answer yet. Check the fight before trying again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_PlusFailureText"></a> PlusFailureText

```csharp
public const string PlusFailureText = "+1 failure"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ReadFailedText"></a> ReadFailedText

```csharp
public const string ReadFailedText = "The fight couldn't be read just now. What you see may be out of date."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ReviewHpText"></a> ReviewHpText

```csharp
public const string ReviewHpText = "End fight: review player HP"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_StableText"></a> StableText

```csharp
public const string StableText = "Stable"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_StaysAliveText"></a> StaysAliveText

```csharp
public const string StaysAliveText = "stable, stays alive"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_TempHpText"></a> TempHpText

```csharp
public const string TempHpText = "Temporary HP"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_UndoButtonText"></a> UndoButtonText

```csharp
public const string UndoButtonText = "Undo"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_WriteFailedText"></a> WriteFailedText

```csharp
public const string WriteFailedText = "That didn't work. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_AsksBeforeReplacing_System_String_System_String_"></a> AsksBeforeReplacing\(string?, string?\)

True when the new name replaces a different one: that asks first. Clearing, a first spell or the same name never asks.

```csharp
public static bool AsksBeforeReplacing(string? current, string? typed)
```

#### Parameters

`current` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`typed` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ClearedByGoodRead_System_String_"></a> ClearedByGoodRead\(string?\)

The read-failed sentence goes away with the next good read; a message about a write stays until the next write.

```csharp
public static bool ClearedByGoodRead(string? error)
```

#### Parameters

`error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ClosesReview_System_Boolean_System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> ClosesReview\(bool, long?, long?\)

The end review belongs to the fight it was opened on. A read that shows no fight, or another one, closes it (the end
went through although its answer timed out, or someone ended and started a fight); the same fight keeps it open.

```csharp
public static bool ClosesReview(bool ending, long? reviewedFightId, long? readFightId)
```

#### Parameters

`ending` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`reviewedFightId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`readFightId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ConcentrationDcText_System_Int32_"></a> ConcentrationDcText\(int\)

The notice after damage to a fighter who kept concentrating.

```csharp
public static string ConcentrationDcText(int dc)
```

#### Parameters

`dc` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ConcentrationFrom_System_String_"></a> ConcentrationFrom\(string?\)

What was typed, trimmed; null when blank (blank clears).

```csharp
public static string? ConcentrationFrom(string? raw)
```

#### Parameters

`raw` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ConcentrationSaveDc_System_String_System_String_System_Int32_DndMcpAICsharpFun_Domain_DndVersion_"></a> ConcentrationSaveDc\(string?, string?, int, DndVersion\)

The save DC to show after damage: the fighter held concentration before the change and still holds it after (a drop
to 0 HP ended it, so nothing is shown). Null otherwise.

```csharp
public static int? ConcentrationSaveDc(string? before, string? after, int hpChange, DndVersion edition)
```

#### Parameters

`before` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`after` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`hpChange` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ErrorAfterReviewClosed_System_String_"></a> ErrorAfterReviewClosed\(string?\)

"That didn't work" must not stay when the review closed because the fight is gone: it did work.

```csharp
public static string? ErrorAfterReviewClosed(string? error)
```

#### Parameters

`error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_FailuresText_System_Int32_"></a> FailuresText\(int\)

```csharp
public static string FailuresText(int count)
```

#### Parameters

`count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_IsDown_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> IsDown\(Combatant\)

At 0 of a maximum that is known; a fighter whose HP was never set is not down.

```csharp
public static bool IsDown(Combatant fighter)
```

#### Parameters

`fighter` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_LineLabel_DndMcpAICsharpFun_Features_Combat_Combatant_System_Int32_"></a> LineLabel\(Combatant, int\)

What a screen reader says for a fighter's line: the name first, then what the line shows.

```csharp
public static string LineLabel(Combatant fighter, int exhaustion = 0)
```

#### Parameters

`fighter` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

`exhaustion` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_LiveBlocked_System_Boolean_System_Boolean_System_Boolean_System_Boolean_"></a> LiveBlocked\(bool, bool, bool, bool\)

A live reload waits only while a write runs, the end-of-fight review is open, or
a number in a row is half typed (moving the row would take the focus, and the browser would save it unfinished), or a
"Name for players" is half typed (a reload would replace the text).
Open row panels and the add form survive a reload (their values live in the component).

```csharp
public static bool LiveBlocked(bool busy, bool ending, bool typingNumber, bool typingText)
```

#### Parameters

`busy` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ending` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`typingNumber` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`typingText` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_LooksDefeated_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Combat_Combatant__"></a> LooksDefeated\(IEnumerable<Combatant\>\)

Every fighter that is no player is down (or gone): how "Encounter defeated" starts.

```csharp
public static bool LooksDefeated(IEnumerable<Combatant> fighters)
```

#### Parameters

`fighters` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_MayRollDeathSave_DndMcpAICsharpFun_Features_Combat_Combatant_System_Nullable_System_Int64__System_Int32_"></a> MayRollDeathSave\(Combatant, long?, int\)

This turn's save of the fighter is still to be made (the fight checks it again).

```csharp
public static bool MayRollDeathSave(Combatant c, long? currentTurnId, int round)
```

#### Parameters

`c` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

`currentTurnId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`round` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_NotSavedText_System_Collections_Generic_IReadOnlyList_System_String__"></a> NotSavedText\(IReadOnlyList<string\>\)

The line under the end of a fight naming the players whose HP could not be saved; null when all were saved.

```csharp
public static string? NotSavedText(IReadOnlyList<string> names)
```

#### Parameters

`names` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_NowText_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> NowText\(Combatant\)

What a fighter has now, in the end review.

```csharp
public static string NowText(Combatant fighter)
```

#### Parameters

`fighter` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_OpenRow_System_Nullable_System_Int64__System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> OpenRow\(long?, long?, long?\)

The one fighter shown open: the one being typed in, else the one pressed, else the one whose turn it is.

```csharp
public static long? OpenRow(long? pressed, long? current, long? typingIn)
```

#### Parameters

`pressed` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`current` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`typingIn` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_RefusalText_DndMcpAICsharpFun_Features_Combat_Live_FightRefusal_"></a> RefusalText\(FightRefusal\)

What the DM is told about a refused change: nothing when the fight is simply gone (the page reads again).

```csharp
public static string? RefusalText(FightRefusal refusal)
```

#### Parameters

`refusal` [FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ReplaceConcentrationText_System_String_System_String_"></a> ReplaceConcentrationText\(string, string\)

The question before a second spell replaces the first.

```csharp
public static string ReplaceConcentrationText(string newSpell, string oldSpell)
```

#### Parameters

`newSpell` [string](https://learn.microsoft.com/dotnet/api/system.string)

`oldSpell` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ResetsRowState_System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> ResetsRowState\(long?, long?\)

Open rows, the condition picker and typed amounts belong to the fight they were made on.

```csharp
public static bool ResetsRowState(long? shownFightId, long? readFightId)
```

#### Parameters

`shownFightId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`readFightId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_ShowsDeathSaves_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> ShowsDeathSaves\(Combatant\)

A hero at 0 hit points of a known maximum: its marks are shown.

```csharp
public static bool ShowsDeathSaves(Combatant c)
```

#### Parameters

`c` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_StrikesName_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> StrikesName\(Combatant\)

A name is struck through once its fighter is out for good: a hero at three failures, anyone else at 0.

```csharp
public static bool StrikesName(Combatant c)
```

#### Parameters

`c` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_SuccessesText_System_Int32_"></a> SuccessesText\(int\)

"Successes 2 of 3".

```csharp
public static string SuccessesText(int count)
```

#### Parameters

`count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_TempText_System_Int32_"></a> TempText\(int\)

Beside a fighter's hit points while it has temporary ones.

```csharp
public static string TempText(int temp)
```

#### Parameters

`temp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_UndoText_System_String_System_Int32_System_Int32_System_Int32_System_Int32_"></a> UndoText\(string, int, int, int, int\)

The line above Undo. A hit that found temporary hit points also says how many are left.

```csharp
public static string UndoText(string name, int delta, int after, int tempBefore = 0, int tempAfter = 0)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`delta` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`after` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`tempBefore` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`tempAfter` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_FightTrackerRules_WriteFailureText_System_Exception_"></a> WriteFailureText\(Exception\)

What a failed change says. A timeout is not a failure: a change decided before the time ran out may still
land, so the DM is told to look first. Any other failure keeps the plain text.

```csharp
public static string WriteFailureText(Exception failure)
```

#### Parameters

`failure` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

