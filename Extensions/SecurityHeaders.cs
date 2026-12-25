using DndMcpAICsharpFun.Features.Auth;

using Microsoft.Extensions.Options;

using NetEscapades.AspNetCore.SecurityHeaders;

namespace DndMcpAICsharpFun.Extensions;

/// <summary>
/// Security response headers on every response (roadmap 58 audit), via
/// NetEscapades.AspNetCore.SecurityHeaders. CSP is tuned for this Blazor Server app: all scripts
/// are served as files (<c>script-src 'self'</c>), the only inline bits are a few <c>style=</c>
/// attributes and the framework reconnect UI (so <c>style-src</c> allows <c>'unsafe-inline'</c>),
/// and the SignalR socket is same-origin (<c>connect-src 'self'</c>). The library emits HSTS on
/// HTTPS responses only, so it is a no-op on the dev http host and takes effect behind the
/// production TLS proxy.
/// </summary>
internal static class SecurityHeaders
{
    /// <param name="signInOrigin">Keycloak's public origin: Exit of a "View as" is a form post whose redirects end there,
    /// and browsers hold <c>form-action</c> against every redirect of a form post.</param>
    private static HeaderPolicyCollection Policy(string signInOrigin) =>
        new HeaderPolicyCollection()
            .AddFrameOptionsDeny()
            .AddContentTypeOptionsNoSniff()
            .AddReferrerPolicyNoReferrer()
            .AddStrictTransportSecurityMaxAgeIncludeSubDomains()
            .AddContentSecurityPolicy(b =>
            {
                b.AddDefaultSrc().Self();
                b.AddScriptSrc().Self();
                b.AddStyleSrc().Self().UnsafeInline();
                b.AddImgSrc().Self().Data();
                b.AddFontSrc().Self();
                b.AddConnectSrc().Self();
                b.AddObjectSrc().None();
                b.AddFrameAncestors().Self();
                b.AddBaseUri().Self();
                b.AddFormAction().Self().From(signInOrigin);
            });

    internal static WebApplication UseDndSecurityHeaders(this WebApplication app)
    {
        var keycloak = app.Services.GetRequiredService<IOptions<KeycloakOptions>>().Value;
        app.UseSecurityHeaders(Policy(new Uri(keycloak.Authority).GetLeftPart(UriPartial.Authority)));
        return app;
    }
}