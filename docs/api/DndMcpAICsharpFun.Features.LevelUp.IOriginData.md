# <a id="DndMcpAICsharpFun_Features_LevelUp_IOriginData"></a> Interface IOriginData

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Species, subrace and background details for hero creation, all from the corpus.

```csharp
public interface IOriginData
```

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_IOriginData_GetBackgroundAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_System_String_"></a> GetBackgroundAsync\(string, DndVersion, CancellationToken, string?\)

```csharp
Task<BackgroundInfo?> GetBackgroundAsync(string name, DndVersion edition, CancellationToken ct, string? source = null)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`source` [string](https://learn.microsoft.com/dotnet/api/system.string)?

As for `GetSpeciesAsync`.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BackgroundInfo](DndMcpAICsharpFun.Features.LevelUp.BackgroundInfo.md)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_IOriginData_GetSpeciesAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_System_String_"></a> GetSpeciesAsync\(string, DndVersion, CancellationToken, string?\)

```csharp
Task<SpeciesInfo?> GetSpeciesAsync(string name, DndVersion edition, CancellationToken ct, string? source = null)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`source` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The book the player picked the entry from (as the pick list shows it); null takes the first
entry of that name.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SpeciesInfo](DndMcpAICsharpFun.Features.LevelUp.SpeciesInfo.md)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_IOriginData_GetSubraceAsync_System_String_System_String_System_Threading_CancellationToken_"></a> GetSubraceAsync\(string, string, CancellationToken\)

```csharp
Task<SpeciesInfo?> GetSubraceAsync(string name, string species, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`species` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SpeciesInfo](DndMcpAICsharpFun.Features.LevelUp.SpeciesInfo.md)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_IOriginData_SubraceNamesAsync_System_String_System_Threading_CancellationToken_"></a> SubraceNamesAsync\(string, CancellationToken\)

Names of the 2014 subraces of a species; empty when the corpus has none.

```csharp
Task<IReadOnlyList<string>> SubraceNamesAsync(string species, CancellationToken ct)
```

#### Parameters

`species` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

