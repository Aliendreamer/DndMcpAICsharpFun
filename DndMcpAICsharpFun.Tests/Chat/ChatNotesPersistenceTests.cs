using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Chat;

[Collection("postgres")]
public sealed class ChatNotesPersistenceTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly DateTimeOffset Stamp = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
    private readonly ChatRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly DndChatServiceTests _factory = new();
    private readonly FakeChatClient _client = new();
    private readonly FakeChatClient _writerClient = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _factory.Dispose();
        return ValueTask.CompletedTask;
    }

    private DndChatService NewService(long user = 1) =>
        _factory.CreateService(
            _client,
            httpContextAccessor: DndChatServiceTests.AuthenticatedAs(user),
            notesWriter: new ConversationNotesWriter(_writerClient),
            chatRepository: _repo);

    private async Task PersistTurnsAsync(int count)
    {
        var start = DateTime.UtcNow.AddMinutes(-count - 10);
        for (var i = 1; i <= count; i++)
            await _repo.AddAsync(new ChatTurn
            {
                UserId = 1,
                Role = i % 2 == 1 ? "user" : "assistant",
                Content = $"m{i}",
                CreatedAt = start.AddSeconds(i),
            });
    }

    private static bool IsNotes(ChatMessage m) =>
        m.Role == ChatRole.System && (m.Text ?? "").StartsWith("Notes on this conversation");

    [Fact]
    public async Task Assistant_turn_persists_trace_id()
    {
        using var _ = pg.Session.RunAsUser(1);
        using var listener = new System.Diagnostics.ActivityListener
        {
            ShouldListenTo = s => s.Name == DndMcpAICsharpFun.Infrastructure.AiTelemetry.SourceName,
            Sample = (ref System.Diagnostics.ActivityCreationOptions<System.Diagnostics.ActivityContext> _) =>
                System.Diagnostics.ActivitySamplingResult.AllData,
        };
        System.Diagnostics.ActivitySource.AddActivityListener(listener);
        var svc = NewService();

        (await svc.SendAsync("What does fireball do?", false, CancellationToken.None)).Should().BeTrue();

        var turns = await _repo.GetHistoryAsync(1, GameSystem.Dnd);
        turns.Single(t => t.Role == "user").TraceId.Should().BeNull();
        var traceId = turns.Single(t => t.Role == "assistant").TraceId;
        traceId.Should().MatchRegex("^[0-9a-f]{32}$");
        svc.History.Last().AdditionalProperties![ChatTraceLink.Key].Should().Be(traceId);
    }

    [Fact]
    public async Task LoadHistory_restores_sources_and_cards()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.AddAsync(new ChatTurn { UserId = 1, Role = "user", Content = "q", CreatedAt = DateTime.UtcNow.AddMinutes(-2) });
        await _repo.AddAsync(new ChatTurn
        {
            UserId = 1,
            Role = "assistant",
            Content = "a",
            CreatedAt = DateTime.UtcNow.AddMinutes(-1),
            Sources = [new ChatSource("PHB", 228)],
            Cards = ["goblin-id"],
        });

        var svc = NewService();
        await svc.LoadHistoryAsync();

        ChatSources.Of(svc.History[1]).Should().Equal(new ChatSource("PHB", 228));
        ChatSources.Of(svc.History[0]).Should().BeEmpty();
        ChatCards.Of(svc.History[1]).Should().Equal("goblin-id");
        ChatCards.Of(svc.History[0]).Should().BeEmpty();
    }

    [Fact]
    public async Task Notes_survive_a_reload()
    {
        using var _ = pg.Session.RunAsUser(1);
        await PersistTurnsAsync(12);
        await _repo.SaveNotesAsync(1, GameSystem.Dnd, "Sera has Charisma 16", 8);
        var svc = NewService();

        await svc.LoadHistoryAsync();
        await svc.SendAsync("note the aura bonus", false, CancellationToken.None);

        var sent = _client.LastMessages!;
        sent[1].Text.Should().StartWith("Notes on this conversation so far").And.Contain("Sera has Charisma 16");
        sent.Skip(3).Select(m => m.Text).Should().Equal("m9", "m10", "m11", "m12", "note the aura bonus");
        _writerClient.LastMessages.Should().BeNull();
    }

    [Fact]
    public async Task A_reload_past_the_load_cap_keeps_the_window_in_range()
    {
        using var _ = pg.Session.RunAsUser(1);
        await PersistTurnsAsync(60);
        await _repo.SaveNotesAsync(1, GameSystem.Dnd, "Sera has Charisma 16", 50);
        var svc = NewService();

        await svc.LoadHistoryAsync(maxTurns: 40);
        await svc.SendAsync("note the aura bonus", false, CancellationToken.None);

        var sent = _client.LastMessages!;
        sent[0].Role.Should().Be(ChatRole.System);
        sent[1].Text.Should().StartWith("Notes on this conversation so far");
        var history = sent.Skip(3).Select(m => m.Text).ToList();
        history.Should().HaveCountLessThanOrEqualTo(12);
        history.Should().Equal(Enumerable.Range(51, 10).Select(i => $"m{i}").Append("note the aura bonus"));
        _writerClient.LastMessages.Should().BeNull();
    }

    [Fact]
    public async Task The_unsaved_greeting_does_not_make_the_notes_skip_a_saved_message()
    {
        using var _ = pg.Session.RunAsUser(1);
        var first = NewService();
        first.AddGreeting();
        for (var i = 1; i <= 5; i++)
            await first.SendAsync($"note p{i}", false, CancellationToken.None);
        await first.NotesTask!.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        // Same page: the window after the notes starts at the fourth prompt.
        await first.SendAsync("note p6", false, CancellationToken.None);
        _client.LastMessages!.Where(m => m.Role == ChatRole.User).Select(m => m.Text)
            .Should().Equal("note p4", "note p5", "note p6");

        var reloaded = NewService();
        await reloaded.LoadHistoryAsync();
        await reloaded.SendAsync("note p7", false, CancellationToken.None);

        _client.LastMessages!.Where(m => m.Role == ChatRole.User).Select(m => m.Text)
            .Should().Equal("note p4", "note p5", "note p6", "note p7");
    }

    [Fact]
    public async Task Clear_deletes_the_notes()
    {
        using var _ = pg.Session.RunAsUser(1);
        await PersistTurnsAsync(12);
        await _repo.SaveNotesAsync(1, GameSystem.Dnd, "Sera has Charisma 16", 8);
        var svc = NewService();
        await svc.LoadHistoryAsync();

        await svc.ClearAsync();
        await svc.SendAsync("hello", false, CancellationToken.None);

        (await _repo.GetNotesAsync(1, GameSystem.Dnd)).Should().BeNull();
        svc.Notes.Should().BeNull();
        _client.LastMessages!.Should().NotContain(m => IsNotes(m));
    }

    [Fact]
    public async Task Notes_are_saved_for_the_user_and_get_their_own_trace()
    {
        // The source is the whole process's and other classes write notes too: a user of this test's own tells them apart.
        const long user = 4711;
        using var _ = pg.Session.RunAsUser(user);
        var started = new List<System.Diagnostics.Activity>();
        using var listener = new System.Diagnostics.ActivityListener
        {
            ShouldListenTo = s => s.Name == DndMcpAICsharpFun.Infrastructure.AiTelemetry.SourceName,
            Sample = (ref System.Diagnostics.ActivityCreationOptions<System.Diagnostics.ActivityContext> _) =>
                System.Diagnostics.ActivitySamplingResult.AllData,
            ActivityStarted = a => { lock (started) started.Add(a); },
        };
        System.Diagnostics.ActivitySource.AddActivityListener(listener);
        var svc = NewService(user);
        for (var i = 1; i <= 5; i++)
            await svc.SendAsync($"note p{i}", false, CancellationToken.None);

        await svc.NotesTask!.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        (await _repo.GetNotesAsync(user, GameSystem.Dnd)).Should().NotBeNull();
        List<System.Diagnostics.Activity> own;
        lock (started)
            own = [.. started.Where(a => a.GetTagItem(DndMcpAICsharpFun.Infrastructure.Telemetry.TurnTracing.UserKey) as string == "4711")];
        var turnIds = own.Where(a => a.OperationName == "chat turn").Select(a => a.TraceId).ToList();
        var notes = own.Single(a => a.OperationName == "conversation notes");
        turnIds.Should().NotBeEmpty().And.NotContain(notes.TraceId);
        notes.Parent.Should().BeNull();
    }

    [Fact]
    public async Task Clear_while_notes_are_written_stores_no_notes()
    {
        using var _ = pg.Session.RunAsUser(1);
        var gated = new DndChatServiceTests.GatedChatClient("Pip is level 7");
        var svc = _factory.CreateService(
            _client,
            httpContextAccessor: DndChatServiceTests.AuthenticatedAs(1),
            notesWriter: new ConversationNotesWriter(gated),
            chatRepository: _repo);
        for (var i = 1; i <= 5; i++)
            await svc.SendAsync($"note p{i}", false, CancellationToken.None);
        var running = svc.NotesTask!;

        await svc.ClearAsync();
        gated.Open();
        await running.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        (await _repo.GetNotesAsync(1, GameSystem.Dnd)).Should().BeNull();
        svc.Notes.Should().BeNull();
    }

    [Fact]
    public async Task A_viewing_chat_turn_answers_and_saves_nothing()
    {
        using (pg.Session.RunAsUser(1)) await _repo.SaveNotesAsync(1, GameSystem.Dnd, "old notes", 0);
        var svc = _factory.CreateService(
            _client,
            httpContextAccessor: DndChatServiceTests.AuthenticatedAs(1),
            notesWriter: new ConversationNotesWriter(_writerClient),
            chatRepository: _repo,
            session: pg.Session);

        using (pg.Session.RunAsUser(1, readOnly: true))
        {
            await svc.LoadHistoryAsync();
            for (var i = 1; i <= 5; i++)
                (await svc.SendAsync($"look p{i}", false, CancellationToken.None)).Should().BeTrue();
        }

        svc.History.Should().HaveCount(10, "the turn still ran and the answers were added");
        svc.NotesTask.Should().BeNull("no notes write was started");
        _writerClient.LastMessages.Should().BeNull("the notes writer was never asked");
        using var _ = pg.Session.RunAsUser(1);
        (await _repo.GetHistoryAsync(1, GameSystem.Dnd)).Should().BeEmpty("no ChatTurn row was written");
        (await _repo.GetNotesAsync(1, GameSystem.Dnd))!.Notes.Should().Be("old notes");
    }

    [Fact]
    public async Task Clearing_during_a_view_is_refused_and_changes_nothing()
    {
        using (pg.Session.RunAsUser(1))
        {
            await PersistTurnsAsync(4);
            await _repo.SaveNotesAsync(1, GameSystem.Dnd, "old notes", 2);
        }
        var svc = _factory.CreateService(
            _client,
            httpContextAccessor: DndChatServiceTests.AuthenticatedAs(1),
            notesWriter: new ConversationNotesWriter(_writerClient),
            chatRepository: _repo,
            session: pg.Session);

        using (pg.Session.RunAsUser(1, readOnly: true))
        {
            await svc.LoadHistoryAsync();
            var count = svc.History.Count;

            var clear = () => svc.ClearAsync();

            await clear.Should().ThrowAsync<DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.LookOnlyException>();
            svc.History.Should().HaveCount(count);
            svc.Notes.Should().Be("old notes");
        }

        using var _ = pg.Session.RunAsUser(1);
        (await _repo.GetHistoryAsync(1, GameSystem.Dnd)).Should().HaveCount(4);
        (await _repo.GetNotesAsync(1, GameSystem.Dnd))!.Notes.Should().Be("old notes");
    }

}