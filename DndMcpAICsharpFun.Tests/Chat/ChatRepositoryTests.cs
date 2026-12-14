using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Chat;

[Collection("postgres")]
public sealed class ChatRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly ChatRepository _repo = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task Saves_and_replays_turns_in_chronological_order()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.AddAsync(new ChatTurn { UserId = 1, Role = "user", Content = "What is fireball?", CreatedAt = DateTime.UtcNow });
        await _repo.AddAsync(new ChatTurn { UserId = 1, Role = "assistant", Content = "A 3rd-level evocation.", CreatedAt = DateTime.UtcNow.AddSeconds(1) });

        var history = await _repo.GetHistoryAsync(1);

        history.Should().HaveCount(2);
        history[0].Role.Should().Be("user");
        history[0].Content.Should().Be("What is fireball?");
        history[1].Role.Should().Be("assistant");
    }

    [Fact]
    public async Task Sources_round_trip()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.AddAsync(new ChatTurn
        {
            UserId = 1,
            Role = "assistant",
            Content = "a",
            CreatedAt = DateTime.UtcNow,
            Sources = [new ChatSource("PHB", 228), new ChatSource("XGE", 85)],
        });

        var history = await _repo.GetHistoryAsync(1);

        history.Should().ContainSingle().Which.Sources.Should()
            .Equal(new ChatSource("PHB", 228), new ChatSource("XGE", 85));
    }

    [Fact]
    public async Task Old_turn_has_null_sources()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.AddAsync(new ChatTurn { UserId = 1, Role = "assistant", Content = "a", CreatedAt = DateTime.UtcNow });

        (await _repo.GetHistoryAsync(1)).Should().ContainSingle().Which.Sources.Should().BeNull();
    }

    [Fact]
    public async Task Cards_round_trip()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.AddAsync(new ChatTurn
        {
            UserId = 1,
            Role = "assistant",
            Content = "a",
            CreatedAt = DateTime.UtcNow,
            Cards = ["id-1", "id-2"],
        });

        (await _repo.GetHistoryAsync(1)).Should().ContainSingle().Which.Cards.Should().Equal("id-1", "id-2");
    }

    [Fact]
    public async Task Old_turn_has_null_cards()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.AddAsync(new ChatTurn { UserId = 1, Role = "assistant", Content = "a", CreatedAt = DateTime.UtcNow });

        (await _repo.GetHistoryAsync(1)).Should().ContainSingle().Which.Cards.Should().BeNull();
    }

    [Fact]
    public async Task GetHistory_scopes_to_the_user()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.AddAsync(new ChatTurn { UserId = 1, Role = "user", Content = "mine", CreatedAt = DateTime.UtcNow });
        using (pg.Session.RunAsUser(2))
        {
            await _repo.AddAsync(new ChatTurn { UserId = 2, Role = "user", Content = "theirs", CreatedAt = DateTime.UtcNow });

            (await _repo.GetHistoryAsync(2)).Should().ContainSingle(t => t.Content == "theirs");
        }
    }

    [Fact]
    public async Task DeleteConversation_removes_only_the_users_scoped_turns()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.AddAsync(new ChatTurn { UserId = 1, Role = "user", Content = "a", CreatedAt = DateTime.UtcNow });
        await _repo.AddAsync(new ChatTurn { UserId = 1, Role = "assistant", Content = "b", CreatedAt = DateTime.UtcNow.AddSeconds(1) });
        using (pg.Session.RunAsUser(2))
            await _repo.AddAsync(new ChatTurn { UserId = 2, Role = "user", Content = "theirs", CreatedAt = DateTime.UtcNow });
        await _repo.AddAsync(new ChatTurn { UserId = 1, CampaignId = 5, Role = "user", Content = "scoped", CreatedAt = DateTime.UtcNow });

        await _repo.DeleteConversationAsync(1);

        (await _repo.GetHistoryAsync(1)).Should().BeEmpty();
        using (pg.Session.RunAsUser(2))
            (await _repo.GetHistoryAsync(2)).Should().ContainSingle(t => t.Content == "theirs");
        (await _repo.GetHistoryAsync(1, campaignId: 5)).Should().ContainSingle(t => t.Content == "scoped");
    }

    [Fact]
    public async Task Saving_notes_twice_keeps_one_row_with_the_newest_text()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.SaveNotesAsync(1, "a", 10);
        await _repo.SaveNotesAsync(1, "b", 20);

        var notes = await _repo.GetNotesAsync(1);

        notes.Should().NotBeNull();
        notes!.Notes.Should().Be("b");
        notes.CoveredMessages.Should().Be(20);
        await using var db = pg.NewContext();
        db.ChatNotes.Count(n => n.UserId == 1).Should().Be(1);
    }

    [Fact]
    public async Task Notes_are_scoped_to_the_conversation()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.SaveNotesAsync(1, "plain", 5);
        await _repo.SaveNotesAsync(1, "campaign", 6, campaignId: 7);
        using (pg.Session.RunAsUser(2))
            await _repo.SaveNotesAsync(2, "other user", 7);

        (await _repo.GetNotesAsync(1))!.Notes.Should().Be("plain");
        (await _repo.GetNotesAsync(1, 7))!.Notes.Should().Be("campaign");
        using (pg.Session.RunAsUser(2))
            (await _repo.GetNotesAsync(2))!.Notes.Should().Be("other user");
        using (pg.Session.RunAsUser(3))
            (await _repo.GetNotesAsync(3)).Should().BeNull();
    }

    [Fact]
    public async Task Deleting_a_conversation_deletes_its_notes_only()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.SaveNotesAsync(1, "plain", 5);
        await _repo.SaveNotesAsync(1, "campaign", 6, campaignId: 7);

        await _repo.DeleteConversationAsync(1);

        (await _repo.GetNotesAsync(1)).Should().BeNull();
        (await _repo.GetNotesAsync(1, 7)).Should().NotBeNull();
    }
}