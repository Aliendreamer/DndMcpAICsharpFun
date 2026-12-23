using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Popular builds page over the real service: its Save and Delete buttons.</summary>
[Collection("postgres")]
public sealed class BuildsPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private GatedDbFactory _db = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private Task SeedAsync() => new PopularBuildRepository(new TestDb(pg)).AddAsync(new PopularBuild
    {
        Slug = "sorlock",
        Name = "Sorlock",
        Edition = "2024",
        Classes = ["Sorcerer"],
        Tags = [],
        Summary = "s",
        HowItWorks = "h",
        SourceTitle = "t",
        SourceUrl = "https://example.com/x",
        Progression = [],
    }, Ct);

    private IRenderedComponent<CompanionUI.Pages.Builds> Render()
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("admin");
        auth.SetPolicies(AuthPolicies.Admin);
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var repo = new PopularBuildRepository(_db);
        var data = Substitute.For<IClassDataSource>();
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(repo);
        _ctx.Services.AddSingleton(sp => new PopularBuildService(
            repo, sp.GetRequiredService<Microsoft.AspNetCore.Authorization.IAuthorizationService>(), TimeProvider.System,
            new BuildPickValidator(data)));
        _ctx.Services.AddSingleton(new BuildRequirementService(data));
        var cut = _ctx.Render<CompanionUI.Pages.Builds>();
        cut.WaitForAssertion(() => cut.Find(".builds-item"), Wait);
        cut.Do(() => cut.Find(".builds-item").Click());
        cut.WaitForAssertion(() => cut.Find(".builds-detail h2"), Wait);
        return cut;
    }

    private static void Edit(IRenderedComponent<CompanionUI.Pages.Builds> cut)
    {
        cut.Do(() => Button(cut, "Edit").Click());
        cut.WaitForAssertion(() => cut.Find(".builds-form"), Wait);
    }

    private static void AskDelete(IRenderedComponent<CompanionUI.Pages.Builds> cut)
    {
        cut.Do(() => Button(cut, "Delete").Click());
        cut.WaitForAssertion(() => cut.Find(".builds-confirm"), Wait);
    }

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<CompanionUI.Pages.Builds> cut, string text) =>
        cut.FindAll("button").Single(b => b.TextContent.Trim() == text);

    private static string[] Errors(IRenderedComponent<CompanionUI.Pages.Builds> cut) =>
        [.. cut.FindAll(".builds-errors li").Select(e => e.TextContent)];

    [Fact]
    public async Task A_second_press_of_Save_saves_once_and_the_button_unlocks()
    {
        await SeedAsync();
        var cut = Render();
        Edit(cut);
        var before = _db.Calls;
        var gate = _db.Hold();

        cut.Do(() => Button(cut, "Save").Click());
        cut.WaitForAssertion(() => Button(cut, "Save").HasAttribute("disabled").Should().BeTrue(), Wait);
        cut.Do(() => Button(cut, "Save").Click());
        await cut.InvokeAsync(() => { });
        _db.Calls.Should().Be(before + 1);
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".builds-form").Should().BeEmpty(), Wait);
    }

    [Fact]
    public async Task A_refused_save_keeps_the_form_and_lists_the_reasons()
    {
        await SeedAsync();
        var cut = Render();
        Edit(cut);
        cut.Do(() => cut.Find(".builds-form input[type=text]").Input("Not A Slug"));

        cut.Do(() => Button(cut, "Save").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().NotBeEmpty(), Wait);
        cut.Find(".builds-form input[type=text]").GetAttribute("value").Should().Be("Not A Slug");
        Button(cut, "Save").HasAttribute("disabled").Should().BeFalse();
        cut.Do(() => Button(cut, "Cancel").Click());
        cut.WaitForAssertion(() => Errors(cut).Should().BeEmpty(), Wait);
    }

    [Fact]
    public async Task A_failed_save_shows_the_sentence_and_unlocks()
    {
        await SeedAsync();
        var cut = Render();
        Edit(cut);
        _db.Fail();

        cut.Do(() => Button(cut, "Save").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().Equal("Couldn't save the build. Try again."), Wait);
        Button(cut, "Save").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_second_press_of_Delete_deletes_once()
    {
        await SeedAsync();
        var cut = Render();
        AskDelete(cut);
        var before = _db.Calls;
        var gate = _db.Hold();

        cut.Do(() => cut.Find(".builds-confirm .btn--danger").Click());
        cut.WaitForAssertion(() => cut.Find(".builds-confirm .btn--danger").HasAttribute("disabled").Should().BeTrue(), Wait);
        cut.Do(() => cut.Find(".builds-confirm .btn--danger").Click());
        await cut.InvokeAsync(() => { });
        _db.Calls.Should().Be(before + 1);
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".builds-item").Should().BeEmpty(), Wait);
    }

    [Fact]
    public async Task A_failed_delete_shows_the_sentence_and_unlocks()
    {
        await SeedAsync();
        var cut = Render();
        AskDelete(cut);
        _db.Fail();

        cut.Do(() => cut.Find(".builds-confirm .btn--danger").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().Equal("Couldn't delete the build. Try again."), Wait);
        cut.Find(".builds-confirm .btn--danger").HasAttribute("disabled").Should().BeFalse();
    }
}
