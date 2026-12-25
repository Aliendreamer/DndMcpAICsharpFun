# <a id="DndMcpAICsharpFun_Features_Encounters_PartyRules"></a> Class PartyRules

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Pure helpers of the party: labels, the levels the rating uses and the lines the advisor reads.

```csharp
public static class PartyRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PartyRules](DndMcpAICsharpFun.Features.Encounters.PartyRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyRules_MaxConcentrationChars"></a> MaxConcentrationChars

```csharp
public const int MaxConcentrationChars = 60
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyRules_MaxHeroes"></a> MaxHeroes

```csharp
public const int MaxHeroes = 10
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyRules_AdvisorLines_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Encounters_PartyEntry__"></a> AdvisorLines\(IEnumerable<PartyEntry\>\)

One line per hero for the advisor's prompt: level, AC, HP, weapon attack, caster numbers, items, Bless and concentration.

```csharp
public static IReadOnlyList<string> AdvisorLines(IEnumerable<PartyEntry> party)
```

#### Parameters

`party` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[PartyEntry](DndMcpAICsharpFun.Features.Encounters.PartyEntry.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyRules_ClampLevel_System_Int32_"></a> ClampLevel\(int\)

A hero's level as encounter math accepts it: a blank or hand-edited sheet can hold 0 or more than 20.

```csharp
public static int ClampLevel(int level)
```

#### Parameters

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyRules_CleanConcentration_System_String_"></a> CleanConcentration\(string?\)

```csharp
public static string? CleanConcentration(string? text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyRules_Label_System_String_System_String_System_Int32_System_String_"></a> Label\(string, string, int, string?\)

```csharp
public static string Label(string name, string classes, int level, string? campaign)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`classes` [string](https://learn.microsoft.com/dotnet/api/system.string)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`campaign` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyRules_Levels_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Encounters_PartyEntry__"></a> Levels\(IEnumerable<PartyEntry\>\)

The total level of each picked hero, which the XP thresholds use.

```csharp
public static IReadOnlyList<int> Levels(IEnumerable<PartyEntry> party)
```

#### Parameters

`party` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[PartyEntry](DndMcpAICsharpFun.Features.Encounters.PartyEntry.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

