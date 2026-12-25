# <a id="DndMcpAICsharpFun_Features_Encounters_RawProposal"></a> Class RawProposal

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A proposal as the model wrote it, before the app checks it.

```csharp
public sealed record RawProposal : IEquatable<RawProposal>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RawProposal](DndMcpAICsharpFun.Features.Encounters.RawProposal.md)

#### Implements

[IEquatable<RawProposal\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_RawProposal__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_ProposedChange__"></a> RawProposal\(string, string, IReadOnlyList<ProposedChange\>\)

A proposal as the model wrote it, before the app checks it.

```csharp
public RawProposal(string Title, string Note, IReadOnlyList<ProposedChange> Changes)
```

#### Parameters

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Note` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Changes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ProposedChange](DndMcpAICsharpFun.Features.Encounters.ProposedChange.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_RawProposal_Changes"></a> Changes

```csharp
public IReadOnlyList<ProposedChange> Changes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ProposedChange](DndMcpAICsharpFun.Features.Encounters.ProposedChange.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_RawProposal_Note"></a> Note

```csharp
public string Note { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_RawProposal_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

