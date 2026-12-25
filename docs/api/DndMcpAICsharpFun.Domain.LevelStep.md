# <a id="DndMcpAICsharpFun_Domain_LevelStep"></a> Class LevelStep

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

One level taken. Choice keys: subclass, asi, fightingStyle, expertise, invocations, metamagic,
maneuvers, skills, cantrips, spells, swapOut, swapIn, epicBoon.

```csharp
public sealed class LevelStep
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LevelStep](DndMcpAICsharpFun.Domain.LevelStep.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_LevelStep_Choices"></a> Choices

```csharp
public Dictionary<string, string> Choices { get; set; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_LevelStep_Class"></a> Class

```csharp
public string Class { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_LevelStep_ClassLevel"></a> ClassLevel

```csharp
public int ClassLevel { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_LevelStep_HpGain"></a> HpGain

The hit die part this level gave (fixed value or roll, before Constitution); written by every replay.

```csharp
public int HpGain { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_LevelStep_HpRoll"></a> HpRoll

The hit die roll of this level (1 to the die size); null = the fixed average. Level 1 of a hero is
always the full die and ignores it.

```csharp
public int? HpRoll { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_LevelStep_HpRolled"></a> HpRolled

What the app rolled for this level. It stays while the fixed value is used, so going back to the roll never
rolls again.

```csharp
public int? HpRolled { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_LevelStep_Level"></a> Level

```csharp
public int Level { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

