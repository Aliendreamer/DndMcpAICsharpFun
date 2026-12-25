# <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext"></a> Class AdvisorContext

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Everything the advisor is told about the encounter being built.

```csharp
public sealed record AdvisorContext : IEquatable<AdvisorContext>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AdvisorContext](DndMcpAICsharpFun.Features.Encounters.AdvisorContext.md)

#### Implements

[IEquatable<AdvisorContext\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext__ctor_System_Collections_Generic_IReadOnlyList_System_Int32__DndMcpAICsharpFun_Domain_DndVersion_System_String_System_String_DndMcpAICsharpFun_Features_Encounters_Difficulty_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__DndMcpAICsharpFun_Features_Encounters_LiveRating_System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Features_Encounters_FightEstimate_DndMcpAICsharpFun_Features_Encounters_GroupSize_"></a> AdvisorContext\(IReadOnlyList<int\>, DndVersion, string?, string?, Difficulty, IReadOnlyList<EncounterMonster\>, LiveRating, IReadOnlyList<string\>?, FightEstimate?, GroupSize\)

Everything the advisor is told about the encounter being built.

```csharp
public AdvisorContext(IReadOnlyList<int> Party, DndVersion Edition, string? Environment, string? Theme, Difficulty Target, IReadOnlyList<EncounterMonster> Monsters, LiveRating Rating, IReadOnlyList<string>? PartyDetails = null, FightEstimate? Estimate = null, GroupSize Size = GroupSize.Any)
```

#### Parameters

`Party` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Environment` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Theme` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Target` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`Monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

`Rating` [LiveRating](DndMcpAICsharpFun.Features.Encounters.LiveRating.md)

`PartyDetails` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Estimate` [FightEstimate](DndMcpAICsharpFun.Features.Encounters.FightEstimate.md)?

`Size` [GroupSize](DndMcpAICsharpFun.Features.Encounters.GroupSize.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext_Environment"></a> Environment

```csharp
public string? Environment { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext_Estimate"></a> Estimate

```csharp
public FightEstimate? Estimate { get; init; }
```

#### Property Value

 [FightEstimate](DndMcpAICsharpFun.Features.Encounters.FightEstimate.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext_Monsters"></a> Monsters

```csharp
public IReadOnlyList<EncounterMonster> Monsters { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext_Party"></a> Party

```csharp
public IReadOnlyList<int> Party { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext_PartyDetails"></a> PartyDetails

```csharp
public IReadOnlyList<string>? PartyDetails { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext_Rating"></a> Rating

```csharp
public LiveRating Rating { get; init; }
```

#### Property Value

 [LiveRating](DndMcpAICsharpFun.Features.Encounters.LiveRating.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext_Size"></a> Size

```csharp
public GroupSize Size { get; init; }
```

#### Property Value

 [GroupSize](DndMcpAICsharpFun.Features.Encounters.GroupSize.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext_Target"></a> Target

```csharp
public Difficulty Target { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorContext_Theme"></a> Theme

```csharp
public string? Theme { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

