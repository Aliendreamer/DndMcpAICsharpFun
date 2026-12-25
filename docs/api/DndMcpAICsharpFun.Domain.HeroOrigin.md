# <a id="DndMcpAICsharpFun_Domain_HeroOrigin"></a> Class HeroOrigin

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class HeroOrigin
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroOrigin](DndMcpAICsharpFun.Domain.HeroOrigin.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_Background"></a> Background

```csharp
public string Background { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_CustomOrigin"></a> CustomOrigin

```csharp
public bool CustomOrigin { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_Features"></a> Features

```csharp
public List<CharacterFeature> Features { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[CharacterFeature](DndMcpAICsharpFun.Domain.CharacterFeature.md)\>

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_Increases"></a> Increases

Origin ability increases keyed by "STR", "DEX", "CON", "INT", "WIS", "CHA".

```csharp
public Dictionary<string, int> Increases { get; set; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_Languages"></a> Languages

```csharp
public List<string> Languages { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_OriginFeat"></a> OriginFeat

```csharp
public string? OriginFeat { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_ScoreMethod"></a> ScoreMethod

"array", "pointbuy" or "manual".

```csharp
public string ScoreMethod { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_Skills"></a> Skills

Background and species grants, filled from the corpus at creation and seeded into the sheet by replay.

```csharp
public List<string> Skills { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_Species"></a> Species

```csharp
public string Species { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_Speed"></a> Speed

Walking speed of the species (subrace), 0 = not recorded (30 is used).

```csharp
public int Speed { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_HeroOrigin_Tools"></a> Tools

```csharp
public List<string> Tools { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

