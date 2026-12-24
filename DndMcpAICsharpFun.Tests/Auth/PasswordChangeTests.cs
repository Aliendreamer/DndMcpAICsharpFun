using System.Security.Claims;
using System.Text;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace DndMcpAICsharpFun.Tests.Auth;

public sealed class PasswordChangeTests
{
    private static ClaimsPrincipal SignedIn() =>
        new(new ClaimsIdentity([new Claim(ClaimTypes.Name, "bob")], CookieAuthenticationDefaults.AuthenticationScheme));

    private static ClaimsPrincipal Viewing() =>
        ViewingPrincipal.Create(new User(2, "bob") { KeycloakSubject = "sub-2" }, 1, 7, DateTimeOffset.UtcNow.AddMinutes(30));

    private static DefaultHttpContext Ctx(ClaimsPrincipal user)
    {
        var ctx = new DefaultHttpContext { User = user, RequestServices = new ServiceCollection().AddLogging().BuildServiceProvider() };
        ctx.Response.Body = new MemoryStream();
        return ctx;
    }

    [Fact]
    public async Task Changing_the_password_goes_to_keycloak_with_a_safe_return_and_never_while_viewing()
    {
        Start_challenges_oidc_with_update_password_and_safe_return();
        Start_falls_back_to_home_for_unsafe_return();
        await Start_refuses_a_viewing_principal();
        AddActionParameter_sets_kc_action_only_for_password_change();
        LinkVisible_only_for_signed_in_non_viewing_users();
        Route_requires_authorization();
    }

    [Fact]
    public async Task A_failed_password_change_returns_safely_and_other_failures_are_left_alone()
    {
        await Remote_failure_of_a_password_change_returns_to_the_safe_url();
        await Remote_failure_of_a_password_change_with_an_unsafe_url_goes_home();
        await Remote_failure_of_a_normal_sign_in_is_left_alone();
        await Inactive_account_still_gets_403_on_a_password_change_round_trip();
    }

    private static void Start_challenges_oidc_with_update_password_and_safe_return()
    {
        var result = PasswordChange.Start(Ctx(SignedIn()), "/campaigns/3");
        var challenge = result.Should().BeOfType<ChallengeHttpResult>().Subject;
        challenge.AuthenticationSchemes.Should().Equal(OpenIdConnectDefaults.AuthenticationScheme);
        challenge.Properties!.RedirectUri.Should().Be("/campaigns/3");
        challenge.Properties.Items[PasswordChange.ItemKey].Should().Be(PasswordChange.UpdatePasswordAction);
    }

    private static void Start_falls_back_to_home_for_unsafe_return()
    {
        var result = PasswordChange.Start(Ctx(SignedIn()), "https://evil.example");
        result.Should().BeOfType<ChallengeHttpResult>().Subject.Properties!.RedirectUri.Should().Be("/");
    }

    private static async Task Start_refuses_a_viewing_principal()
    {
        var ctx = Ctx(Viewing());
        var result = PasswordChange.Start(ctx, "/");
        await result.ExecuteAsync(ctx);
        ctx.Response.StatusCode.Should().Be(403);
        ctx.Response.Body.Position = 0;
        Encoding.UTF8.GetString(((MemoryStream)ctx.Response.Body).ToArray()).Should().Be(LookOnlyException.Text);
    }

    private static void AddActionParameter_sets_kc_action_only_for_password_change()
    {
        var withItem = new AuthenticationProperties();
        withItem.Items[PasswordChange.ItemKey] = PasswordChange.UpdatePasswordAction;
        var message = new OpenIdConnectMessage();
        PasswordChange.AddActionParameter(withItem, message);
        message.GetParameter(PasswordChange.KcActionParameter).Should().Be(PasswordChange.UpdatePasswordAction);

        var plain = new OpenIdConnectMessage();
        PasswordChange.AddActionParameter(new AuthenticationProperties(), plain);
        plain.GetParameter(PasswordChange.KcActionParameter).Should().BeNull();

        var none = new OpenIdConnectMessage();
        PasswordChange.AddActionParameter(null, none);
        none.GetParameter(PasswordChange.KcActionParameter).Should().BeNull();
    }

    private static void LinkVisible_only_for_signed_in_non_viewing_users()
    {
        PasswordChange.LinkVisible(new ClaimsPrincipal(new ClaimsIdentity())).Should().BeFalse();
        PasswordChange.LinkVisible(SignedIn()).Should().BeTrue();
        PasswordChange.LinkVisible(Viewing()).Should().BeFalse();
    }

    private static void Route_requires_authorization()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddAuthorization();
        builder.Services.AddRateLimiter(_ => { });
        var app = builder.Build();
        PasswordChange.MapPasswordChange(app);
        var endpoint = ((IEndpointRouteBuilder)app).DataSources.SelectMany(d => d.Endpoints).OfType<RouteEndpoint>()
            .Single(e => e.RoutePattern.RawText == PasswordChange.Route);
        endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Should().NotBeEmpty();
        endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()!.HttpMethods.Should().Equal(HttpMethods.Get);
    }

    private static AuthenticationProperties PasswordProps(string redirect)
    {
        var props = new AuthenticationProperties { RedirectUri = redirect };
        props.Items[PasswordChange.ItemKey] = PasswordChange.UpdatePasswordAction;
        return props;
    }

    private static async Task Remote_failure_of_a_password_change_returns_to_the_safe_url()
    {
        var ctx = Ctx(SignedIn());
        var handled = await PasswordChange.HandleRemoteFailureAsync(ctx, new InvalidOperationException("access_denied"), PasswordProps("/campaigns/3"));
        handled.Should().BeTrue();
        ctx.Response.StatusCode.Should().Be(302);
        ctx.Response.Headers.Location.ToString().Should().Be("/campaigns/3");
    }

    private static async Task Remote_failure_of_a_password_change_with_an_unsafe_url_goes_home()
    {
        var ctx = Ctx(SignedIn());
        await PasswordChange.HandleRemoteFailureAsync(ctx, new InvalidOperationException("x"), PasswordProps("https://evil.example"));
        ctx.Response.Headers.Location.ToString().Should().Be("/");
    }

    private static async Task Remote_failure_of_a_normal_sign_in_is_left_alone()
    {
        var ctx = Ctx(SignedIn());
        var handled = await PasswordChange.HandleRemoteFailureAsync(ctx, new InvalidOperationException("x"), new AuthenticationProperties { RedirectUri = "/" });
        handled.Should().BeFalse();
        ctx.Response.StatusCode.Should().Be(200);
    }

    private static async Task Inactive_account_still_gets_403_on_a_password_change_round_trip()
    {
        var ctx = Ctx(SignedIn());
        var failure = new AccountInactiveException(UserStatus.Disabled);
        var handled = await PasswordChange.HandleRemoteFailureAsync(ctx, failure, PasswordProps("/campaigns/3"));
        handled.Should().BeTrue();
        ctx.Response.StatusCode.Should().Be(403);
        ctx.Response.Headers.Location.ToString().Should().BeEmpty();
    }
}
