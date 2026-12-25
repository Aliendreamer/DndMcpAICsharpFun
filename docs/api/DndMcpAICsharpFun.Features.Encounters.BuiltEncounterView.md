# <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounterView"></a> Class BuiltEncounterView

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The grouped, model-facing shape of a built encounter — the flat repeated monster list collapsed
to per-monster counts so the chat tool echoes "8× Goblin" instead of eight separate entries.

```csharp
public sealed record BuiltEncounterView : IEquatable<BuiltEncounterView>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuiltEncounterView](DndMcpAICsharpFun.Features.Encounters.BuiltEncounterView.md)

#### Implements

[IEquatable<BuiltEncounterView\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounterView__ctor_DndMcpAICsharpFun_Features_Encounters_Difficulty_System_Int32_System_Int32_System_Boolean_System_String_System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterCount__"></a> BuiltEncounterView\(Difficulty, int, int, bool, string?, IReadOnlyList<int\>, IReadOnlyList<MonsterCount\>\)

The grouped, model-facing shape of a built encounter — the flat repeated monster list collapsed
to per-monster counts so the chat tool echoes "8× Goblin" instead of eight separate entries.

```csharp
public BuiltEncounterView(Difficulty Difficulty, int TotalMonsterXp, int AdjustedXp, bool FullyMatched, string? Note, IReadOnlyList<int> PartyLevels, IReadOnlyList<MonsterCount> Groups)
```

#### Parameters

`Difficulty` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`TotalMonsterXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AdjustedXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`FullyMatched` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Note` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`PartyLevels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Groups` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterCount](DndMcpAICsharpFun.Features.Encounters.MonsterCount.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounterView_AdjustedXp"></a> AdjustedXp

```csharp
public int AdjustedXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounterView_Difficulty"></a> Difficulty

```csharp
public Difficulty Difficulty { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounterView_FullyMatched"></a> FullyMatched

```csharp
public bool FullyMatched { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounterView_Groups"></a> Groups

```csharp
public IReadOnlyList<MonsterCount> Groups { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterCount](DndMcpAICsharpFun.Features.Encounters.MonsterCount.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounterView_Note"></a> Note

```csharp
public string? Note { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounterView_PartyLevels"></a> PartyLevels

```csharp
public IReadOnlyList<int> PartyLevels { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounterView_TotalMonsterXp"></a> TotalMonsterXp

```csharp
public int TotalMonsterXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

