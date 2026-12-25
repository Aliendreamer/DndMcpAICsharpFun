# <a id="DndMcpAICsharpFun_Features_Dice_WeaponProficiency"></a> Class WeaponProficiency

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads the weapon proficiency strings a sheet stores ("Simple weapons", "Rapiers", "Martial weapons that
have the light property"…) against one weapon.

```csharp
public static class WeaponProficiency
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[WeaponProficiency](DndMcpAICsharpFun.Features.Dice.WeaponProficiency.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponProficiency_Check_System_Collections_Generic_IEnumerable_System_String__DndMcpAICsharpFun_Features_Dice_WeaponInfo_"></a> Check\(IEnumerable<string\>, WeaponInfo\)

Proficient when a plain entry names the weapon or its category. A conditional or unreadable entry that
could cover the weapon's category makes the answer Unknown when no plain entry decides it.

```csharp
public static ProficiencyMatch Check(IEnumerable<string> stored, WeaponInfo weapon)
```

#### Parameters

`stored` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`weapon` [WeaponInfo](DndMcpAICsharpFun.Features.Dice.WeaponInfo.md)

#### Returns

 [ProficiencyMatch](DndMcpAICsharpFun.Features.Dice.ProficiencyMatch.md)

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponProficiency_Normalise_System_String_"></a> Normalise\(string\)

Lower case, item tags replaced by their name, no trailing " weapon"/" weapons", singular
("Rapiers" and "Rapier" give the same text).

```csharp
public static string Normalise(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

