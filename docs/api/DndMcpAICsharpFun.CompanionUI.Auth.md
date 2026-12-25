# <a id="DndMcpAICsharpFun_CompanionUI_Auth"></a> Namespace DndMcpAICsharpFun.CompanionUI.Auth

### Classes

 [SignedOutGuard](DndMcpAICsharpFun.CompanionUI.Auth.SignedOutGuard.md)

 [SignedOutGuardLogic](DndMcpAICsharpFun.CompanionUI.Auth.SignedOutGuardLogic.md)

The decision behind <code>SignedOutGuard</code>: leave the page when the auth state is no longer authenticated.

 [UserStatusRevalidatingStateProvider](DndMcpAICsharpFun.CompanionUI.Auth.UserStatusRevalidatingStateProvider.md)

Re-checks every minute that an open circuit's user is still Active and still has the admin role it signed in with; a
Disabled or Deleted user's circuit, or a former admin's, is signed out.

