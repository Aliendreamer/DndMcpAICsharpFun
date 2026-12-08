namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>
/// Sends the app's server-to-server Keycloak calls (discovery, JWKS, token) to the internal
/// <c>Keycloak:BackchannelUrl</c> while Keycloak advertises its public origin. A request whose scheme, host and port
/// equal the public origin is re-addressed to the backchannel origin (path and query kept, Host header set to the
/// backchannel authority); every other request passes through untouched.
/// </summary>
public sealed class KeycloakBackchannelHandler(Uri publicOrigin, Uri backchannelOrigin) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var uri = request.RequestUri;
        if (uri is { IsAbsoluteUri: true }
            && string.Equals(uri.Scheme, publicOrigin.Scheme, StringComparison.OrdinalIgnoreCase)
            && string.Equals(uri.Host, publicOrigin.Host, StringComparison.OrdinalIgnoreCase)
            && uri.Port == publicOrigin.Port)
        {
            request.RequestUri = new UriBuilder(uri)
            {
                Scheme = backchannelOrigin.Scheme,
                Host = backchannelOrigin.Host,
                Port = backchannelOrigin.Port,
            }.Uri;
            request.Headers.Host = backchannelOrigin.Authority;
        }

        return base.SendAsync(request, cancellationToken);
    }

    /// <summary>Null when <see cref="KeycloakOptions.BackchannelUrl"/> is unset or blank (no rewrite), else the rewriting handler.</summary>
    public static HttpMessageHandler? CreateOrNull(KeycloakOptions o) =>
        string.IsNullOrWhiteSpace(o.BackchannelUrl)
            ? null
            : new KeycloakBackchannelHandler(new Uri(o.Authority), new Uri(o.BackchannelUrl)) { InnerHandler = new HttpClientHandler() };
}