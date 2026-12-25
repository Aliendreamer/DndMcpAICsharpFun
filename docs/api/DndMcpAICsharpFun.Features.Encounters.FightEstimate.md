# <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate"></a> Class FightEstimate

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A second opinion next to the book rating: roughly how many rounds the fight lasts and which hero is most at risk.
Pure and deterministic (no dice): both sides deal their expected damage per round at full strength.

<ul><li>Hit chance is (21 + to-hit - AC) / 20, never below 5% (a natural 20 hits) nor above 95% (a natural 1 misses). Critical hits are not
counted extra, and saving-throw attacks and spells are not counted at all.</li><li>A hero attacks as often as the sheet says (one, or more with Extra Attack) with the main weapon against the monsters' average AC;
Bless adds 2.5 on average to the hero's attack rolls. A hero whose weapon attack cannot be read has "offence unknown" and adds nothing.</li><li>A monster uses its best attack routine from the stat block (Multiattack when readable); when it cannot be read the DMG's
"monster statistics by CR" table gives its attack bonus and damage per round, and the monster is named in the notes.</li><li>A quick party (levels only) uses the default hero of `QuickHero`, named as a default.</li></ul>

Nothing is made up: an input that cannot be read is listed in `Unknowns` and what needs it is left out.

```csharp
public sealed record FightEstimate : IEquatable<FightEstimate>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightEstimate](DndMcpAICsharpFun.Features.Encounters.FightEstimate.md)

#### Implements

[IEquatable<FightEstimate\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate__ctor_DndMcpAICsharpFun_Features_Encounters_FightVerdict_System_Nullable_System_Int32__System_Nullable_System_Int32__DndMcpAICsharpFun_Features_Encounters_AtRiskHero_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__"></a> FightEstimate\(FightVerdict, int?, int?, AtRiskHero?, IReadOnlyList<string\>, IReadOnlyList<string\>\)

A second opinion next to the book rating: roughly how many rounds the fight lasts and which hero is most at risk.
Pure and deterministic (no dice): both sides deal their expected damage per round at full strength.

<ul><li>Hit chance is (21 + to-hit - AC) / 20, never below 5% (a natural 20 hits) nor above 95% (a natural 1 misses). Critical hits are not
counted extra, and saving-throw attacks and spells are not counted at all.</li><li>A hero attacks as often as the sheet says (one, or more with Extra Attack) with the main weapon against the monsters' average AC;
Bless adds 2.5 on average to the hero's attack rolls. A hero whose weapon attack cannot be read has "offence unknown" and adds nothing.</li><li>A monster uses its best attack routine from the stat block (Multiattack when readable); when it cannot be read the DMG's
"monster statistics by CR" table gives its attack bonus and damage per round, and the monster is named in the notes.</li><li>A quick party (levels only) uses the default hero of `QuickHero`, named as a default.</li></ul>

Nothing is made up: an input that cannot be read is listed in `Unknowns` and what needs it is left out.

```csharp
public FightEstimate(FightVerdict Verdict, int? PartyRounds, int? MonsterRounds, AtRiskHero? MostAtRisk, IReadOnlyList<string> Assumptions, IReadOnlyList<string> Unknowns)
```

#### Parameters

`Verdict` [FightVerdict](DndMcpAICsharpFun.Features.Encounters.FightVerdict.md)

`PartyRounds` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`MonsterRounds` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`MostAtRisk` [AtRiskHero](DndMcpAICsharpFun.Features.Encounters.AtRiskHero.md)?

`Assumptions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Unknowns` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_BlessAverage"></a> BlessAverage

```csharp
public const double BlessAverage = 2.5
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_LoseRatio"></a> LoseRatio

The party likely loses when it needs at least this many times the rounds the monsters need.

```csharp
public const double LoseRatio = 1.3
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_MaxHitChance"></a> MaxHitChance

```csharp
public const double MaxHitChance = 0.95
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_MinHitChance"></a> MinHitChance

```csharp
public const double MinHitChance = 0.05
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_WinRatio"></a> WinRatio

The party wins when it needs at most this share of the rounds the monsters need.

```csharp
public const double WinRatio = 0.7
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_AdvisorText"></a> AdvisorText

The lines the advisor is told (numbers from code only).

```csharp
public string AdvisorText { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_Assumptions"></a> Assumptions

```csharp
public IReadOnlyList<string> Assumptions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_AtRiskText"></a> AtRiskText

```csharp
public string? AtRiskText { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_MonsterRounds"></a> MonsterRounds

```csharp
public int? MonsterRounds { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_MostAtRisk"></a> MostAtRisk

```csharp
public AtRiskHero? MostAtRisk { get; init; }
```

#### Property Value

 [AtRiskHero](DndMcpAICsharpFun.Features.Encounters.AtRiskHero.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_NotesText"></a> NotesText

Assumptions and unknown inputs on one muted line.

```csharp
public string NotesText { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_PartyRounds"></a> PartyRounds

```csharp
public int? PartyRounds { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_RoundsText"></a> RoundsText

```csharp
public string RoundsText { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_Unknowns"></a> Unknowns

```csharp
public IReadOnlyList<string> Unknowns { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_Verdict"></a> Verdict

```csharp
public FightVerdict Verdict { get; init; }
```

#### Property Value

 [FightVerdict](DndMcpAICsharpFun.Features.Encounters.FightVerdict.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_VerdictText"></a> VerdictText

```csharp
public string VerdictText { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_Compute_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_PartyEntry__System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__System_Collections_Generic_IReadOnlyDictionary_System_String_DndMcpAICsharpFun_Features_Encounters_MonsterOffence__"></a> Compute\(IReadOnlyList<PartyEntry\>?, IReadOnlyList<int\>, IReadOnlyList<EncounterMonster\>, IReadOnlyDictionary<string, MonsterOffence\>\)

The estimate, or null with no monsters or no party.

```csharp
public static FightEstimate? Compute(IReadOnlyList<PartyEntry>? entries, IReadOnlyList<int> levels, IReadOnlyList<EncounterMonster> lines, IReadOnlyDictionary<string, MonsterOffence> offences)
```

#### Parameters

`entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PartyEntry](DndMcpAICsharpFun.Features.Encounters.PartyEntry.md)\>?

The real heroes, or null/empty for a quick party.

`levels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

One level per hero (the quick party's levels).

`lines` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

`offences` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MonsterOffence](DndMcpAICsharpFun.Features.Encounters.MonsterOffence.md)\>

Parsed attack routines by monster id; a monster without one uses the CR table.

#### Returns

 [FightEstimate](DndMcpAICsharpFun.Features.Encounters.FightEstimate.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_HitChance_System_Double_System_Double_"></a> HitChance\(double, double\)

The chance one attack hits: (21 + to-hit + bonus - AC) / 20 between `MinHitChance` and `MaxHitChance`.

```csharp
public static double HitChance(double toHit, double ac)
```

#### Parameters

`toHit` [double](https://learn.microsoft.com/dotnet/api/system.double)

`ac` [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Returns

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_QuickHeroFor_System_Int32_"></a> QuickHeroFor\(int\)

```csharp
public static FightEstimate.QuickHero QuickHeroFor(int level)
```

#### Parameters

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [FightEstimate](DndMcpAICsharpFun.Features.Encounters.FightEstimate.md).[QuickHero](DndMcpAICsharpFun.Features.Encounters.FightEstimate.QuickHero.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_VerdictFor_System_Double_System_Double_"></a> VerdictFor\(double, double\)

```csharp
public static FightVerdict VerdictFor(double partyRounds, double monsterRounds)
```

#### Parameters

`partyRounds` [double](https://learn.microsoft.com/dotnet/api/system.double)

`monsterRounds` [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Returns

 [FightVerdict](DndMcpAICsharpFun.Features.Encounters.FightVerdict.md)

