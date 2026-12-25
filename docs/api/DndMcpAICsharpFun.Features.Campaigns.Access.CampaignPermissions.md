# <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions"></a> Class CampaignPermissions

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Access](DndMcpAICsharpFun.Features.Campaigns.Access.md)  
Assembly: DndMcpAICsharpFun.dll  

The campaign permission matrix written as code, one answer per role x table x action. It mirrors the
row-level security policies and is checked against the live database by <code>RlsPolicyMatrixTests</code>. Admin reads every
campaign (never a private note) and writes nothing; an archived campaign allows no write except a member leaving.
The `Members` Create/Change/Remove rules describe the SECURITY DEFINER functions
(invite, respond, release, change role); direct writes to <code>CampaignMembers</code> are refused. They are tested in
<code>CampaignMemberServiceTests</code>, not in the matrix.

```csharp
public static class CampaignPermissions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignPermissions](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignPermissions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_Allows_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignTable_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAction_DndMcpAICsharpFun_Features_Campaigns_Access_RowOwner_System_Boolean_"></a> Allows\(CampaignViewer, CampaignTable, CampaignAction, RowOwner, bool\)

```csharp
public static bool Allows(CampaignViewer v, CampaignTable t, CampaignAction a, RowOwner row, bool archived)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`t` [CampaignTable](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignTable.md)

`a` [CampaignAction](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAction.md)

`row` [RowOwner](DndMcpAICsharpFun.Features.Campaigns.Access.RowOwner.md)

`archived` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanAddLogEntry_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_DndMcpAICsharpFun_Domain_CampaignLogKind_System_Boolean_DndMcpAICsharpFun_Features_Campaigns_Access_RowOwner_System_Boolean_"></a> CanAddLogEntry\(CampaignViewer, CampaignLogKind, bool, RowOwner, bool\)

An entry is always inserted as oneself; a Player adds only a non-hidden Roll or Rest.

```csharp
public static bool CanAddLogEntry(CampaignViewer v, CampaignLogKind kind, bool hidden, RowOwner author, bool archived)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`kind` [CampaignLogKind](DndMcpAICsharpFun.Domain.CampaignLogKind.md)

`hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`author` [RowOwner](DndMcpAICsharpFun.Features.Campaigns.Access.RowOwner.md)

`archived` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanChangeLogEntry_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_System_Boolean_"></a> CanChangeLogEntry\(CampaignViewer, bool\)

Reveal and delete are for Owner and Co-DM of a live campaign.

```csharp
public static bool CanChangeLogEntry(CampaignViewer v, bool archived)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`archived` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanReadHistory_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_"></a> CanReadHistory\(CampaignViewer\)

History is readable by every member, public watchers included, and by admin.

```csharp
public static bool CanReadHistory(CampaignViewer v)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanReadLogEntry_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_System_Boolean_System_Boolean_"></a> CanReadLogEntry\(CampaignViewer, bool, bool\)

Hidden entries are readable only by Owner, Co-DM and admin, and one that names a hero also by that hero's owner while
they are in the campaign. Every other role, Viewer members and public watchers included, reads the non-hidden
entries: the owner's ruling, kept on purpose.

```csharp
public static bool CanReadLogEntry(CampaignViewer v, bool hidden, bool forOwnHero = false)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`forOwnHero` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanReadMap_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_System_Boolean_"></a> CanReadMap\(CampaignViewer, bool\)

Owner and Co-DM read every map; everyone else who can see the campaign, admins included, only shown ones.

```csharp
public static bool CanReadMap(CampaignViewer v, bool shown)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`shown` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanReadNote_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_DndMcpAICsharpFun_Features_Campaigns_Access_RowOwner_"></a> CanReadNote\(CampaignViewer, RowOwner\)

A note is private to its writer: only the author reads it, and only while Owner, Co-DM or Player. Admins read none.

```csharp
public static bool CanReadNote(CampaignViewer v, RowOwner author)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`author` [RowOwner](DndMcpAICsharpFun.Features.Campaigns.Access.RowOwner.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanReadSessionEncounters_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_"></a> CanReadSessionEncounters\(CampaignViewer\)

The encounters of a session are for the Owner and Co-DMs, as the campaign's encounter list is.

```csharp
public static bool CanReadSessionEncounters(CampaignViewer v)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanReadSessions_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_"></a> CanReadSessions\(CampaignViewer\)

Sessions are read like history: every member, public watchers included, and admin.

```csharp
public static bool CanReadSessions(CampaignViewer v)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanWriteHistory_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_System_Boolean_"></a> CanWriteHistory\(CampaignViewer, bool\)

History is written (added, edited, deleted) by Owner and Co-DM of a live campaign.

```csharp
public static bool CanWriteHistory(CampaignViewer v, bool archived)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`archived` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanWriteMaps_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_System_Boolean_"></a> CanWriteMaps\(CampaignViewer, bool\)

A campaign's maps are written (linked from the writer's own library, switched, taken out) by Owner and Co-DM of a
live campaign. The library itself belongs to one user and knows no campaign roles.

```csharp
public static bool CanWriteMaps(CampaignViewer v, bool archived)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`archived` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanWriteNote_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_DndMcpAICsharpFun_Features_Campaigns_Access_RowOwner_System_Boolean_"></a> CanWriteNote\(CampaignViewer, RowOwner, bool\)

Notes are written only by their author, who must be Owner, Co-DM or Player, in a live campaign.

```csharp
public static bool CanWriteNote(CampaignViewer v, RowOwner author, bool archived)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`author` [RowOwner](DndMcpAICsharpFun.Features.Campaigns.Access.RowOwner.md)

`archived` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanWriteSessionEncounters_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_System_Boolean_"></a> CanWriteSessionEncounters\(CampaignViewer, bool\)

Encounters are linked and unlinked by Owner and Co-DM of a live campaign.

```csharp
public static bool CanWriteSessionEncounters(CampaignViewer v, bool archived)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`archived` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_CanWriteSessions_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_System_Boolean_"></a> CanWriteSessions\(CampaignViewer, bool\)

Sessions are run, renamed, added and deleted by Owner and Co-DM of a live campaign.

```csharp
public static bool CanWriteSessions(CampaignViewer v, bool archived)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

`archived` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignPermissions_SeesSecrets_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_System_Boolean_"></a> SeesSecrets\(CampaignViewer?, bool\)

Who sees a hero's secret items: its owner, the Owner, the Co-DMs and an admin.

```csharp
public static bool SeesSecrets(CampaignViewer? v, bool ownHero)
```

#### Parameters

`v` [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)?

`ownHero` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

