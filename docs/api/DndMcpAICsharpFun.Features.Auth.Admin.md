# <a id="DndMcpAICsharpFun_Features_Auth_Admin"></a> Namespace DndMcpAICsharpFun.Features.Auth.Admin

### Classes

 [AdminRoleMembers](DndMcpAICsharpFun.Features.Auth.Admin.AdminRoleMembers.md)

Who has the realm role <code>dnd-admin</code>, as Keycloak says, cached for a minute: the Users tab and the sign-in checks
share the one entry. A role change made in the app calls `EvictAsync`.

 [KeycloakAdminClient](DndMcpAICsharpFun.Features.Auth.Admin.KeycloakAdminClient.md)

Small client over Keycloak's admin REST API, authenticated with a client-credentials token of the
<code>dnd-web</code> service account (cached until 30 s before it expires).

 [KeycloakAdminException](DndMcpAICsharpFun.Features.Auth.Admin.KeycloakAdminException.md)

A Keycloak admin call failed; the message is readable enough for a UI toast.

 [KeycloakConflictException](DndMcpAICsharpFun.Features.Auth.Admin.KeycloakConflictException.md)

Keycloak answered 409: the username or email already exists.

 [UserAccountView](DndMcpAICsharpFun.Features.Auth.Admin.UserAccountView.md)

One row of the Admin Users tab.

 [UserAccountViewPage](DndMcpAICsharpFun.Features.Auth.Admin.UserAccountViewPage.md)

One page of the Users tab: its rows, the total matching the filters, and the 1-based page shown.

 [UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)

What an administration action did; `Message` is readable enough for a toast.

 [UserAdminService](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminService.md)

Orchestrates account administration across Keycloak (account store), the local Users table and the status cache.
Revoking actions (disable, delete) block locally first and then update Keycloak; enable and restore update
Keycloak first and leave the local row unchanged if it fails. Every change first re-checks that the acting admin
is still Active.

 [UserCampaignLookup](DndMcpAICsharpFun.Features.Auth.Admin.UserCampaignLookup.md)

Lists the campaigns a user is a member of (any status), so open pages can be told when an account is deleted or restored.
Administration has no signed-in user inside those campaigns, so the read runs in system mode (named and logged).

 [UserPurgeService](DndMcpAICsharpFun.Features.Auth.Admin.UserPurgeService.md)

Removes everything a soft-deleted user owns, and their Keycloak account. The database part is one
row-locked transaction under the retrying execution strategy. Keycloak is deleted first, inside that
transaction; any failure rolls the local deletes back and the account is retried on the next daily pass.

 [UserPurgeWorker](DndMcpAICsharpFun.Features.Auth.Admin.UserPurgeWorker.md)

Daily job: purges every soft-deleted user whose purge date has passed. One failure never stops the rest.

### Interfaces

 [IKeycloakAdminClient](DndMcpAICsharpFun.Features.Auth.Admin.IKeycloakAdminClient.md)

Keycloak admin REST calls made with the <code>dnd-web</code> service account.

### Enums

 [UserAdminOutcome](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminOutcome.md)

