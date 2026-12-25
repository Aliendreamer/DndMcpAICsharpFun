# <a id="DndMcpAICsharpFun_Features_Campaigns_Access"></a> Namespace DndMcpAICsharpFun.Features.Campaigns.Access

### Classes

 [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

The gate pages, repositories, chat and MCP ask "what may this user do in this campaign?". The role is read on every
call (no cache), so a removed member loses access at once.

 [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

What one user may do in one campaign, answered by `CampaignPermissions` so the app and the database agree.

 [CampaignPermissions](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignPermissions.md)

The campaign permission matrix written as code, one answer per role x table x action. It mirrors the
row-level security policies and is checked against the live database by <code>RlsPolicyMatrixTests</code>. Admin reads every
campaign (never a private note) and writes nothing; an archived campaign allows no write except a member leaving.
The `Members` Create/Change/Remove rules describe the SECURITY DEFINER functions
(invite, respond, release, change role); direct writes to <code>CampaignMembers</code> are refused. They are tested in
<code>CampaignMemberServiceTests</code>, not in the matrix.

 [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

Who is asking: a campaign role (`Viewer` also stands for a public watcher; <code>null</code> for a
non-member of a private campaign) and whether the account holds the admin role.

### Enums

 [CampaignAction](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAction.md)

 [CampaignTable](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignTable.md)

 [RowOwner](DndMcpAICsharpFun.Features.Campaigns.Access.RowOwner.md)

Whose row is acted on, relative to the viewer.

