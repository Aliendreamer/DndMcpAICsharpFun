# <a id="DndMcpAICsharpFun_CompanionUI_Auth_UserStatusRevalidatingStateProvider"></a> Class UserStatusRevalidatingStateProvider

Namespace: [DndMcpAICsharpFun.CompanionUI.Auth](DndMcpAICsharpFun.CompanionUI.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

Re-checks every minute that an open circuit's user is still Active and still has the admin role it signed in with; a
Disabled or Deleted user's circuit, or a former admin's, is signed out.

```csharp
public class UserStatusRevalidatingStateProvider : RevalidatingServerAuthenticationStateProvider, IHostEnvironmentAuthenticationStateProvider, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AuthenticationStateProvider](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.authorization.authenticationstateprovider) ← 
ServerAuthenticationStateProvider ← 
[RevalidatingServerAuthenticationStateProvider](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.revalidatingserverauthenticationstateprovider) ← 
[UserStatusRevalidatingStateProvider](DndMcpAICsharpFun.CompanionUI.Auth.UserStatusRevalidatingStateProvider.md)

#### Implements

[IHostEnvironmentAuthenticationStateProvider](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.authorization.ihostenvironmentauthenticationstateprovider), 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

[RevalidatingServerAuthenticationStateProvider.ValidateAuthenticationStateAsync\(AuthenticationState, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.revalidatingserverauthenticationstateprovider.validateauthenticationstateasync), 
[RevalidatingServerAuthenticationStateProvider.Dispose\(bool\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.revalidatingserverauthenticationstateprovider.dispose), 
[RevalidatingServerAuthenticationStateProvider.RevalidationInterval](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.revalidatingserverauthenticationstateprovider.revalidationinterval), 
ServerAuthenticationStateProvider.GetAuthenticationStateAsync\(\), 
ServerAuthenticationStateProvider.SetAuthenticationState\(Task<AuthenticationState\>\), 
[AuthenticationStateProvider.GetAuthenticationStateAsync\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.authorization.authenticationstateprovider.getauthenticationstateasync), 
[AuthenticationStateProvider.NotifyAuthenticationStateChanged\(Task<AuthenticationState\>\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.authorization.authenticationstateprovider.notifyauthenticationstatechanged), 
[AuthenticationStateProvider.AuthenticationStateChanged](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.authorization.authenticationstateprovider.authenticationstatechanged), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Auth_UserStatusRevalidatingStateProvider__ctor_Microsoft_Extensions_Logging_ILoggerFactory_DndMcpAICsharpFun_Features_Auth_UserStatusCache_DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_DndMcpAICsharpFun_Features_Auth_UserRepository_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_System_TimeProvider_"></a> UserStatusRevalidatingStateProvider\(ILoggerFactory, UserStatusCache, AdminRoleMembers, UserRepository, ViewAsRepository, TimeProvider\)

Re-checks every minute that an open circuit's user is still Active and still has the admin role it signed in with; a
Disabled or Deleted user's circuit, or a former admin's, is signed out.

```csharp
public UserStatusRevalidatingStateProvider(ILoggerFactory loggerFactory, UserStatusCache status, AdminRoleMembers admins, UserRepository users, ViewAsRepository views, TimeProvider clock)
```

#### Parameters

`loggerFactory` [ILoggerFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerfactory)

`status` [UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

`admins` [AdminRoleMembers](DndMcpAICsharpFun.Features.Auth.Admin.AdminRoleMembers.md)

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

`views` [ViewAsRepository](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.md)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Auth_UserStatusRevalidatingStateProvider_Interval"></a> Interval

```csharp
public static readonly TimeSpan Interval
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Auth_UserStatusRevalidatingStateProvider_RevalidationInterval"></a> RevalidationInterval

Gets the interval between revalidation attempts.

```csharp
protected override TimeSpan RevalidationInterval { get; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Auth_UserStatusRevalidatingStateProvider_ValidateAuthenticationStateAsync_Microsoft_AspNetCore_Components_Authorization_AuthenticationState_System_Threading_CancellationToken_"></a> ValidateAuthenticationStateAsync\(AuthenticationState, CancellationToken\)

Determines whether the authentication state is still valid.

```csharp
protected override Task<bool> ValidateAuthenticationStateAsync(AuthenticationState authenticationState, CancellationToken cancellationToken)
```

#### Parameters

`authenticationState` [AuthenticationState](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.authorization.authenticationstate)

The current `AuthenticationState`.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

A `CancellationToken` to observe while performing the operation.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

A `Task` that resolves as true if the <code class="paramref">authenticationState</code> is still valid, or false if it is not.

