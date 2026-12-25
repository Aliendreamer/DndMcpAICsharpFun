# <a id="DndMcpAICsharpFun_Features_LevelUp_SubclassSpellTable"></a> Class SubclassSpellTable

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Cantrip and spell counts a subclass grants (Eldritch Knight, Arcane Trickster, any subclass with progression data),
read from the subclass entity: 2014 <code>cantripProgression</code> / <code>spellsKnownProgression</code>, 2024 the
"Spells Prepared" column of <code>subclassTableGroups</code> (with the same fallbacks the other way round). Index 0 is
class level 1. Counts are totals at each class level; the engine takes differences.

```csharp
public sealed record SubclassSpellTable : IEquatable<SubclassSpellTable>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SubclassSpellTable](DndMcpAICsharpFun.Features.LevelUp.SubclassSpellTable.md)

#### Implements

[IEquatable<SubclassSpellTable\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_SubclassSpellTable__ctor_System_Int32___System_Int32___System_String_"></a> SubclassSpellTable\(int\[\], int\[\], string\)

Cantrip and spell counts a subclass grants (Eldritch Knight, Arcane Trickster, any subclass with progression data),
read from the subclass entity: 2014 <code>cantripProgression</code> / <code>spellsKnownProgression</code>, 2024 the
"Spells Prepared" column of <code>subclassTableGroups</code> (with the same fallbacks the other way round). Index 0 is
class level 1. Counts are totals at each class level; the engine takes differences.

```csharp
public SubclassSpellTable(int[] Cantrips, int[] Spells, string Source)
```

#### Parameters

`Cantrips` [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

`Spells` [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

`Source` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_SubclassSpellTable_Cantrips"></a> Cantrips

```csharp
public int[] Cantrips { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

### <a id="DndMcpAICsharpFun_Features_LevelUp_SubclassSpellTable_Source"></a> Source

```csharp
public string Source { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SubclassSpellTable_Spells"></a> Spells

```csharp
public int[] Spells { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_SubclassSpellTable_CantripsKnown_System_Int32_"></a> CantripsKnown\(int\)

```csharp
public int CantripsKnown(int classLevel)
```

#### Parameters

`classLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SubclassSpellTable_From_DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_DndMcpAICsharpFun_Domain_DndVersion_"></a> From\(SubclassFields?, DndVersion\)

The table of a subclass, or null when its entity carries no cantrip or spell counts.

```csharp
public static SubclassSpellTable? From(SubclassFields? sub, DndVersion edition)
```

#### Parameters

`sub` [SubclassFields](DndMcpAICsharpFun.Domain.Entities.Fields.SubclassFields.md)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [SubclassSpellTable](DndMcpAICsharpFun.Features.LevelUp.SubclassSpellTable.md)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_SubclassSpellTable_SchoolNote_System_String_DndMcpAICsharpFun_Domain_DndVersion_"></a> SchoolNote\(string, DndVersion\)

The 2014 school limit note; null for 2024 (no school limit) and for subclasses without one.

```csharp
public static string? SchoolNote(string subclass, DndVersion edition)
```

#### Parameters

`subclass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_SubclassSpellTable_SpellsKnown_System_Int32_"></a> SpellsKnown\(int\)

```csharp
public int SpellsKnown(int classLevel)
```

#### Parameters

`classLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

