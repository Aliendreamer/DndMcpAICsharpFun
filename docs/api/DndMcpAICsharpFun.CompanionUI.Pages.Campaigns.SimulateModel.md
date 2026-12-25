# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel"></a> Class SimulateModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The choices of the hero page's Simulate tab and the line about the picked roll. It is one hero's: another hero gets
another model. Nothing is saved; <code class="paramref">preview</code> asks what a roll would be without rolling it.

```csharp
public sealed class SimulateModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SimulateModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.SimulateModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel__ctor_System_Func_DndMcpAICsharpFun_Features_Dice_RollRequest_DndMcpAICsharpFun_Features_Dice_SimulatedHero_System_Threading_Tasks_Task_DndMcpAICsharpFun_Features_Dice_RollPreview___System_Action_System_Exception__"></a> SimulateModel\(Func<RollRequest, SimulatedHero, Task<RollPreview?\>\>, Action<Exception\>\)

The choices of the hero page's Simulate tab and the line about the picked roll. It is one hero's: another hero gets
another model. Nothing is saved; <code class="paramref">preview</code> asks what a roll would be without rolling it.

```csharp
public SimulateModel(Func<RollRequest, SimulatedHero, Task<RollPreview?>> preview, Action<Exception> failed)
```

#### Parameters

`preview` [Func](https://learn.microsoft.com/dotnet/api/system.func\-3)<[RollRequest](DndMcpAICsharpFun.Features.Dice.RollRequest.md), [SimulatedHero](DndMcpAICsharpFun.Features.Dice.SimulatedHero.md), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RollPreview](DndMcpAICsharpFun.Features.Dice.RollPreview.md)?\>\>

`failed` [Action](https://learn.microsoft.com/dotnet/api/system.action\-1)<[Exception](https://learn.microsoft.com/dotnet/api/system.exception)\>

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_FailedText"></a> FailedText

```csharp
public const string FailedText = "What the roll would be couldn't be worked out."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_Conditions"></a> Conditions

```csharp
public IReadOnlySet<Condition> Conditions { get; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_Exhaustion"></a> Exhaustion

```csharp
public int Exhaustion { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_Lines"></a> Lines

What the picked roll would be, then the rules the app cannot apply; empty with nothing to say.

```csharp
public IReadOnlyList<string> Lines { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_Simulated"></a> Simulated

```csharp
public SimulatedHero Simulated { get; }
```

#### Property Value

 [SimulatedHero](DndMcpAICsharpFun.Features.Dice.SimulatedHero.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_Toggles"></a> Toggles

The conditions to tick; exhaustion has its level instead.

```csharp
public static IReadOnlyList<Condition> Toggles { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_AsNowAsync"></a> AsNowAsync\(\)

```csharp
public Task AsNowAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_Describe_DndMcpAICsharpFun_Features_Dice_RollRequest_DndMcpAICsharpFun_Features_Dice_RollPreview_"></a> Describe\(RollRequest, RollPreview\)

"d20 + 5 with disadvantage: Poisoned", "fails: Paralyzed", "d20, bonus unknown", then the
reminders. Empty while neither dice nor a roll to make are picked.

```csharp
public static IReadOnlyList<string> Describe(RollRequest request, RollPreview preview)
```

#### Parameters

`request` [RollRequest](DndMcpAICsharpFun.Features.Dice.RollRequest.md)

`preview` [RollPreview](DndMcpAICsharpFun.Features.Dice.RollPreview.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_Follow_DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_"></a> Follow\(HeroNow?\)

The hero was read. The first read gives the choices; a later one only waits for
`AsNowAsync`.

```csharp
public void Follow(HeroNow? now)
```

#### Parameters

`now` [HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_PickedAsync_DndMcpAICsharpFun_Features_Dice_RollRequest_"></a> PickedAsync\(RollRequest\)

```csharp
public Task PickedAsync(RollRequest request)
```

#### Parameters

`request` [RollRequest](DndMcpAICsharpFun.Features.Dice.RollRequest.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_RefreshAsync"></a> RefreshAsync\(\)

Asks again; an answer to an earlier question that arrives later is dropped.

```csharp
public Task RefreshAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_SetExhaustionAsync_System_Int32_"></a> SetExhaustionAsync\(int\)

```csharp
public Task SetExhaustionAsync(int level)
```

#### Parameters

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_SimulateModel_ToggleAsync_DndMcpAICsharpFun_Features_Combat_Condition_"></a> ToggleAsync\(Condition\)

```csharp
public Task ToggleAsync(Condition condition)
```

#### Parameters

`condition` [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

