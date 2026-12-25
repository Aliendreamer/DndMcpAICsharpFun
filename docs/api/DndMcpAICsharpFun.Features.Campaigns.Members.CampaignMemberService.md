# <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService"></a> Class CampaignMemberService

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Members](DndMcpAICsharpFun.Features.Campaigns.Members.md)  
Assembly: DndMcpAICsharpFun.dll  

Invites, answers, leaving, removal and role changes. Each change is one SECURITY DEFINER database function that checks
the caller itself (and returns a leaving member's heroes and Bastions), so no row of another member is edited directly.

```csharp
public sealed class CampaignMemberService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignMemberService](DndMcpAICsharpFun.Features.Campaigns.Members.CampaignMemberService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> CampaignMemberService\(IDbContextFactory<AppDbContext\>, CampaignAccess, ILiveAnnouncer?\)

Invites, answers, leaving, removal and role changes. Each change is one SECURITY DEFINER database function that checks
the caller itself (and returns a leaving member's heroes and Bastions), so no row of another member is edited directly.

```csharp
public CampaignMemberService(IDbContextFactory<AppDbContext> dbf, CampaignAccess access, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_FormerMemberLabel"></a> FormerMemberLabel

The name shown for a member whose account was purged.

```csharp
public const string FormerMemberLabel = "former member"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_ChangeRoleAsync_System_Int64_System_Int64_System_Int64_DndMcpAICsharpFun_Domain_CampaignRole_System_Threading_CancellationToken_"></a> ChangeRoleAsync\(long, long, long, CampaignRole, CancellationToken\)

Owner only, never to Owner. A change to Viewer returns the member's heroes and Bastions first.

```csharp
public Task<bool> ChangeRoleAsync(long campaignId, long ownerId, long memberId, CampaignRole role, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`memberId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_Describe_DndMcpAICsharpFun_Features_Campaigns_Members_InviteResult_"></a> Describe\(InviteResult\)

The line to show the Owner for an invite result.

```csharp
public static string Describe(InviteResult result)
```

#### Parameters

`result` [InviteResult](DndMcpAICsharpFun.Features.Campaigns.Members.InviteResult.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_InviteAsync_System_Int64_System_Int64_System_String_DndMcpAICsharpFun_Domain_CampaignRole_System_Threading_CancellationToken_"></a> InviteAsync\(long, long, string, CampaignRole, CancellationToken\)

Owner only, 20 attempts per rolling hour (misses count). The email is matched exactly (trimmed, any case) against active accounts; every miss reads alike.

```csharp
public Task<InviteResult> InviteAsync(long campaignId, long ownerId, string email, CampaignRole role, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`email` [string](https://learn.microsoft.com/dotnet/api/system.string)

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[InviteResult](DndMcpAICsharpFun.Features.Campaigns.Members.InviteResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_LeaveAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> LeaveAsync\(long, long, CancellationToken\)

A member leaves. The Owner cannot. In an archived campaign the frozen hero stays inside.

```csharp
public Task<bool> LeaveAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_ListAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ListAsync\(long, long, CancellationToken\)

What the caller's row-level policy lets them read: every row for Owner, Co-DM and admin, only their own row for a
Player. Soft-deleted users are hidden; usernames are the current ones.

```csharp
public Task<IReadOnlyList<MemberView>> ListAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MemberView](DndMcpAICsharpFun.Features.Campaigns.Members.MemberView.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_PendingAsync_System_Int64_System_Threading_CancellationToken_"></a> PendingAsync\(long, CancellationToken\)

The caller's own pending invites (campaign, owner and role come from a definer function).

```csharp
public Task<IReadOnlyList<PendingInvite>> PendingAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PendingInvite](DndMcpAICsharpFun.Features.Campaigns.Members.PendingInvite.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_PlayerNamesAsync_System_Int64_System_Threading_CancellationToken_"></a> PlayerNamesAsync\(long, CancellationToken\)

The usernames of who plays in the campaign (Owner, Co-DMs, Players) by user id, for the hero cards. The database
function gives them to members and admins only: a watcher of a public campaign gets none.

```csharp
public Task<IReadOnlyDictionary<long, string>> PlayerNamesAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_RemoveAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> RemoveAsync\(long, long, long, CancellationToken\)

Owner only; also revokes a pending invite.

```csharp
public Task<bool> RemoveAsync(long campaignId, long ownerId, long memberId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`memberId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_RespondAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> RespondAsync\(long, long, bool, CancellationToken\)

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

