# <a id="DndMcpAICsharpFun_Features_LevelUp_ClassSpecificOptions"></a> Class ClassSpecificOptions

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Hand lists of the names of class-specific option sets. A name is only offered when an entity of that exact name
exists in the edition's corpus (the data source checks that and takes the citation from the entity), so a name the
books on file lack is never offered. Invocations and 2024 Epic Boons have no hand list: invocations are the Lore
entities with category "Eldritch Invocations", Epic Boons are the Feat entities whose name starts with "Boon of".

```csharp
public static class ClassSpecificOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ClassSpecificOptions](DndMcpAICsharpFun.Features.LevelUp.ClassSpecificOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassSpecificOptions_EpicBoonPrefix"></a> EpicBoonPrefix

```csharp
public const string EpicBoonPrefix = "Boon of"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassSpecificOptions_InvocationCategory"></a> InvocationCategory

```csharp
public const string InvocationCategory = "Eldritch Invocations"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassSpecificOptions_Names_DndMcpAICsharpFun_Features_LevelUp_ChoiceListKind_DndMcpAICsharpFun_Domain_DndVersion_"></a> Names\(ChoiceListKind, DndVersion\)

The hand list for a kind; empty for kinds that have none.

```csharp
public static IReadOnlyList<string> Names(ChoiceListKind kind, DndVersion edition)
```

#### Parameters

`kind` [ChoiceListKind](DndMcpAICsharpFun.Features.LevelUp.ChoiceListKind.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

