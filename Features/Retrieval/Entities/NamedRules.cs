using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.Retrieval.Entities;

/// <summary>
/// The rules and conditions of one Player's Handbook that a question names by their title, in whatever form it uses the
/// word: "concentrating" names Concentration, "grappled" names Grappled. The book decides what is a name: a title whose
/// words stand in many of its rules ("attack", "target", "hit points") is ordinary wording and names nothing.
/// </summary>
public sealed class NamedRules
{
    // A title that more of the book's rules use than this is ordinary wording.
    private const int MaxRulesUsingTitle = 16;
    // A longer section is the rules search's job; it would crowd out the thing the question is about.
    private const int MaxTextChars = 1500;
    // A shorter rule only says what a word stands for ("Constitution, measuring endurance"); a short condition is whole.
    private const int MinRuleChars = 150;
    private const int MaxTitleWords = 4;
    private const int MinStem = 4;

    private static readonly string[] Suffixes =
        ["ations", "ation", "ating", "ated", "ates", "ate", "ings", "ing", "ied", "ies", "ed", "es", "s", "e"];

    private sealed record Title(string Stems, string Id, int Used);

    private readonly List<Title> _titles;

    /// <param name="book">The rules and conditions of one book.</param>
    /// <param name="isThing">Whether a name (in normal form) is also that of a spell, class or other thing: the
    /// question then means the thing.</param>
    public NamedRules(IReadOnlyCollection<(string Id, string Name, EntityType Type, string Text)> book, Func<string, bool> isThing)
    {
        var texts = book.Select(r => Padded(Stems(r.Text))).ToList();
        _titles =
        [
            .. book
                .Where(r => r.Text.Length <= MaxTextChars && (r.Type == EntityType.Condition || r.Text.Length >= MinRuleChars))
                .Select(r => (Rule: r, Name: NamedEntityLookup.Normal(Bare(r.Name))))
                .Where(r => r.Name.Length > 0 && r.Name.Split(' ').Length <= MaxTitleWords && !isThing(r.Name))
                .GroupBy(r => Stems(r.Name), StringComparer.Ordinal)
                // "Grappled" the condition says what it does to a creature; of several sections the longest says most.
                .Select(g => (Stems: g.Key, Rule: g.OrderByDescending(r => r.Rule.Type == EntityType.Condition)
                    .ThenByDescending(r => r.Rule.Text.Length).First().Rule))
                .Select(t => new Title(t.Stems, t.Rule.Id, texts.Count(x => x.Contains(Padded(t.Stems), StringComparison.Ordinal))))
                .Where(t => t.Used <= MaxRulesUsingTitle),
        ];
    }

    /// <summary>The id of the most specific rule the question names, or null. A title that is only a part of one of
    /// <paramref name="names"/> ("Inspiration" in "Bardic Inspiration") is not named.</summary>
    public string? Find(string question, IEnumerable<string> names)
    {
        var asked = Padded(Stems(question));
        foreach (var name in names)
            asked = asked.Replace(Padded(Stems(name)), " | ", StringComparison.Ordinal);
        return _titles.Where(t => asked.Contains(Padded(t.Stems), StringComparison.Ordinal))
            .OrderBy(t => t.Used).ThenByDescending(t => t.Stems.Length).ThenBy(t => t.Id, StringComparer.Ordinal)
            .FirstOrDefault()?.Id;
    }

    private static string Padded(string stems) => $" {stems} ";

    // "Prone [Condition]" is named Prone.
    private static string Bare(string name) => name.IndexOfAny(['[', '(']) is var at and > 0 ? name[..at] : name;

    private static string Stems(string text) => string.Join(' ', NamedEntityLookup.Normal(text).Split(' ').Select(Stem));

    // The ending goes when enough of the word is left; both sides are cut the same way, so it need not be a real stem.
    private static string Stem(string word)
    {
        foreach (var suffix in Suffixes)
        {
            if (word.Length - suffix.Length < MinStem || !word.EndsWith(suffix, StringComparison.Ordinal)) continue;
            var stem = word[..^suffix.Length];
            // "stunned" and "stun", but "spelling" and "spell".
            return stem.Length > MinStem && stem[^1] == stem[^2] && stem[^1] is not ('l' or 's') ? stem[..^1] : stem;
        }
        return word;
    }
}