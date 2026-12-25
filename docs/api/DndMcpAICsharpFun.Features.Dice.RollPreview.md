# <a id="DndMcpAICsharpFun_Features_Dice_RollPreview"></a> Class RollPreview

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

What a roll would be, without rolling it: the hero's bonus (null = unknown; exhaustion's penalty is not in
it), the mode, what the conditions, exhaustion and a heavy load do, and the rules the app cannot apply itself.

```csharp
public sealed record RollPreview : IEquatable<RollPreview>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollPreview](DndMcpAICsharpFun.Features.Dice.RollPreview.md)

#### Implements

[IEquatable<RollPreview\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_RollPreview__ctor_System_Nullable_System_Int32__DndMcpAICsharpFun_Features_Dice_RollMode_DndMcpAICsharpFun_Features_Campaigns_State_ConditionsOnRoll_DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionOnRoll_System_Collections_Generic_IReadOnlyList_System_String__System_Boolean_"></a> RollPreview\(int?, RollMode, ConditionsOnRoll, ExhaustionOnRoll?, IReadOnlyList<string\>, bool\)

What a roll would be, without rolling it: the hero's bonus (null = unknown; exhaustion's penalty is not in
it), the mode, what the conditions, exhaustion and a heavy load do, and the rules the app cannot apply itself.

```csharp
public RollPreview(int? Bonus, RollMode Mode, ConditionsOnRoll Conditions, ExhaustionOnRoll? Exhaustion, IReadOnlyList<string> Reminders, bool HeavyLoad = false)
```

#### Parameters

`Bonus` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Mode` [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

`Conditions` [ConditionsOnRoll](DndMcpAICsharpFun.Features.Campaigns.State.ConditionsOnRoll.md)

`Exhaustion` [ExhaustionOnRoll](DndMcpAICsharpFun.Features.Campaigns.State.ExhaustionOnRoll.md)?

`Reminders` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`HeavyLoad` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_RollPreview_Bonus"></a> Bonus

```csharp
public int? Bonus { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Dice_RollPreview_Conditions"></a> Conditions

```csharp
public ConditionsOnRoll Conditions { get; init; }
```

#### Property Value

 [ConditionsOnRoll](DndMcpAICsharpFun.Features.Campaigns.State.ConditionsOnRoll.md)

### <a id="DndMcpAICsharpFun_Features_Dice_RollPreview_Exhaustion"></a> Exhaustion

```csharp
public ExhaustionOnRoll? Exhaustion { get; init; }
```

#### Property Value

 [ExhaustionOnRoll](DndMcpAICsharpFun.Features.Campaigns.State.ExhaustionOnRoll.md)?

### <a id="DndMcpAICsharpFun_Features_Dice_RollPreview_HeavyLoad"></a> HeavyLoad

```csharp
public bool HeavyLoad { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Dice_RollPreview_Mode"></a> Mode

```csharp
public RollMode Mode { get; init; }
```

#### Property Value

 [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

### <a id="DndMcpAICsharpFun_Features_Dice_RollPreview_Reminders"></a> Reminders

```csharp
public IReadOnlyList<string> Reminders { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

