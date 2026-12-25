# <a id="DndMcpAICsharpFun_Features_Rules_CoreRuleEntities"></a> Class CoreRuleEntities

Namespace: [DndMcpAICsharpFun.Features.Rules](DndMcpAICsharpFun.Features.Rules.md)  
Assembly: DndMcpAICsharpFun.dll  

The best-scoring entities a question finds in the chat edition's core rulebooks. Headings the question names join
the entity search first, unscored ("attack rolls" in an exhaustion question), and the other edition's version often
ranks above the chat's own ("Two-Weapon Fighting": the 2024 feat over the 2014 rule): the best-SCORING hits from
the chat edition's core books are the rules the question is about. A runner-up within `NearTie` comes
too: the two rules a question touches score alike ("Modifiers to the Roll" 0.815 and "Two-Weapon Fighting" 0.81).

```csharp
public static class CoreRuleEntities
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CoreRuleEntities](DndMcpAICsharpFun.Features.Rules.CoreRuleEntities.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Rules_CoreRuleEntities_Candidates"></a> Candidates

How many entity hits the best core-rulebook entity is chosen from (ask_rules).

```csharp
public const int Candidates = 10
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Rules_CoreRuleEntities_NearTie"></a> NearTie

A runner-up this close to the best entity's score is picked too.

```csharp
public const float NearTie = 0.02
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="DndMcpAICsharpFun_Features_Rules_CoreRuleEntities_WholeChars"></a> WholeChars

A rule's stored text stands in for its snippet up to this length (as ask_rules shows a whole rule).

```csharp
public const int WholeChars = 4000
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Rules_CoreRuleEntities_WideCandidates"></a> WideCandidates

The general search's pool: its short queries ("ritual casting time") draw unscored name matches (classes that
list rituals) first, and the rule ranked 8th of 20 ("Rituals").

```csharp
public const int WideCandidates = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Rules_CoreRuleEntities_WideHits"></a> WideHits

How many top entity hits carry their wide text (the entity search's own wide count).

```csharp
public const int WideHits = 3
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Rules_CoreRuleEntities_BestAsync_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Func_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchResult_System_Boolean__System_Threading_CancellationToken_System_Int32_"></a> BestAsync\(IEntityRetrievalService, string, DndVersion, Func<EntitySearchResult, bool\>?, CancellationToken, int\)

The best one or two hits, each with its wide, question-matched text.

```csharp
public static Task<IReadOnlyList<EntitySearchResult>> BestAsync(IEntityRetrievalService entities, string question, DndVersion edition, Func<EntitySearchResult, bool>? keep, CancellationToken ct, int candidates = 10)
```

#### Parameters

`entities` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`question` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`keep` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[EntitySearchResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchResult.md), [bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`candidates` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntitySearchResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchResult.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Rules_CoreRuleEntities_IsRule_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchResult_"></a> IsRule\(EntitySearchResult\)

Rules and conditions: what a rules question that went to the general search is about.

```csharp
public static bool IsRule(EntitySearchResult hit)
```

#### Parameters

`hit` [EntitySearchResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchResult.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

