# <a id="DndMcpAICsharpFun_Features_Chat_Tools_SessionPrepTool"></a> Class SessionPrepTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class SessionPrepTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionPrepTool](DndMcpAICsharpFun.Features.Chat.Tools.SessionPrepTool.md)

#### Implements

[ICompanionTool](DndMcpAICsharpFun.Features.Chat.Tools.ICompanionTool.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_SessionPrepTool__ctor_DndMcpAICsharpFun_Features_SessionPrep_SessionPrepService_DndMcpAICsharpFun_Features_Chat_Tools_ToolEditions_"></a> SessionPrepTool\(SessionPrepService, ToolEditions\)

```csharp
public SessionPrepTool(SessionPrepService sessionPrepService, ToolEditions editions)
```

#### Parameters

`sessionPrepService` [SessionPrepService](DndMcpAICsharpFun.Features.SessionPrep.SessionPrepService.md)

`editions` [ToolEditions](DndMcpAICsharpFun.Features.Chat.Tools.ToolEditions.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_SessionPrepTool_Description"></a> Description

```csharp
public const string Description = "Prep a game session for a campaign the user runs as DM or co-DM (campaignId). Pass a theme (e.g. 'Sharn intrigue'), an optional difficulty (Trivial/Easy/Medium/Hard/Deadly), and the NPC stat-block archetype you pick to fit the theme (e.g. Spy, Guard, Cult Fanatic). Returns a cohesive packet: an encounter built for the campaign's party, a grounded NPC, and setting lore hooks scoped to the campaign's world. The encounter is a party-appropriate baseline (built for the party's power level, not filtered by the narrative theme) — RE-SKIN it in your session outline to fit the theme (reflavor the monsters' names/descriptions), but keep their real stat blocks. Compose a session outline STRICTLY from the returned pieces — cite the encounter's monsters, the NPC's real stat block, and the lore hooks; if the NPC archetype isn't in the corpus (npc.archetypeInCorpus false), re-pick from npc.availableArchetypes. Never invent stat numbers or world lore."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_SessionPrepTool_Name"></a> Name

```csharp
public const string Name = "prep_session"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_SessionPrepTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_SessionPrepTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_Int64_System_String_System_String_System_String_System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, long, string, string, string?, CancellationToken\)

```csharp
public Task<SessionPrepPacket> InvokeAsync(CompanionToolContext ctx, long campaignId, string theme, string npcArchetype, string? difficulty, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)

`npcArchetype` [string](https://learn.microsoft.com/dotnet/api/system.string)

`difficulty` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SessionPrepPacket](DndMcpAICsharpFun.Features.SessionPrep.SessionPrepPacket.md)\>

