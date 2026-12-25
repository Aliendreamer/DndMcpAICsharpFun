# <a id="DndMcpAICsharpFun_Domain_PopularBuild"></a> Class PopularBuild

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A curated, community-popular character build (multiclass recipe) with a level-by-level progression.

```csharp
public sealed class PopularBuild
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_AbilityOrder"></a> AbilityOrder

Ability abbreviations (STR, DEX, CON, INT, WIS, CHA), most important first, 1 to 6, no duplicates; the
standard array is placed by it when a hero is made from the build. Null or empty means no order.

```csharp
public List<string>? AbilityOrder { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_Classes"></a> Classes

```csharp
public List<string> Classes { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_CreatedAt"></a> CreatedAt

```csharp
public DateTimeOffset CreatedAt { get; set; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_Edition"></a> Edition

```csharp
public string Edition { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_HowItWorks"></a> HowItWorks

```csharp
public string HowItWorks { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_Id"></a> Id

```csharp
public int Id { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_Progression"></a> Progression

```csharp
public List<ProgressionStep> Progression { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[ProgressionStep](DndMcpAICsharpFun.Domain.ProgressionStep.md)\>

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_Slug"></a> Slug

```csharp
public string Slug { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_SourceTitle"></a> SourceTitle

```csharp
public string SourceTitle { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_SourceUrl"></a> SourceUrl

```csharp
public string SourceUrl { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_Summary"></a> Summary

```csharp
public string Summary { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_Tags"></a> Tags

```csharp
public List<string> Tags { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_PopularBuild_UpdatedAt"></a> UpdatedAt

```csharp
public DateTimeOffset UpdatedAt { get; set; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

