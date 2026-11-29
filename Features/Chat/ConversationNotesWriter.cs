using System.Text;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Folds new conversation turns into a short running set of notes with one think-off model call.
/// </summary>
public sealed class ConversationNotesWriter(IChatClient chatClient)
{
    internal const string NotesSystem =
        "You keep short notes for a D&D assistant about one player's conversation. Return the updated notes only.";

    internal const string NotesAsk =
        "Current notes:\n{0}\n\nNew conversation turns:\n{1}\n\nUpdate the notes. Keep every fact the player gave about themselves and their game: each character's name, class, level, race and ability scores, the campaign, the setting and where the party is, house rules, decisions made, and anything they asked you to remember. When a fact changed, keep only the newest value. Leave out the questions the player asked and the rules answers; they can be looked up again. At most 150 words, one fact per line.";

    public async Task<string> WriteAsync(
        string? previousNotes,
        IReadOnlyList<ChatMessage> newMessages,
        CancellationToken ct)
    {
        var turns = new StringBuilder();
        foreach (var message in newMessages)
        {
            if (message.Role == ChatRole.User)
                turns.Append("Player: ").AppendLine(message.Text);
            else if (message.Role == ChatRole.Assistant)
                turns.Append("Assistant: ").AppendLine(message.Text);
        }

        var ask = string.Format(
            NotesAsk,
            string.IsNullOrWhiteSpace(previousNotes) ? "(none yet)" : previousNotes,
            turns.ToString().TrimEnd());

        var options = new ChatOptions
        {
            MaxOutputTokens = 400,
            RawRepresentationFactory = _ => new OllamaSharp.Models.Chat.ChatRequest { Think = false },
        };

        var response = await chatClient.GetResponseAsync(
            [new ChatMessage(ChatRole.System, NotesSystem), new ChatMessage(ChatRole.User, ask)],
            options,
            ct);

        return response.Text.Trim();
    }
}