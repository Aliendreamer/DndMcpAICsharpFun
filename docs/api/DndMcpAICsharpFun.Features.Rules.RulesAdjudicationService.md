# <a id="DndMcpAICsharpFun_Features_Rules_RulesAdjudicationService"></a> Class RulesAdjudicationService

Namespace: [DndMcpAICsharpFun.Features.Rules](DndMcpAICsharpFun.Features.Rules.md)  
Assembly: DndMcpAICsharpFun.dll  

Retrieves rule prose for a universal (non-campaign, non-user) rules question, scoped to the core
rulebooks so monster/lore prose is excluded, and returns cited passages for the chat persona to
frame into a ruling. Not ownership-gated. Does NOT call an LLM.

```csharp
public sealed class RulesAdjudicationService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RulesAdjudicationService](DndMcpAICsharpFun.Features.Rules.RulesAdjudicationService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Rules_RulesAdjudicationService__ctor_DndMcpAICsharpFun_Features_Retrieval_IRagRetrievalService_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup_"></a> RulesAdjudicationService\(IRagRetrievalService, IEntityRetrievalService?, NamedEntityLookup?\)

Retrieves rule prose for a universal (non-campaign, non-user) rules question, scoped to the core
rulebooks so monster/lore prose is excluded, and returns cited passages for the chat persona to
frame into a ruling. Not ownership-gated. Does NOT call an LLM.

```csharp
public RulesAdjudicationService(IRagRetrievalService rag, IEntityRetrievalService? entities = null, NamedEntityLookup? holders = null)
```

#### Parameters

`rag` [IRagRetrievalService](DndMcpAICsharpFun.Features.Retrieval.IRagRetrievalService.md)

`entities` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)?

`holders` [NamedEntityLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.NamedEntityLookup.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Rules_RulesAdjudicationService_AskAsync_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Nullable_DndMcpAICsharpFun_Domain_DndVersion__System_Threading_CancellationToken_"></a> AskAsync\(string, IReadOnlyList<string\>?, DndVersion?, CancellationToken\)

```csharp
public Task<RulesRulingResult> AskAsync(string question, IReadOnlyList<string>? ruleTopics, DndVersion? edition, CancellationToken ct)
```

#### Parameters

`question` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ruleTopics` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RulesRulingResult](DndMcpAICsharpFun.Features.Rules.RulesRulingResult.md)\>

