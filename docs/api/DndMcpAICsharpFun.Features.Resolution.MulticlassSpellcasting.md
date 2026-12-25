# <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting"></a> Class MulticlassSpellcasting

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic multiclass spellcasting composition (PHB "Multiclassing" — Spellcasting).
Combined caster level = Σ full-caster levels + ⌊half-caster levels / 2⌋ (Artificer ⌈level/2⌉)
+ ⌊third-caster levels / 3⌋. Warlock Pact Magic is EXCLUDED and reported separately.

```csharp
public static class MulticlassSpellcasting
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MulticlassSpellcasting](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_Classify_DndMcpAICsharpFun_Domain_ClassLevel_"></a> Classify\(ClassLevel\)

```csharp
public static CasterType Classify(ClassLevel c)
```

#### Parameters

`c` [ClassLevel](DndMcpAICsharpFun.Domain.ClassLevel.md)

#### Returns

 [CasterType](DndMcpAICsharpFun.Features.Resolution.CasterType.md)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_CombinedCasterLevel_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Domain_ClassLevel__DndMcpAICsharpFun_Domain_DndVersion_"></a> CombinedCasterLevel\(IEnumerable<ClassLevel\>, DndVersion\)

2024 PHB (books/canonical/phb24.json, Multiclassing - Spell Slots): "Half your levels (round up)"
in Paladin and Ranger; Eldritch Knight / Arcane Trickster are unchanged (third, round down).

```csharp
public static int CombinedCasterLevel(IEnumerable<ClassLevel> classes, DndVersion edition)
```

#### Parameters

`classes` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[ClassLevel](DndMcpAICsharpFun.Domain.ClassLevel.md)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_ResolveSlotSource_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Domain_ClassLevel__DndMcpAICsharpFun_Domain_DndVersion_"></a> ResolveSlotSource\(IEnumerable<ClassLevel\>, DndVersion\)

```csharp
public static MulticlassSpellcasting.SlotSource ResolveSlotSource(IEnumerable<ClassLevel> classes, DndVersion edition)
```

#### Parameters

`classes` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[ClassLevel](DndMcpAICsharpFun.Domain.ClassLevel.md)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [MulticlassSpellcasting](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.md).[SlotSource](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.SlotSource.md)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_SpellcastingAbility_System_String_"></a> SpellcastingAbility\(string\)

```csharp
public static string? SpellcastingAbility(string @class)
```

#### Parameters

`class` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_WarlockPact_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Domain_ClassLevel__"></a> WarlockPact\(IEnumerable<ClassLevel\>\)

```csharp
public static MulticlassSpellcasting.PactMagic? WarlockPact(IEnumerable<ClassLevel> classes)
```

#### Parameters

`classes` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[ClassLevel](DndMcpAICsharpFun.Domain.ClassLevel.md)\>

#### Returns

 [MulticlassSpellcasting](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.md).[PactMagic](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.PactMagic.md)?

