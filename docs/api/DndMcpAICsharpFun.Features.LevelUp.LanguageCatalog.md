# <a id="DndMcpAICsharpFun_Features_LevelUp_LanguageCatalog"></a> Class LanguageCatalog

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Read once, on first use. 2014 takes every source except the 2024 Player's Handbook (XPHB); 2024 takes every
source except the 2014 one (PHB); core-book duplicates collapse by name.

```csharp
public sealed class LanguageCatalog : ILanguageCatalog
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.LanguageCatalog.md)

#### Implements

[ILanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.ILanguageCatalog.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_LanguageCatalog__ctor_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_LevelUp_LanguageCatalog__"></a> LanguageCatalog\(IOptions<EntityIngestionOptions\>, ILogger<LanguageCatalog\>\)

```csharp
public LanguageCatalog(IOptions<EntityIngestionOptions> options, ILogger<LanguageCatalog> log)
```

#### Parameters

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)\>

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[LanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.LanguageCatalog.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LanguageCatalog__ctor_System_String_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_LevelUp_LanguageCatalog__"></a> LanguageCatalog\(string, ILogger<LanguageCatalog\>?\)

```csharp
public LanguageCatalog(string fivetoolsDirectory, ILogger<LanguageCatalog>? log = null)
```

#### Parameters

`fivetoolsDirectory` [string](https://learn.microsoft.com/dotnet/api/system.string)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[LanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.LanguageCatalog.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_LanguageCatalog_Canonical_DndMcpAICsharpFun_Domain_DndVersion_System_String_"></a> Canonical\(DndVersion, string\)

The list's display name for a granted name (any case), or null when it is not a book language.

```csharp
public string? Canonical(DndVersion edition, string name)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_LanguageCatalog_Names_DndMcpAICsharpFun_Domain_DndVersion_"></a> Names\(DndVersion\)

The distinct language names of the edition, sorted; empty when the file is missing.

```csharp
public IReadOnlyList<string> Names(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LanguageCatalog_StandardNames_DndMcpAICsharpFun_Domain_DndVersion_"></a> StandardNames\(DndVersion\)

The names the file marks as standard languages (type "standard"); empty when none is marked.

```csharp
public IReadOnlyList<string> StandardNames(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

