# <a id="DndMcpAICsharpFun_Features_Chat_Routing_QuerySignals"></a> Class QuerySignals

Namespace: [DndMcpAICsharpFun.Features.Chat.Routing](DndMcpAICsharpFun.Features.Chat.Routing.md)  
Assembly: DndMcpAICsharpFun.dll  

High-precision deterministic signal pass for the query router. Returns a tool group ONLY when
exactly one signal family matches — an ambiguous query (0 or ≥2 matches) returns null and defers
to the embedding backstop. This keeps the fast path precise: it fires on clear intent and stays
silent when unsure, rather than guessing.

```csharp
public static class QuerySignals
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QuerySignals](DndMcpAICsharpFun.Features.Chat.Routing.QuerySignals.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_QuerySignals_Detect_System_String_"></a> Detect\(string\)

The group when exactly one signal family matches; null when none or several do.

```csharp
public static string? Detect(string query)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_QuerySignals_IsLevelUp_System_String_"></a> IsLevelUp\(string\)

True when the query is about levelling up a character ("reach level 5", "level up", "next level",
"what should I take at level 4"). Not a routing family: it only decides whether <code>plan_level_up</code> is
offered on top of the routed group, so ordinary "my …" questions keep the smaller tool set.

```csharp
public static bool IsLevelUp(string query)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_QuerySignals_IsSessionPrep_System_String_"></a> IsSessionPrep\(string\)

True when the query asks to prep a game session ("prep my next game session", "prepare our session",
"session prep"). Not a routing family: like `IsLevelUp` it only decides whether
<code>prep_session</code> is offered on top of the routed group, because a DM's "my"/"our" sends the query to
character resolution or the embedding backstop (roadmap 42, 2026-12-21).

```csharp
public static bool IsSessionPrep(string query)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

