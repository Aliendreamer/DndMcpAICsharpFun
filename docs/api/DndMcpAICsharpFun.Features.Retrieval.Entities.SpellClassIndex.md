# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_SpellClassIndex"></a> Class SpellClassIndex

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic spell↔class join (spell-class-join). Loads the 5etools reverse index
<code>&lt;fivetoolsDir&gt;/spells/sources.json</code> — <code>{ SOURCE: { SpellName: { class:[{name}] } } }</code> —
once, and answers whether a class can cast a spell. Names/sources are normalized
(lowercase alphanumerics) so entity names match the 5etools keys. A missing file yields an empty
index (no relationships, no throw), so <code>castableByClass</code> degrades to an empty honest set.

```csharp
public sealed class SpellClassIndex
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellClassIndex](DndMcpAICsharpFun.Features.Retrieval.Entities.SpellClassIndex.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_SpellClassIndex__ctor_System_String_"></a> SpellClassIndex\(string\)

```csharp
public SpellClassIndex(string fivetoolsDir)
```

#### Parameters

`fivetoolsDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_SpellClassIndex_CanCast_System_String_System_String_System_String_"></a> CanCast\(string, string, string?\)

```csharp
public bool CanCast(string className, string name, string? source)
```

#### Parameters

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`source` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_SpellClassIndex_ClassesFor_System_String_System_String_"></a> ClassesFor\(string, string?\)

The (display-name) casting classes for a spell — source-specific if known, else the
union across all sources bearing that spell name.

```csharp
public IReadOnlyCollection<string> ClassesFor(string name, string? source)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`source` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

