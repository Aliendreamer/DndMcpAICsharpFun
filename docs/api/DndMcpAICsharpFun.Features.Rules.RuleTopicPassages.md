# <a id="DndMcpAICsharpFun_Features_Rules_RuleTopicPassages"></a> Class RuleTopicPassages

Namespace: [DndMcpAICsharpFun.Features.Rules](DndMcpAICsharpFun.Features.Rules.md)  
Assembly: DndMcpAICsharpFun.dll  

The passages grounding one named rule in a multi-hop rules query.

```csharp
public sealed record RuleTopicPassages : IEquatable<RuleTopicPassages>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RuleTopicPassages](DndMcpAICsharpFun.Features.Rules.RuleTopicPassages.md)

#### Implements

[IEquatable<RuleTopicPassages\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Rules_RuleTopicPassages__ctor_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Lore_CitedPassage__"></a> RuleTopicPassages\(string, IReadOnlyList<CitedPassage\>\)

The passages grounding one named rule in a multi-hop rules query.

```csharp
public RuleTopicPassages(string Topic, IReadOnlyList<CitedPassage> Passages)
```

#### Parameters

`Topic` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Passages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Rules_RuleTopicPassages_Passages"></a> Passages

```csharp
public IReadOnlyList<CitedPassage> Passages { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)\>

### <a id="DndMcpAICsharpFun_Features_Rules_RuleTopicPassages_Topic"></a> Topic

```csharp
public string Topic { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

