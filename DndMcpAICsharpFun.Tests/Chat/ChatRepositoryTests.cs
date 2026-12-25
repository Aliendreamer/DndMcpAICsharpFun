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
    public async Task The_recent_history_is_the_newest_turns_in_order_and_counts_the_older_ones()
    {
        using var _ = pg.Session.RunAsUser(1);
        var start = DateTimeOffset.UtcNow;
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(start);
        var repo = new ChatRepository(new TestDb(pg), clock);
        for (var i = 1; i <= 7; i++)
        {
            await repo.AddAsync(new ChatTurn { UserId = 1, Role = i % 2 == 1 ? "user" : "assistant", Content = $"m{i}" });
            clock.Advance(TimeSpan.FromSeconds(1));
        }
        await repo.AddAsync(new ChatTurn { UserId = 1, CampaignId = 5, Role = "user", Content = "scoped" });

        var recent = await repo.GetRecentHistoryAsync(1, 3);

        recent.Turns.Select(t => t.Content).Should().Equal("m5", "m6", "m7");
        (recent.Older, recent.OlderUserTurns).Should().Be((4, 2));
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