# <a id="DndMcpAICsharpFun_Features_LevelUp_RetrievalOriginData"></a> Class RetrievalOriginData

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class RetrievalOriginData : IOriginData
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RetrievalOriginData](DndMcpAICsharpFun.Features.LevelUp.RetrievalOriginData.md)

#### Implements

[IOriginData](DndMcpAICsharpFun.Features.LevelUp.IOriginData.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_RetrievalOriginData__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_"></a> RetrievalOriginData\(IEntityRetrievalService\)

```csharp
public RetrievalOriginData(IEntityRetrievalService retrieval)
```

#### Parameters

`retrieval` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_LevelUp_RetrievalOriginData_AllSkills"></a> AllSkills

The 18 skills; "any skill" picks come from this list.

```csharp
public static readonly IReadOnlyList<string> AllSkills
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_RetrievalOriginData_GetBackgroundAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_System_String_"></a> GetBackgroundAsync\(string, DndVersion, CancellationToken, string?\)

```csharp
public Task<BackgroundInfo?> GetBackgroundAsync(string name, DndVersion edition, CancellationToken ct, string? source = null)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`source` [string](https://learn.microsoft.com/dotnet/api/system.string)?

As for `GetSpeciesAsync`.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BackgroundInfo](DndMcpAICsharpFun.Features.LevelUp.BackgroundInfo.md)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_RetrievalOriginData_GetSpeciesAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_System_String_"></a> GetSpeciesAsync\(string, DndVersion, CancellationToken, string?\)

```csharp
public Task<SpeciesInfo?> GetSpeciesAsync(string name, DndVersion edition, CancellationToken ct, string? source = null)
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

### <a id="DndMcpAICsharpFun_Features_LevelUp_RetrievalOriginData_GetSubraceAsync_System_String_System_String_System_Threading_CancellationToken_"></a> GetSubraceAsync\(string, string, CancellationToken\)

```csharp
public Task<SpeciesInfo?> GetSubraceAsync(string name, string species, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`species` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SpeciesInfo](DndMcpAICsharpFun.Features.LevelUp.SpeciesInfo.md)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_RetrievalOriginData_SubraceNamesAsync_System_String_System_Threading_CancellationToken_"></a> SubraceNamesAsync\(string, CancellationToken\)

Names of the 2014 subraces of a species; empty when the corpus has none.

```csharp
public Task<IReadOnlyList<string>> SubraceNamesAsync(string species, CancellationToken ct)
```

#### Parameters

`species` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

