# <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounter"></a> Class BuiltEncounter

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The result of building an encounter toward a target `Difficulty`: the shared
Assessor's rating of the final monster set, whether the target band was actually reached,
— when it wasn't — an explanatory `Note`, and the resolved `PartyLevels`
actually used for the build (so callers that only pass a campaignId/heroes can still surface
the concrete levels, e.g. in a campaign-log payload).

```csharp
public sealed record BuiltEncounter : IEquatable<BuiltEncounter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuiltEncounter](DndMcpAICsharpFun.Features.Encounters.BuiltEncounter.md)

#### Implements

[IEquatable<BuiltEncounter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounter__ctor_DndMcpAICsharpFun_Features_Encounters_EncounterAssessment_System_Boolean_System_String_System_Collections_Generic_IReadOnlyList_System_Int32__System_String_"></a> BuiltEncounter\(EncounterAssessment, bool, string?, IReadOnlyList<int\>, string?\)

The result of building an encounter toward a target `Difficulty`: the shared
Assessor's rating of the final monster set, whether the target band was actually reached,
— when it wasn't — an explanatory `Note`, and the resolved `PartyLevels`
actually used for the build (so callers that only pass a campaignId/heroes can still surface
the concrete levels, e.g. in a campaign-log payload).

```csharp
public BuiltEncounter(EncounterAssessment Assessment, bool FullyMatched, string? Note, IReadOnlyList<int> PartyLevels, string? Environment = null)
```

#### Parameters

`Assessment` [EncounterAssessment](DndMcpAICsharpFun.Features.Encounters.EncounterAssessment.md)

`FullyMatched` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Note` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`PartyLevels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Environment` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounter_Assessment"></a> Assessment

```csharp
public EncounterAssessment Assessment { get; init; }
```

#### Property Value

 [EncounterAssessment](DndMcpAICsharpFun.Features.Encounters.EncounterAssessment.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounter_Environment"></a> Environment

```csharp
[JsonIgnore]
public string? Environment { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounter_FullyMatched"></a> FullyMatched

```csharp
public bool FullyMatched { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounter_Note"></a> Note

```csharp
public string? Note { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_BuiltEncounter_PartyLevels"></a> PartyLevels

```csharp
public IReadOnlyList<int> PartyLevels { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

