# companion-program-structure Specification

## Purpose
The composition root stays short: each group of services is registered by its own extension method.

## Requirements

### Requirement: Program.cs delegates configuration loading to an extension method
The system SHALL provide an extension method `AddDndConfiguration` on `WebApplicationBuilder` in `Extensions/ConfigurationExtensions.cs` that loads `Config/appsettings.json`, the environment-specific overlay, and environment variables, so `Program.cs` makes a single call instead of three chained `AddJsonFile`/`AddEnvironmentVariables` calls.

#### Scenario: Configuration sources are loaded via extension method

- **WHEN** `builder.AddDndConfiguration()` is called
- **THEN** `Config/appsettings.json`, `Config/appsettings.<env>.json`, and environment variables are added to the configuration pipeline

### Requirement: Program.cs delegates database service registration to an extension method
The system SHALL provide an extension method `AddDatabase` on `IServiceCollection` in `Extensions/DatabaseExtensions.cs` that binds the `Postgres` options and registers the repositories, among them `UserRepository`, `CampaignRepository` and `HeroRepository`, and `ChatRateLimiter`.

#### Scenario: Database services are registered via extension method

- **WHEN** `services.AddDatabase(configuration)` is called
- **THEN** `UserRepository`, `CampaignRepository`, `HeroRepository`, and `ChatRateLimiter` are registered in the DI container as singletons

### Requirement: Program.cs delegates chat service registration to an extension method
The system SHALL provide an extension method `AddDndChat` on `IServiceCollection` in `Extensions/ChatExtensions.cs` that registers `IHttpContextAccessor`, `McpToolsProvider`, a transient `IChatClient` for the configured chat provider, and scoped `DndChatService`.

#### Scenario: Chat services are registered via extension method

- **WHEN** `services.AddDndChat(configuration)` is called
- **THEN** `IHttpContextAccessor`, `McpToolsProvider`, `IChatClient`, and `DndChatService` are registered in the DI container

### Requirement: Program.cs delegates authentication registration to an extension method
The system SHALL provide an extension method `AddDndAuthentication` on `IServiceCollection` in `Extensions/AuthExtensions.cs` that registers cookie authentication (default scheme, `/login` and `/logout` paths), OpenID Connect against the configured Keycloak realm, JWT bearer validation for `/mcp`, the MCP SDK's protected-resource scheme, and authorization services.

#### Scenario: Authentication is registered via extension method

- **WHEN** `services.AddDndAuthentication(configuration)` is called
- **THEN** cookie authentication with `LoginPath = "/login"` and `LogoutPath = "/logout"`, the OpenID Connect and JWT bearer schemes, and authorization services are registered in the DI container

### Requirement: Program.cs delegates rate limiting registration to an extension method
The system SHALL provide an extension method `AddDndRateLimiting` on `IServiceCollection` in `Extensions/RateLimitExtensions.cs` that registers the named rate limit policies (`global`, `bookPages`, `mapImages`, `retrieval`, `adminMcp`), partitioned per caller, using settings from configuration.

#### Scenario: Rate limiting is registered via extension method

- **WHEN** `services.AddDndRateLimiting(configuration)` is called
- **THEN** the `global` policy is a sliding one-minute window per caller with the permit limit from `RateLimit:RequestsPerMinute`

### Requirement: Program.cs delegates Blazor/Razor registration to an extension method
The system SHALL provide an extension method `AddDndBlazor` on `IServiceCollection` in `Extensions/BlazorExtensions.cs` that calls `AddRazorComponents().AddInteractiveServerComponents()`.

#### Scenario: Blazor is registered via extension method

- **WHEN** `services.AddDndBlazor()` is called
- **THEN** Razor components with interactive server render mode are registered in the DI container

### Requirement: Program.cs delegates database initialisation to an extension method
The system SHALL provide an extension method `InitializeDatabaseAsync` on `WebApplication` in `Extensions/AppExtensions.cs` that seeds the `eval` service user if absent.

#### Scenario: Database is initialised via extension method

- **WHEN** `await app.InitializeDatabaseAsync()` is called on the built application
- **THEN** the `eval` user (no Keycloak subject) exists

### Requirement: Program.cs delegates middleware pipeline setup to an extension method
The system SHALL provide an extension method `UseDndMiddleware` on `WebApplication` in `Extensions/AppExtensions.cs` that adds authentication, the `/mcp` key or token check, the rate limiter, authorization and antiforgery, in that order.

#### Scenario: Middleware pipeline is configured via extension method

- **WHEN** `app.UseDndMiddleware()` is called
- **THEN** authentication, `McpAuthMiddleware` (on `/mcp` only), rate limiter, authorization, and antiforgery middleware are added to the pipeline in that order

### Requirement: Program.cs delegates endpoint mapping to an extension method
The system SHALL provide an extension method `MapDndEndpoints` on `WebApplication` in `Extensions/AppExtensions.cs` that maps the `/login` and `/logout` GET endpoints, the password-change and view-as endpoints, and the Razor component tree with interactive server render mode and global rate limiting.

#### Scenario: Endpoints are mapped via extension method

- **WHEN** `app.MapDndEndpoints()` is called
- **THEN** the `/login` and `/logout` routes and Razor components (`App`) with `RequireRateLimiting("global")` are registered
