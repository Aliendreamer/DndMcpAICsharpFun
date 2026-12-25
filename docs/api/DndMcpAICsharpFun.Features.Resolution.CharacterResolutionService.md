# <a id="DndMcpAICsharpFun_Features_Resolution_CharacterResolutionService"></a> Class CharacterResolutionService

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic resolution engine: resolves character features (e.g. breath weapon stats) from
structured facts stored in Postgres, citing provenance for every component.

```csharp
public sealed class CharacterResolutionService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CharacterResolutionService](DndMcpAICsharpFun.Features.Resolution.CharacterResolutionService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_CharacterResolutionService__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_"></a> CharacterResolutionService\(IDbContextFactory<AppDbContext\>, HeroRepository, IClassDataSource?\)

Deterministic resolution engine: resolves character features (e.g. breath weapon stats) from
structured facts stored in Postgres, citing provenance for every component.

```csharp
public CharacterResolutionService(IDbContextFactory<AppDbContext> dbf, HeroRepository heroes, IClassDataSource? classes = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`classes` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_CharacterResolutionService_ResolveArmorClass_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> ResolveArmorClass\(CharacterSheet\)

Armor Class from the structured worn armor: unarmored 10+Dex raised to the best Unarmored Defense;
Light base+Dex, Medium base+min(Dex,2), Heavy base; +2 shield; +magic. Pure/computed (no DB, no
provenance). Unknown armor name =&gt; needsReview (no fabricated base AC).

```csharp
public static ResolvedFact ResolveArmorClass(CharacterSheet sheet)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [ResolvedFact](DndMcpAICsharpFun.Features.Resolution.ResolvedFact.md)

### <a id="DndMcpAICsharpFun_Features_Resolution_CharacterResolutionService_ResolveForUserAsync_System_Int64_System_Int64_System_String_System_Threading_CancellationToken_"></a> ResolveForUserAsync\(long, long, string, CancellationToken\)

User-scoped resolution: loads the snapshot only if it belongs to a campaign owned by
<code class="paramref">userId</code>, throwing `UnauthorizedAccessException` otherwise.
This is the security boundary for character-scoped resolution (SEC-08) — the ownership
check is enforced here, server-side, so a caller can never resolve another user's snapshot.

```csharp
public Task<ResolvedFact> ResolveForUserAsync(long heroSnapshotId, long userId, string feature, CancellationToken ct = default)
```

#### Parameters

`heroSnapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`feature` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ResolvedFact](DndMcpAICsharpFun.Features.Resolution.ResolvedFact.md)\>

### <a id="DndMcpAICsharpFun_Features_Resolution_CharacterResolutionService_ResolveMulticlassRequirement_System_String_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo_"></a> ResolveMulticlassRequirement\(string, MulticlassInfo?\)

The general rule when no saved hero is given (heroSnapshotId 0): "which ability scores do I need to multiclass
into monk" asked in a chat with no hero. The model calls the multiclass tool anyway; a failure left it guessing.

```csharp
public static ResolvedFact ResolveMulticlassRequirement(string targetClass, MulticlassRules.MulticlassInfo? info)
```

#### Parameters

`targetClass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`info` [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?

#### Returns

 [ResolvedFact](DndMcpAICsharpFun.Features.Resolution.ResolvedFact.md)

### <a id="DndMcpAICsharpFun_Features_Resolution_CharacterResolutionService_ResolveMulticlassValidity_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_System_Func_System_String_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo__"></a> ResolveMulticlassValidity\(CharacterSheet, string, Func<string, MulticlassInfo?\>\)

Deterministic multiclass-validity answer for a target class: prerequisite check + reduced
proficiency subset. Pure (no DB) so it serves non-caster combos with zero spellcasting.

```csharp
public static ResolvedFact ResolveMulticlassValidity(CharacterSheet sheet, string targetClass, Func<string, MulticlassRules.MulticlassInfo?> info)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`targetClass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`info` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>

#### Returns

 [ResolvedFact](DndMcpAICsharpFun.Features.Resolution.ResolvedFact.md)

### <a id="DndMcpAICsharpFun_Features_Resolution_CharacterResolutionService_ResolveMulticlassValidityForUserAsync_System_Int64_System_Int64_System_String_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_System_Threading_CancellationToken_"></a> ResolveMulticlassValidityForUserAsync\(long, long, string, DndVersion, IClassDataSource?, CancellationToken\)

User-scoped wrapper: enforces snapshot ownership (SEC-08) then runs the pure check.

```csharp
public Task<ResolvedFact> ResolveMulticlassValidityForUserAsync(long heroSnapshotId, long userId, string targetClass, DndVersion fallbackEdition, IClassDataSource? classData = null, CancellationToken ct = default)
```

#### Parameters

`heroSnapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`targetClass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`fallbackEdition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`classData` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ResolvedFact](DndMcpAICsharpFun.Features.Resolution.ResolvedFact.md)\>

### <a id="DndMcpAICsharpFun_Features_Resolution_CharacterResolutionService_ResolveSavingThrows_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> ResolveSavingThrows\(CharacterSheet\)

Per-ability saving-throw bonus = ability modifier + (proficiency bonus if the STARTING class is
proficient in that save). Pure/computed — no DB, no provenance. Unknown starting class =&gt; needsReview.

```csharp
public static ResolvedFact ResolveSavingThrows(CharacterSheet sheet)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [ResolvedFact](DndMcpAICsharpFun.Features.Resolution.ResolvedFact.md)

