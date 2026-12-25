# <a id="DndMcpAICsharpFun_Features_Campaigns_State_FeatureUseRules"></a> Class FeatureUseRules

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

The rules of a hero's counters, pure: which entries of the book list hold for a sheet, how many uses each gives, and
what a step does. Maximums are worked out from the sheet each time; a stored number above one counts as the maximum.

```csharp
public static class FeatureUseRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FeatureUseRules](DndMcpAICsharpFun.Features.Campaigns.State.FeatureUseRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_FeatureUseRules_MaxOwnCounters"></a> MaxOwnCounters

```csharp
public const int MaxOwnCounters = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_FeatureUseRules_MaxOwnName"></a> MaxOwnName

```csharp
public const int MaxOwnName = 60
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_FeatureUseRules_MaxOwnUses"></a> MaxOwnUses

```csharp
public const int MaxOwnUses = 99
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_FeatureUseRules_Read_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_HeroState_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Resolution_FeatureUse__"></a> Read\(CharacterSheet, HeroState, IReadOnlyList<FeatureUse\>\)

```csharp
public static HeroFeatures Read(CharacterSheet sheet, HeroState state, IReadOnlyList<FeatureUse> uses)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

`uses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureUse](DndMcpAICsharpFun.Features.Resolution.FeatureUse.md)\>

#### Returns

 [HeroFeatures](DndMcpAICsharpFun.Features.Campaigns.State.HeroFeatures.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_FeatureUseRules_WaitDice_DndMcpAICsharpFun_Domain_CharacterSheet_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Resolution_FeatureUse__System_String_"></a> WaitDice\(CharacterSheet, IReadOnlyList<FeatureUse\>, string\)

The dice of the wait after a counter's special use; null when its wait is not rolled.

```csharp
public static (int Count, int Size)? WaitDice(CharacterSheet sheet, IReadOnlyList<FeatureUse> uses, string key)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`uses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureUse](DndMcpAICsharpFun.Features.Resolution.FeatureUse.md)\>

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 \([int](https://learn.microsoft.com/dotnet/api/system.int32) [Count](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32\-.count), [int](https://learn.microsoft.com/dotnet/api/system.int32) [Size](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32\-.size)\)?

