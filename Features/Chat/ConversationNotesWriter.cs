using System.Text;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat.Systems;
using DndMcpAICsharpFun.Infrastructure.Chat;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Folds new conversation turns into a short running set of notes with one think-off model call to the game's client.
/// </summary>
public sealed partial class ConversationNotesWriter(IOptions<ChatModelOptions>? chatModel = null)
{
    internal static string NotesSystemFor(GameSystem game) =>
        $"You keep short notes for a {game.Title()} assistant about one player's conversation. Return the updated notes only.";

    internal const string NotesAsk =
        "Current notes:\n{0}\n\nNew player messages:\n{1}\n\nUpdate the notes. Keep every line of the current notes that is still true, word for word, unless the player changed it; never drop a fact because the new messages do not repeat it. Write down only what the player stated or chose; never copy suggestions, examples or details the assistant offered unless the player said they take them. Keep every fact the player gave about themselves and their game: each character's name, class, level, race and ability scores, the campaign, the setting and where the party is, house rules, decisions made, and anything they asked you to remember. When a fact changed, keep only the newest value. Leave out the questions the player asked and the rules answers; they can be looked up again. At most 150 words, one fact per line.";

    public async Task<string> WriteAsync(
        IChatSystem system,
        string? previousNotes,
        IReadOnlyList<ChatMessage> newMessages,
        CancellationToken ct)
    {
        var turns = new StringBuilder();
        var skipReply = false;
        foreach (var message in newMessages)
        {
            if (message.Role == ChatRole.User)
            {
                // A message that only asks ("How long is a short rest?") states no fact; left in, the model lists
                // the questions and drops real facts when it folds the notes. Its reply goes with it.
                skipReply = OnlyAsks(message.Text);
                if (!skipReply) turns.Append("Player: ").AppendLine(message.Text);
            }
            else if (message.Role == ChatRole.Assistant && !skipReply)
            {
                var question = LastQuestionSentence(message.Text);
                if (question is not null)
                    turns.Append("Assistant asked: ").AppendLine(question);
            }
        }

        var ask = string.Format(
            NotesAsk,
            string.IsNullOrWhiteSpace(previousNotes) ? "(none yet)" : previousNotes,
            turns.Length == 0 ? "(no new facts)" : turns.ToString().TrimEnd());

        var options = new ChatOptions
        {
            MaxOutputTokens = 400,
        };
        // `think` is an Ollama request field; an OpenAI-compatible server gets no such field (its reasoning is the server's setting).
        if (chatModel?.Value.Provider is null or ChatProvider.Ollama)
            options.RawRepresentationFactory = _ => new OllamaSharp.Models.Chat.ChatRequest { Think = false };

        var response = await system.Client.GetResponseAsync(
            [new ChatMessage(ChatRole.System, NotesSystemFor(system.Game)), new ChatMessage(ChatRole.User, ask)],
            options,
            ct);

        return response.Text.Trim();
    }

    /// <summary>A question that says nothing about the player: it ends in "?" and has no I, my, me, we, our or us.</summary>
    internal static bool OnlyAsks(string? text)
    {
        var trimmed = text?.Trim();
        return !string.IsNullOrEmpty(trimmed) && trimmed.EndsWith('?') && !FirstPerson().IsMatch(trimmed);
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"\b(i|i'm|im|my|me|we|we're|our|us)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase)]
    private static partial System.Text.RegularExpressions.Regex FirstPerson();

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