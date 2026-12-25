# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildCritiqueService"></a> Class BuildCritiqueService

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

Ownership-gated build critique: three grounded finding sets over a caller-owned hero snapshot.
(A) Untaken choices — needs the class entity (edition-pinned, like `LevelUpAdviceService`)
for <code>classFeatures</code> + <code>subclassTitle</code>: flags a class past its subclass-selection level with
no subclass recorded, and flags parsed class features not present (name-normalized) on the sheet.
(B) Stat consistency and (C) ability alignment are pure-sheet checks against shipped primitives —
no class-entity lookup. A class entity that can't be found in the typed store simply contributes no
(A) findings for that class, rather than fabricating one (the grounding contract).

```csharp
public sealed class BuildCritiqueService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildCritiqueService](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritiqueService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildCritiqueService__ctor_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_"></a> BuildCritiqueService\(HeroRepository, IEntityRetrievalService\)

Ownership-gated build critique: three grounded finding sets over a caller-owned hero snapshot.
(A) Untaken choices — needs the class entity (edition-pinned, like `LevelUpAdviceService`)
for <code>classFeatures</code> + <code>subclassTitle</code>: flags a class past its subclass-selection level with
no subclass recorded, and flags parsed class features not present (name-normalized) on the sheet.
(B) Stat consistency and (C) ability alignment are pure-sheet checks against shipped primitives —
no class-entity lookup. A class entity that can't be found in the typed store simply contributes no
(A) findings for that class, rather than fabricating one (the grounding contract).

```csharp
public BuildCritiqueService(HeroRepository heroes, IEntityRetrievalService retrieval)
```

#### Parameters

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`retrieval` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildCritiqueService_CritiqueForUserAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> CritiqueForUserAsync\(long, long, CancellationToken\)

```csharp
public Task<BuildCritique> CritiqueForUserAsync(long heroSnapshotId, long userId, CancellationToken ct)
```

#### Parameters

`heroSnapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuildCritique](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritique.md)\>

