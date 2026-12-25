# <a id="DndMcpAICsharpFun_Features_SessionPrep_SessionPrepService"></a> Class SessionPrepService

Namespace: [DndMcpAICsharpFun.Features.SessionPrep](DndMcpAICsharpFun.Features.SessionPrep.md)  
Assembly: DndMcpAICsharpFun.dll  

Composes the shipped encounter, NPC, and setting-lore surfaces into one campaign-scoped prep
packet. Adds no grounding of its own — each sub-service keeps its grounding and ownership check.
The encounter build runs FIRST so its ownership check gates the whole prep. No LLM call.

```csharp
public sealed class SessionPrepService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionPrepService](DndMcpAICsharpFun.Features.SessionPrep.SessionPrepService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_SessionPrep_SessionPrepService__ctor_DndMcpAICsharpFun_Features_Encounters_EncounterDesignService_DndMcpAICsharpFun_Features_Npc_NpcGenerationService_DndMcpAICsharpFun_Features_Lore_SettingLoreService_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_"></a> SessionPrepService\(EncounterDesignService, NpcGenerationService, SettingLoreService, CampaignRepository\)

Composes the shipped encounter, NPC, and setting-lore surfaces into one campaign-scoped prep
packet. Adds no grounding of its own — each sub-service keeps its grounding and ownership check.
The encounter build runs FIRST so its ownership check gates the whole prep. No LLM call.

```csharp
public SessionPrepService(EncounterDesignService encounters, NpcGenerationService npcs, SettingLoreService lore, CampaignRepository campaigns)
```

#### Parameters

`encounters` [EncounterDesignService](DndMcpAICsharpFun.Features.Encounters.EncounterDesignService.md)

`npcs` [NpcGenerationService](DndMcpAICsharpFun.Features.Npc.NpcGenerationService.md)

`lore` [SettingLoreService](DndMcpAICsharpFun.Features.Lore.SettingLoreService.md)

`campaigns` [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_SessionPrep_SessionPrepService_PrepForUserAsync_System_Int64_System_Int64_System_String_DndMcpAICsharpFun_Features_Encounters_Difficulty_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> PrepForUserAsync\(long, long, string, Difficulty, string, DndVersion, CancellationToken\)

```csharp
public Task<SessionPrepPacket> PrepForUserAsync(long userId, long campaignId, string theme, Difficulty difficulty, string npcArchetype, DndVersion edition, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)

`difficulty` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`npcArchetype` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SessionPrepPacket](DndMcpAICsharpFun.Features.SessionPrep.SessionPrepPacket.md)\>

