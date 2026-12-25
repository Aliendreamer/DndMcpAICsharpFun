# <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminOutcome"></a> Enum UserAdminOutcome

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public enum UserAdminOutcome
```

## Fields

`BlockedKeycloakNotUpdated = 6` 

The local block is in place but Keycloak could not be updated; repeating the same disable or delete redoes only the Keycloak calls (status and purge date stay as they are).



`Conflict = 3` 

`Created = 1` 

`CreatedEmailFailed = 2` 

`Failed = 5` 

`Ok = 0` 

`Refused = 4` 

