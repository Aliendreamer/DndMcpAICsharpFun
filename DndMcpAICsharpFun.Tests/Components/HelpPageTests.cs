using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Auth;
using DndMcpAICsharpFun.CompanionUI.Layout;
using DndMcpAICsharpFun.CompanionUI.Pages.Help;
using DndMcpAICsharpFun.Features.Auth;

namespace DndMcpAICsharpFun.Tests.Components;

public sealed class HelpPageTests
{
    [Fact]
    public async Task Only_an_admin_gets_the_administration_part()
    {
        using var scope = new AssertionScope();
        (await PartIdsAsync(admin: false)).Should().Contain("story").And.NotContain("admin");
        (await PartIdsAsync(admin: true)).Should().Contain("admin");
    }

    [Fact]
    public async Task Every_link_of_the_contents_list_has_its_part()
    {
        await using var ctx = Context(admin: true);

        var page = ctx.Render<HelpPage>();

        var links = page.FindAll("nav a").Select(a => a.GetAttribute("href")).ToList();
        links.Should().NotBeEmpty().And.Equal(page.FindAll("section").Select(s => $"/help#{s.Id}"));
    }

    [Fact]
    public void The_version_shows_a_short_commit_only_when_there_is_one()
    {
        using var scope = new AssertionScope();
        AppVersion.Text("0.9.0+5a22633cdeadbeef").Should().Be("Version 0.9.0 · 5a22633c");
        AppVersion.Text("0.9.0").Should().Be("Version 0.9.0");
    }

    private static async Task<List<string?>> PartIdsAsync(bool admin)
    {
        await using var ctx = Context(admin);
        return [.. ctx.Render<HelpPage>().FindAll("section").Select(s => s.Id)];
    }

    private static BunitContext Context(bool admin)
    {
        var ctx = new BunitContext();
        ctx.ComponentFactories.AddStub<SignedOutGuard>();
        var auth = ctx.AddAuthorization();
        auth.SetAuthorized("someone");
        if (admin) auth.SetPolicies(AuthPolicies.Admin);
        return ctx;
    }
}
