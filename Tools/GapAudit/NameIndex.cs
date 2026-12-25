using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Tools.GapAudit;

/// <summary>Our names, to say why an entry of a source found none. It only counts reasons; it never matches.</summary>
public sealed partial class NameIndex
{
    private readonly HashSet<(DndVersion, string)> _names = [];
    private readonly HashSet<(DndVersion, string)> _withoutMaker = [];
    private readonly HashSet<(DndVersion, string)> _singular = [];
    private readonly HashSet<(DndVersion, string)> _anyOrder = [];
    private readonly HashSet<string> _everyEdition = [];

    public NameIndex(IReadOnlyList<OurEntity> corpus)
    {
        foreach (var ours in corpus)
        {
            var words = Words(ours.Envelope.Name);
            _names.Add((ours.Edition, Plain(words)));
            _singular.Add((ours.Edition, Singular(words)));
            _anyOrder.Add((ours.Edition, Sorted(words)));
            _everyEdition.Add(Plain(words));
            if (Maker().Match(ours.Envelope.Name.Replace('’', '\'')) is { Success: true } made)
                _withoutMaker.Add((ours.Edition, Plain(Words(made.Groups["rest"].Value))));
        }
    }

    public string Reason(SourceEntry entry)
    {
        var words = Words(entry.Name);
        var name = (entry.Edition, Plain(words));
        if (_names.Contains(name))
            return "we have the name under another type";
        if (_withoutMaker.Contains(name))
            return "we have the name with its maker's name in front";
        if (Plus().IsMatch(entry.Name) && _names.Contains((entry.Edition, Plain(Words(Plus().Replace(entry.Name, ""))))))
            return "a +N variant of something we have";
        if (_singular.Contains((entry.Edition, Singular(words))))
            return "singular or plural of a name we have";
        if (_anyOrder.Contains((entry.Edition, Sorted(words))))
            return "the words of a name we have, in another order";
        if (_everyEdition.Contains(Plain(words)))
            return "we have the name only in the other edition";
        return "no name of ours like it";
    }

    private static List<string> Words(string name) =>
        [.. Separators().Split(name.ToLowerInvariant().Replace("'", "", StringComparison.Ordinal).Replace("’", "", StringComparison.Ordinal))
            .Where(w => w.Length > 0)];

    private static string Plain(List<string> words) => string.Join(' ', words);

    private static string Sorted(List<string> words) => string.Join(' ', words.Order(StringComparer.Ordinal));

    private static string Singular(List<string> words) => string.Join(' ', words.Select(w => w.TrimEnd('s')));

    [GeneratedRegex(@"[^\p{L}\p{N}+]+")]
    private static partial Regex Separators();

    [GeneratedRegex(@"^\S+'s (?<rest>.+)$")]
    private static partial Regex Maker();

    [GeneratedRegex(@",? *\(?\+[1-3]\)?")]
    private static partial Regex Plus();
}