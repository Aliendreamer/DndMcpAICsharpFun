using System.Security.Claims;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Langfuse;
using DndMcpAICsharpFun.Tests.Chat;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using ChatPage = DndMcpAICsharpFun.CompanionUI.Pages.Chat;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The chat page's tabs, one per game, with a second game made up for the test.</summary>
[Collection("postgres")]
public sealed class ChatPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly DndChatServiceTests _factory = new();
    private readonly DndChatServiceTests.GatedChatClient _cosmere = new("cosmere-answer");
    private readonly ChatRepository _chat = new(new TestDb(pg), TimeProvider.System);
    private long _user;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _user = 1;
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        _factory.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<ChatPage> Render(string query = "")
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("mira");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, _user.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(_factory.CreateService(
            new FakeChatClient { Reply = "dnd-answer" },
            httpContextAccessor: DndChatServiceTests.AuthenticatedAs(_user), chatRepository: _chat,
            otherSystems: [new FakeChatSystem(GameSystem.Cosmere, _cosmere)]));
        _ctx.Services.AddSingleton(new ChatCardLoader(
            Substitute.For<IEntityRetrievalService>(), Microsoft.Extensions.Logging.Abstractions.NullLogger<ChatCardLoader>.Instance));
        _ctx.Services.AddSingleton(Options.Create(new LangfuseOptions()));
        _ctx.Services.AddSingleton(new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.SetRendererInfo(new RendererInfo("Server", isInteractive: true));
        if (query.Length > 0)
            _ctx.Services.GetRequiredService<NavigationManager>().NavigateTo(query);
        var cut = _ctx.Render<ChatPage>();
        cut.WaitForAssertion(() => cut.Find(".messages .bubble"), Wait);
        return cut;
    }

    private static void Open(IRenderedComponent<ChatPage> cut, GameSystem game) =>
        cut.Do(() => cut.Find($"#tab-{game.WireName()}").Click());

    private static string[] Messages(IRenderedComponent<ChatPage> cut) =>
        [.. cut.FindAll(".messages .bubble").Select(b => b.TextContent.Trim())];

    private static string Typed(IRenderedComponent<ChatPage> cut) => cut.Find("textarea").GetAttribute("value") ?? "";

    private static void Type(IRenderedComponent<ChatPage> cut, string text) => cut.Do(() => cut.Find("textarea").Input(text));

    [Fact]
    public void Each_tab_keeps_its_own_typed_text()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        Type(cut, "half a question");

        Open(cut, GameSystem.Cosmere);
        cut.WaitForAssertion(() => Typed(cut).Should().BeEmpty(), Wait);
        Type(cut, "another one");
        Open(cut, GameSystem.Dnd);

        cut.WaitForAssertion(() => Typed(cut).Should().Be("half a question"), Wait);
    }

    [Fact]
    public void An_answer_that_arrives_after_a_change_of_tab_is_shown_only_where_it_was_asked()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        Open(cut, GameSystem.Cosmere);
        cut.WaitForAssertion(() => Messages(cut).Should().ContainSingle(), Wait);
        Type(cut, "cosmere-question");
        cut.Do(() => cut.Find("button.chat-send").Click());

        Open(cut, GameSystem.Dnd);
        cut.WaitForAssertion(() => Messages(cut).Should().NotContain("cosmere-question"), Wait);
        cut.Find("button.chat-send").HasAttribute("disabled").Should().BeTrue("one answer at a time");
        _cosmere.Open();
        cut.WaitForAssertion(() => cut.Find("button.chat-send").HasAttribute("disabled").Should().BeFalse(), Wait);

        Messages(cut).Should().NotContain(["cosmere-question", "cosmere-answer"]);
        Open(cut, GameSystem.Cosmere);
        cut.WaitForAssertion(() => Messages(cut).Should().Contain(["cosmere-question", "cosmere-answer"]), Wait);
    }

    [Fact]
    public async Task The_page_opens_where_the_player_last_wrote_unless_the_link_brings_a_DnD_question()
    {
        using var _ = pg.Session.RunAsUser(_user);
        await _chat.AddAsync(new ChatTurn
        {
            UserId = _user,
            GameSystem = GameSystem.Cosmere,
            Role = "user",
            Content = "newest",
        });

        var opened = Render();
        opened.WaitForAssertion(() => Messages(opened).Should().Equal("newest"), Wait);

        _ctx.Services.GetRequiredService<NavigationManager>().NavigateTo("/?prompt=level&levelup=99&target=3");
        var linked = _ctx.Render<ChatPage>();

        linked.WaitForAssertion(() => Typed(linked).Should().Be("level"), Wait);
        linked.Find($"#tab-{GameSystem.Dnd.WireName()}").GetAttribute("aria-selected").Should().Be("true");
    }
}