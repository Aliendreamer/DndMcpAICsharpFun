using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>Which accounts the Users tab lists. <see cref="ActiveAndDisabled"/> (the default) hides soft-deleted ones.</summary>
public enum UserStatusFilter
{
    ActiveAndDisabled,
    All,
    Active,
    Disabled,
    Deleted,
}

/// <summary>
/// One page of the Users list. <paramref name="Search"/> is a case-insensitive "contains" on username or email;
/// <paramref name="OnlySubjects"/> (when set) keeps only accounts whose Keycloak subject is in the set.
/// </summary>
public sealed record UserListQuery(
    string? Search,
    UserStatusFilter Status,
    IReadOnlySet<string>? OnlySubjects,
    int Page,
    int PageSize);

public sealed record UserAccountPage(IReadOnlyList<User> Items, int Total);