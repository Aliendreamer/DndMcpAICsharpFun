# <a id="DndMcpAICsharpFun_Features_Lore_SettingLoreService"></a> Class SettingLoreService

Namespace: [DndMcpAICsharpFun.Features.Lore](DndMcpAICsharpFun.Features.Lore.md)  
Assembly: DndMcpAICsharpFun.dll  

Answers a lore question for a campaign the caller has a playing role in, scoped to that campaign's setting
source books. Access is enforced here (SEC-08, mirrors EncounterDesignService): a campaign that
is not available to the caller throws and never reaches retrieval. Returns cited passages for the chat persona
to synthesize from — it does NOT itself call an LLM.

```csharp
public sealed class SettingLoreService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SettingLoreService](DndMcpAICsharpFun.Features.Lore.SettingLoreService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Lore_SettingLoreService__ctor_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_DndMcpAICsharpFun_Features_Retrieval_IRagRetrievalService_"></a> SettingLoreService\(CampaignRepository, IRagRetrievalService\)

Answers a lore question for a campaign the caller has a playing role in, scoped to that campaign's setting
source books. Access is enforced here (SEC-08, mirrors EncounterDesignService): a campaign that
is not available to the caller throws and never reaches retrieval. Returns cited passages for the chat persona
to synthesize from — it does NOT itself call an LLM.

```csharp
public SettingLoreService(CampaignRepository campaigns, IRagRetrievalService rag)
```

#### Parameters

`campaigns` [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

`rag` [IRagRetrievalService](DndMcpAICsharpFun.Features.Retrieval.IRagRetrievalService.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Lore_SettingLoreService_AskAsync_System_String_System_String_System_Threading_CancellationToken_"></a> AskAsync\(string?, string, CancellationToken\)

Answers from a named setting's books, or from every book when the setting is blank or
unknown. Reads no campaign.

```csharp
public Task<SettingLoreResult> AskAsync(string? setting, string question, CancellationToken ct)
```

#### Parameters

`setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`question` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Lore_SettingLoreService_AskForUserAsync_System_Int64_System_Int64_System_String_System_Nullable_DndMcpAICsharpFun_Domain_DndVersion__System_Threading_CancellationToken_"></a> AskForUserAsync\(long, long, string, DndVersion?, CancellationToken\)

```csharp
public Task<SettingLoreResult> AskForUserAsync(long userId, long campaignId, string question, DndVersion? version, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`question` [string](https://learn.microsoft.com/dotnet/api/system.string)

`version` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)\>

