using System.ComponentModel.DataAnnotations;

namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>
/// Keycloak (realm <c>Dnd</c>) settings, bound from the <c>Keycloak</c> section. <see cref="ClientSecret"/> comes only
/// from the <c>Keycloak__ClientSecret</c> environment variable; an empty value fails startup.
/// </summary>
public sealed class KeycloakOptions
{
    public const string SectionName = "Keycloak";

    public string Authority { get; set; } = "http://keycloak.pcc.localhost/realms/Dnd";
    public string ClientId { get; set; } = "dnd-web";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Keycloak:ClientSecret must be configured. Set the Keycloak__ClientSecret environment variable.")]
    public string ClientSecret { get; set; } = "";

    public string McpAudience { get; set; } = "http://localhost:5101/mcp";
    public bool RequireHttpsMetadata { get; set; }
}
