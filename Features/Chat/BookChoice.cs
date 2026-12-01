using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>A book offered to the player, with the id of that book's copy of the named thing.</summary>
public sealed record AskedBook(string Key, string Title, string EntityId);

/// <summary>Writes the app's "which book?" question and, once the player answers, the note for the model.</summary>
public static class BookChoice
{
    private const string QuestionEnd = "and the versions differ. Which one do you want?";
    private const string IsIn = " is in ";

    /// <summary>The books of the versions, resolved from their source names, in catalog order; unknown ones dropped.</summary>
    public static IReadOnlyList<AskedBook> Books(IReadOnlyList<EntityVersion> versions)
    {
        var resolved = new List<(int Order, AskedBook Book)>();
        var order = Retrieval.BookCatalog.All.ToList();
        foreach (var v in versions)
        {
            var info = BookMentions.Resolve(v.SourceBook);
            if (info is null || resolved.Any(r => r.Book.Key == info.Key))
            {
                continue;
            }
            resolved.Add((order.IndexOf(info), new AskedBook(info.Key, BookMentions.Title(info), v.Id)));
        }
        return resolved.OrderBy(r => r.Order).Select(r => r.Book).ToList();
    }

    public static string Question(string name, IReadOnlyList<AskedBook> books)
    {
        var titles = books.Select(b => b.Title).ToList();
        var list = titles.Count <= 1
            ? string.Join("", titles)
            : string.Join(", ", titles.Take(titles.Count - 1)) + " and " + titles[^1];
        return $"{name}{IsIn}{list}, {QuestionEnd}";
    }

    public static bool IsQuestion(string? assistantText) =>
        assistantText is not null && assistantText.TrimEnd().EndsWith(QuestionEnd, StringComparison.Ordinal);

    /// <summary>The note for the model when the last user message answers an app book question; otherwise null.</summary>
    public static string? ChoiceNote(IReadOnlyList<ChatMessage> conversation) => Choose(conversation)?.Note;

    /// <summary>The book the player picked, with the note for the model.</summary>
    public sealed record Choice(string Note, string Title);

    /// <summary>The player's pick when the last user message answers an app book question; otherwise null.</summary>
    public static Choice? Choose(IReadOnlyList<ChatMessage> conversation)
    {
        if (conversation.Count < 2)
        {
            return null;
        }
        var reply = conversation[^1];
        var asked = conversation[^2];
        if (reply.Role != ChatRole.User || asked.Role != ChatRole.Assistant || !IsQuestion(asked.Text))
        {
            return null;
        }

        var text = asked.Text.Trim();
        var at = text.IndexOf(IsIn, StringComparison.Ordinal);
        if (at < 0)
        {
            return null;
        }
        var name = text[..at];
        var inQuestion = BookMentions.Find(text[(at + IsIn.Length)..]).Select(b => b.Key).ToHashSet();
        var chosen = BookMentions.Find(reply.Text ?? "").FirstOrDefault(b => inQuestion.Contains(b.Key));
        if (chosen is null)
        {
            return null;
        }
        var title = BookMentions.Title(chosen);
        return new Choice($"The player chose the {title} version of {name}; use it (sourceBook {chosen.Key}).", title);
    }

    /// <summary>
    /// The conversation as the model pipeline should read it: when the last message picks a book, that message
    /// becomes the question it answered plus the chosen title; otherwise the conversation itself.
    /// </summary>
    public static IReadOnlyList<ChatMessage> WithQuestionRestored(IReadOnlyList<ChatMessage> conversation)
    {
        if (Choose(conversation) is not { } choice
            || conversation.Count < 3 || conversation[^3].Role != ChatRole.User
            || string.IsNullOrWhiteSpace(conversation[^3].Text))
        {
            return conversation;
        }
        var copy = conversation.ToList();
        copy[^1] = new ChatMessage(ChatRole.User, $"{conversation[^3].Text!.Trim()} ({choice.Title})");
        return copy;
    }
}
