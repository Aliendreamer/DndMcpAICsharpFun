# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdvice"></a> Class LevelUpAdvice

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record LevelUpAdvice : IEquatable<LevelUpAdvice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LevelUpAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdvice.md)

#### Implements

[IEquatable<LevelUpAdvice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdvice__ctor_System_Nullable_System_Int64__System_String_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_AdvancementCandidate__System_Collections_Generic_IReadOnlyList_System_String__"></a> LevelUpAdvice\(long?, string, string, IReadOnlyList<AdvancementCandidate\>, IReadOnlyList<string\>?\)

```csharp
public LevelUpAdvice(long? HeroSnapshotId, string HeroName, string Edition, IReadOnlyList<AdvancementCandidate> Candidates, IReadOnlyList<string>? Notes = null)
```

#### Parameters

`HeroSnapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`HeroName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Candidates` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AdvancementCandidate](DndMcpAICsharpFun.Features.CharacterAdvice.AdvancementCandidate.md)\>

`Notes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdvice_Candidates"></a> Candidates

```csharp
public IReadOnlyList<AdvancementCandidate> Candidates { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AdvancementCandidate](DndMcpAICsharpFun.Features.CharacterAdvice.AdvancementCandidate.md)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdvice_Edition"></a> Edition

```csharp
public string Edition { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdvice_HeroName"></a> HeroName

```csharp
public string HeroName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdvice_HeroSnapshotId"></a> HeroSnapshotId

```csharp
public long? HeroSnapshotId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdvice_Notes"></a> Notes

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public IReadOnlyList<string>? Notes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

