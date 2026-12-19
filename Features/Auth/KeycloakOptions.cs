using System.ComponentModel.DataAnnotations;

namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>
/// Keycloak (realm <c>Dnd</c>) settings, bound from the <c>Keycloak</c> section. <see cref="ClientSecret"/> comes only
/// from the <c>Keycloak__ClientSecret</c> environment variable; an empty value fails startup.
/// </summary>
public sealed class KeycloakOptions
{
    public const string SectionName = "Keycloak";

    /// <summary>Public realm URL: the token issuer and the address browsers are sent to.</summary>
    public string Authority { get; set; } = "http://localhost:8180/realms/Dnd";

    /// <summary>
    /// Internal Keycloak origin (e.g. <c>http://keycloak.pcc.localhost</c>) the app uses for its own server-to-server
    /// calls when the public <see cref="Authority"/> is not reachable from the app. Unset means no rewrite.
    /// </summary>
    public string? BackchannelUrl { get; set; }

    public string ClientId { get; set; } = "dnd-web";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Keycloak:ClientSecret must be configured. Set the Keycloak__ClientSecret environment variable.")]
    public string ClientSecret { get; set; } = "";

    /// <summary>Address Keycloak's "account updated" page links back to after the set-password email (must be a valid redirect URI of the client).</summary>
    public string AppBaseUrl { get; set; } = "http://localhost:5101/";

    public string McpAudience { get; set; } = "http://localhost:5101/mcp";
    public bool RequireHttpsMetadata { get; set; }
}