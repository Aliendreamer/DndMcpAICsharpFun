# <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionRules"></a> Class ExhaustionRules

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

What a level of exhaustion does, from the condition's text in both editions. Worked out when asked, never stored:
the sheet keeps its own values. Level 6 is death, which is the DM's to play.

```csharp
public static class ExhaustionRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ExhaustionRules](DndMcpAICsharpFun.Features.Campaigns.State.ExhaustionRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionRules_ForRoll_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_DndMcpAICsharpFun_Features_Dice_RollPurposeKind_"></a> ForRoll\(DndVersion, int, RollPurposeKind\)

Null when it does nothing to such a roll. Initiative is an ability check.

```csharp
public static ExhaustionOnRoll? ForRoll(DndVersion edition, int level, RollPurposeKind kind)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`kind` [RollPurposeKind](DndMcpAICsharpFun.Features.Dice.RollPurposeKind.md)

#### Returns

 [ExhaustionOnRoll](DndMcpAICsharpFun.Features.Campaigns.State.ExhaustionOnRoll.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionRules_Half_System_Int32_"></a> Half\(int\)

Rounded down.

```csharp
public static int Half(int max)
```

#### Parameters

`max` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionRules_HalvesMaxHp_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_"></a> HalvesMaxHp\(DndVersion, int\)

```csharp
public static bool HalvesMaxHp(DndVersion edition, int level)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionRules_MaxHp_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_System_Int32_"></a> MaxHp\(DndVersion, int, int\)

```csharp
public static int MaxHp(DndVersion edition, int level, int sheetMax)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`sheetMax` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionRules_Note_System_Int32_"></a> Note\(int\)

```csharp
public static string Note(int level)
```

#### Parameters

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionRules_RollText_System_Int32_System_Int32_System_Boolean_"></a> RollText\(int, int, bool\)

How a roll names what exhaustion did: "Exhaustion 2: -4", or disadvantage when nothing was taken off.

```csharp
public static string RollText(int level, int penalty, bool cancelsAdvantage)
```

#### Parameters

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`penalty` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`cancelsAdvantage` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_ExhaustionRules_Speed_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_System_Int32_"></a> Speed\(DndVersion, int, int\)

Rounded down, never below 0.

```csharp
public static int Speed(DndVersion edition, int level, int speed)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`speed` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

