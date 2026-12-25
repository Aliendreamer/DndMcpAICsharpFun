# <a id="DndMcpAICsharpFun_Domain_SeededBuildSlug"></a> Class SeededBuildSlug

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A starting-list build short name the seeder has handled, so an admin's delete or rename sticks.

```csharp
public sealed class SeededBuildSlug
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SeededBuildSlug](DndMcpAICsharpFun.Domain.SeededBuildSlug.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_SeededBuildSlug_AbilityOrderSeededAt"></a> AbilityOrderSeededAt

When the seeder filled this build's ability order; null until it has.

```csharp
public DateTimeOffset? AbilityOrderSeededAt { get; set; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Domain_SeededBuildSlug_PicksSeededAt"></a> PicksSeededAt

When the seeder filled this build's per-level picks; null until it has.

```csharp
public DateTimeOffset? PicksSeededAt { get; set; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Domain_SeededBuildSlug_SeededAt"></a> SeededAt

```csharp
public DateTimeOffset SeededAt { get; set; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Domain_SeededBuildSlug_Slug"></a> Slug

```csharp
public string Slug { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

