# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignsPageSource"></a> Interface ICampaignsPageSource

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

What the Campaigns page reads and answers; the real one wraps the repository and the member service.

```csharp
public interface ICampaignsPageSource
```

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignsPageSource_DeleteAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(long, long, CancellationToken\)

```csharp
Task<bool> DeleteAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignsPageSource_MineAsync_System_Int64_System_Threading_CancellationToken_"></a> MineAsync\(long, CancellationToken\)

```csharp
Task<IReadOnlyList<MyCampaign>> MineAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MyCampaign](DndMcpAICsharpFun.Features.Campaigns.MyCampaign.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignsPageSource_PendingAsync_System_Int64_System_Threading_CancellationToken_"></a> PendingAsync\(long, CancellationToken\)

```csharp
Task<IReadOnlyList<PendingInvite>> PendingAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PendingInvite](DndMcpAICsharpFun.Features.Campaigns.Members.PendingInvite.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignsPageSource_PublicAsync_System_Int64_System_Int32_System_Int32_System_Threading_CancellationToken_"></a> PublicAsync\(long, int, int, CancellationToken\)

```csharp
Task<IReadOnlyList<PublicCampaign>> PublicAsync(long userId, int skip, int take, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`skip` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`take` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PublicCampaign](DndMcpAICsharpFun.Features.Campaigns.PublicCampaign.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignsPageSource_RespondAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> RespondAsync\(long, long, bool, CancellationToken\)

```csharp
Task<bool> RespondAsync(long campaignId, long userId, bool accept, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`accept` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

