# <a id="DndMcpAICsharpFun_Features_SessionPrep_SessionPrepPacket"></a> Class SessionPrepPacket

Namespace: [DndMcpAICsharpFun.Features.SessionPrep](DndMcpAICsharpFun.Features.SessionPrep.md)  
Assembly: DndMcpAICsharpFun.dll  

A cohesive, campaign-scoped prep packet: an encounter for the party, a fitting NPC, and
setting lore hooks — each a grounded sub-result the persona weaves into a session outline.

```csharp
public sealed record SessionPrepPacket : IEquatable<SessionPrepPacket>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionPrepPacket](DndMcpAICsharpFun.Features.SessionPrep.SessionPrepPacket.md)

#### Implements

[IEquatable<SessionPrepPacket\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_SessionPrep_SessionPrepPacket__ctor_System_String_DndMcpAICsharpFun_Features_Encounters_BuiltEncounter_DndMcpAICsharpFun_Features_Npc_GeneratedNpc_DndMcpAICsharpFun_Features_Lore_SettingLoreResult_"></a> SessionPrepPacket\(string, BuiltEncounter, GeneratedNpc, SettingLoreResult\)

A cohesive, campaign-scoped prep packet: an encounter for the party, a fitting NPC, and
setting lore hooks — each a grounded sub-result the persona weaves into a session outline.

```csharp
public SessionPrepPacket(string Theme, BuiltEncounter Encounter, GeneratedNpc Npc, SettingLoreResult LoreHooks)
```

#### Parameters

`Theme` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Encounter` [BuiltEncounter](DndMcpAICsharpFun.Features.Encounters.BuiltEncounter.md)

`Npc` [GeneratedNpc](DndMcpAICsharpFun.Features.Npc.GeneratedNpc.md)

`LoreHooks` [SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_SessionPrep_SessionPrepPacket_Encounter"></a> Encounter

```csharp
public BuiltEncounter Encounter { get; init; }
```

#### Property Value

 [BuiltEncounter](DndMcpAICsharpFun.Features.Encounters.BuiltEncounter.md)

### <a id="DndMcpAICsharpFun_Features_SessionPrep_SessionPrepPacket_LoreHooks"></a> LoreHooks

```csharp
public SettingLoreResult LoreHooks { get; init; }
```

#### Property Value

 [SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)

### <a id="DndMcpAICsharpFun_Features_SessionPrep_SessionPrepPacket_Npc"></a> Npc

```csharp
public GeneratedNpc Npc { get; init; }
```

#### Property Value

 [GeneratedNpc](DndMcpAICsharpFun.Features.Npc.GeneratedNpc.md)

### <a id="DndMcpAICsharpFun_Features_SessionPrep_SessionPrepPacket_Theme"></a> Theme

```csharp
public string Theme { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

