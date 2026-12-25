# <a id="DndMcpAICsharpFun_Features_Auth"></a> Namespace DndMcpAICsharpFun.Features.Auth

### Namespaces

 [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)

 [DndMcpAICsharpFun.Features.Auth.ViewAs](DndMcpAICsharpFun.Features.Auth.ViewAs.md)

### Classes

 [AccountInactiveException](DndMcpAICsharpFun.Features.Auth.AccountInactiveException.md)

A sign-in was refused because the local account is Disabled or Deleted.

 [AuthPolicies](DndMcpAICsharpFun.Features.Auth.AuthPolicies.md)

 [FailedKeyBudget](DndMcpAICsharpFun.Features.Auth.FailedKeyBudget.md)

How many wrong keys one address may send in a minute. An attempt is reserved before the key is looked at, so
parallel guesses cannot pass the limit, and given back when the key is right, so good requests cost nothing.
Keyed on the connection's address only, never on a header. One instance per guarded surface.

 [KeycloakBackchannelHandler](DndMcpAICsharpFun.Features.Auth.KeycloakBackchannelHandler.md)

Sends the app's server-to-server Keycloak calls (discovery, JWKS, token) to the internal
<code>Keycloak:BackchannelUrl</code> while Keycloak advertises its public origin. A request whose scheme, host and port
equal the public origin is re-addressed to the backchannel origin (path and query kept, Host header set to the
backchannel authority); every other request passes through untouched.

 [KeycloakDiscoveryCheck](DndMcpAICsharpFun.Features.Auth.KeycloakDiscoveryCheck.md)

On startup, asks the Keycloak realm for its discovery document and logs one warning when it cannot be reached.
The app still starts (the realm may come up later); it never throws and waits at most `Timeout`.

 [KeycloakOptions](DndMcpAICsharpFun.Features.Auth.KeycloakOptions.md)

Keycloak (realm <code>Dnd</code>) settings, bound from the <code>Keycloak</code> section. An empty
`ClientSecret` fails startup.

 [KeycloakSignIn](DndMcpAICsharpFun.Features.Auth.KeycloakSignIn.md)

Turns a validated Keycloak principal into the local cookie principal (local user id + role claims).

 [PasswordChange](DndMcpAICsharpFun.Features.Auth.PasswordChange.md)

"Change password" through Keycloak: the app sends the user to the realm's own update-password page with
<code>kc_action=UPDATE_PASSWORD</code>. The app never sees a password.

 [UpsertResult](DndMcpAICsharpFun.Features.Auth.UpsertResult.md)

Outcome of a sign-in upsert: the local id and the account's current status (never changed by the upsert).

 [UserAccountPage](DndMcpAICsharpFun.Features.Auth.UserAccountPage.md)

 [UserListQuery](DndMcpAICsharpFun.Features.Auth.UserListQuery.md)

One page of the Users list. <code class="paramref">Search</code> is a case-insensitive "contains" on username or email;
<code class="paramref">OnlySubjects</code> (when set) keeps only accounts whose Keycloak subject is in the set.

 [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

 [UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

Answers "is user N active?" for the per-request checks (cookie, circuits, MCP) over a one-minute cache.
A missing user counts as not active. Status changes made through this process call `Evict`.

### Enums

 [UserStatusFilter](DndMcpAICsharpFun.Features.Auth.UserStatusFilter.md)

Which accounts the Users tab lists. `ActiveAndDisabled` (the default) hides soft-deleted ones.

