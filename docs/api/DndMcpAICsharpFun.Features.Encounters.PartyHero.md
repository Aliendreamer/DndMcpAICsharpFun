# <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero"></a> Class PartyHero

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero as the party shows it, read from the latest sheet: level, AC, hit points, the main weapon's attack and damage,
the spell DC and attack of a caster and the attuned items. A number the sheet cannot give is null or says "unknown"
(never guessed). The numeric fields (to-hit, average damage per hit and its dice text, spell DC and attack, attacks per round, initiative bonus) follow the
same rules as the text lines and feed the fight estimate; `AttacksPerRound` is 1 unless the sheet lists Extra Attack.

```csharp
public sealed record PartyHero : IEquatable<PartyHero>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PartyHero](DndMcpAICsharpFun.Features.Encounters.PartyHero.md)

#### Implements

[IEquatable<PartyHero\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero__ctor_System_Int64_System_String_System_String_System_Int32_System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Nullable_System_Int32__System_Nullable_System_Double__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Int32_System_String_System_Int32_"></a> PartyHero\(long, string, string, int, int?, int?, string?, string?, IReadOnlyList<string\>, string?, DndVersion, int?, double?, int?, int?, int, string?, int\)

A hero as the party shows it, read from the latest sheet: level, AC, hit points, the main weapon's attack and damage,
the spell DC and attack of a caster and the attuned items. A number the sheet cannot give is null or says "unknown"
(never guessed). The numeric fields (to-hit, average damage per hit and its dice text, spell DC and attack, attacks per round, initiative bonus) follow the
same rules as the text lines and feed the fight estimate; `AttacksPerRound` is 1 unless the sheet lists Extra Attack.

```csharp
public PartyHero(long HeroId, string Name, string Classes, int Level, int? Ac, int? MaxHp, string? Weapon, string? Caster, IReadOnlyList<string> Items, string? CampaignName, DndVersion Edition, int? WeaponToHit = null, double? WeaponDamageAverage = null, int? SpellSaveDc = null, int? SpellAttack = null, int AttacksPerRound = 1, string? WeaponDamageDice = null, int InitiativeMod = 0)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Classes` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Ac` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`MaxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Weapon` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Caster` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`CampaignName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`WeaponToHit` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`WeaponDamageAverage` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`SpellSaveDc` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`SpellAttack` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`AttacksPerRound` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`WeaponDamageDice` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`InitiativeMod` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_Ac"></a> Ac

```csharp
public int? Ac { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_AttacksPerRound"></a> AttacksPerRound

```csharp
public int AttacksPerRound { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_CampaignName"></a> CampaignName

```csharp
public string? CampaignName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_Caster"></a> Caster

```csharp
public string? Caster { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_Classes"></a> Classes

```csharp
public string Classes { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_InitiativeMod"></a> InitiativeMod

```csharp
public int InitiativeMod { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_Items"></a> Items

```csharp
public IReadOnlyList<string> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_Label"></a> Label

"Aria — Fighter 5 (World)".

```csharp
public string Label { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_MaxHp"></a> MaxHp

```csharp
public int? MaxHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_SpellAttack"></a> SpellAttack

```csharp
public int? SpellAttack { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_SpellSaveDc"></a> SpellSaveDc

```csharp
public int? SpellSaveDc { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_Summary"></a> Summary

The compact line under a picked hero.

```csharp
public string Summary { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_Weapon"></a> Weapon

```csharp
public string? Weapon { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_WeaponDamageAverage"></a> WeaponDamageAverage

```csharp
public double? WeaponDamageAverage { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_WeaponDamageDice"></a> WeaponDamageDice

```csharp
public string? WeaponDamageDice { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyHero_WeaponToHit"></a> WeaponToHit

```csharp
public int? WeaponToHit { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

