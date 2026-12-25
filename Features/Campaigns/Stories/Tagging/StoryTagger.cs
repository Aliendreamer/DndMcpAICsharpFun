using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories.Tagging;

/// <summary><paramref name="Unclear"/> facts were left out; <paramref name="Unsorted"/> paragraphs were in no part of the
/// model's answer and are private notes.</summary>
public sealed record TaggedStory(string Text, int Unclear, int Unsorted);

/// <summary>
/// Writes the tagged story from the text's own paragraphs. The model only points: every paragraph ends up once, unchanged
/// and in order, whatever it answered, and a fact becomes a line only when its paragraph says it.
/// </summary>
public static partial class StoryTagger
{
    private const string PartyName = "party";
    private const string SessionPart = "#session";
    private const string HistoryTitle = "The story";
    private const string NoteTitle = "Note";
    private const string UnsortedTitle = "Not sorted";

    private static readonly Dictionary<string, (Coin Coin, string Short)> CoinWords =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["cp"] = (Coin.Copper, "cp"),
            ["copper"] = (Coin.Copper, "cp"),
            ["sp"] = (Coin.Silver, "sp"),
            ["silver"] = (Coin.Silver, "sp"),
            ["ep"] = (Coin.Electrum, "ep"),
            ["electrum"] = (Coin.Electrum, "ep"),
            ["gp"] = (Coin.Gold, "gp"),
            ["gold"] = (Coin.Gold, "gp"),
            ["pp"] = (Coin.Platinum, "pp"),
            ["platinum"] = (Coin.Platinum, "pp"),
        };

    public static TaggedStory Build(
        IReadOnlyList<(StoryPiece Piece, StoryAnswer? Answer)> answers, IReadOnlyList<string> heroes)
    {
        var names = heroes.Select(h => h.Trim())
            .Where(h => h.Length > 0 && h.AsSpan().IndexOfAny('\r', '\n') < 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var text = string.Concat(answers.SelectMany(a => a.Piece.Paragraphs));
        var newLine = text.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var story = new StringBuilder();

        void Tag(string line)
        {
            if (story.Length > 0 && !IsLineEnd(story[^1])) story.Append(newLine);
            story.Append(line.TrimEnd()).Append(newLine);
        }

        var fitted = answers
            .Select(a => (a.Piece, a.Answer,
                Fit: Fit(a.Answer?.Parts ?? [], a.Piece.First, a.Piece.First + a.Piece.Paragraphs.Count - 1)))
            .ToList();

        // Everyone who can open the campaign reads the session, its title, its day and who was there: they come only from
        // what is history. A title the model made after reading a secret may tell it.
        var open = string.Join('\n', fitted.SelectMany(f => f.Fit.Parts
            .Where(p => p.Kind == StoryPart.History)
            .Select(p => Body(f.Piece, p))));
        var title = SessionTitle(fitted.Where(f => !HasNote(f.Fit.Parts)).Select(f => f.Answer?.Title));
        Tag($"{SessionPart} {Date(open)} {title}".Replace("  ", " ", StringComparison.Ordinal));
        var with = Named(open, names).Where(n => !n.Contains(',')).ToList();
        if (with.Count > 0) Tag($"#with {string.Join(", ", with)}");

        var unclear = 0;
        var unsorted = 0;
        foreach (var (piece, answer, (parts, left)) in fitted)
        {
            var last = piece.First + piece.Paragraphs.Count - 1;
            unsorted += left;
            var secrets = HasNote(parts);

            var facts = new List<(int Paragraph, string Line)>();
            foreach (var fact in answer?.Facts ?? [])
            {
                // A line becomes a log entry everyone reads, so a note's paragraph gives none; the DM can write it.
                var line = parts.Any(p => p.Kind == StoryPart.History && p.From <= fact.Paragraph && fact.Paragraph <= p.To)
                    ? Line(fact, piece.Paragraphs[fact.Paragraph - piece.First], names)
                    : null;
                if (line is null) unclear++;
                else if (!facts.Contains((fact.Paragraph, line))) facts.Add((fact.Paragraph, line));
            }

            foreach (var part in parts)
            {
                var (tag, fallback) = part.Kind == StoryPart.History ? ("#history", HistoryTitle) : ("#note", NoteTitle);
                var told = part.Kind == StoryPart.History && secrets ? "" : Title(part.Title);
                Tag($"{tag} {(told.Length == 0 ? fallback : told)}");
                // A '#' of the text itself would be read as a tag.
                story.Append(TagLike().Replace(Body(piece, part), " #"));
                foreach (var (_, line) in facts.Where(f => f.Paragraph >= part.From && f.Paragraph <= part.To)
                             .OrderBy(f => f.Paragraph))
                {
                    Tag(line);
                }
            }
        }

        return new TaggedStory(story.ToString(), unclear, unsorted);
    }

    /// <summary>The parts as ranges that follow each other from the first paragraph to the last. A paragraph in a note
    /// and a history part is the note's; else the part that starts first has it. Paragraphs no part named are notes of
    /// their own, so nothing the model did not sort is read by others. <c>Unsorted</c> counts them.</summary>
    private static (List<AnswerPart> Parts, int Unsorted) Fit(IReadOnlyList<AnswerPart> parts, int first, int last)
    {
        // A secret is kept whichever way round its range is written; one that is nowhere in the piece is somewhere else
        // than the model says, so then nothing of the piece is history.
        var ordered = parts
            .Select(p => p.Kind == StoryPart.Note && p.From > p.To ? p with { From = p.To, To = p.From } : p)
            .OrderBy(p => p.From)
            .ToList();
        if (ordered.Any(p => p.Kind == StoryPart.Note && (p.To < first || p.From > last))) ordered.Clear();
        var kept = new List<AnswerPart>();
        var unsorted = 0;
        var before = 0;
        for (var paragraph = first; paragraph <= last; paragraph++)
        {
            bool Names(AnswerPart p) => p.From <= paragraph && paragraph <= p.To;
            var owner = ordered.FindIndex(p => p.Kind == StoryPart.Note && Names(p));
            if (owner < 0) owner = ordered.FindIndex(Names);
            if (owner < 0) unsorted++;

            if (kept.Count > 0 && owner == before)
                kept[^1] = kept[^1] with { To = paragraph };
            else
                kept.Add(owner < 0
                    ? new AnswerPart(StoryPart.Note, UnsortedTitle, paragraph, paragraph)
                    : ordered[owner] with { From = paragraph, To = paragraph });
            before = owner;
        }

        return (kept, unsorted);
    }

    /// <summary>One line of the model's words without a '#' in front, no longer than a title may be.</summary>
    private static string Title(string? title)
    {
        var line = OneLine(title).TrimStart('#', ' ');
        if (line.Length <= HistoryRepository.TitleMax) return line;
        var cut = HistoryRepository.TitleMax;
        if (char.IsHighSurrogate(line[cut - 1])) cut--;
        return line[..cut].TrimEnd();
    }

    private static string Body(StoryPiece piece, AnswerPart part) =>
        string.Concat(piece.Paragraphs.Skip(part.From - piece.First).Take(part.To - part.From + 1));

    private static bool HasNote(List<AnswerPart> parts) => parts.Any(p => p.Kind == StoryPart.Note);

    private static string SessionTitle(IEnumerable<string?> titles)
    {
        var title = titles.Select(Title).FirstOrDefault(t => t.Length > 0) ?? "";
        // A date only comes from the text, never from the model's title.
        while (StoryParser.ReadSession(title) is { Date: not null } head)
            title = head.Title;
        return title.Length > SessionRepository.TitleMax ? title[..SessionRepository.TitleMax].TrimEnd() : title;
    }

    private static string OneLine(string? text) => Spaces().Replace(text ?? "", " ").Trim();

    private static bool IsLineEnd(char c) => c is '\n' or '\r' or '\f' or '\u0085' or '\u2028' or '\u2029';

    private static string Date(string text) => DateLike().Matches(text)
        .Select(m => m.Value)
        .FirstOrDefault(v => DateOnly.TryParseExact(
            v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)) ?? "";

    /// <summary>The heroes a text names as whole words, in the order it names them; the longest name wins a place.</summary>
    internal static List<string> Named(string text, IReadOnlyList<string> heroes)
    {
        var taken = new List<(int From, int To, string Name)>();
        foreach (var name in heroes.OrderByDescending(h => h.Length))
        {
            foreach (var match in Words(text, name))
            {
                if (taken.All(t => match.Index >= t.To || match.Index + match.Length <= t.From))
                    taken.Add((match.Index, match.Index + match.Length, name));
            }
        }

        return taken.OrderBy(t => t.From).Select(t => t.Name).Distinct().ToList();
    }

    private static IEnumerable<Match> Words(string text, string words) => Regex.Matches(
        text, $@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(words)}(?![\p{{L}}\p{{N}}])",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static bool Stands(string paragraph, string words) => words.Length > 0 && Words(paragraph, words).Any();

    /// <summary>The whole number, not part of another one, of a date, a range or dice. "1,200" is 1200.</summary>
    private static bool StandsNumber(string paragraph, int number) => Regex.IsMatch(
        Thousands().Replace(paragraph, ""),
        $@"(?<![0-9]|(?<!\p{{L}})[dD]|[0-9][.,:/\-]){number.ToString(CultureInfo.InvariantCulture)}(?![0-9]|[.,:/\-][0-9]|[dD][0-9])",
        RegexOptions.CultureInvariant);

    /// <summary>A count of 1 needs no number in the text.</summary>
    private static bool StandsCount(string paragraph, int count) => count == 1 || (count > 1 && StandsNumber(paragraph, count));

    /// <summary>The tag line of a fact; null when its paragraph does not say it or the line would not read back.</summary>
    private static string? Line(AnswerFact fact, string paragraph, List<string> heroes)
    {
        var words = OneLine(fact.Words);
        var party = string.Equals(fact.Hero?.Trim(), PartyName, StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(fact.Hero);
        if (fact.Kind == StoryTag.Xp) return Xp(fact.Number, words, paragraph);
        if (fact.Kind == StoryTag.Treasure && party) return Treasure(PartyName, fact.Number, words, paragraph);

        var hero = Named(paragraph, heroes)
            .FirstOrDefault(n => string.Equals(n, fact.Hero?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (hero is null) return null;
        return fact.Kind switch
        {
            StoryTag.Roll => Roll(hero, fact.Number, words, paragraph, heroes),
            StoryTag.Hp => Hp(hero, fact.Number, words, paragraph),
            StoryTag.Spent => Spent(hero, fact.Number ?? 1, words, paragraph),
            StoryTag.Use => Use(hero, fact.Number ?? 1, words, paragraph),
            // "party" is who everyone means, so a hero of that name can't be given treasure by a line.
            StoryTag.Treasure when !hero.Equals(PartyName, StringComparison.OrdinalIgnoreCase) =>
                Treasure(hero, fact.Number, words, paragraph),
            _ => null,
        };
    }

    private static string? Roll(string hero, int? number, string words, string paragraph, List<string> heroes)
    {
        if (number is not { } total || total < 0 || !StandsNumber(paragraph, total)) return null;
        // What was rolled is left out rather than guessed, and when it would read as another hero's name.
        var label = Stands(paragraph, words) && words.Length <= RollService.MaxPurposeLength
            && !heroes.Any(h => h.Length > hero.Length
                && $"{hero} {words}".StartsWith(h, StringComparison.OrdinalIgnoreCase))
            ? words
            : "";
        var subject = label.Length == 0 ? hero : $"{hero} {label}";
        var head = $"{subject} {total.ToString(CultureInfo.InvariantCulture)}";
        return StoryParser.ReadRoll(head) == new RollHead(subject, total) ? $"#roll {head}" : null;
    }

    private static string? Hp(string hero, int? number, string words, string paragraph)
    {
        if (number is not { } n || n == int.MinValue || !StandsNumber(paragraph, Math.Abs(n))) return null;
        var sign = n < 0 ? "-" : words.ToLowerInvariant() switch
        {
            "lost" => "-",
            "healed" => "+",
            "now" => "",
            _ => null,
        };
        if (sign is null) return null;
        var head = $"{hero} {sign}{Math.Abs(n).ToString(CultureInfo.InvariantCulture)}";
        return StoryHeads.Hp(head) is { Change: not null } read && read.Subject == hero ? $"#hp {head}" : null;
    }

    private static string? Spent(string hero, int count, string words, string paragraph)
    {
        var head = Counted($"{hero} {words}", count);
        var (subject, change, _) = StoryHeads.Spent(head);
        var said = change switch
        {
            StoryChange.Slots s => StandsNumber(paragraph, s.SlotLevel) && StandsCount(paragraph, s.Count),
            StoryChange.PactSlots p => Stands(paragraph, "pact") && StandsCount(paragraph, p.Count),
            StoryChange.HitDice d => Regex.IsMatch(paragraph, $@"(?<!\p{{L}})[dD]{d.Size}(?![0-9])")
                && StandsCount(paragraph, d.Count),
            _ => false,
        };
        return count >= 1 && said && subject == hero ? $"#spent {head}" : null;
    }

    private static string? Use(string hero, int count, string words, string paragraph)
    {
        if (count < 1 || !Stands(paragraph, words) || !StandsCount(paragraph, count)) return null;
        var subject = $"{hero} {words}";
        var head = Counted(subject, count);
        var read = StoryHeads.Use(head);
        return read.Change is StoryChange.Uses uses && uses.Count == count && read.Subject == subject
            ? $"#use {head}"
            : null;
    }

    /// <summary>Never one hero's and never guessed between "each" and "shared": the preview asks.</summary>
    private static string? Xp(int? number, string words, string paragraph)
    {
        if (number is not { } n || n < 1 || n > StoryHeads.MaxExperience || !StandsNumber(paragraph, n)) return null;
        var to = words.ToLowerInvariant();
        var head = to is "each" or "shared" && Stands(paragraph, to)
            ? $"{to} {n.ToString(CultureInfo.InvariantCulture)}"
            : n.ToString(CultureInfo.InvariantCulture);
        return StoryHeads.Xp(head).Amount == n ? $"#xp {head}" : null;
    }

    private static string? Treasure(string who, int? number, string words, string paragraph)
    {
        if (CoinWords.TryGetValue(words.Split(' ')[0], out var money))
        {
            var units = string.Join('|', CoinWords.Where(c => c.Value.Coin == money.Coin).Select(c => c.Key));
            if (number is not { } n || n < 1 || !StandsNumber(paragraph, n)
                || !Regex.IsMatch(paragraph, $@"(?<!\p{{L}})(?:{units})(?!\p{{L}})", RegexOptions.IgnoreCase))
            {
                return null;
            }

            var line = $"{who}: {n.ToString(CultureInfo.InvariantCulture)} {money.Short}";
            var read = StoryHeads.Treasure(line, "");
            return read.Problem is null && read.Subject == who && read.Coins.Of(money.Coin) == n
                ? $"#treasure {line}"
                : null;
        }

        var quantity = number ?? 1;
        if (quantity < 1 || words.Contains(',') || !Stands(paragraph, words) || !StandsCount(paragraph, quantity))
            return null;
        var head = Counted($"{who}: {words}", quantity);
        var item = StoryHeads.Treasure(head, "");
        return item.Problem is null && item.Subject == who && item.Items is [var only]
            && only == new StoryItem(words, quantity, false)
            ? $"#treasure {head}"
            : null;
    }

    private static string Counted(string head, int count) =>
        count > 1 ? $"{head} x{count.ToString(CultureInfo.InvariantCulture)}" : head;

    [GeneratedRegex(@"(?<=\A|[\r\n\f\u0085\u2028\u2029])#(?=\p{L})")]
    private static partial Regex TagLike();

    [GeneratedRegex(@"[\s\p{Cc}]+")]
    private static partial Regex Spaces();

    [GeneratedRegex(@"(?<![0-9]|[0-9][-/.])[0-9]{4}-[0-9]{2}-[0-9]{2}(?![0-9]|-[0-9])")]
    private static partial Regex DateLike();

    [GeneratedRegex(@"(?<=[0-9]),(?=[0-9]{3}(?![0-9]))")]
    private static partial Regex Thousands();
}