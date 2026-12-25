# <a id="DndMcpAICsharpFun_Features_Dice_AuraRules"></a> Class AuraRules

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

Pure rules for the Aura of Protection.

```csharp
public static class AuraRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AuraRules](DndMcpAICsharpFun.Features.Dice.AuraRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Dice_AuraRules_Covering_System_Int64_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Dice_AuraMember__System_Collections_Generic_IReadOnlyDictionary_System_Int64_DndMcpAICsharpFun_Features_Dice_AuraState__"></a> Covering\(long, IReadOnlyList<AuraMember\>, IReadOnlyDictionary<long, AuraState\>\)

The paladin whose aura covers the hero (the paladin itself, or a hero standing in the aura), the one
with the highest Charisma modifier; null when none. A missing state is the default.

```csharp
public static AuraSource? Covering(long heroId, IReadOnlyList<AuraMember> party, IReadOnlyDictionary<long, AuraState> states)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`party` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AuraMember](DndMcpAICsharpFun.Features.Dice.AuraMember.md)\>

`states` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [AuraState](DndMcpAICsharpFun.Features.Dice.AuraState.md)\>

#### Returns

 [AuraSource](DndMcpAICsharpFun.Features.Dice.AuraSource.md)?

### <a id="DndMcpAICsharpFun_Features_Dice_AuraRules_HasAura_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> HasAura\(CharacterSheet\)

A paladin: the sheet has a feature whose name starts with "Aura of Protection".

```csharp
public static bool HasAura(CharacterSheet sheet)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Dice_AuraRules_RangeLabel_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> RangeLabel\(CharacterSheet\)

"30 ft" from paladin level 18, else "10 ft".

```csharp
public static string RangeLabel(CharacterSheet sheet)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

