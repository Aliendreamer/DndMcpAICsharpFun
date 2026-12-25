# <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpc"></a> Class GeneratedNpc

Namespace: [DndMcpAICsharpFun.Features.Npc](DndMcpAICsharpFun.Features.Npc.md)  
Assembly: DndMcpAICsharpFun.dll  

The generation result: the grounded stat block when the archetype resolved, or the
not-in-corpus flag + the available-archetypes menu for the caller to re-pick.

```csharp
public sealed record GeneratedNpc : IEquatable<GeneratedNpc>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GeneratedNpc](DndMcpAICsharpFun.Features.Npc.GeneratedNpc.md)

#### Implements

[IEquatable<GeneratedNpc\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpc__ctor_System_String_System_String_DndMcpAICsharpFun_Features_Npc_NpcStatBlock_System_Boolean_System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Features_Lore_SettingLoreResult_"></a> GeneratedNpc\(string, string, NpcStatBlock?, bool, IReadOnlyList<string\>, SettingLoreResult?\)

The generation result: the grounded stat block when the archetype resolved, or the
not-in-corpus flag + the available-archetypes menu for the caller to re-pick.

```csharp
public GeneratedNpc(string Concept, string Archetype, NpcStatBlock? StatBlock, bool ArchetypeInCorpus, IReadOnlyList<string> AvailableArchetypes, SettingLoreResult? SettingLore = null)
```

#### Parameters

`Concept` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Archetype` [string](https://learn.microsoft.com/dotnet/api/system.string)

`StatBlock` [NpcStatBlock](DndMcpAICsharpFun.Features.Npc.NpcStatBlock.md)?

`ArchetypeInCorpus` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`AvailableArchetypes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`SettingLore` [SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpc_Archetype"></a> Archetype

```csharp
public string Archetype { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpc_ArchetypeInCorpus"></a> ArchetypeInCorpus

```csharp
public bool ArchetypeInCorpus { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpc_AvailableArchetypes"></a> AvailableArchetypes

```csharp
public IReadOnlyList<string> AvailableArchetypes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpc_Concept"></a> Concept

```csharp
public string Concept { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpc_SettingLore"></a> SettingLore

```csharp
public SettingLoreResult? SettingLore { get; init; }
```

#### Property Value

 [SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)?

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpc_StatBlock"></a> StatBlock

```csharp
public NpcStatBlock? StatBlock { get; init; }
```

#### Property Value

 [NpcStatBlock](DndMcpAICsharpFun.Features.Npc.NpcStatBlock.md)?

