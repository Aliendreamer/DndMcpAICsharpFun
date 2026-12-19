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
    DateTimeOffset? PurgeAfter,
    string? KeycloakSubject = null);

/// <summary>One page of the Users tab: its rows, the total matching the filters, and the 1-based page shown.</summary>
public sealed record UserAccountViewPage(IReadOnlyList<UserAccountView> Items, int Total, int Page);