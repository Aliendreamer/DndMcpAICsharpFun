using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Scenes;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Scenes tab over the made-up rules: resisting costs 1 or 3 focus; the example "Short" needs 2 successes, 1 failure.</summary>
[Collection("postgres")]
public sealed class CosmereScenePanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly MadeUpHandbook _book = new();
    private readonly SessionWorld _w = new(pg);
    private readonly CosmereSceneRepository _repo = new(new TestDb(pg));
    private long _campaign;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(_repo);
        _ctx.Services.AddSingleton(_book.Heroes(new CosmereHeroRepository(new TestDb(pg), TimeProvider.System)));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    private static AngleSharp.Dom.IElement? Button(IRenderedComponent<CosmereScenePanel> page, string text) => page.FindAll("button")
        .FirstOrDefault(b => (b.TextContent.Trim() == text || b.GetAttribute("aria-label") == text) && !b.HasAttribute("disabled"));

    private static void Press(IRenderedComponent<CosmereScenePanel> page, string text)
    {
        page.WaitForAssertion(() => (Button(page, text) is not null).Should().BeTrue("there is a button {0}", text));
        page.Do(() => Button(page, text)!.Click());
    }

    [Fact]
    public async Task A_DM_counts_an_endeavor_with_the_books_numbers_and_an_NPCs_focus()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var page = _ctx.Render<CosmereScenePanel>(p => p.Add(c => c.CampaignId, _campaign).Add(c => c.World, CosmereWorld.Stormlight));

        Press(page, "+ Endeavor");
        page.Do(() => page.Find("form input, .cf-form input").Change("The gate"));
        page.Do(() => page.Find("select").Change("Short"));
        Press(page, "Save");
        Press(page, "Successes of The gate: one more");
        page.WaitForAssertion(() => page.Markup.Contains("Successes 1 of 2").Should().BeTrue());
        Press(page, "Successes of The gate: one more");
        page.WaitForAssertion(() => page.Markup.Contains("The goal is reached.").Should().BeTrue());

        Press(page, "+ Conversation");
        page.Do(() => page.Find(".cf-form input").Change("At the inn"));
        Press(page, "Save");
        page.WaitForAssertion(() => page.FindAll(".scene-add").Count.Should().Be(1));
        page.Do(() => page.Find(".scene-add input").Input("Warden"));
        Press(page, "Add");
        Press(page, "Resist, strong: −3 for Warden");
        page.WaitForAssertion(() => page.Markup.Contains("focus 1 of 4").Should().BeTrue());

        using var scope = new AssertionScope();
        Button(page, "Resist, strong: −3 for Warden").Should().BeNull("one focus doesn't pay for three");
        page.Find(".scene-add input").GetAttribute("value").Should().BeNullOrEmpty("the name was added");
        (await _repo.InCampaignAsync(_campaign, Ct)).Select(s => s.Name).Should().Equal("The gate", "At the inn");
    }

    [Fact]
    public async Task A_name_being_typed_stays_when_another_DM_adds_someone()
    {
        await _w.AsAsync(OwnerId, () => _repo.AddAsync(_campaign, "At the inn", SceneState.Conversation, Ct));
        using var _ = pg.Session.RunAsUser(OwnerId);
        var page = _ctx.Render<CosmereScenePanel>(p => p.Add(c => c.CampaignId, _campaign).Add(c => c.World, CosmereWorld.Stormlight));
        page.WaitForAssertion(() => page.FindAll(".scene-add").Count.Should().Be(1));
        page.Do(() => page.Find(".scene-add input").Input("Ward"));

        var id = (await _repo.InCampaignAsync(_campaign, Ct)).Single().Id;
        await _repo.StepAsync(_campaign, id, new AddTalker("Clerk", 2), Ct);
        await page.InvokeAsync(page.Instance.ReloadFromLiveAsync);

        page.WaitForAssertion(() => page.Markup.Contains("Clerk").Should().BeTrue());
        page.Find(".scene-add input").GetAttribute("value").Should().Be("Ward");
    }
}