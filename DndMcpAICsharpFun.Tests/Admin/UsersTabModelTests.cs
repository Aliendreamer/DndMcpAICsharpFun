using AwesomeAssertions;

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

    [Theory]
    [InlineData(UserStatus.Active)]
    [InlineData(UserStatus.Disabled)]
    public void View_as_is_offered_for_other_active_and_disabled_users(UserStatus status)
    {
        UsersTabModel.ActionsFor(WithSubject(Other, status, "kc-2"), Me).Should().Contain(UserRowAction.ViewAs);
    }

    [Fact]
    public void View_as_is_not_offered_for_self_deleted_or_no_keycloak()
    {
        UsersTabModel.ActionsFor(WithSubject(Me, UserStatus.Active, "kc-1"), Me).Should().NotContain(UserRowAction.ViewAs);
        UsersTabModel.ActionsFor(WithSubject(Other, UserStatus.Deleted, "kc-2"), Me).Should().NotContain(UserRowAction.ViewAs);
        UsersTabModel.ActionsFor(WithSubject(Other, UserStatus.Active, null), Me).Should().NotContain(UserRowAction.ViewAs);
    }

    [Fact]
    public void ActiveUser_OffersDisableDeleteAndTheCommonActions()
    {
        UsersTabModel.ActionsFor(User(Other, UserStatus.Active), Me).Should().Equal(
            UserRowAction.Disable, UserRowAction.Delete, UserRowAction.SendReset,
            UserRowAction.SetPassword, UserRowAction.MakeAdmin);
    }

    [Fact]
    public void DisabledUser_OffersEnableAndDelete_NotDisable()
    {
        var actions = UsersTabModel.ActionsFor(User(Other, UserStatus.Disabled, admin: true), Me);

        actions.Should().Contain([UserRowAction.Enable, UserRowAction.Delete, UserRowAction.RemoveAdmin]);
        actions.Should().NotContain([UserRowAction.Disable, UserRowAction.MakeAdmin]);
    }

    [Fact]
    public void DeletedUser_OffersOnlyRestore()
    {
        UsersTabModel.ActionsFor(User(Other, UserStatus.Deleted), Me).Should().Equal(UserRowAction.Restore);
    }

    [Fact]
    public void OwnRow_HidesDisableDeleteAndRemoveAdmin()
    {
        var actions = UsersTabModel.ActionsFor(User(Me, UserStatus.Active, admin: true), Me);

        actions.Should().NotContain([UserRowAction.Disable, UserRowAction.Delete, UserRowAction.RemoveAdmin]);
        actions.Should().Contain([UserRowAction.SendReset, UserRowAction.SetPassword]);
    }

    [Fact]
    public void RetryAfterBlocked_KeepsThatActionAvailable()
    {
        var actions = UsersTabModel.ActionsFor(User(Other, UserStatus.Disabled), Me, UserRowAction.Disable);

        actions.Should().Contain(UserRowAction.Disable);
        actions.Count(a => a == UserRowAction.Disable).Should().Be(1);
    }

    [Fact]
    public void RetryAfterBlocked_DoesNotOverrideTheOwnRowGuard()
    {
        UsersTabModel.ActionsFor(User(Me, UserStatus.Disabled), Me, UserRowAction.Disable)
            .Should().NotContain(UserRowAction.Disable);
    }

    [Fact]
    public void StatusText_ShowsPurgeDateForDeleted()
    {
        var purge = new DateTimeOffset(2027, 6, 14, 23, 30, 0, TimeSpan.Zero);

        UsersTabModel.StatusText(User(Other, UserStatus.Deleted, purge: purge)).Should().Be("Deleted (purge 2027-06-14)");
        UsersTabModel.StatusText(User(Other, UserStatus.Active)).Should().Be("Active");
        UsersTabModel.StatusText(User(Other, UserStatus.Disabled)).Should().Be("Disabled");
    }

    [Fact]
    public void LastSignInText_IsDateOrDash()
    {
        UsersTabModel.LastSignInText(null).Should().Be("never");
        UsersTabModel.LastSignInText(new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero)).Should().Be("2026-12-01");
    }

    [Theory]
    [InlineData(UserAdminOutcome.Ok, ToastKind.Success)]
    [InlineData(UserAdminOutcome.Created, ToastKind.Success)]
    [InlineData(UserAdminOutcome.CreatedEmailFailed, ToastKind.Warning)]
    [InlineData(UserAdminOutcome.Conflict, ToastKind.Error)]
    [InlineData(UserAdminOutcome.Refused, ToastKind.Error)]
    [InlineData(UserAdminOutcome.Failed, ToastKind.Error)]
    [InlineData(UserAdminOutcome.BlockedKeycloakNotUpdated, ToastKind.Error)]
    public void ToastKindFor_MapsOutcomes(UserAdminOutcome outcome, ToastKind expected)
    {
        UsersTabModel.ToastKindFor(outcome).Should().Be(expected);
    }

    [Fact]
    public void ToastText_UsesSuccessTextOnSuccess_AndMessageOtherwise()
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

    [Theory]
    [InlineData("/admin/users", "text/html,application/xhtml+xml", "GET", true)]
    [InlineData("/admin", "text/html", "GET", true)]
    [InlineData("/admin/review", "text/html", "GET", true)]
    [InlineData("/admin/library", "text/html", "GET", true)]
    [InlineData("/admin/maintenance", "text/html", "GET", true)]
    [InlineData("/admin/library", "application/json", "GET", false)]
    [InlineData("/admin/books", "text/html", "GET", false)]
    [InlineData("/admin/users", "application/json", "GET", false)]
    [InlineData("/admin/users", null, "GET", false)]
    [InlineData("/admin/users", "text/html", "POST", false)]
    [InlineData("/admin/books/abc/ingest", "text/html", "GET", false)]
    [InlineData("/admin/users", "text/html", "HEAD", false)]
    [InlineData("/admin/users/", "text/html", "GET", true)]
    [InlineData("/Admin/USERS", "text/html", "GET", true)]
    [InlineData("/admin/users/x", "text/html", "GET", false)]
    [InlineData("/admin/users", "*/*", "GET", false)]
    public void IsAdminUiPage_OnlyBrowserNavigationsToThePages(string path, string? accept, string method, bool expected)
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Path = path;
        ctx.Request.Method = method;
        if (accept is not null) ctx.Request.Headers.Accept = accept;

        DndMcpAICsharpFun.Extensions.WebApplicationExtensions.IsAdminUiPage(ctx.Request).Should().Be(expected);
    }
}