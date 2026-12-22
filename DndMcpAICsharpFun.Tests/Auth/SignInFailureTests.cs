using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Auth;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Auth;

public sealed class SignInFailureTests
{
    private static async Task<(int Status, string? Type, string Body)> AnswerAsync(AuthenticationProperties? props)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var sp = new ServiceCollection().AddLogging().BuildServiceProvider();
        var http = new DefaultHttpContext { RequestServices = sp };
        http.Response.Body = new MemoryStream();

        await SignInFailure.AnswerAsync(http, new AuthenticationFailureException("Correlation failed."), props);

        http.Response.Body.Position = 0;
        return (http.Response.StatusCode, http.Response.ContentType, await new StreamReader(http.Response.Body).ReadToEndAsync(ct));
    }

    [Fact]
    public async Task A_sign_in_that_waited_too_long_gets_a_page_with_a_way_back_in()
    {
        var (status, type, body) = await AnswerAsync(new AuthenticationProperties { RedirectUri = "/campaigns/7?tab=notes" });

        status.Should().Be(StatusCodes.Status400BadRequest);
        type.Should().Be("text/html; charset=utf-8");
        body.Should().Contain("Sign-in didn't finish")
            .And.Contain("href=\"/login?returnUrl=%2Fcampaigns%2F7%3Ftab%3Dnotes\"")
            .And.NotContain("Correlation");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("https://evil.example/")]
    [InlineData("//evil.example")]
    public async Task The_way_back_in_never_leaves_the_app(string? target)
    {
        var (_, _, body) = await AnswerAsync(target is null ? null : new AuthenticationProperties { RedirectUri = target });

        body.Should().Contain("href=\"/login?returnUrl=%2F\"").And.NotContain("evil");
    }
}
