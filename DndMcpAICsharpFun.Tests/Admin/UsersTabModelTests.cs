using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Pages.Admin;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth.Admin;

using Microsoft.AspNetCore.Http;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class UsersTabModelTests
{
    private const long Me = 1;
    private const long Other = 2;

    private static UserAccountView User(long id, UserStatus status, bool admin = false, DateTimeOffset? purge = null) =>
        new(id, "u" + id, null, admin, status, null, purge);

    private static UserAccountView WithSubject(long id, UserStatus status, string? subject) =>
        new(id, "u" + id, null, false, status, null, null, subject);

    [Fact]
    public void A_row_offers_only_the_actions_its_status_and_owner_allow()
    {
        View_as_is_offered_for_other_active_and_disabled_users(UserStatus.Active);
        View_as_is_offered_for_other_active_and_disabled_users(UserStatus.Disabled);
        View_as_is_not_offered_for_self_deleted_or_no_keycloak();
        ActiveUser_OffersDisableDeleteAndTheCommonActions();
        DisabledUser_OffersEnableAndDelete_NotDisable();
        DeletedUser_OffersOnlyRestore();
        OwnRow_HidesDisableDeleteAndRemoveAdmin();
        RetryAfterBlocked_KeepsThatActionAvailable();
        RetryAfterBlocked_DoesNotOverrideTheOwnRowGuard();
        ToastText_UsesSuccessTextOnSuccess_AndMessageOtherwise();
    }

    private static void View_as_is_offered_for_other_active_and_disabled_users(UserStatus status)
    {
        UsersTabModel.ActionsFor(WithSubject(Other, status, "kc-2"), Me).Should().Contain(UserRowAction.ViewAs);
    }

    private static void View_as_is_not_offered_for_self_deleted_or_no_keycloak()
    {
        UsersTabModel.ActionsFor(WithSubject(Me, UserStatus.Active, "kc-1"), Me).Should().NotContain(UserRowAction.ViewAs);
        UsersTabModel.ActionsFor(WithSubject(Other, UserStatus.Deleted, "kc-2"), Me).Should().NotContain(UserRowAction.ViewAs);
        UsersTabModel.ActionsFor(WithSubject(Other, UserStatus.Active, null), Me).Should().NotContain(UserRowAction.ViewAs);
    }

    private static void ActiveUser_OffersDisableDeleteAndTheCommonActions()
    {
        UsersTabModel.ActionsFor(User(Other, UserStatus.Active), Me).Should().Equal(
            UserRowAction.Disable, UserRowAction.Delete, UserRowAction.SendReset,
            UserRowAction.SetPassword, UserRowAction.MakeAdmin);
    }

    private static void DisabledUser_OffersEnableAndDelete_NotDisable()
    {
        var actions = UsersTabModel.ActionsFor(User(Other, UserStatus.Disabled, admin: true), Me);

        actions.Should().Contain([UserRowAction.Enable, UserRowAction.Delete, UserRowAction.RemoveAdmin]);
        actions.Should().NotContain([UserRowAction.Disable, UserRowAction.MakeAdmin]);
    }

    private static void DeletedUser_OffersOnlyRestore()
    {
        UsersTabModel.ActionsFor(User(Other, UserStatus.Deleted), Me).Should().Equal(UserRowAction.Restore);
    }

    private static void OwnRow_HidesDisableDeleteAndRemoveAdmin()
    {
        var actions = UsersTabModel.ActionsFor(User(Me, UserStatus.Active, admin: true), Me);

        actions.Should().NotContain([UserRowAction.Disable, UserRowAction.Delete, UserRowAction.RemoveAdmin]);
        actions.Should().Contain([UserRowAction.SendReset, UserRowAction.SetPassword]);
    }

    private static void RetryAfterBlocked_KeepsThatActionAvailable()
    {
        var actions = UsersTabModel.ActionsFor(User(Other, UserStatus.Disabled), Me, UserRowAction.Disable);

        actions.Should().Contain(UserRowAction.Disable);
        actions.Count(a => a == UserRowAction.Disable).Should().Be(1);
    }

    private static void RetryAfterBlocked_DoesNotOverrideTheOwnRowGuard()
    {
        UsersTabModel.ActionsFor(User(Me, UserStatus.Disabled), Me, UserRowAction.Disable)
            .Should().NotContain(UserRowAction.Disable);
    }

    [Fact]
    public void ToastKindFor_MapsOutcomes()
    {
        using var _ = new AssertionScope();
        foreach (var (outcome, expected) in new (UserAdminOutcome, ToastKind)[]
        {
            (UserAdminOutcome.Ok, ToastKind.Success),
            (UserAdminOutcome.Created, ToastKind.Success),
            (UserAdminOutcome.CreatedEmailFailed, ToastKind.Warning),
            (UserAdminOutcome.Conflict, ToastKind.Error),
            (UserAdminOutcome.Refused, ToastKind.Error),
            (UserAdminOutcome.Failed, ToastKind.Error),
            (UserAdminOutcome.BlockedKeycloakNotUpdated, ToastKind.Error),
        })
            UsersTabModel.ToastKindFor(outcome).Should().Be(expected, "{0}", outcome);
    }

    private static void ToastText_UsesSuccessTextOnSuccess_AndMessageOtherwise()
    {
        UsersTabModel.ToastText(UserAdminResult.Ok(), "Done.").Should().Be("Done.");
        UsersTabModel.ToastText(UserAdminResult.Refused("No."), "Done.").Should().Be("No.");
        UsersTabModel.ToastText(UserAdminResult.CreatedEmailFailed("Mail down."), "Created.").Should().Contain("Created.").And.Contain("Mail down.");
    }

    [Fact]
    public void GeneratedPassword_IsSixteenCharsWithMixedClasses_AndDiffers()
    {
        var a = UsersTabModel.GeneratePassword();
        var b = UsersTabModel.GeneratePassword();

        a.Should().HaveLength(16);
        a.Any(char.IsUpper).Should().BeTrue();
        a.Any(char.IsLower).Should().BeTrue();
        a.Any(char.IsDigit).Should().BeTrue();
        a.Should().NotBe(b);
    }

    [Fact]
    public void IsAdminUiPage_OnlyBrowserNavigationsToThePages()
    {
        using var _ = new AssertionScope();
        foreach (var (path, accept, method, expected) in new (string, string?, string, bool)[]
        {
            ("/admin/users", "text/html,application/xhtml+xml", "GET", true),
            ("/admin", "text/html", "GET", true),
            ("/admin/review", "text/html", "GET", true),
            ("/admin/library", "text/html", "GET", true),
            ("/admin/maintenance", "text/html", "GET", true),
            ("/admin/library", "application/json", "GET", false),
            ("/admin/books", "text/html", "GET", false),
            ("/admin/users", "application/json", "GET", false),
            ("/admin/users", null, "GET", false),
            ("/admin/users", "text/html", "POST", false),
            ("/admin/books/abc/ingest", "text/html", "GET", false),
            ("/admin/users", "text/html", "HEAD", false),
            ("/admin/users/", "text/html", "GET", true),
            ("/Admin/USERS", "text/html", "GET", true),
            ("/admin/users/x", "text/html", "GET", false),
            ("/admin/users", "*/*", "GET", false),
        })
        {
            var ctx = new DefaultHttpContext();
            ctx.Request.Path = path;
            ctx.Request.Method = method;
            if (accept is not null) ctx.Request.Headers.Accept = accept;

            DndMcpAICsharpFun.Extensions.WebApplicationExtensions.IsAdminUiPage(ctx.Request)
                .Should().Be(expected, "{0} {1} {2}", method, path, accept);
        }
    }
}