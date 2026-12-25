# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster"></a> Class EncounterMonster

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

One line of a saved encounter: a monster and how many of it. Carries what a fight needs to take the monsters in
(challenge rating, XP, initiative, hit points, AC) so adding a saved encounter to a fight never has to look anything up.

```csharp
public sealed record EncounterMonster : IEquatable<EncounterMonster>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)

#### Implements

[IEquatable<EncounterMonster\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster__ctor_System_String_System_String_System_Int32_System_Double_System_Int32_System_Int32_System_Int32_System_String_System_Nullable_System_Int32__"></a> EncounterMonster\(string, string, int, double, int, int, int, string?, int?\)

One line of a saved encounter: a monster and how many of it. Carries what a fight needs to take the monsters in
(challenge rating, XP, initiative, hit points, AC) so adding a saved encounter to a fight never has to look anything up.

```csharp
public EncounterMonster(string Id, string Name, int Count, double Cr, int Xp, int InitiativeModifier = 0, int AverageHp = 0, string? HpFormula = null, int? Ac = null)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Cr` [double](https://learn.microsoft.com/dotnet/api/system.double)

`Xp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`InitiativeModifier` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AverageHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`HpFormula` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Ac` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_Ac"></a> Ac

```csharp
public int? Ac { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_AverageHp"></a> AverageHp

```csharp
public int AverageHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_Count"></a> Count

```csharp
public int Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_Cr"></a> Cr

```csharp
public double Cr { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_HpFormula"></a> HpFormula

```csharp
public string? HpFormula { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_InitiativeModifier"></a> InitiativeModifier

```csharp
public int InitiativeModifier { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_Xp"></a> Xp

```csharp
public int Xp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_Flatten_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__"></a> Flatten\(IEnumerable<EncounterMonster\>\)

The flat per-combatant list (a count of 3 is three entries) the assessor and the fight use.

```csharp
public static IReadOnlyList<MonsterRef> Flatten(IEnumerable<EncounterMonster> lines)
```

#### Parameters

`lines` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMonster_From_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterRef__"></a> From\(IReadOnlyList<MonsterRef\>\)

The grouped lines of a flat monster list, first appearance first.

```csharp
public static IReadOnlyList<EncounterMonster> From(IReadOnlyList<MonsterRef> monsters)
```

#### Parameters

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

