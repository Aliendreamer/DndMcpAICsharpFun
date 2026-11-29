using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Tests.TestDoubles;

using FluentAssertions;

using Microsoft.Extensions.AI;


namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class ConversationNotesWriterTests
{
    [Fact]
    public async Task Writes_from_the_previous_notes_and_the_new_turns()
    {
        var client = new FakeChatClient { Reply = "  Pip is level 7  " };
        var writer = new ConversationNotesWriter(client);

        var notes = await writer.WriteAsync(
            "Pip is a rogue",
            [new ChatMessage(ChatRole.User, "Pip reached level 7!"), new ChatMessage(ChatRole.Assistant, "Congratulations!")],
            CancellationToken.None);

        notes.Should().Be("Pip is level 7");
        client.LastMessages.Should().HaveCount(2);
        client.LastMessages![0].Role.Should().Be(ChatRole.System);
        client.LastMessages[0].Text.Should().Be(ConversationNotesWriter.NotesSystem);
        client.LastMessages[1].Role.Should().Be(ChatRole.User);
        var ask = client.LastMessages[1].Text;
        ask.Should().Contain("Current notes:\nPip is a rogue");
        ask.Should().Contain("Player: Pip reached level 7!");
        ask.Should().NotContain("Congratulations!");
    }

    [Fact]
    public async Task Assistant_text_that_is_not_a_question_is_left_out()
    {
        var client = new FakeChatClient();
        var writer = new ConversationNotesWriter(client);

        await writer.WriteAsync(
            null,
            [new ChatMessage(ChatRole.User, "I play Tamsin."), new ChatMessage(ChatRole.Assistant, "You might carry a Staff of Embers.")],
            CancellationToken.None);

        var ask = client.LastMessages![1].Text;
        ask.Should().Contain("Player: I play Tamsin.");
        ask.Should().NotContain("Staff of Embers");
        ask.Should().NotContain("Assistant");
    }

    [Fact]
    public async Task An_assistant_reply_ending_in_a_question_yields_only_its_last_sentence()
    {
        var client = new FakeChatClient();
        var writer = new ConversationNotesWriter(client);

        await writer.WriteAsync(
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
    public async Task First_notes_say_none_yet()
    {
        var client = new FakeChatClient();
        var writer = new ConversationNotesWriter(client);

        await writer.WriteAsync(null, [new ChatMessage(ChatRole.User, "Hi")], CancellationToken.None);

        client.LastMessages![1].Text.Should().Contain("(none yet)");
    }

    [Fact]
    public async Task Asks_with_reasoning_off_and_no_tools()
    {
        var client = new FakeChatClient();
        var writer = new ConversationNotesWriter(client);

        await writer.WriteAsync(null, [new ChatMessage(ChatRole.User, "Hi")], CancellationToken.None);

        client.LastOptions!.Tools.Should().BeNullOrEmpty();
        client.LastOptions.MaxOutputTokens.Should().Be(400);
        var raw = client.LastOptions.RawRepresentationFactory!(client) as OllamaSharp.Models.Chat.ChatRequest;
        raw!.Think.Should().NotBeNull();
        raw.Think!.Value.ToBoolean().Should().BeFalse();
    }
}