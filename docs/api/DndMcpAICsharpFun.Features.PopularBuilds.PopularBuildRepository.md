# <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository"></a> Class PopularBuildRepository

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

Persistence for `PopularBuild`; short-lived contexts per call (Blazor-safe).

```csharp
public sealed class PopularBuildRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PopularBuildRepository](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__"></a> PopularBuildRepository\(IDbContextFactory<AppDbContext\>\)

Persistence for `PopularBuild`; short-lived contexts per call (Blazor-safe).

```csharp
public PopularBuildRepository(IDbContextFactory<AppDbContext> dbf)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_AddAsync_DndMcpAICsharpFun_Domain_PopularBuild_System_Threading_CancellationToken_"></a> AddAsync\(PopularBuild, CancellationToken\)

```csharp
public Task<int> AddAsync(PopularBuild build, CancellationToken ct = default)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_AddSeededAsync_DndMcpAICsharpFun_Domain_PopularBuild_System_DateTimeOffset_System_Threading_CancellationToken_System_Nullable_System_DateTimeOffset__System_Nullable_System_DateTimeOffset__"></a> AddSeededAsync\(PopularBuild, DateTimeOffset, CancellationToken, DateTimeOffset?, DateTimeOffset?\)

Adds a seeded build and records its short name in one save; <code class="paramref">picksSeededAt</code> is set
when the build went in with its picks filled.

```csharp
public Task AddSeededAsync(PopularBuild build, DateTimeOffset now, CancellationToken ct = default, DateTimeOffset? picksSeededAt = null, DateTimeOffset? abilityOrderSeededAt = null)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`picksSeededAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

`abilityOrderSeededAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_BackfillAbilityOrderAsync_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_DateTimeOffset_System_Threading_CancellationToken_"></a> BackfillAbilityOrderAsync\(string, IReadOnlyList<string\>, DateTimeOffset, CancellationToken\)

Sets the build's ability order only when it has none, touches no other field, and stamps
<code>AbilityOrderSeededAt</code> in one save. A non-empty order is never overwritten.

```csharp
public Task BackfillAbilityOrderAsync(string slug, IReadOnlyList<string> order, DateTimeOffset now, CancellationToken ct = default)
```

#### Parameters

`slug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`order` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_BackfillPicksAsync_System_String_System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_ValueTuple_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String____System_DateTimeOffset_System_Threading_CancellationToken_"></a> BackfillPicksAsync\(string, IReadOnlyDictionary<int, \(string Class, IReadOnlyList<string\>? Subclasses, IReadOnlyList<string\>? Feats\)\>, DateTimeOffset, CancellationToken\)

Fills the picks of the build's rows (by character level) whose list is empty or missing, touches no other
field, and stamps <code>PicksSeededAt</code> — all in one save. A row with a filled list is left as it is.

```csharp
public Task BackfillPicksAsync(string slug, IReadOnlyDictionary<int, (string Class, IReadOnlyList<string>? Subclasses, IReadOnlyList<string>? Feats)> picksByLevel, DateTimeOffset now, CancellationToken ct = default)
```

#### Parameters

`slug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`picksByLevel` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), \([string](https://learn.microsoft.com/dotnet/api/system.string) [Class](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.collections.generic.ireadonlylist\-system.string\-,system.collections.generic.ireadonlylist\-system.string\-\-.class), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>? [Subclasses](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.collections.generic.ireadonlylist\-system.string\-,system.collections.generic.ireadonlylist\-system.string\-\-.subclasses), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>? [Feats](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.collections.generic.ireadonlylist\-system.string\-,system.collections.generic.ireadonlylist\-system.string\-\-.feats)\)\>

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_CountFollowersAsync_System_Int32_System_Threading_CancellationToken_"></a> CountFollowersAsync\(int, CancellationToken\)

How many heroes follow the build, across every user. Row-level security hides other users' heroes, so the
count comes from a SECURITY DEFINER function that returns the number and nothing else.

```csharp
public Task<int> CountFollowersAsync(int buildId, CancellationToken ct = default)
```

#### Parameters

`buildId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_DeleteAsync_System_Int32_System_Threading_CancellationToken_"></a> DeleteAsync\(int, CancellationToken\)

```csharp
public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_GetAbilityOrderSeededAtAsync_System_String_System_Threading_CancellationToken_"></a> GetAbilityOrderSeededAtAsync\(string, CancellationToken\)

When the seeder filled this short name's ability order; null when it has not (or the name is unknown).

```csharp
public Task<DateTimeOffset?> GetAbilityOrderSeededAtAsync(string slug, CancellationToken ct = default)
```

#### Parameters

`slug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_GetAsync_System_Int32_System_Threading_CancellationToken_"></a> GetAsync\(int, CancellationToken\)

```csharp
public Task<PopularBuild?> GetAsync(int id, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)?\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_GetBySlugAsync_System_String_System_Threading_CancellationToken_"></a> GetBySlugAsync\(string, CancellationToken\)

```csharp
public Task<PopularBuild?> GetBySlugAsync(string slug, CancellationToken ct = default)
```

#### Parameters

`slug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)?\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_GetManyAsync_System_Collections_Generic_IEnumerable_System_Int32__System_Threading_CancellationToken_"></a> GetManyAsync\(IEnumerable<int\>, CancellationToken\)

```csharp
public Task<IReadOnlyDictionary<int, PopularBuild>> GetManyAsync(IEnumerable<int> ids, CancellationToken ct = default)
```

#### Parameters

`ids` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)\>\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_GetPicksSeededAtAsync_System_String_System_Threading_CancellationToken_"></a> GetPicksSeededAtAsync\(string, CancellationToken\)

When the seeder filled this short name's per-level picks; null when it has not (or the name is unknown).

```csharp
public Task<DateTimeOffset?> GetPicksSeededAtAsync(string slug, CancellationToken ct = default)
```

#### Parameters

`slug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_ListAsync_System_Threading_CancellationToken_"></a> ListAsync\(CancellationToken\)

```csharp
public Task<IReadOnlyList<PopularBuild>> ListAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)\>\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_MarkSeededAsync_System_String_System_DateTimeOffset_System_Threading_CancellationToken_"></a> MarkSeededAsync\(string, DateTimeOffset, CancellationToken\)

Records a short name as seeded without adding a build (it already exists by hand).

```csharp
public Task MarkSeededAsync(string slug, DateTimeOffset now, CancellationToken ct = default)
```

#### Parameters

`slug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_SeededSlugsAsync_System_Threading_CancellationToken_"></a> SeededSlugsAsync\(CancellationToken\)

Short names the seeder has already handled (added, or found already present).

```csharp
public Task<IReadOnlySet<string>> SeededSlugsAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_SlugExistsAsync_System_String_System_Nullable_System_Int32__System_Threading_CancellationToken_"></a> SlugExistsAsync\(string, int?, CancellationToken\)

```csharp
public Task<bool> SlugExistsAsync(string slug, int? exceptId, CancellationToken ct = default)
```

#### Parameters

`slug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`exceptId` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_SlugsAsync_System_Threading_CancellationToken_"></a> SlugsAsync\(CancellationToken\)

```csharp
public Task<IReadOnlySet<string>> SlugsAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_UpdateAsync_DndMcpAICsharpFun_Domain_PopularBuild_System_Threading_CancellationToken_"></a> UpdateAsync\(PopularBuild, CancellationToken\)

```csharp
public Task UpdateAsync(PopularBuild build, CancellationToken ct = default)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

