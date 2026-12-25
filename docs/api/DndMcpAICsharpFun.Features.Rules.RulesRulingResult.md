# <a id="DndMcpAICsharpFun_Features_Rules_RulesRulingResult"></a> Class RulesRulingResult

Namespace: [DndMcpAICsharpFun.Features.Rules](DndMcpAICsharpFun.Features.Rules.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record RulesRulingResult : IEquatable<RulesRulingResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RulesRulingResult](DndMcpAICsharpFun.Features.Rules.RulesRulingResult.md)

#### Implements

[IEquatable<RulesRulingResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Rules_RulesRulingResult__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Lore_CitedPassage__System_Collections_Generic_IReadOnlyCollection_System_String__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Rules_RuleTopicPassages__"></a> RulesRulingResult\(IReadOnlyList<CitedPassage\>, IReadOnlyCollection<string\>, IReadOnlyList<RuleTopicPassages\>\)

```csharp
public RulesRulingResult(IReadOnlyList<CitedPassage> Passages, IReadOnlyCollection<string> ScopedBooks, IReadOnlyList<RuleTopicPassages> Topics)
```

#### Parameters

`Passages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)\>

`ScopedBooks` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Topics` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RuleTopicPassages](DndMcpAICsharpFun.Features.Rules.RuleTopicPassages.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Rules_RulesRulingResult_Passages"></a> Passages

```csharp
public IReadOnlyList<CitedPassage> Passages { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)\>

### <a id="DndMcpAICsharpFun_Features_Rules_RulesRulingResult_ScopedBooks"></a> ScopedBooks

```csharp
public IReadOnlyCollection<string> ScopedBooks { get; init; }
```

#### Property Value

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Rules_RulesRulingResult_Topics"></a> Topics

```csharp
public IReadOnlyList<RuleTopicPassages> Topics { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RuleTopicPassages](DndMcpAICsharpFun.Features.Rules.RuleTopicPassages.md)\>

