# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommenderService"></a> Class BuildRecommenderService

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

Validates a class exists (edition-pinned) and assembles cited build-option menus (subclasses,
feats, and — for casters only — spells up to the highest level the class can learn
at <code>targetLevel</code>, or 1st level when no target is given)
for a concept. Mirrors the class-lookup pattern in `LevelUpAdviceService`: exact
name + edition match only, never a fuzzy first-hit (grounding contract — the service never
invents options, only surfaces cited retrieval results).

```csharp
public sealed class BuildRecommenderService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildRecommenderService](DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommenderService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommenderService__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_"></a> BuildRecommenderService\(IEntityRetrievalService, EntityOptionProvider\)

Validates a class exists (edition-pinned) and assembles cited build-option menus (subclasses,
feats, and — for casters only — spells up to the highest level the class can learn
at <code>targetLevel</code>, or 1st level when no target is given)
for a concept. Mirrors the class-lookup pattern in `LevelUpAdviceService`: exact
name + edition match only, never a fuzzy first-hit (grounding contract — the service never
invents options, only surfaces cited retrieval results).

```csharp
public BuildRecommenderService(IEntityRetrievalService retrieval, EntityOptionProvider options)
```

#### Parameters

`retrieval` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`options` [EntityOptionProvider](DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommenderService_RecommendBuildOptionsAsync_System_String_System_String_System_Nullable_System_Int32__DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> RecommendBuildOptionsAsync\(string, string, int?, DndVersion, CancellationToken\)

```csharp
public Task<BuildRecommendation> RecommendBuildOptionsAsync(string className, string concept, int? targetLevel, DndVersion edition, CancellationToken ct)
```

#### Parameters

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`concept` [string](https://learn.microsoft.com/dotnet/api/system.string)

`targetLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuildRecommendation](DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommendation.md)\>

