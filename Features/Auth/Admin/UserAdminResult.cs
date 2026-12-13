namespace DndMcpAICsharpFun.Features.Auth.Admin;

public enum UserAdminOutcome
{
    Ok,
    Created,
    CreatedEmailFailed,
    Conflict,
    Refused,
    Failed,

    /// <summary>The local block is in place but Keycloak could not be updated; repeating the same disable or delete redoes only the Keycloak calls (status and purge date stay as they are).</summary>
    BlockedKeycloakNotUpdated,
}

/// <summary>What an administration action did; <see cref="Message"/> is readable enough for a toast.</summary>
public sealed record UserAdminResult(UserAdminOutcome Outcome, string? Message = null)
{
    public bool Succeeded => Outcome is UserAdminOutcome.Ok or UserAdminOutcome.Created or UserAdminOutcome.CreatedEmailFailed;

    public static UserAdminResult Ok() => new(UserAdminOutcome.Ok);
    public static UserAdminResult Created() => new(UserAdminOutcome.Created);
    public static UserAdminResult CreatedEmailFailed(string message) => new(UserAdminOutcome.CreatedEmailFailed, message);
    public static UserAdminResult Conflict(string message) => new(UserAdminOutcome.Conflict, message);
    public static UserAdminResult Refused(string message) => new(UserAdminOutcome.Refused, message);
    public static UserAdminResult Failed(string message) => new(UserAdminOutcome.Failed, message);
    public static UserAdminResult BlockedKeycloakNotUpdated(string message) => new(UserAdminOutcome.BlockedKeycloakNotUpdated, message);
}