# <a id="DndMcpAICsharpFun_Features_Rules_RuleSources"></a> Class RuleSources

Namespace: [DndMcpAICsharpFun.Features.Rules](DndMcpAICsharpFun.Features.Rules.md)  
Assembly: DndMcpAICsharpFun.dll  

The core rulebooks rules-adjudication retrieval is scoped to. VALUES are the stable
`dnd_blocks.source_key` payloads (see <code>BookCatalog</code>), not display names — a mismatch scopes to
nothing. Scoping to these excludes monster/lore prose (e.g. Monster Manual) that a naive semantic
query surfaces for a rules question.

```csharp
public static class RuleSources
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RuleSources](DndMcpAICsharpFun.Features.Rules.RuleSources.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Rules_RuleSources_Keys"></a> Keys

```csharp
public static readonly IReadOnlyCollection<string> Keys
```

#### Field Value

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Rules_RuleSources_TopK"></a> TopK

Higher than the default so a multi-rule question (grapple + prone) can surface each rule.

```csharp
public const int TopK = 10
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Rules_RuleSources_TopicTopK"></a> TopicTopK

Per-topic result cap for multi-hop retrieval, so N topics don't balloon the passage count.

```csharp
public const int TopicTopK = 5
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Rules_RuleSources_KeysFor_DndMcpAICsharpFun_Domain_DndVersion_"></a> KeysFor\(DndVersion\)

The core rulebooks of one edition: 2014 PHB and DMG, 2024 XPHB and XDMG.

```csharp
public static IReadOnlyCollection<string> KeysFor(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

