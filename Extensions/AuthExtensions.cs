using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Infrastructure.Http;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;

using ModelContextProtocol.AspNetCore.Authentication;
using ModelContextProtocol.Authentication;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Extensions;

internal static class AuthExtensions
{
    /// <summary>
    /// Keeps the Data Protection keys (which encrypt the login cookie) in <c>DataProtection:KeysPath</c>.
    /// Without it the keys lived inside the container, so every rebuild minted new keys and logged everyone out.
    /// </summary>
    internal static IServiceCollection AddDndDataProtection(this IServiceCollection services, IConfiguration config)
    {
        var keysPath = config["DataProtection:KeysPath"];
        var builder = services.AddDataProtection().SetApplicationName("DndMcpAICsharpFun");
        if (!string.IsNullOrWhiteSpace(keysPath))
            builder.PersistKeysToFileSystem(new DirectoryInfo(keysPath));
        return services;
    }

    internal static IServiceCollection AddDndAuthentication(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<KeycloakOptions>()
            .Bind(config.GetSection(KeycloakOptions.SectionName))
            .ValidateDataAnnotations()
            .Validate(o => KeycloakBackchannelHandler.IsValid(o.BackchannelUrl), KeycloakBackchannelHandler.BackchannelUrlError(null))
            .ValidateOnStart();

        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(o =>
            {
                o.LoginPath = "/login";
                o.LogoutPath = "/logout";
                o.AccessDeniedPath = "/";
                // New name so cookies from the retired password login are never sent to this handler;
                // OnValidatePrincipal additionally rejects any principal without the Keycloak marker claim.
                o.Cookie.Name = ".Dnd.Auth.Kc";
                o.Events.OnValidatePrincipal = KeycloakSignIn.ValidateCookieAsync;
                // Session cookie hardening: always Secure (TLS terminated at the reverse proxy —
                // pair with UseForwardedHeaders so the framework treats requests as HTTPS), and an
                // explicit SameSite to limit cross-site submission.
                o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                o.Cookie.SameSite = SameSiteMode.Lax;
                o.Cookie.HttpOnly = true;
                // Roles are read at sign-in only, so bound how long a session (and a stale role) can live.
                o.ExpireTimeSpan = TimeSpan.FromHours(12);
                o.SlidingExpiration = false;
            })
            .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, _ => { })
            // /mcp accepts Keycloak access tokens. The Bearer scheme only validates; the MCP scheme serves the
            // protected-resource metadata and turns a failed /mcp request into the 401 + resource_metadata challenge.
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, _ => { })
            .AddMcp(_ => { });

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<KeycloakOptions>>((o, kc) =>
            {
                var k = kc.Value;
                o.Authority = k.Authority;
                o.BackchannelHttpHandler = KeycloakBackchannelHandler.CreateOrNull(k);
                o.Audience = k.McpAudience;
                o.RequireHttpsMetadata = k.RequireHttpsMetadata;
                o.MapInboundClaims = false;
                o.TokenValidationParameters.ValidateIssuer = true;
                o.TokenValidationParameters.ValidateAudience = true;
                o.TokenValidationParameters.ValidateLifetime = true;
            });

        // The resource is the configured MCP audience, never derived from the request host.
        services.AddOptions<McpAuthenticationOptions>(McpAuthenticationDefaults.AuthenticationScheme)
            .Configure<IOptions<KeycloakOptions>>((o, kc) =>
            {
                var k = kc.Value;
                o.ResourceMetadata = new ProtectedResourceMetadata
                {
                    Resource = k.McpAudience,
                    AuthorizationServers = [k.Authority],
                };
            });

        // Configured via IOptions so it reads the validated KeycloakOptions.
        services.AddOptions<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme)
            .Configure<IOptions<KeycloakOptions>>((o, kc) =>
            {
                var k = kc.Value;
                o.Authority = k.Authority;
                o.BackchannelHttpHandler = KeycloakBackchannelHandler.CreateOrNull(k);
                o.ClientId = k.ClientId;
                o.ClientSecret = k.ClientSecret;
                o.RequireHttpsMetadata = k.RequireHttpsMetadata;
                o.ResponseType = "code";
                o.UsePkce = true;
                o.SaveTokens = false;
                // The realm puts preferred_username, email and the flat `roles` claim in the ID token; the
                // userinfo merge would run after OnTokenValidated has swapped in the local principal.
                o.GetClaimsFromUserInfoEndpoint = false;
                o.MapInboundClaims = false;
                o.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                o.SignedOutRedirectUri = "/";
                o.Scope.Clear();
                o.Scope.Add("openid");
                o.Scope.Add("profile");
                o.Scope.Add("email");
                // Keycloak 18+ only honours post_logout_redirect_uri with id_token_hint or client_id; tokens are not
                // saved, so there is no hint — send client_id instead.
                o.Events.OnRedirectToIdentityProviderForSignOut = ctx =>
                {
                    ctx.ProtocolMessage.ClientId = o.ClientId;
                    return Task.CompletedTask;
                };
                o.Events.OnTokenValidated = async ctx =>
                {
                    var users = ctx.HttpContext.RequestServices.GetRequiredService<UserRepository>();
                    try
                    {
                        ctx.Principal = await KeycloakSignIn.ToLocalPrincipalAsync(ctx.Principal!, users, ctx.HttpContext.RequestAborted);
                    }
                    catch (AccountInactiveException ex)
                    {
                        // No cookie is issued. Every page needs sign-in, so redirecting would loop through Keycloak SSO;
                        // OnRemoteFailure answers with a plain 403 page instead.
                        ctx.Fail(ex);
                    }
                };
                o.Events.OnRedirectToIdentityProvider = ctx =>
                {
                    PasswordChange.AddActionParameter(ctx.Properties, ctx.ProtocolMessage);
                    return Task.CompletedTask;
                };
                o.Events.OnRemoteFailure = async ctx =>
                {
                    if (!await PasswordChange.HandleRemoteFailureAsync(ctx.HttpContext, ctx.Failure, ctx.Properties))
                        await SignInFailure.AnswerAsync(ctx.HttpContext, ctx.Failure, ctx.Properties);
                    ctx.HandleResponse();
                };
            });

        // Startup-only reachability warning for the realm (never blocks or fails startup).
        services.AddHttpClient(KeycloakDiscoveryCheck.ClientName)
            .ConfigurePrimaryHttpMessageHandler(sp =>
                KeycloakBackchannelHandler.CreateOrNull(sp.GetRequiredService<IOptions<KeycloakOptions>>().Value)
                ?? new HttpClientHandler())
            .AddDndResilience(KeycloakDiscoveryCheck.Timeout);
        services.AddHostedService<KeycloakDiscoveryCheck>();

        // Admin REST calls with the dnd-web service account (user administration, purge job).
        services.AddHttpClient(KeycloakAdminClient.ClientName)
            .ConfigurePrimaryHttpMessageHandler(sp =>
                KeycloakBackchannelHandler.CreateOrNull(sp.GetRequiredService<IOptions<KeycloakOptions>>().Value)
                ?? new HttpClientHandler())
            .AddDndResilience(TimeSpan.FromSeconds(15));
        services.AddSingleton<IKeycloakAdminClient, KeycloakAdminClient>();

        // Who is an admin, over a one-minute cache: the Users tab and the sign-in checks share it.
        services.AddFusionCache(AdminRoleMembers.CacheName)
            .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromMinutes(1));
        services.AddSingleton(sp => ActivatorUtilities.CreateInstance<AdminRoleMembers>(
            sp, sp.GetRequiredService<IFusionCacheProvider>().GetCache(AdminRoleMembers.CacheName)));

        // Per-request "is this user still Active?" answers (cookie, circuits, MCP) over a one-minute cache.
        services.AddFusionCache(UserStatusCache.CacheName)
            .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromMinutes(1));
        services.AddSingleton(sp => ActivatorUtilities.CreateInstance<UserStatusCache>(
            sp, sp.GetRequiredService<IFusionCacheProvider>().GetCache(UserStatusCache.CacheName)));

        services.AddDndDataProtection(config);
        services.AddAuthorization(AddAdminPolicy);
        return services;
    }

    /// <summary>Admin = signed in with the realm role <c>dnd-admin</c>.</summary>
    internal static void AddAdminPolicy(AuthorizationOptions o) =>
        o.AddPolicy(AuthPolicies.Admin, p => p.RequireAuthenticatedUser().RequireRole(KeycloakSignIn.AdminRole));
}