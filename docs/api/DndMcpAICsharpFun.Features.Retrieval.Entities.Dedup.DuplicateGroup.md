# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateGroup"></a> Class DuplicateGroup

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.md)  
Assembly: DndMcpAICsharpFun.dll  

One dedup group: the surviving winner and the loser ids to be removed.

```csharp
public sealed record DuplicateGroup : IEquatable<DuplicateGroup>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DuplicateGroup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.DuplicateGroup.md)

#### Implements

[IEquatable<DuplicateGroup\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateGroup__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_String__"></a> DuplicateGroup\(string, string, IReadOnlyList<string\>\)

One dedup group: the surviving winner and the loser ids to be removed.

```csharp
public DuplicateGroup(string Key, string WinnerId, IReadOnlyList<string> LoserIds)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`WinnerId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`LoserIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateGroup_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateGroup_LoserIds"></a> LoserIds

```csharp
public IReadOnlyList<string> LoserIds { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateGroup_WinnerId"></a> WinnerId

```csharp
public string WinnerId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

