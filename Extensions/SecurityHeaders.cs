namespace DndMcpAICsharpFun.Extensions;

/// <summary>
/// Sets security response headers on every response (roadmap 58 audit: our responses carried none).
/// CSP is tuned for this Blazor Server app: all scripts are served as files (`script-src 'self'`),
/// the only inline bits are a handful of <c>style=</c> attributes and the framework's reconnect UI
/// (so <c>style-src</c> allows <c>'unsafe-inline'</c>), and the SignalR socket is same-origin
/// (covered by <c>connect-src 'self'</c>). HSTS is set only over HTTPS, so it is a no-op in local dev
/// and takes effect behind the production TLS proxy.
/// </summary>
internal static class SecurityHeaders
{
    private const string ContentSecurityPolicy =
        "default-src 'self'; " +
        "script-src 'self'; " +
        "style-src 'self' 'unsafe-inline'; " +
        "img-src 'self' data:; " +
        "font-src 'self'; " +
        "connect-src 'self'; " +
        "frame-ancestors 'self'; " +
        "object-src 'none'; " +
        "base-uri 'self'; " +
        "form-action 'self'";

    internal static WebApplication UseSecurityHeaders(this WebApplication app)
    {
        app.Use(static (ctx, next) =>
        {
            var headers = ctx.Response.Headers;
            headers["Content-Security-Policy"] = ContentSecurityPolicy;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["Referrer-Policy"] = "no-referrer";
            headers["X-Frame-Options"] = "DENY";
            // HSTS only matters, and is only honoured, over HTTPS — a no-op on the dev http host.
            if (ctx.Request.IsHttps)
                headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
            return next();
        });
        return app;
    }
}