namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// A local user row. Identity lives in Keycloak: <see cref="KeycloakSubject"/> (the token <c>sub</c>) is the
/// match key; <see cref="Username"/> is only a display name and is deliberately not unique against other
/// accounts' names. The <c>eval</c> user has no subject.
/// </summary>
public sealed record User(long Id, string Username)
{
    public string? KeycloakSubject { get; init; }
    public string? Email { get; init; }
    public UserStatus Status { get; init; } = UserStatus.Active;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? LastSignInAt { get; init; }
    public DateTimeOffset? DeletedAt { get; init; }
    public DateTimeOffset? PurgeAfter { get; init; }
}