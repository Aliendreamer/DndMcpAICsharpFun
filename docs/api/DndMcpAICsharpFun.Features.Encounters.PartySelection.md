# <a id="DndMcpAICsharpFun_Features_Encounters_PartySelection"></a> Class PartySelection

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The party as the page hands it on: one level per hero and, for real heroes, the heroes (null for a quick party).

```csharp
public sealed record PartySelection : IEquatable<PartySelection>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PartySelection](DndMcpAICsharpFun.Features.Encounters.PartySelection.md)

#### Implements

[IEquatable<PartySelection\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_PartySelection__ctor_System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_PartyEntry__"></a> PartySelection\(IReadOnlyList<int\>, IReadOnlyList<PartyEntry\>?\)

The party as the page hands it on: one level per hero and, for real heroes, the heroes (null for a quick party).

```csharp
public PartySelection(IReadOnlyList<int> Levels, IReadOnlyList<PartyEntry>? Entries)
```

#### Parameters

`Levels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PartyEntry](DndMcpAICsharpFun.Features.Encounters.PartyEntry.md)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_PartySelection_Entries"></a> Entries

```csharp
public IReadOnlyList<PartyEntry>? Entries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PartyEntry](DndMcpAICsharpFun.Features.Encounters.PartyEntry.md)\>?

### <a id="DndMcpAICsharpFun_Features_Encounters_PartySelection_Levels"></a> Levels

```csharp
public IReadOnlyList<int> Levels { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

