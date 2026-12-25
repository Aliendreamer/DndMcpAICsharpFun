# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageSource"></a> Class CampaignsPageSource

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class CampaignsPageSource : ICampaignsPageSource
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignsPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignsPageSource.md)

#### Implements

[ICampaignsPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ICampaignsPageSource.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageSource__ctor_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_"></a> CampaignsPageSource\(CampaignRepository, CampaignMemberService\)

```csharp
public CampaignsPageSource(CampaignRepository campaigns, CampaignMemberService members)
```

#### Parameters

`campaigns` [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

`members` [CampaignMemberService](DndMcpAICsharpFun.Features.Campaigns.Members.CampaignMemberService.md)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageSource_DeleteAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(long, long, CancellationToken\)

```csharp
public Task<bool> DeleteAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageSource_MineAsync_System_Int64_System_Threading_CancellationToken_"></a> MineAsync\(long, CancellationToken\)

```csharp
public Task<IReadOnlyList<MyCampaign>> MineAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MyCampaign](DndMcpAICsharpFun.Features.Campaigns.MyCampaign.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageSource_PendingAsync_System_Int64_System_Threading_CancellationToken_"></a> PendingAsync\(long, CancellationToken\)

```csharp
public Task<IReadOnlyList<PendingInvite>> PendingAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PendingInvite](DndMcpAICsharpFun.Features.Campaigns.Members.PendingInvite.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageSource_PublicAsync_System_Int64_System_Int32_System_Int32_System_Threading_CancellationToken_"></a> PublicAsync\(long, int, int, CancellationToken\)

```csharp
public Task<IReadOnlyList<PublicCampaign>> PublicAsync(long userId, int skip, int take, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`skip` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`take` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PublicCampaign](DndMcpAICsharpFun.Features.Campaigns.PublicCampaign.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageSource_RespondAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> RespondAsync\(long, long, bool, CancellationToken\)

```csharp
public Task<bool> RespondAsync(long campaignId, long userId, bool accept, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`accept` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

