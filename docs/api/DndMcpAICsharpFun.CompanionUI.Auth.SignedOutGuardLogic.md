# <a id="DndMcpAICsharpFun_CompanionUI_Auth_SignedOutGuardLogic"></a> Class SignedOutGuardLogic

Namespace: [DndMcpAICsharpFun.CompanionUI.Auth](DndMcpAICsharpFun.CompanionUI.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

The decision behind <code>SignedOutGuard</code>: leave the page when the auth state is no longer authenticated.

```csharp
public static class SignedOutGuardLogic
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SignedOutGuardLogic](DndMcpAICsharpFun.CompanionUI.Auth.SignedOutGuardLogic.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Auth_SignedOutGuardLogic_LoginPath"></a> LoginPath

```csharp
public const string LoginPath = "/login"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Auth_SignedOutGuardLogic_ShouldRedirect_Microsoft_AspNetCore_Components_Authorization_AuthenticationState_"></a> ShouldRedirect\(AuthenticationState\)

```csharp
public static bool ShouldRedirect(AuthenticationState state)
```

#### Parameters

`state` [AuthenticationState](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.authorization.authenticationstate)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

