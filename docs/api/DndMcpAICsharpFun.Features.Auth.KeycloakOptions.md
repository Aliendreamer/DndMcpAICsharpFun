# <a id="DndMcpAICsharpFun_Features_Auth_KeycloakOptions"></a> Class KeycloakOptions

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

Keycloak (realm <code>Dnd</code>) settings, bound from the <code>Keycloak</code> section. An empty
`ClientSecret` fails startup.

```csharp
public sealed class KeycloakOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[KeycloakOptions](DndMcpAICsharpFun.Features.Auth.KeycloakOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakOptions_SectionName"></a> SectionName

```csharp
public const string SectionName = "Keycloak"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakOptions_AppBaseUrl"></a> AppBaseUrl

Address Keycloak's "account updated" page links back to after the set-password email (must be a valid redirect URI of the client).

```csharp
public string AppBaseUrl { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakOptions_Authority"></a> Authority

Public realm URL: the token issuer and the address browsers are sent to.

```csharp
public string Authority { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakOptions_BackchannelUrl"></a> BackchannelUrl

Internal Keycloak origin (e.g. <code>http://keycloak.pcc.localhost</code>) the app uses for its own server-to-server
calls when the public `Authority` is not reachable from the app. Unset means no rewrite.

```csharp
public string? BackchannelUrl { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakOptions_ClientId"></a> ClientId

```csharp
public string ClientId { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakOptions_ClientSecret"></a> ClientSecret

```csharp
[Required(AllowEmptyStrings = false, ErrorMessage = "Keycloak:ClientSecret must be configured in Config/appsettings.{environment}.json.")]
public string ClientSecret { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakOptions_McpAudience"></a> McpAudience

```csharp
public string McpAudience { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakOptions_RequireHttpsMetadata"></a> RequireHttpsMetadata

```csharp
public bool RequireHttpsMetadata { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

