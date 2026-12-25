# <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorSuggestions"></a> Class AdvisorSuggestions

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Checked proposals, or the reason there are none.

```csharp
public sealed record AdvisorSuggestions : IEquatable<AdvisorSuggestions>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AdvisorSuggestions](DndMcpAICsharpFun.Features.Encounters.AdvisorSuggestions.md)

#### Implements

[IEquatable<AdvisorSuggestions\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorSuggestions__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterProposal__System_String_"></a> AdvisorSuggestions\(IReadOnlyList<EncounterProposal\>, string?\)

Checked proposals, or the reason there are none.

```csharp
public AdvisorSuggestions(IReadOnlyList<EncounterProposal> Proposals, string? Error)
```

#### Parameters

`Proposals` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterProposal](DndMcpAICsharpFun.Features.Encounters.EncounterProposal.md)\>

`Error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorSuggestions_Error"></a> Error

```csharp
public string? Error { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_AdvisorSuggestions_Proposals"></a> Proposals

```csharp
public IReadOnlyList<EncounterProposal> Proposals { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterProposal](DndMcpAICsharpFun.Features.Encounters.EncounterProposal.md)\>

