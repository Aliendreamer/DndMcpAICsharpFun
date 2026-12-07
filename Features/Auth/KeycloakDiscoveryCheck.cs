using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>
/// On startup, asks the Keycloak realm for its discovery document and logs one warning when it cannot be reached.
/// The app still starts (the realm may come up later); it never throws and waits at most <see cref="Timeout"/>.
/// </summary>
public sealed class KeycloakDiscoveryCheck(
    IHttpClientFactory httpClientFactory,
    IOptions<KeycloakOptions> options,
    ILogger<KeycloakDiscoveryCheck> logger) : IHostedService
{
    public const string ClientName = "keycloak-discovery";
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(3);

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var authority = options.Value.Authority;
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(Timeout);
            var client = httpClientFactory.CreateClient(ClientName);
            using var response = await client.GetAsync($"{authority.TrimEnd('/')}/.well-known/openid-configuration", cts.Token);
            if (response.IsSuccessStatusCode)
                return;
        }
        catch (Exception)
        {
            // Reported by the one warning below; startup must never fail on this check.
        }

        logger.LogWarning("Keycloak realm {Authority} unreachable; web sign-in and MCP tokens will fail until it is up", authority);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
