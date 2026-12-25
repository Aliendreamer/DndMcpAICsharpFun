# <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcPartyTool"></a> Class NpcPartyTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class NpcPartyTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NpcPartyTool](DndMcpAICsharpFun.Features.Chat.Tools.NpcPartyTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcPartyTool__ctor_DndMcpAICsharpFun_Features_Npc_NpcGenerationService_"></a> NpcPartyTool\(NpcGenerationService\)

```csharp
public NpcPartyTool(NpcGenerationService npcGenerationService)
```

#### Parameters

`npcGenerationService` [NpcGenerationService](DndMcpAICsharpFun.Features.Npc.NpcGenerationService.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcPartyTool_Description"></a> Description

```csharp
public const string Description = "Generate a themed CAST of NPCs for a scene from a single theme string (e.g. 'a Sharn heist crew', 'a temple cult', 'the city watch'). Returns an ENSEMBLE — a leader plus supporting members — each anchored to a REAL Monster stat block (CR/HP/abilities + rendered block). Compose each member's name, personality, and hook to fit the theme, but take ALL mechanical stats from the returned blocks and CITE them (source book); NEVER invent stat numbers. If a member says archetypeInCorpus false, drop or replace it. Pass setting (e.g. Eberron) or a campaignId of a campaign the user runs or plays in — never make one up — to also get cited setting passages: take the names, ties and hooks from them and cite each; never invent world lore. Not tied to any campaign or character."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcPartyTool_Name"></a> Name

```csharp
public const string Name = "generate_npc_party"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcPartyTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcPartyTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_String_System_String_System_Nullable_System_Int64__System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, string, string?, long?, CancellationToken\)

```csharp
public Task<GeneratedNpcParty> InvokeAsync(CompanionToolContext ctx, string theme, string? setting, long? campaignId, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)

`setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GeneratedNpcParty](DndMcpAICsharpFun.Features.Npc.GeneratedNpcParty.md)\>

