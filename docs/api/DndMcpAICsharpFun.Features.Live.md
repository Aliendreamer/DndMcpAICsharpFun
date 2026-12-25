# <a id="DndMcpAICsharpFun_Features_Live"></a> Namespace DndMcpAICsharpFun.Features.Live

### Classes

 [CampaignAccessCheck](DndMcpAICsharpFun.Features.Live.CampaignAccessCheck.md)

The campaign access gate, run as the connection's user so row-level security answers for that user.

 [CampaignChangedMessage](DndMcpAICsharpFun.Features.Live.CampaignChangedMessage.md)

With <code class="paramref">ForUserId</code> it goes to that user's pages of the campaign only, else to everyone there.

 [CampaignPresence](DndMcpAICsharpFun.Features.Live.CampaignPresence.md)

Who has a page of a campaign open. All that is kept is who the pages were told about, checked against the open
connections at each step, so that a reload does not turn a dot grey and a second tab says nothing new. A "View as"
connection is never online. Nothing is saved and nothing here touches the database.

 [InvitesChangedMessage](DndMcpAICsharpFun.Features.Live.InvitesChangedMessage.md)

 [LiveAnnouncer](DndMcpAICsharpFun.Features.Live.LiveAnnouncer.md)

Writes to an unbounded queue that `LiveWorker` reads in order. No caller identity flows into the worker,
so a save by one user never runs a reload as that user.

 [LiveConnection](DndMcpAICsharpFun.Features.Live.LiveConnection.md)

One open hub connection: who it is, which campaigns it joined, and how to close it.

 [LiveConnections](DndMcpAICsharpFun.Features.Live.LiveConnections.md)

The open connections and their joined campaigns. The hub registers before it checks access.

 [LiveHub](DndMcpAICsharpFun.Features.Live.LiveHub.md)

Tells open pages that a campaign changed. It offers no way to change data: only join and leave. Calls run as the
connection's user through `LiveHubFilter`.

 [LiveHubFilter](DndMcpAICsharpFun.Features.Live.LiveHubFilter.md)

A long connection does not pass `DbSessionMiddleware` for each call, so every hub call runs as the
connection's own user here, and row-level security answers for that user.

 [LiveHubGuardMiddleware](DndMcpAICsharpFun.Features.Live.LiveHubGuardMiddleware.md)

Guards <code>/hubs</code>: 401 when not signed in, and 403 when the <code>Origin</code> is not the app's own address
(the cookie is SameSite=Lax; this closes cross-site connections as well).

 [LiveMessage](DndMcpAICsharpFun.Features.Live.LiveMessage.md)

One queued announcement. Ids and the kind of change only.

 [LiveServiceCollectionExtensions](DndMcpAICsharpFun.Features.Live.LiveServiceCollectionExtensions.md)

 [LiveWorker](DndMcpAICsharpFun.Features.Live.LiveWorker.md)

Delivers the queued announcements in order, takes connections out of a campaign that their user can no longer see
(failing closed when the check itself fails), and closes connections of disabled or deleted users.
A failure in one message or one connection never stops the loops.

### Interfaces

 [ILiveAccessCheck](DndMcpAICsharpFun.Features.Live.ILiveAccessCheck.md)

"May this user see this campaign right now?", asked for the connection's own user. Throws when it cannot tell.

 [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)

Tells open pages that something changed. Call it after the save has committed. It never throws and never waits:
the message is queued and a background worker delivers it.

### Enums

 [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)

Which part of a campaign changed. The hub message carries this name and ids, never saved content.

