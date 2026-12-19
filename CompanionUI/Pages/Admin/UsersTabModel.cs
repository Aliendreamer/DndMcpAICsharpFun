using System.Globalization;
using System.Security.Cryptography;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Features.Auth.ViewAs;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Admin;

public enum UserRowAction
{
    Disable,
    Enable,
    Delete,
    Restore,
    SendReset,
    SetPassword,
    MakeAdmin,
    RemoveAdmin,
    ViewAs,
}

public enum ToastKind
{
    Success,
    Warning,
    Error,
}

/// <summary>The decisions of the Users tab, kept out of the markup so they can be unit-tested.</summary>
public static class UsersTabModel
{
    public const string ViewErrorText = "Can't view as that user.";
    public const string ViewErrorQuery = "viewError";
    public const int RecentViewCount = 20;

    private const string PasswordAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789-_.!";
    private const int PasswordLength = 16;

    /// <summary>
    /// The actions a row offers. <paramref name="retry"/> is an action whose Keycloak step failed and
    /// may be repeated; it is offered even if the status would not list it, except on the admin's own row.
    /// </summary>
    public static IReadOnlyList<UserRowAction> ActionsFor(UserAccountView user, long actingUserId, UserRowAction? retry = null)
    {
        var own = user.Id == actingUserId;
        var actions = new List<UserRowAction>();

        switch (user.Status)
        {
            case UserStatus.Active:
                if (!own) actions.Add(UserRowAction.Disable);
                if (!own) actions.Add(UserRowAction.Delete);
                break;
            case UserStatus.Disabled:
                actions.Add(UserRowAction.Enable);
                if (!own) actions.Add(UserRowAction.Delete);
                break;
            case UserStatus.Deleted:
                if (retry == UserRowAction.Delete && !own) actions.Add(UserRowAction.Delete);
                actions.Add(UserRowAction.Restore);
                return actions;
        }

        actions.Add(UserRowAction.SendReset);
        actions.Add(UserRowAction.SetPassword);
        if (user.IsAdmin)
        {
            if (!own) actions.Add(UserRowAction.RemoveAdmin);
        }
        else
        {
            actions.Add(UserRowAction.MakeAdmin);
        }

        if (ViewAsEndpoints.CanView(user.Id, user.Status, user.KeycloakSubject, actingUserId))
            actions.Add(UserRowAction.ViewAs);

        if (retry is { } r && !own && !actions.Contains(r)
            && r is UserRowAction.Disable or UserRowAction.Delete)
        {
            actions.Insert(0, r);
        }

        return actions;
    }

    public static string StatusText(UserAccountView user) => user.Status switch
    {
        UserStatus.Deleted when user.PurgeAfter is { } p => $"Deleted (purge {DateText(p)})",
        UserStatus.Deleted => "Deleted",
        UserStatus.Disabled => "Disabled",
        _ => "Active",
    };

    public static string LastSignInText(DateTimeOffset? lastSignInAt) =>
        lastSignInAt is { } t ? DateText(t) : "never";

    public static ToastKind ToastKindFor(UserAdminOutcome outcome) => outcome switch
    {
        UserAdminOutcome.Ok or UserAdminOutcome.Created => ToastKind.Success,
        UserAdminOutcome.CreatedEmailFailed => ToastKind.Warning,
        _ => ToastKind.Error,
    };

    public static string ToastText(UserAdminResult result, string successText) => result.Outcome switch
    {
        UserAdminOutcome.Ok or UserAdminOutcome.Created => successText,
        UserAdminOutcome.CreatedEmailFailed => $"{successText} {result.Message}".Trim(),
        _ => result.Message ?? "The action failed.",
    };

    /// <summary>A 16-character suggestion from a cryptographically secure generator, with upper, lower and digit.</summary>
    public static string GeneratePassword()
    {
        while (true)
        {
            var chars = RandomNumberGenerator.GetItems<char>(PasswordAlphabet, PasswordLength);
            if (chars.Any(char.IsUpper) && chars.Any(char.IsLower) && chars.Any(char.IsDigit))
                return new string(chars);
        }
    }

    private static string DateText(DateTimeOffset t) => t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}