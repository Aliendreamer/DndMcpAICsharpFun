namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>A Keycloak admin call failed; the message is readable enough for a UI toast.</summary>
public class KeycloakAdminException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>Keycloak answered 409: the username or email already exists.</summary>
public sealed class KeycloakConflictException(string message) : KeycloakAdminException(message);