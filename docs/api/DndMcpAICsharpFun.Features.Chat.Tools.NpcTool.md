# <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcTool"></a> Class NpcTool

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class NpcTool : ICompanionTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NpcTool](DndMcpAICsharpFun.Features.Chat.Tools.NpcTool.md)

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

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcTool__ctor_DndMcpAICsharpFun_Features_Npc_NpcGenerationService_"></a> NpcTool\(NpcGenerationService\)

```csharp
public NpcTool(NpcGenerationService npcGenerationService)
```

#### Parameters

`npcGenerationService` [NpcGenerationService](DndMcpAICsharpFun.Features.Npc.NpcGenerationService.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcTool_Description"></a> Description

```csharp
public const string Description = "Generate an NPC for a scene from a concept (e.g. 'a shifty Sharn dockworker'). YOU pick the stat-block archetype that best fits the concept and pass it as archetype (e.g. Spy, Commoner, Guard, Bandit Captain, Veteran); the tool returns that archetype's REAL stat block (CR/HP/ability scores + the rendered block). Compose the NPC's name, personality, appearance, and a hook to fit the concept, but take ALL mechanical stats from the returned block and CITE it (source book) — NEVER invent stat numbers. If the result says the archetype is not in the corpus (archetypeInCorpus false), pick a different one from availableArchetypes and call again. Optional maxCr caps the archetype's power. Pass setting (e.g. Eberron) or a campaignId of a campaign the user runs or plays in — never make one up — to also get cited setting passages: take the NPC's name style, ties and hook from them and cite each; never invent world lore. Not tied to any campaign or character."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcTool_Name"></a> Name

```csharp
public const string Name = "generate_npc"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcTool_Create_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_"></a> Create\(CompanionToolContext\)

```csharp
public AIFunction Create(CompanionToolContext ctx)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

#### Returns

 AIFunction

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_NpcTool_InvokeAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_String_System_String_System_Nullable_System_Double__System_String_System_Nullable_System_Int64__System_Threading_CancellationToken_"></a> InvokeAsync\(CompanionToolContext, string, string, double?, string?, long?, CancellationToken\)

```csharp
public Task<GeneratedNpc> InvokeAsync(CompanionToolContext ctx, string concept, string archetype, double? maxCr, string? setting, long? campaignId, CancellationToken ct)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`concept` [string](https://learn.microsoft.com/dotnet/api/system.string)

`archetype` [string](https://learn.microsoft.com/dotnet/api/system.string)

`maxCr` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GeneratedNpc](DndMcpAICsharpFun.Features.Npc.GeneratedNpc.md)\>

