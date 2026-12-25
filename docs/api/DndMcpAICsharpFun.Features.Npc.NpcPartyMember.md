# <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyMember"></a> Class NpcPartyMember

Namespace: [DndMcpAICsharpFun.Features.Npc](DndMcpAICsharpFun.Features.Npc.md)  
Assembly: DndMcpAICsharpFun.dll  

One member of a generated NPC ensemble: its role plus the grounded NPC.

```csharp
public sealed record NpcPartyMember : IEquatable<NpcPartyMember>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NpcPartyMember](DndMcpAICsharpFun.Features.Npc.NpcPartyMember.md)

#### Implements

[IEquatable<NpcPartyMember\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyMember__ctor_System_String_DndMcpAICsharpFun_Features_Npc_GeneratedNpc_"></a> NpcPartyMember\(string, GeneratedNpc\)

One member of a generated NPC ensemble: its role plus the grounded NPC.

```csharp
public NpcPartyMember(string Role, GeneratedNpc Npc)
```

#### Parameters

`Role` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Npc` [GeneratedNpc](DndMcpAICsharpFun.Features.Npc.GeneratedNpc.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyMember_Npc"></a> Npc

```csharp
public GeneratedNpc Npc { get; init; }
```

#### Property Value

 [GeneratedNpc](DndMcpAICsharpFun.Features.Npc.GeneratedNpc.md)

### <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyMember_Role"></a> Role

```csharp
public string Role { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

