using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>One row of the Admin Users tab.</summary>
public sealed record UserAccountView(
    long Id,
    string Username,
    string? Email,
    bool IsAdmin,
    UserStatus Status,
    DateTimeOffset? LastSignInAt,
    DateTimeOffset? PurgeAfter);