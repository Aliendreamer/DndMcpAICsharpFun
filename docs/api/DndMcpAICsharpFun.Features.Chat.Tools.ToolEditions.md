# <a id="DndMcpAICsharpFun_Features_Chat_Tools_ToolEditions"></a> Class ToolEditions

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class ToolEditions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ToolEditions](DndMcpAICsharpFun.Features.Chat.Tools.ToolEditions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_ToolEditions__ctor_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_"></a> ToolEditions\(CampaignRepository?\)

```csharp
public ToolEditions(CampaignRepository? campaigns = null)
```

#### Parameters

`campaigns` [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_ToolEditions_ForAsync_DndMcpAICsharpFun_Features_Chat_Tools_CompanionToolContext_System_Nullable_System_Int64__"></a> ForAsync\(CompanionToolContext, long?\)

The edition a campaign tool works in: a campaign the caller may use in chat, else the chat's.

```csharp
public Task<DndVersion> ForAsync(CompanionToolContext ctx, long? campaignId)
```

#### Parameters

`ctx` [CompanionToolContext](DndMcpAICsharpFun.Features.Chat.Tools.CompanionToolContext.md)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)\>

