using DndMcpAICsharpFun.Domain;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>The notes text and how many persisted messages it covers change together, so they are one immutable value.</summary>
internal sealed record NotesState(string Text, int CoveredMessages);

/// <summary>One game's conversation as <see cref="DndChatService"/> holds it: its messages and its notes.</summary>
internal sealed class ChatConversation(GameSystem game)
{
    // Shown on screen only, so it must not count towards the persisted messages the notes cover.
    private const string UnsavedKey = "unsaved";

    public GameSystem Game => game;

    public List<ChatMessage> Messages { get; } = [];

    // A single reference write publishes both the notes text and its coverage.
    public NotesState? Notes { get; set; }

    // Persisted turns older than the load cap that Messages does not hold (set on load).
    public int NotLoadedMessages { get; set; }

    public int NotLoadedUserPrompts { get; set; }

    // Bumped by Clear so a notes write started earlier is discarded; NotesStarts makes only the most
    // recently started write eligible, so an older one finishing late cannot overwrite newer notes.
    public int NotesGeneration { get; set; }

    public int NotesStarts { get; set; }

    /// <summary>The load of the saved messages, while or after it runs.</summary>
    public Task? Loading { get; set; }

    public Task? NotesTask { get; set; }

    public SemaphoreSlim NotesLock { get; } = new(1, 1);

    public void AddUnsaved(ChatRole role, string text) =>
        Messages.Add(new ChatMessage(role, text)
        {
            AdditionalProperties = new AdditionalPropertiesDictionary { [UnsavedKey] = true },
        });

    public static bool IsSaved(ChatMessage message) =>
        message.AdditionalProperties?.ContainsKey(UnsavedKey) != true;

    /// <summary>The index where the messages after the first <paramref name="saved"/> persisted ones start.</summary>
    public int IndexAfter(int saved)
    {
        if (saved <= 0) return 0;
        var seen = 0;
        for (var i = 0; i < Messages.Count; i++)
            if (IsSaved(Messages[i]) && seen++ == saved) return i;
        return Messages.Count;
    }
}