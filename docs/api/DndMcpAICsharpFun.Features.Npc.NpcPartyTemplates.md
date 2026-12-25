# <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyTemplates"></a> Class NpcPartyTemplates

Namespace: [DndMcpAICsharpFun.Features.Npc](DndMcpAICsharpFun.Features.Npc.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic theme→ensemble templates. The theme selects a template by keyword substring
(first match wins) and is otherwise handed to the LLM for flavor — it is NEVER used as a monster
search filter. Every archetype is a member of the edition's grounded roster in `NpcArchetypes` (per-edition: the 2014 and 2024 rosters differ).

```csharp
public static class NpcPartyTemplates
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NpcPartyTemplates](DndMcpAICsharpFun.Features.Npc.NpcPartyTemplates.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyTemplates_All"></a> All

```csharp
public static readonly IReadOnlyList<NpcPartyTemplates.Template> All
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NpcPartyTemplates](DndMcpAICsharpFun.Features.Npc.NpcPartyTemplates.md).[Template](DndMcpAICsharpFun.Features.Npc.NpcPartyTemplates.Template.md)\>

### <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyTemplates_DefaultRoster"></a> DefaultRoster

```csharp
public static readonly IReadOnlyList<(string Role, string Archetype)> DefaultRoster
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [Role](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.role), [string](https://learn.microsoft.com/dotnet/api/system.string) [Archetype](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.archetype)\)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyTemplates_Resolve_System_String_DndMcpAICsharpFun_Domain_DndVersion_"></a> Resolve\(string, DndVersion\)

```csharp
public static (string Name, IReadOnlyList<(string Role, string Archetype)> Roster) Resolve(string theme, DndVersion edition)
```

#### Parameters

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 \([string](https://learn.microsoft.com/dotnet/api/system.string) [Name](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.collections.generic.ireadonlylist\-system.valuetuple\-system.string,system.string\-\-\-.name), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [Role](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.role), [string](https://learn.microsoft.com/dotnet/api/system.string) [Archetype](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.archetype)\)\> [Roster](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.collections.generic.ireadonlylist\-system.valuetuple\-system.string,system.string\-\-\-.roster)\)

