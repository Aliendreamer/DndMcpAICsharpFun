# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel"></a> Class CampaignDetailModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The decisions of the campaign page (tabs per role, which write controls show, archived and public lines, note
visibility, members, leave), kept out of the markup so they can be unit-tested.

```csharp
public sealed class CampaignDetailModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignDetailModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignDetailModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel__ctor_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_System_Int64_Microsoft_Extensions_Logging_ILogger_"></a> CampaignDetailModel\(CampaignAccessInfo, ICampaignDetailSource, long, ILogger?\)

The decisions of the campaign page (tabs per role, which write controls show, archived and public lines, note
visibility, members, leave), kept out of the markup so they can be unit-tested.

```csharp
public CampaignDetailModel(CampaignAccessInfo access, ICampaignDetailSource source, long userId, ILogger? logger = null)
```

#### Parameters

`access` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

`source` [ICampaignDetailSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ICampaignDetailSource.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)?

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_AddHistoryText"></a> AddHistoryText

```csharp
public const string AddHistoryText = "+ Add entry"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_AdminDeleteConfirmText"></a> AdminDeleteConfirmText

```csharp
public const string AdminDeleteConfirmText = "Delete this archived campaign for good? Its notes, log and party heroes go; other members' heroes and Bastions go back to them."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_ArchivedBanner"></a> ArchivedBanner

```csharp
public const string ArchivedBanner = "Archived — its DM's account was removed."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_BastionsTab"></a> BastionsTab

```csharp
public const string BastionsTab = "Bastions"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_DeleteHistoryConfirmText"></a> DeleteHistoryConfirmText

```csharp
public const string DeleteHistoryConfirmText = "Delete this entry for good?"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_DeleteNoteConfirmText"></a> DeleteNoteConfirmText

```csharp
public const string DeleteNoteConfirmText = "Delete this note for good?"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_EncountersTab"></a> EncountersTab

```csharp
public const string EncountersTab = "Encounters"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_FailureNotice"></a> FailureNotice

```csharp
public const string FailureNotice = "Something went wrong — try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_HistoryEmptyText"></a> HistoryEmptyText

```csharp
public const string HistoryEmptyText = "No history yet."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_HistoryGoneText"></a> HistoryGoneText

```csharp
public const string HistoryGoneText = "That entry was removed or changed, so it couldn't be saved."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_HistoryTab"></a> HistoryTab

```csharp
public const string HistoryTab = "History"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_InviteRoles"></a> InviteRoles

```csharp
public static readonly CampaignRole[] InviteRoles
```

#### Field Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)\[\]

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_MapsTab"></a> MapsTab

```csharp
public const string MapsTab = "Maps"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_MembersTab"></a> MembersTab

```csharp
public const string MembersTab = "Players"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_NoteGoneText"></a> NoteGoneText

```csharp
public const string NoteGoneText = "That note was removed or changed, so it couldn't be saved."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_NotesHintText"></a> NotesHintText

```csharp
public const string NotesHintText = "Only you see your notes."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_NotesTab"></a> NotesTab

```csharp
public const string NotesTab = "Notes"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_PartyTab"></a> PartyTab

```csharp
public const string PartyTab = "Party"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_PublicConfirmText"></a> PublicConfirmText

```csharp
public const string PublicConfirmText = "Everyone signed in will be able to see this campaign's party, history and the maps shown to players."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_PublicLine"></a> PublicLine

```csharp
public const string PublicLine = "This campaign is public."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_PublicShows"></a> PublicShows

```csharp
public const string PublicShows = "party, history and the maps shown to players"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_SessionsTab"></a> SessionsTab

```csharp
public const string SessionsTab = "Sessions"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_SettingsTab"></a> SettingsTab

```csharp
public const string SettingsTab = "Settings & books"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_ShowOlderText"></a> ShowOlderText

```csharp
public const string ShowOlderText = "Show older"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_Access"></a> Access

```csharp
public CampaignAccessInfo Access { get; }
```

#### Property Value

 [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_AdminDeleteConfirming"></a> AdminDeleteConfirming

```csharp
public bool AdminDeleteConfirming { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_BastionsAvailable"></a> BastionsAvailable

```csharp
public bool BastionsAvailable { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanAddBastion"></a> CanAddBastion

```csharp
public bool CanAddBastion { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanEditSettings"></a> CanEditSettings

Settings, books, edition and the visibility switch.

```csharp
public bool CanEditSettings { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanLeave"></a> CanLeave

Any member but the Owner may leave, even from an archived campaign.

```csharp
public bool CanLeave { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanManageMembers"></a> CanManageMembers

Invite, change roles, remove: the Owner of a live campaign. A Co-DM reads the list only.

```csharp
public bool CanManageMembers { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanOpenTable"></a> CanOpenTable

The game table opens for anyone who may see the campaign; what it shows depends on the role (`CampaignTableModel`).

```csharp
public bool CanOpenTable { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanReadHistory"></a> CanReadHistory

```csharp
public bool CanReadHistory { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanReadSessions"></a> CanReadSessions

```csharp
public bool CanReadSessions { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanSeeEncounters"></a> CanSeeEncounters

The encounters kept here: the Owner and Co-DMs, also of an archived campaign.

```csharp
public bool CanSeeEncounters { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanSeeMembers"></a> CanSeeMembers

```csharp
public bool CanSeeMembers { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanSeeNotes"></a> CanSeeNotes

Notes are private to their writer: only an Owner, Co-DM or Player has the tab (never a Viewer, a public watcher or an admin-only reader).

```csharp
public bool CanSeeNotes { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanWriteHistory"></a> CanWriteHistory

History is written by the Owner and Co-DMs of a live campaign; everyone who sees the campaign reads it.

```csharp
public bool CanWriteHistory { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanWriteNotes"></a> CanWriteNotes

```csharp
public bool CanWriteNotes { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanWriteSessions"></a> CanWriteSessions

The Owner and Co-DMs of a live campaign: "Start session" starts or continues a session for them.

```csharp
public bool CanWriteSessions { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CreateHeroHref"></a> CreateHeroHref

```csharp
public string CreateHeroHref { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_Edition"></a> Edition

```csharp
public DndVersion Edition { get; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_IsArchived"></a> IsArchived

```csharp
public bool IsArchived { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_IsPublic"></a> IsPublic

```csharp
public bool IsPublic { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_LeaveConfirming"></a> LeaveConfirming

```csharp
public bool LeaveConfirming { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_Members"></a> Members

```csharp
public IReadOnlyList<MemberView> Members { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MemberView](DndMcpAICsharpFun.Features.Campaigns.Members.MemberView.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_Notice"></a> Notice

```csharp
public string? Notice { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_NoticeIsInfo"></a> NoticeIsInfo

True for a success line such as "Invite sent."; the page shows it in the neutral style, not as an error.

```csharp
public bool NoticeIsInfo { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_PublicConfirming"></a> PublicConfirming

```csharp
public bool PublicConfirming { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_PublicNotice"></a> PublicNotice

The line members see while the campaign is public (R11); a public watcher is not a member and sees none.

```csharp
public string? PublicNotice { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_PublicRevision"></a> PublicRevision

Bumped whenever the visibility switch must be redrawn from the model (a cancelled confirm).

```csharp
public int PublicRevision { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_RemoveConfirmId"></a> RemoveConfirmId

```csharp
public long? RemoveConfirmId { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_Role"></a> Role

```csharp
public CampaignRole? Role { get; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_ShowArchivedBanner"></a> ShowArchivedBanner

```csharp
public bool ShowArchivedBanner { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_Tabs"></a> Tabs

```csharp
public string[] Tabs { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_AdminDeleteAsync_System_Nullable_System_DateTime__System_DateTimeOffset_System_Threading_CancellationToken_"></a> AdminDeleteAsync\(DateTime?, DateTimeOffset, CancellationToken\)

True when the campaign was deleted (the page then goes back to the campaign list).

```csharp
public Task<bool> AdminDeleteAsync(DateTime? archivedAt, DateTimeOffset now, CancellationToken ct)
```

#### Parameters

`archivedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_AskAdminDelete_System_Nullable_System_DateTime__System_DateTimeOffset_"></a> AskAdminDelete\(DateTime?, DateTimeOffset\)

```csharp
public void AskAdminDelete(DateTime? archivedAt, DateTimeOffset now)
```

#### Parameters

`archivedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_AskLeave"></a> AskLeave\(\)

```csharp
public void AskLeave()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_AskRemove_System_Int64_"></a> AskRemove\(long\)

```csharp
public void AskRemove(long memberId)
```

#### Parameters

`memberId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_BeginAccessRead"></a> BeginAccessRead\(\)

Take this before reading access again; `TryUpdate` drops the answer when a newer one came first.

```csharp
public long BeginAccessRead()
```

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CanAdminDelete_System_Nullable_System_DateTime__System_DateTimeOffset_"></a> CanAdminDelete\(DateTime?, DateTimeOffset\)

The admin's "Delete archived campaign": only for an admin, on a campaign archived more than a year ago.

```csharp
public bool CanAdminDelete(DateTime? archivedAt, DateTimeOffset now)
```

#### Parameters

`archivedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CancelAdminDelete"></a> CancelAdminDelete\(\)

```csharp
public void CancelAdminDelete()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CancelLeave"></a> CancelLeave\(\)

```csharp
public void CancelLeave()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CancelPublic"></a> CancelPublic\(\)

```csharp
public void CancelPublic()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_CancelRemove"></a> CancelRemove\(\)

```csharp
public void CancelRemove()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_ChangeRoleAsync_System_Int64_DndMcpAICsharpFun_Domain_CampaignRole_System_Threading_CancellationToken_"></a> ChangeRoleAsync\(long, CampaignRole, CancellationToken\)

```csharp
public Task ChangeRoleAsync(long memberId, CampaignRole role, CancellationToken ct)
```

#### Parameters

`memberId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_ClearNotice"></a> ClearNotice\(\)

A new action starts: the last one's line goes.

```csharp
public void ClearNotice()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_ConfirmPublicAsync_System_Threading_CancellationToken_"></a> ConfirmPublicAsync\(CancellationToken\)

```csharp
public Task ConfirmPublicAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_GuardAsync_System_String_System_Func_System_Threading_Tasks_Task__"></a> GuardAsync\(string, Func<Task\>\)

Runs a page action; a failure is logged and becomes the short notice instead of reaching the Blazor error UI.

```csharp
public Task GuardAsync(string action, Func<Task> work)
```

#### Parameters

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

`work` [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_InviteAsync_System_String_DndMcpAICsharpFun_Domain_CampaignRole_System_Threading_CancellationToken_"></a> InviteAsync\(string, CampaignRole, CancellationToken\)

True when the person was invited or their role updated (the page then empties the email field).

```csharp
public Task<bool> InviteAsync(string email, CampaignRole role, CancellationToken ct)
```

#### Parameters

`email` [string](https://learn.microsoft.com/dotnet/api/system.string)

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_KeepEditedNote_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Note__DndMcpAICsharpFun_Domain_Note_"></a> KeepEditedNote\(IReadOnlyList<Note\>, Note?\)

The notes read again, plus the note being edited when it is no longer there (deleted in another tab): the open form
stays, and saving it says the note is gone.

```csharp
public static List<Note> KeepEditedNote(IReadOnlyList<Note> fresh, Note? editing)
```

#### Parameters

`fresh` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Note](DndMcpAICsharpFun.Domain.Note.md)\>

`editing` [Note](DndMcpAICsharpFun.Domain.Note.md)?

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Note](DndMcpAICsharpFun.Domain.Note.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_LeaveAsync_System_Threading_CancellationToken_"></a> LeaveAsync\(CancellationToken\)

True when the member left (the page then goes back to the campaign list).

```csharp
public Task<bool> LeaveAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_LoadMembersAsync_System_Threading_CancellationToken_System_Boolean_"></a> LoadMembersAsync\(CancellationToken, bool\)

Reads the member list. <code class="paramref">quiet</code> is for a live reload: a failure is logged, keeps the old list and
never replaces the page's notice. An older read never overwrites a newer one.

```csharp
public Task LoadMembersAsync(CancellationToken ct, bool quiet = false)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`quiet` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_NoteTime_System_DateTime_System_DateTime_"></a> NoteTime\(DateTime, DateTime\)

When a note was written, and when it was last edited if that was later (to the minute).

```csharp
public static string NoteTime(DateTime written, DateTime changed)
```

#### Parameters

`written` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`changed` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_RemoveAsync_System_Int64_System_Threading_CancellationToken_"></a> RemoveAsync\(long, CancellationToken\)

```csharp
public Task RemoveAsync(long memberId, CancellationToken ct)
```

#### Parameters

`memberId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_ReportFailure"></a> ReportFailure\(\)

A write the repository refused without throwing.

```csharp
public void ReportFailure()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_RoleLabel_DndMcpAICsharpFun_Domain_CampaignRole_"></a> RoleLabel\(CampaignRole\)

```csharp
public static string RoleLabel(CampaignRole role)
```

#### Parameters

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_SetBooksAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> SetBooksAsync\(DndVersion, IReadOnlyList<string\>, CancellationToken\)

True when the owner edit was applied; otherwise the Settings tab shows why (member heroes or Bastions in the way).

```csharp
public Task<bool> SetBooksAsync(DndVersion edition, IReadOnlyList<string> bookKeys, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`bookKeys` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_SetPublicRequestAsync_System_Boolean_System_Threading_CancellationToken_"></a> SetPublicRequestAsync\(bool, CancellationToken\)

Private to public asks first (R11); public to private needs no confirmation.

```csharp
public Task SetPublicRequestAsync(bool wantPublic, CancellationToken ct)
```

#### Parameters

`wantPublic` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_SetUsesBastionsAsync_System_Boolean_System_Threading_CancellationToken_"></a> SetUsesBastionsAsync\(bool, CancellationToken\)

True when the Bastions switch was applied; otherwise the notice says why.

```csharp
public Task<bool> SetUsesBastionsAsync(bool uses, CancellationToken ct)
```

#### Parameters

`uses` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_SetUsesEncumbranceAsync_System_Boolean_System_Threading_CancellationToken_"></a> SetUsesEncumbranceAsync\(bool, CancellationToken\)

True when the variant Encumbrance switch was applied; otherwise the notice says why.

```csharp
public Task<bool> SetUsesEncumbranceAsync(bool uses, CancellationToken ct)
```

#### Parameters

`uses` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_TabHref_System_Int64_System_String_"></a> TabHref\(long, string\)

The campaign page with one tab open, for links from other pages.

```csharp
public static string TabHref(long campaignId, string tab)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`tab` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_TryUpdate_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_System_Int64_"></a> TryUpdate\(CampaignAccessInfo, long\)

Swaps in an access answer read after `BeginAccessRead`; false (nothing changed) when it is stale.

```csharp
public bool TryUpdate(CampaignAccessInfo access, long ticket)
```

#### Parameters

`access` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

`ticket` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailModel_Update_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_"></a> Update\(CampaignAccessInfo\)

Swaps in a freshly read access answer (after the visibility switch, say).

```csharp
public void Update(CampaignAccessInfo access)
```

#### Parameters

`access` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

