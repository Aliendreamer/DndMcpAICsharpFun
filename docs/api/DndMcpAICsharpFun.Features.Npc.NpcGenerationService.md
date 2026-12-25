# <a id="DndMcpAICsharpFun_Features_Npc_NpcGenerationService"></a> Class NpcGenerationService

Namespace: [DndMcpAICsharpFun.Features.Npc](DndMcpAICsharpFun.Features.Npc.md)  
Assembly: DndMcpAICsharpFun.dll  

Grounds an NPC to a real corpus stat block: the caller (chat LLM) picks the archetype fitting a
concept, this validates it exists as a Monster entity by exact name and returns its real stats;
a miss (or a CR over maxCr) yields the not-in-corpus flag + the archetype menu. Not ownership-gated;
does NOT call an LLM — the persona invents the flavour around the returned numbers.

```csharp
public sealed class NpcGenerationService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NpcGenerationService](DndMcpAICsharpFun.Features.Npc.NpcGenerationService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Npc_NpcGenerationService__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_DndMcpAICsharpFun_Features_Lore_SettingLoreService_"></a> NpcGenerationService\(IEntityRetrievalService, SettingLoreService?\)

Grounds an NPC to a real corpus stat block: the caller (chat LLM) picks the archetype fitting a
concept, this validates it exists as a Monster entity by exact name and returns its real stats;
a miss (or a CR over maxCr) yields the not-in-corpus flag + the archetype menu. Not ownership-gated;
does NOT call an LLM — the persona invents the flavour around the returned numbers.

```csharp
public NpcGenerationService(IEntityRetrievalService retrieval, SettingLoreService? lore = null)
```

#### Parameters

`retrieval` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`lore` [SettingLoreService](DndMcpAICsharpFun.Features.Lore.SettingLoreService.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Npc_NpcGenerationService_GenerateAsync_System_String_System_String_System_Nullable_System_Double__DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GenerateAsync\(string, string, double?, DndVersion, CancellationToken\)

```csharp
public Task<GeneratedNpc> GenerateAsync(string concept, string archetype, double? maxCr, DndVersion edition, CancellationToken ct)
```

#### Parameters

`concept` [string](https://learn.microsoft.com/dotnet/api/system.string)

`archetype` [string](https://learn.microsoft.com/dotnet/api/system.string)

`maxCr` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GeneratedNpc](DndMcpAICsharpFun.Features.Npc.GeneratedNpc.md)\>

### <a id="DndMcpAICsharpFun_Features_Npc_NpcGenerationService_GeneratePartyAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GeneratePartyAsync\(string, DndVersion, CancellationToken\)

```csharp
public Task<GeneratedNpcParty> GeneratePartyAsync(string theme, DndVersion edition, CancellationToken ct)
```

#### Parameters

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GeneratedNpcParty](DndMcpAICsharpFun.Features.Npc.GeneratedNpcParty.md)\>

### <a id="DndMcpAICsharpFun_Features_Npc_NpcGenerationService_GeneratePartyWithSettingAsync_System_Int64_System_String_System_Nullable_System_Int64__System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GeneratePartyWithSettingAsync\(long, string?, long?, string, DndVersion, CancellationToken\)

Like `GeneratePartyAsync`, plus cited setting passages (fetched once for the party).

```csharp
public Task<GeneratedNpcParty> GeneratePartyWithSettingAsync(long userId, string? setting, long? campaignId, string theme, DndVersion edition, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GeneratedNpcParty](DndMcpAICsharpFun.Features.Npc.GeneratedNpcParty.md)\>

### <a id="DndMcpAICsharpFun_Features_Npc_NpcGenerationService_GenerateWithSettingAsync_System_Int64_System_String_System_Nullable_System_Int64__System_String_System_String_System_Nullable_System_Double__DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GenerateWithSettingAsync\(long, string?, long?, string, string, double?, DndVersion, CancellationToken\)

Like `GenerateAsync`, plus cited setting passages when a setting or campaign is given.

```csharp
public Task<GeneratedNpc> GenerateWithSettingAsync(long userId, string? setting, long? campaignId, string concept, string archetype, double? maxCr, DndVersion edition, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`concept` [string](https://learn.microsoft.com/dotnet/api/system.string)

`archetype` [string](https://learn.microsoft.com/dotnet/api/system.string)

`maxCr` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GeneratedNpc](DndMcpAICsharpFun.Features.Npc.GeneratedNpc.md)\>

