# <a id="DndMcpAICsharpFun_Features_Npc_NpcArchetypes"></a> Class NpcArchetypes

Namespace: [DndMcpAICsharpFun.Features.Npc](DndMcpAICsharpFun.Features.Npc.md)  
Assembly: DndMcpAICsharpFun.dll  

Curated common NPC stat-block names (the MM NPC appendix roster) used as the suggestion
list when the caller's chosen archetype isn't in the corpus. The service can fetch ANY monster by
name; this is only the fallback menu. `Common` is the 2014 Monster Manual roster;
`For` returns the roster for an edition (2024 renames/replaces a few names).

```csharp
public static class NpcArchetypes
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NpcArchetypes](DndMcpAICsharpFun.Features.Npc.NpcArchetypes.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Npc_NpcArchetypes_Common"></a> Common

```csharp
public static readonly IReadOnlyList<string> Common
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Npc_NpcArchetypes_For_DndMcpAICsharpFun_Domain_DndVersion_"></a> For\(DndVersion\)

```csharp
public static IReadOnlyList<string> For(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Npc_NpcArchetypes_Normalize_System_String_DndMcpAICsharpFun_Domain_DndVersion_"></a> Normalize\(string, DndVersion\)

Maps a 2014 archetype spelling to the edition's name (identity for 2014 and unknown names).

```csharp
public static string Normalize(string archetype, DndVersion edition)
```

#### Parameters

`archetype` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

