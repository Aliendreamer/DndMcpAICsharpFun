# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterProposal"></a> Class EncounterProposal

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A proposal the app checked: the changes that resolved to real monsters, the resulting list and its rating, which
the app computed itself. `Dropped` counts the changes that named an unknown monster or made no sense.

```csharp
public sealed record EncounterProposal : IEquatable<EncounterProposal>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterProposal](DndMcpAICsharpFun.Features.Encounters.EncounterProposal.md)

#### Implements

[IEquatable<EncounterProposal\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterProposal__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__DndMcpAICsharpFun_Features_Encounters_LiveRating_System_Int32_"></a> EncounterProposal\(string, string, IReadOnlyList<string\>, IReadOnlyList<EncounterMonster\>, LiveRating, int\)

A proposal the app checked: the changes that resolved to real monsters, the resulting list and its rating, which
the app computed itself. `Dropped` counts the changes that named an unknown monster or made no sense.

```csharp
public EncounterProposal(string Title, string Note, IReadOnlyList<string> ChangeTexts, IReadOnlyList<EncounterMonster> Monsters, LiveRating Rating, int Dropped)
```

#### Parameters

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Note` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ChangeTexts` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

`Rating` [LiveRating](DndMcpAICsharpFun.Features.Encounters.LiveRating.md)

`Dropped` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterProposal_ChangeTexts"></a> ChangeTexts

```csharp
public IReadOnlyList<string> ChangeTexts { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterProposal_Dropped"></a> Dropped

```csharp
public int Dropped { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterProposal_Monsters"></a> Monsters

```csharp
public IReadOnlyList<EncounterMonster> Monsters { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterProposal_Note"></a> Note

```csharp
public string Note { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterProposal_Rating"></a> Rating

```csharp
public LiveRating Rating { get; init; }
```

#### Property Value

 [LiveRating](DndMcpAICsharpFun.Features.Encounters.LiveRating.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterProposal_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

