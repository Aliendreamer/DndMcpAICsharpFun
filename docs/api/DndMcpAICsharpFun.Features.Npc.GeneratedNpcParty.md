# <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpcParty"></a> Class GeneratedNpcParty

Namespace: [DndMcpAICsharpFun.Features.Npc](DndMcpAICsharpFun.Features.Npc.md)  
Assembly: DndMcpAICsharpFun.dll  

A themed ensemble of grounded NPCs (leader first) resolved from a party template.

```csharp
public sealed record GeneratedNpcParty : IEquatable<GeneratedNpcParty>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GeneratedNpcParty](DndMcpAICsharpFun.Features.Npc.GeneratedNpcParty.md)

#### Implements

[IEquatable<GeneratedNpcParty\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpcParty__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Npc_NpcPartyMember__DndMcpAICsharpFun_Features_Lore_SettingLoreResult_"></a> GeneratedNpcParty\(string, string, IReadOnlyList<NpcPartyMember\>, SettingLoreResult?\)

A themed ensemble of grounded NPCs (leader first) resolved from a party template.

```csharp
public GeneratedNpcParty(string Theme, string Template, IReadOnlyList<NpcPartyMember> Members, SettingLoreResult? SettingLore = null)
```

#### Parameters

`Theme` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Template` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Members` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NpcPartyMember](DndMcpAICsharpFun.Features.Npc.NpcPartyMember.md)\>

`SettingLore` [SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpcParty_Members"></a> Members

```csharp
public IReadOnlyList<NpcPartyMember> Members { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NpcPartyMember](DndMcpAICsharpFun.Features.Npc.NpcPartyMember.md)\>

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpcParty_SettingLore"></a> SettingLore

```csharp
public SettingLoreResult? SettingLore { get; init; }
```

#### Property Value

 [SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)?

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpcParty_Template"></a> Template

```csharp
public string Template { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Npc_GeneratedNpcParty_Theme"></a> Theme

```csharp
public string Theme { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

