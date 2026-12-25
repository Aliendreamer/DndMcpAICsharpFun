# <a id="DndMcpAICsharpFun_Features_LevelUp_AbilityScoreRules"></a> Class AbilityScoreRules

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class AbilityScoreRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityScoreRules](DndMcpAICsharpFun.Features.LevelUp.AbilityScoreRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_LevelUp_AbilityScoreRules_MaxScore"></a> MaxScore

```csharp
public const int MaxScore = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AbilityScoreRules_PointBuyBudget"></a> PointBuyBudget

```csharp
public const int PointBuyBudget = 27
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AbilityScoreRules_StandardArray"></a> StandardArray

```csharp
public static readonly int[] StandardArray
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_AbilityScoreRules_ApplyIncreases_System_Collections_Generic_Dictionary_System_String_System_Int32__System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Int32___"></a> ApplyIncreases\(Dictionary<string, int\>, IEnumerable<KeyValuePair<string, int\>\>\)

Adds origin increases (keys in any case) to the totals, each clamped at 20; unknown keys are ignored.

```csharp
public static void ApplyIncreases(Dictionary<string, int> totals, IEnumerable<KeyValuePair<string, int>> increases)
```

#### Parameters

`totals` [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`increases` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_AbilityScoreRules_LevelOneTotals_DndMcpAICsharpFun_Domain_AbilityScores_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Int32___"></a> LevelOneTotals\(AbilityScores, IEnumerable<KeyValuePair<string, int\>\>?\)

The level-1 totals, keyed "STR".."CHA": base scores plus origin increases, clamped at 20. The one
source for the engine's level-1 sheet and the new-hero form's live check.

```csharp
public static Dictionary<string, int> LevelOneTotals(AbilityScores scores, IEnumerable<KeyValuePair<string, int>>? increases)
```

#### Parameters

`scores` [AbilityScores](DndMcpAICsharpFun.Domain.AbilityScores.md)

`increases` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>\>?

#### Returns

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_AbilityScoreRules_PointBuyCost_DndMcpAICsharpFun_Domain_AbilityScores_"></a> PointBuyCost\(AbilityScores\)

Total point-buy cost; scores outside 8-15 count as 0 (Validate refuses them).

```csharp
public static int PointBuyCost(AbilityScores scores)
```

#### Parameters

`scores` [AbilityScores](DndMcpAICsharpFun.Domain.AbilityScores.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_AbilityScoreRules_Validate_System_String_DndMcpAICsharpFun_Domain_AbilityScores_"></a> Validate\(string, AbilityScores\)

Null when valid, otherwise the message to show.

```csharp
public static string? Validate(string method, AbilityScores scores)
```

#### Parameters

`method` [string](https://learn.microsoft.com/dotnet/api/system.string)

`scores` [AbilityScores](DndMcpAICsharpFun.Domain.AbilityScores.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

