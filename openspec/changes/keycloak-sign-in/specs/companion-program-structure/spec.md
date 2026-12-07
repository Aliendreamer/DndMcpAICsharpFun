## MODIFIED Requirements

### Requirement: Companion Program.cs delegates authentication registration to an extension method
The system SHALL provide an extension method `AddDndAuthentication` on `IServiceCollection` in `Extensions/AuthExtensions.cs` that registers cookie authentication (default scheme, `/login` and `/logout` paths), OpenID Connect against the configured Keycloak realm, JWT bearer validation for `/mcp`, the MCP SDK's protected-resource scheme, and authorization services.

#### Scenario: Authentication is registered via extension method

- **WHEN** `services.AddDndAuthentication()` is called
- **THEN** cookie authentication with `LoginPath = "/login"` and `LogoutPath = "/logout"`, the OpenID Connect and JWT bearer schemes, and authorization services are registered in the DI container
