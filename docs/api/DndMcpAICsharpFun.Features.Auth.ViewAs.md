# <a id="DndMcpAICsharpFun_Features_Auth_ViewAs"></a> Namespace DndMcpAICsharpFun.Features.Auth.ViewAs

### Classes

 [ViewAsEndpoints](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsEndpoints.md)

The HTTP endpoints that start and exit a look-only view.

 [ViewAsLimits](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsLimits.md)

Constants of the look-only "view as user" feature.

 [ViewAsListItem](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsListItem.md)

One row of the admin's recent-views list. An open view past the limit is shown as ended by the time limit.

 [ViewAsRepository](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.md)

The records of look-only views, and the viewed user's one-line notice about them.

 [ViewInfo](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewInfo.md)

Who and which record a look-only view belongs to, read from the viewing cookie.

 [ViewingPrincipal](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewingPrincipal.md)

The cookie principal of a look-only view: the target user's id, name and Keycloak subject, no roles, and the
<code>view_by</code>, <code>view_id</code> and <code>view_until</code> claims that mark it.

### Enums

 [ViewCheck](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewCheck.md)

The answer of `CheckAsync`: whether a view may go on.

