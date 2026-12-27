using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.AI;


namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class ConversationNotesWriterTests
{
    private static FakeChatSystem Dnd(IChatClient client) => new(GameSystem.Dnd, client);

    [Fact]
    public async Task Writes_from_the_previous_notes_and_the_new_turns()
    {
        var client = new FakeChatClient { Reply = "  Pip is level 7  " };
        var writer = new ConversationNotesWriter();

        var notes = await writer.WriteAsync(Dnd(client), 
            "Pip is a rogue",
            [new ChatMessage(ChatRole.User, "Pip reached level 7!"), new ChatMessage(ChatRole.Assistant, "Congratulations!")],
            CancellationToken.None);

        notes.Should().Be("Pip is level 7");
        client.LastMessages.Should().HaveCount(2);
        client.LastMessages![0].Role.Should().Be(ChatRole.System);
        client.LastMessages[0].Text.Should().Be(ConversationNotesWriter.NotesSystemFor(GameSystem.Dnd));
        client.LastMessages[1].Role.Should().Be(ChatRole.User);
        var ask = client.LastMessages[1].Text;
        ask.Should().Contain("Current notes:\nPip is a rogue");
        ask.Should().Contain("Player: Pip reached level 7!");
        ask.Should().NotContain("Congratulations!");
    }

    [Fact]
    public async Task An_assistant_reply_ending_in_a_question_yields_only_its_last_sentence()
    {
        var client = new FakeChatClient();
        var writer = new ConversationNotesWriter();

        await writer.WriteAsync(Dnd(client), 
            null,
            [
                new ChatMessage(ChatRole.User, "I play Tamsin."),
                new ChatMessage(ChatRole.Assistant, "Welcome, Tamsin! You might have an Intelligence of 19. What school of magic do you favour?"),
            ],
            CancellationToken.None);

        var ask = client.LastMessages![1].Text;
        ask.Should().Contain("Assistant asked: What school of magic do you favour?");
        ask.Should().NotContain("Intelligence of 19");
        ask.Should().NotContain("Welcome");
    }

    [Fact]
    public async Task A_message_that_only_asks_is_left_out_with_its_reply()
    {
        var client = new FakeChatClient();
        var writer = new ConversationNotesWriter();

        await writer.WriteAsync(Dnd(client), 
            "Pip is a level 6 rogue",
            [
                new ChatMessage(ChatRole.User, "How long is a short rest?"),
                new ChatMessage(ChatRole.Assistant, "At least 1 hour. Anything else?"),
                new ChatMessage(ChatRole.User, "What level am I now that I levelled up?"),
                new ChatMessage(ChatRole.User, "Pip reached level 7!"),
            ],
            CancellationToken.None);

        var ask = client.LastMessages![1].Text;
        ask.Should().NotContain("short rest").And.NotContain("Anything else");
        // A question about the player themselves can carry a fact, so it stays.
        ask.Should().Contain("Player: What level am I now that I levelled up?");
        ask.Should().Contain("Player: Pip reached level 7!");
        ask.Should().Contain("Keep every line of the current notes that is still true");
    }

    [Fact]
    public async Task Only_questions_send_no_new_facts()
    {
        var client = new FakeChatClient();
        var writer = new ConversationNotesWriter();

        await writer.WriteAsync(Dnd(client), 
            "Pip is a level 7 rogue",
            [new ChatMessage(ChatRole.User, "What does fireball do?"), new ChatMessage(ChatRole.Assistant, "8d6 fire damage.")],
            CancellationToken.None);

        client.LastMessages![1].Text.Should().Contain("New player messages:\n(no new facts)");
    }

    [Fact]
    public void Only_asks_is_a_question_without_I_my_we_or_our()
    {
        using var _ = new AssertionScope();
        foreach (var (text, expected) in new[]
        {
            ("How long is a short rest?", true),
            ("Can my rogue use Cunning Action to Dash?", false),
            ("I play a level 3 rogue.", false),
            ("", false),
        })
        {
            ConversationNotesWriter.OnlyAsks(text).Should().Be(expected, $"text '{text}'");
        }
    }

    [Fact]
    public async Task Asks_with_reasoning_off_and_no_tools_and_says_when_there_are_no_notes_yet()
    {
        var client = new FakeChatClient();
        var writer = new ConversationNotesWriter();

        await writer.WriteAsync(Dnd(client), null, [new ChatMessage(ChatRole.User, "Hi")], CancellationToken.None);

        client.LastMessages![1].Text.Should().Contain("(none yet)");
        client.LastOptions!.Tools.Should().BeNullOrEmpty();
        client.LastOptions.MaxOutputTokens.Should().Be(400);
        var raw = client.LastOptions.RawRepresentationFactory!(client) as OllamaSharp.Models.Chat.ChatRequest;
        raw!.Think.Should().NotBeNull();
        raw.Think!.Value.ToBoolean().Should().BeFalse();
    }
}
