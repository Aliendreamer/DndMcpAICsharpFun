# <a id="DndMcpAICsharpFun_Features_Chat_Routing_ToolGroups"></a> Class ToolGroups

Namespace: [DndMcpAICsharpFun.Features.Chat.Routing](DndMcpAICsharpFun.Features.Chat.Routing.md)  
Assembly: DndMcpAICsharpFun.dll  

Static tool-name → group map for the chat query router (chat-query-router). The classifier tags
a query to one group; the router then offers only that group's tools plus the always-safe core.
A tool name NOT in `Map` is treated as always-offered, so a newly-added chat tool is
never silently hidden by an out-of-date map.

```csharp
public static class ToolGroups
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ToolGroups](DndMcpAICsharpFun.Features.Chat.Routing.ToolGroups.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_ToolGroups_All"></a> All

All group keys — used to build the exemplar index and validate options.

```csharp
public static readonly IReadOnlyList<string> All
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_ToolGroups_Calculators"></a> Calculators

```csharp
public const string Calculators = "calculators"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_ToolGroups_CharacterResolution"></a> CharacterResolution

```csharp
public const string CharacterResolution = "character-resolution"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_ToolGroups_Generation"></a> Generation

```csharp
public const string Generation = "generation"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_ToolGroups_Map"></a> Map

```csharp
public static readonly IReadOnlyDictionary<string, string> Map
```

#### Field Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_ToolGroups_RetrievalLore"></a> RetrievalLore

```csharp
public const string RetrievalLore = "retrieval-lore"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_ToolGroups_StructuredLookup"></a> StructuredLookup

```csharp
public const string StructuredLookup = "structured-lookup"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

