# <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfoService"></a> Class SpellInfoService

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Exact-name spell lookup (payload filter, no embedding), cached per edition and name.

```csharp
public sealed class SpellInfoService : ISpellInfoService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellInfoService](DndMcpAICsharpFun.Features.LevelUp.SpellInfoService.md)

#### Implements

[ISpellInfoService](DndMcpAICsharpFun.Features.LevelUp.ISpellInfoService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfoService__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> SpellInfoService\(IEntityRetrievalService, IFusionCache\)

Exact-name spell lookup (payload filter, no embedding), cached per edition and name.

```csharp
public SpellInfoService(IEntityRetrievalService retrieval, IFusionCache cache)
```

#### Parameters

`retrieval` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`cache` IFusionCache

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfoService_Build_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> Build\(EntityEnvelope\)

The popup data of a spell entity: the books' fields in plain words, the text from the entries (else the
canonical text). Pure, so it is tested without stores.

```csharp
public static SpellInfo Build(EntityEnvelope e)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [SpellInfo](DndMcpAICsharpFun.Features.LevelUp.SpellInfo.md)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellInfoService_GetAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GetAsync\(string, DndVersion, CancellationToken\)

The spell of that exact name in the edition, or null when the books on file do not have it.

```csharp
public Task<SpellInfo?> GetAsync(string name, DndVersion edition, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SpellInfo](DndMcpAICsharpFun.Features.LevelUp.SpellInfo.md)?\>

