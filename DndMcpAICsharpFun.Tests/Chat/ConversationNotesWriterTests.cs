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
        ask.Should().Contain("Assistant: Congratulations!");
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