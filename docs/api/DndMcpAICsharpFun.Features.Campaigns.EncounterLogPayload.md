# <a id="DndMcpAICsharpFun_Features_Campaigns_EncounterLogPayload"></a> Class EncounterLogPayload

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record EncounterLogPayload : IEquatable<EncounterLogPayload>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterLogPayload](DndMcpAICsharpFun.Features.Campaigns.EncounterLogPayload.md)

#### Implements

[IEquatable<EncounterLogPayload\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_EncounterLogPayload__ctor_System_String_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_EncounterMonsterLog__System_Boolean_System_String_"></a> EncounterLogPayload\(string, int, int, IReadOnlyList<int\>, IReadOnlyList<EncounterMonsterLog\>, bool, string?\)

```csharp
public EncounterLogPayload(string Difficulty, int TotalXp, int AdjustedXp, IReadOnlyList<int> PartyLevels, IReadOnlyList<EncounterMonsterLog> Monsters, bool FullyMatched, string? Note)
```

#### Parameters

`Difficulty` [string](https://learn.microsoft.com/dotnet/api/system.string)

`TotalXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AdjustedXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`PartyLevels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonsterLog](DndMcpAICsharpFun.Features.Campaigns.EncounterMonsterLog.md)\>

`FullyMatched` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Note` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_EncounterLogPayload_AdjustedXp"></a> AdjustedXp

```csharp
public int AdjustedXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_EncounterLogPayload_Difficulty"></a> Difficulty

```csharp
public string Difficulty { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_EncounterLogPayload_FullyMatched"></a> FullyMatched

```csharp
public bool FullyMatched { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_EncounterLogPayload_Monsters"></a> Monsters

```csharp
public IReadOnlyList<EncounterMonsterLog> Monsters { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonsterLog](DndMcpAICsharpFun.Features.Campaigns.EncounterMonsterLog.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_EncounterLogPayload_Note"></a> Note

```csharp
public string? Note { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_EncounterLogPayload_PartyLevels"></a> PartyLevels

```csharp
public IReadOnlyList<int> PartyLevels { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_EncounterLogPayload_TotalXp"></a> TotalXp

```csharp
public int TotalXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

