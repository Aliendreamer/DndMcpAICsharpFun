# <a id="DndMcpAICsharpFun_Features_Resolution_BreathWeaponRules"></a> Class BreathWeaponRules

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic Dragonborn breath-weapon rules (PHB): damage scales by character level tier,
and the save DC is 8 + proficiency bonus + Constitution modifier.

```csharp
public static class BreathWeaponRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BreathWeaponRules](DndMcpAICsharpFun.Features.Resolution.BreathWeaponRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_BreathWeaponRules_DiceForLevel_System_Int32_"></a> DiceForLevel\(int\)

```csharp
public static string DiceForLevel(int level)
```

#### Parameters

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_BreathWeaponRules_ProficiencyBonus_System_Int32_"></a> ProficiencyBonus\(int\)

```csharp
public static int ProficiencyBonus(int level)
```

#### Parameters

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Resolution_BreathWeaponRules_SaveDc_System_Int32_System_Int32_"></a> SaveDc\(int, int\)

```csharp
public static int SaveDc(int level, int conMod)
```

#### Parameters

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`conMod` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

