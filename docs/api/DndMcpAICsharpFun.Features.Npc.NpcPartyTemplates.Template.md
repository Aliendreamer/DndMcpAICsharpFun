# <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyTemplates_Template"></a> Class NpcPartyTemplates.Template

Namespace: [DndMcpAICsharpFun.Features.Npc](DndMcpAICsharpFun.Features.Npc.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record NpcPartyTemplates.Template : IEquatable<NpcPartyTemplates.Template>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NpcPartyTemplates.Template](DndMcpAICsharpFun.Features.Npc.NpcPartyTemplates.Template.md)

#### Implements

[IEquatable<NpcPartyTemplates.Template\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyTemplates_Template__ctor_System_String_System_String___System_Collections_Generic_IReadOnlyList_System_ValueTuple_System_String_System_String___"></a> Template\(string, string\[\], IReadOnlyList<\(string Role, string Archetype\)\>\)

```csharp
public Template(string Name, string[] Keywords, IReadOnlyList<(string Role, string Archetype)> Roster)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Keywords` [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

`Roster` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [Role](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.role), [string](https://learn.microsoft.com/dotnet/api/system.string) [Archetype](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.archetype)\)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyTemplates_Template_Keywords"></a> Keywords

```csharp
public string[] Keywords { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

### <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyTemplates_Template_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Npc_NpcPartyTemplates_Template_Roster"></a> Roster

```csharp
public IReadOnlyList<(string Role, string Archetype)> Roster { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [Role](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.role), [string](https://learn.microsoft.com/dotnet/api/system.string) [Archetype](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.archetype)\)\>

