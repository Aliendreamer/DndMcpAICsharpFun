# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel"></a> Class CampaignsPageModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The decisions of the Campaigns page (tabs, invite cards, role chips, paging), kept out of the markup so they can be unit-tested.

```csharp
public sealed class CampaignsPageModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignsPageModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignsPageModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel__ctor_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignsPageSource_System_Int64_Microsoft_Extensions_Logging_ILogger_"></a> CampaignsPageModel\(ICampaignsPageSource, long, ILogger?\)

The decisions of the Campaigns page (tabs, invite cards, role chips, paging), kept out of the markup so they can be unit-tested.

```csharp
public CampaignsPageModel(ICampaignsPageSource source, long userId, ILogger? logger = null)
```

#### Parameters

`source` [ICampaignsPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ICampaignsPageSource.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)?

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_ClosedNotice"></a> ClosedNotice

```csharp
public const string ClosedNotice = "You can no longer see that campaign."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_DeleteRefusedNotice"></a> DeleteRefusedNotice

```csharp
public const string DeleteRefusedNotice = "That campaign can't be deleted."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_DeletedNotice"></a> DeletedNotice

```csharp
public const string DeletedNotice = "That campaign was deleted."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_FailureNotice"></a> FailureNotice

```csharp
public const string FailureNotice = "Something went wrong — try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_InviteGoneNotice"></a> InviteGoneNotice

```csharp
public const string InviteGoneNotice = "That invite is no longer available."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_InvitesTab"></a> InvitesTab

```csharp
public const string InvitesTab = "Invites"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_ListTab"></a> ListTab

The user's own campaigns, then the public ones of other people; a chip says which are public.

```csharp
public const string ListTab = "Campaigns"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_PageSize"></a> PageSize

```csharp
public const int PageSize = 15
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_PublicWarning"></a> PublicWarning

```csharp
public const string PublicWarning = "This campaign is public: everyone signed in can see its party, history and the maps shown to players."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_Tabs"></a> Tabs

```csharp
public static readonly string[] Tabs
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_ActiveTab"></a> ActiveTab

```csharp
public string ActiveTab { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_Busy"></a> Busy

An invite is being answered or a campaign deleted.

```csharp
public bool Busy { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_Counts"></a> Counts

Tab name to the number shown in its badge (only the Invites tab has one, and only when there is something to answer).

```csharp
public IReadOnlyDictionary<string, int> Counts { get; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_DeleteConfirmId"></a> DeleteConfirmId

The campaign whose Delete button was pressed and now waits for Confirm; cleared on a tab change.

```csharp
public long? DeleteConfirmId { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_HasNextPublicPage"></a> HasNextPublicPage

```csharp
public bool HasNextPublicPage { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_HasPreviousPublicPage"></a> HasPreviousPublicPage

```csharp
public bool HasPreviousPublicPage { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_Invites"></a> Invites

```csharp
public IReadOnlyList<PendingInvite> Invites { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PendingInvite](DndMcpAICsharpFun.Features.Campaigns.Members.PendingInvite.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_Loaded"></a> Loaded

False until every list has been read once: an empty list means nothing before that.

```csharp
public bool Loaded { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_Mine"></a> Mine

```csharp
public IReadOnlyList<MyCampaign> Mine { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MyCampaign](DndMcpAICsharpFun.Features.Campaigns.MyCampaign.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_Notice"></a> Notice

```csharp
public string? Notice { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_Public"></a> Public

```csharp
public IReadOnlyList<PublicCampaign> Public { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PublicCampaign](DndMcpAICsharpFun.Features.Campaigns.PublicCampaign.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_PublicPage"></a> PublicPage

```csharp
public int PublicPage { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_AcceptAsync_System_Int64_System_Threading_CancellationToken_"></a> AcceptAsync\(long, CancellationToken\)

```csharp
public Task AcceptAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_ApplyNotice_System_String_"></a> ApplyNotice\(string?\)

Shows the sentence for a <code>?notice=</code> address value; any other value shows nothing.

```csharp
public void ApplyNotice(string? key)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_AskDelete_System_Int64_"></a> AskDelete\(long\)

```csharp
public void AskDelete(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_CancelDelete"></a> CancelDelete\(\)

```csharp
public void CancelDelete()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_DeclineAsync_System_Int64_System_Threading_CancellationToken_"></a> DeclineAsync\(long, CancellationToken\)

```csharp
public Task DeclineAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_DeleteAsync_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(long, CancellationToken\)

```csharp
public Task DeleteAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_InviteText_DndMcpAICsharpFun_Features_Campaigns_Members_PendingInvite_"></a> InviteText\(PendingInvite\)

```csharp
public static string InviteText(PendingInvite invite)
```

#### Parameters

`invite` [PendingInvite](DndMcpAICsharpFun.Features.Campaigns.Members.PendingInvite.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_InviteWarning_DndMcpAICsharpFun_Features_Campaigns_Members_PendingInvite_"></a> InviteWarning\(PendingInvite\)

The line shown on an invite to a public campaign; null for a private one.

```csharp
public static string? InviteWarning(PendingInvite invite)
```

#### Parameters

`invite` [PendingInvite](DndMcpAICsharpFun.Features.Campaigns.Members.PendingInvite.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_LoadAsync_System_Threading_CancellationToken_"></a> LoadAsync\(CancellationToken\)

```csharp
public Task LoadAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_NextPublicPageAsync_System_Threading_CancellationToken_"></a> NextPublicPageAsync\(CancellationToken\)

```csharp
public Task NextPublicPageAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_PreviousPublicPageAsync_System_Threading_CancellationToken_"></a> PreviousPublicPageAsync\(CancellationToken\)

```csharp
public Task PreviousPublicPageAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_RoleChip_DndMcpAICsharpFun_Domain_CampaignRole_"></a> RoleChip\(CampaignRole\)

```csharp
public static string RoleChip(CampaignRole role)
```

#### Parameters

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_SetTab_System_String_"></a> SetTab\(string\)

```csharp
public void SetTab(string tab)
```

#### Parameters

`tab` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignsPageModel_VisibilityChip_System_Boolean_"></a> VisibilityChip\(bool\)

```csharp
public static string VisibilityChip(bool isPublic)
```

#### Parameters

`isPublic` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

