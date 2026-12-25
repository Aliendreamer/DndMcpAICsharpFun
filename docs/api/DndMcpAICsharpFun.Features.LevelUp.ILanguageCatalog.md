# <a id="DndMcpAICsharpFun_Features_LevelUp_ILanguageCatalog"></a> Interface ILanguageCatalog

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

The book languages of an edition, from <code>5etools/languages.json</code>.

```csharp
public interface ILanguageCatalog
```

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_ILanguageCatalog_Canonical_DndMcpAICsharpFun_Domain_DndVersion_System_String_"></a> Canonical\(DndVersion, string\)

The list's display name for a granted name (any case), or null when it is not a book language.

```csharp
string? Canonical(DndVersion edition, string name)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_ILanguageCatalog_Names_DndMcpAICsharpFun_Domain_DndVersion_"></a> Names\(DndVersion\)

The distinct language names of the edition, sorted; empty when the file is missing.

```csharp
IReadOnlyList<string> Names(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_ILanguageCatalog_StandardNames_DndMcpAICsharpFun_Domain_DndVersion_"></a> StandardNames\(DndVersion\)

The names the file marks as standard languages (type "standard"); empty when none is marked.

```csharp
IReadOnlyList<string> StandardNames(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

