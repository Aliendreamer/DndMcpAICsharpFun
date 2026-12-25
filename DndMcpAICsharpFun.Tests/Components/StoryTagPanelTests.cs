using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Campaigns.Stories.Tagging;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>"Find the tags" in the story panel: the model is a fake that answers when the test says so.</summary>
[Collection("postgres")]
public sealed class StoryTagPanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);
    private const string Plain = "The miller was tied up.";

    private readonly BunitContext _ctx = new();
    private readonly SessionWorld _w = new(pg);
    private readonly SessionsTab.Kept _kept = new() { StoryOpen = true };
    private readonly Held _model = new();

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var db = new TestDb(pg);
        var sessions = new SessionRepository(db, _w.Clock, pg.Gate, _w.Live);
        var stories = StoryWorld.Repository(db, pg, _w);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(sessions);
        _ctx.Services.AddSingleton(new SessionJournal(db, pg.Gate));
        _ctx.Services.AddSingleton(stories);
        _ctx.Services.AddSingleton(new StoryTaggingService(
            stories, new ChatRateLimiter(10, _w.Clock), _model, NullLogger<StoryTaggingService>.Instance));
        _ctx.Services.AddSingleton<TimeProvider>(_w.Clock);
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    /// <summary>Answers when released, also after the request was cancelled, as a late answer would.</summary>
    private sealed class Held : IChatClient
    {
        public TaskCompletionSource Answer { get; set; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public CancellationToken Token { get; private set; }

        /// <summary>One release per request: nothing renders when the model is asked, so the test waits for it.</summary>
        public SemaphoreSlim Asked { get; } = new(0);

        public async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Token = cancellationToken;
            Asked.Release();
            await Answer.Task;
            return new ChatResponse(new ChatMessage(
                ChatRole.Assistant, """{"parts":[{"kind":"history","title":"The mill","from":1,"to":1}]}"""));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose()
        {
        }
    }

    private IRenderedComponent<SessionsTab> Render(long campaign)
    {
        var cut = _ctx.Render<SessionsTab>(p => p
            .Add(c => c.CampaignId, campaign)
            .Add(c => c.UserId, OwnerId)
            .Add(c => c.CanWrite, true)
            .Add(c => c.State, _kept));
        cut.WaitForAssertion(() => cut.Find(".story-panel textarea"), Wait);
        return cut;
    }

    private static AngleSharp.Dom.IElement? Button(IRenderedComponent<SessionsTab> cut, string text) =>
        cut.FindAll("button").FirstOrDefault(b => b.TextContent.Trim() == text);

    private static Task PressAsync(IRenderedComponent<SessionsTab> cut, string text) =>
        cut.InvokeAsync(() => Button(cut, text)!.Click());

    private static Task TypeAsync(IRenderedComponent<SessionsTab> cut, string text) =>
        cut.InvokeAsync(() => cut.Find(".story-panel textarea").Input(text));

    private static string Box(IRenderedComponent<SessionsTab> cut) =>
        cut.Find(".story-panel textarea").GetAttribute("value") ?? "";

    [Fact]
    public async Task The_result_lands_in_the_box_and_back_brings_the_text_until_the_DM_types()
    {
        var c = await _w.CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        Button(cut, SessionText.FindTags).Should().BeNull("there is no text");
        await TypeAsync(cut, "#history Mine\ntext");
        Button(cut, SessionText.FindTags).Should().BeNull("the text has tags");
        await TypeAsync(cut, Plain);
        await PressAsync(cut, SessionText.ReadStory);
        cut.WaitForAssertion(() => cut.Find(".story-line"), Wait);

        _model.Answer.SetResult();
        await PressAsync(cut, SessionText.FindTags);

        cut.WaitForAssertion(() => Box(cut).Should().Contain("#history The mill").And.Contain(Plain), Wait);
        _kept.Story.Should().Be(Box(cut));
        cut.FindAll(".story-line").Should().BeEmpty("the preview was of another text");
        Button(cut, SessionText.FindTags).Should().BeNull();

        // Another tab and back.
        var again = Render(c);
        await PressAsync(again, SessionText.BackToText);
        Box(again).Should().Be(Plain);

        await PressAsync(again, SessionText.FindTags);
        again.WaitForAssertion(() => Button(again, SessionText.BackToText).Should().NotBeNull(), Wait);
        await TypeAsync(again, Box(again) + "\nmore");
        Button(again, SessionText.BackToText).Should().BeNull();

        // As long as a story may be: the tags put it over.
        await TypeAsync(again, new string('a', StoryPlanner.TextMax));
        again.Markup.Should().NotContain(SessionText.TagTooLong);
        await PressAsync(again, SessionText.FindTags);
        again.WaitForAssertion(() => again.Markup.Should().Contain(SessionText.TagTooLong), Wait);
        Button(again, SessionText.BackToText).Should().NotBeNull();
    }

    [Fact]
    public async Task Text_typed_meanwhile_is_never_replaced()
    {
        var c = await _w.CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await TypeAsync(cut, Plain);

        await PressAsync(cut, SessionText.FindTags);
        (await _model.Asked.WaitAsync(Wait, Xunit.TestContext.Current.CancellationToken)).Should().BeTrue();
        await TypeAsync(cut, "Something else.");
        _model.Answer.SetResult();

        cut.WaitForAssertion(() => cut.Markup.Should().Contain(SessionText.TagTyped), Wait);
        Box(cut).Should().Be("Something else.");
        Button(cut, SessionText.BackToText).Should().BeNull();
    }

    [Fact]
    public async Task Cancel_and_leaving_the_panel_stop_the_request_and_a_late_answer_changes_nothing()
    {
        var c = await _w.CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await TypeAsync(cut, Plain);
        await PressAsync(cut, SessionText.FindTags);
        (await _model.Asked.WaitAsync(Wait, Xunit.TestContext.Current.CancellationToken)).Should().BeTrue();

        await PressAsync(cut, SessionText.CancelTags);
        _model.Token.IsCancellationRequested.Should().BeTrue();
        _model.Answer.SetResult();
        cut.WaitForAssertion(() => Button(cut, SessionText.FindTags)!.HasAttribute("disabled").Should().BeFalse(), Wait);
        Box(cut).Should().Be(Plain);

        _model.Answer = new(TaskCreationOptions.RunContinuationsAsynchronously);
        await PressAsync(cut, SessionText.FindTags);
        (await _model.Asked.WaitAsync(Wait, Xunit.TestContext.Current.CancellationToken)).Should().BeTrue();
        await PressAsync(cut, SessionText.CloseStory);

        _model.Token.IsCancellationRequested.Should().BeTrue();
        _model.Answer.SetResult();
        // The answer's continuation runs before this.
        await cut.InvokeAsync(() => { });
        _kept.Story.Should().Be(Plain);
    }
}