# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_BackgroundFields"></a> Class BackgroundFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BackgroundFields : IEquatable<BackgroundFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundFields](DndMcpAICsharpFun.Domain.Entities.Fields.BackgroundFields.md)

#### Implements

[IEquatable<BackgroundFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_BackgroundFields__ctor_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_String_System_String_"></a> BackgroundFields\(IReadOnlyList<string\>, IReadOnlyList<string\>, IReadOnlyList<string\>, IReadOnlyList<string\>, string, string\)

```csharp
public BackgroundFields(IReadOnlyList<string> SkillProficiencies, IReadOnlyList<string> ToolProficiencies, IReadOnlyList<string> Languages, IReadOnlyList<string> Equipment, string FeatureName, string FeatureSummary)
```

#### Parameters

`SkillProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ToolProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Languages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Equipment` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`FeatureName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`FeatureSummary` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_BackgroundFields_Equipment"></a> Equipment

```csharp
public IReadOnlyList<string> Equipment { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_BackgroundFields_FeatureName"></a> FeatureName

```csharp
public string FeatureName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_BackgroundFields_FeatureSummary"></a> FeatureSummary

```csharp
public string FeatureSummary { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_BackgroundFields_Languages"></a> Languages

```csharp
public IReadOnlyList<string> Languages { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_BackgroundFields_SkillProficiencies"></a> SkillProficiencies

```csharp
public IReadOnlyList<string> SkillProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_BackgroundFields_ToolProficiencies"></a> ToolProficiencies

```csharp
public IReadOnlyList<string> ToolProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

