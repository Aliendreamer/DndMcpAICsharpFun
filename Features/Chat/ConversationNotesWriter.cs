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
        "Current notes:\n{0}\n\nNew player messages:\n{1}\n\nUpdate the notes. Write down only what the player stated or chose; never copy suggestions, examples or details the assistant offered unless the player said they take them. Keep every fact the player gave about themselves and their game: each character's name, class, level, race and ability scores, the campaign, the setting and where the party is, house rules, decisions made, and anything they asked you to remember. When a fact changed, keep only the newest value. Leave out the questions the player asked and the rules answers; they can be looked up again. At most 150 words, one fact per line.";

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
            {
                var question = LastQuestionSentence(message.Text);
                if (question is not null)
                    turns.Append("Assistant asked: ").AppendLine(question);
            }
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

    // The assistant's reply is only useful as context for the player's next answer, so keep just its
    // closing question (when it ends in one); everything else it said may be invented suggestions.
    private static string? LastQuestionSentence(string? text)
    {
        var trimmed = text?.Trim();
        if (string.IsNullOrEmpty(trimmed) || !trimmed.EndsWith('?')) return null;
        var body = trimmed[..^1];
        var cut = body.LastIndexOfAny(['.', '!', '?', '\n']);
        return (cut < 0 ? trimmed : trimmed[(cut + 1)..]).Trim();
    }
}