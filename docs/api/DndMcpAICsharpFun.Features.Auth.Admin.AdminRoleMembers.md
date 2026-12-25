# <a id="DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers"></a> Class AdminRoleMembers

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Who has the realm role <code>dnd-admin</code>, as Keycloak says, cached for a minute: the Users tab and the sign-in checks
share the one entry. A role change made in the app calls `EvictAsync`.

```csharp
public sealed class AdminRoleMembers
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AdminRoleMembers](DndMcpAICsharpFun.Features.Auth.Admin.AdminRoleMembers.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers__ctor_DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_ZiggyCreatures_Caching_Fusion_IFusionCache_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers__"></a> AdminRoleMembers\(IKeycloakAdminClient, IFusionCache, TimeProvider, ILogger<AdminRoleMembers\>\)

Who has the realm role <code>dnd-admin</code>, as Keycloak says, cached for a minute: the Users tab and the sign-in checks
share the one entry. A role change made in the app calls `EvictAsync`.

```csharp
public AdminRoleMembers(IKeycloakAdminClient keycloak, IFusionCache cache, TimeProvider time, ILogger<AdminRoleMembers> logger)
```

#### Parameters

`keycloak` [IKeycloakAdminClient](DndMcpAICsharpFun.Features.Auth.Admin.IKeycloakAdminClient.md)

`cache` IFusionCache

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[AdminRoleMembers](DndMcpAICsharpFun.Features.Auth.Admin.AdminRoleMembers.md)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_CacheName"></a> CacheName

```csharp
public const string CacheName = "user-admin"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_RetryAfter"></a> RetryAfter

How long the sign-in checks leave Keycloak alone after it could not be asked.

```csharp
public static readonly TimeSpan RetryAfter
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_EvictAsync"></a> EvictAsync\(\)

```csharp
public Task EvictAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_ListAsync_System_Threading_CancellationToken_"></a> ListAsync\(CancellationToken\)

The Keycloak subjects of the admins. Throws when Keycloak cannot be asked.

```csharp
public Task<IReadOnlySet<string>> ListAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_MayStillBeAdminAsync_System_String_System_Threading_CancellationToken_"></a> MayStillBeAdminAsync\(string, CancellationToken\)

Whether Keycloak says the subject is an admin. When it cannot be asked its last answer counts, so an outage neither
signs the admins out nor lets someone back in who had lost the role. Before the first answer it is true.

```csharp
public Task<bool> MayStillBeAdminAsync(string subject, CancellationToken ct)
```

#### Parameters

`subject` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_Remember_System_String_System_Boolean_"></a> Remember\(string, bool\)

A role change the app made itself: it counts at once, also when Keycloak goes down before the next read.

```csharp
public void Remember(string subject, bool isAdmin)
```

#### Parameters

`subject` [string](https://learn.microsoft.com/dotnet/api/system.string)

`isAdmin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

