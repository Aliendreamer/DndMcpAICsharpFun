using System.Globalization;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories;

/// <summary>What one line of a round does to a hero; <paramref name="Amount"/> is 0 for a fall.</summary>
public sealed record StoryFightStep(FightLineKind Kind, int Amount);

/// <summary>What one fight does to one hero's hit points, in the order of the text.</summary>
public sealed record StoryHeroSteps(long HeroId, IReadOnlyList<StoryFightStep> Steps);

/// <summary>A fight of a story; <paramref name="Line"/> is its #fight line.</summary>
public sealed record StoryFight(
    int Line, string Name, IReadOnlyList<FightLineName> Fighters, IReadOnlyList<FightLine> Lines, string? End,
    IReadOnlyList<StoryHeroSteps> HeroSteps);

/// <summary><paramref name="Problems"/>: why a line of a fight asks, by the line of its block.</summary>
public sealed record StoryFightsRead(IReadOnlyList<StoryFight> Fights, IReadOnlyDictionary<int, string> Problems);

/// <summary>
/// Reads the fights of a story: fighters, rounds and the end. Pure: what can't be read asks. A line that may tell the
/// players a secret (a hidden fighter, a number) is marked for the DM only; in doubt it is marked.
/// </summary>
public static partial class StoryFights
{
    public const int MaxName = 200, MaxFighters = 40, MaxLines = 500, MaxText = 500;

    private const string NoFight = "Put a #fight line above this one.";
    private const string NoName = "Give the fight a name.";
    private const string LongName = "Keep the fight's name to 200 characters.";
    private const string SecretName = "Everyone reads the fight's name: leave out numbers and hidden fighters.";
    private const string SecretEnd = "Everyone reads the end of a fight: leave out numbers and hidden fighters.";
    private const string LongText = "Keep a line of text to 500 characters.";
    private const string LongAttacker = "Keep who did it to 200 characters.";
    private const string TextUnder = "The text under this line would be lost: put it under #round or #end.";
    private const string SecondFighters = "A fight has one #fighters line.";
    private const string NoFighters = "Name who fights, with commas between.";
    private const string FighterName = "A fighter's name has 1 to 200 characters.";
    private const string TooManyFighters = "A fight has at most 40 fighters.";
    private const string CountRange = "Count the fighters from x1 up.";
    private const string RoundNumber = "Number the round, higher than the one before: #round 2.";
    private const string AmountRange = "Give 1 to 9999 hit points.";
    private const string NoAmount = "Say how much: A heals B 3.";
    private const string TooManyLines = "A fight holds at most 500 lines.";
    private const string OneThing = "One thing between commas, like A hits B for 5 or A heals B 3.";
    private const string HiddenWord = "Write a hidden fighter as its name, then (hidden).";
    private const string NameNumber =
        "Everyone reads a fighter's name: the only number in it may be a count at its end, up to 40.";

    public static StoryFightsRead Read(Story story, IReadOnlyList<StoryHero> heroes)
    {
        var problems = new Dictionary<int, List<string>>();
        var blocks = new List<List<StoryBlock>>();
        List<StoryBlock>? open = null;
        foreach (var block in story.Blocks)
        {
            if (block.Tag == StoryTag.Fight)
            {
                open = [block];
                blocks.Add(open);
                continue;
            }

            if (block.Tag is not (StoryTag.Fighters or StoryTag.Round or StoryTag.End)) continue;
            if (open is null) Add(problems, block, NoFight);
            else open.Add(block);
            if (block.Tag == StoryTag.End) open = null;
        }

        List<StoryFight> fights = [.. blocks.Select(b => Fight(b, heroes, problems))];
        return new(fights, problems.ToDictionary(p => p.Key, p => string.Join(" ", p.Value.Distinct())));
    }

    private static void Add(Dictionary<int, List<string>> problems, StoryBlock block, string problem)
    {
        if (!problems.TryGetValue(block.Line, out var list)) problems[block.Line] = list = [];
        list.Add(problem);
    }

    /// <summary>A fighter of one fight; <c>HeroId</c> for a hero of the campaign.</summary>
    private sealed record Fighter(FightLineName Name, long? HeroId, string? Group);

    /// <summary>One fight while it is read.</summary>
    private sealed class Reading(IReadOnlyList<Fighter> fighters)
    {
        private readonly Secrets _secrets = new(fighters);
        private readonly Dictionary<long, List<StoryFightStep>> _steps = [];
        private readonly List<long> _order = [];

        public List<FightLine> Lines { get; } = [];

        public int Round { get; set; }

        public bool Secret(string text) => _secrets.In(text);

        /// <summary>Whether it holds a number that is no part of a fighter's name.</summary>
        public bool Counts(string text) => _secrets.Number(text);

        public IReadOnlyList<StoryHeroSteps> HeroSteps => [.. _order.Select(id => new StoryHeroSteps(id, _steps[id]))];

        /// <summary>The whole name, ignoring case.</summary>
        public Fighter? Named(string written) =>
            fighters.FirstOrDefault(f => string.Equals(f.Name.Name, written, StringComparison.OrdinalIgnoreCase));

        /// <summary>The fighter a part ends with after the verb, the longest name, and what stands before the verb.</summary>
        public (Fighter? Target, string By) After(string part, string verb)
        {
            foreach (var fighter in fighters.OrderByDescending(f => f.Name.Name.Length))
            {
                if (!part.EndsWith(fighter.Name.Name, StringComparison.OrdinalIgnoreCase)) continue;
                var before = part[..^fighter.Name.Name.Length];
                var match = Regex.Match(
                    before, $@"^(?<by>.+?)\s+{verb}\s+$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                if (match.Success) return (fighter, match.Groups["by"].Value);
            }

            return (null, "");
        }

        public string Unknown(string written)
        {
            var one = fighters.FirstOrDefault(f => string.Equals(f.Group, written, StringComparison.OrdinalIgnoreCase));
            return one is null
                ? $"No fighter of this fight is named {written}."
                : $"Name the fighter in full, like {one.Name.Name}.";
        }

        /// <summary>A hit, heal, miss or fall; null when it is added, else why not.</summary>
        public string? Event(FightLineKind kind, Fighter target, string by, int? amount)
        {
            // Words before the verb that hold another one are a second thing that would be lost.
            if (by.Length > 0 && Named(by) is null && SecondVerb().IsMatch(by)) return OneThing;
            if (by.Length > MaxName) return LongAttacker;
            var attacker = by.Length == 0 ? null : Named(by)?.Name ?? new FightLineName(null, by, null, false, false);
            var hidden = target.Name.Hidden || (by.Length > 0 && (Named(by) is { } f ? f.Name.Hidden : Secret(by)));
            if (!Line(new FightLine(0, 0, kind, null, target.Name, amount, By: attacker, DmOnly: hidden)))
                return TooManyLines;
            if (target.HeroId is { } hero && kind != FightLineKind.Missed)
            {
                if (!_steps.TryGetValue(hero, out var steps))
                {
                    _steps[hero] = steps = [];
                    _order.Add(hero);
                }

                steps.Add(new StoryFightStep(kind, amount ?? 0));
            }

            return null;
        }

        public bool Line(FightLine line)
        {
            if (Lines.Count >= MaxLines) return false;
            Lines.Add(line with { Seq = Lines.Count + 1, Round = Math.Max(1, Round) });
            return true;
        }
    }

    private static StoryFight Fight(
        List<StoryBlock> blocks, IReadOnlyList<StoryHero> heroes, Dictionary<int, List<string>> problems)
    {
        var head = blocks[0];
        var listed = blocks.Where(b => b.Tag == StoryTag.Fighters).ToList();
        var fighters = listed.Count > 0 ? Fighters(listed[0], heroes, problems) : [];
        foreach (var second in listed.Skip(1))
            Add(problems, second, SecondFighters);

        var reading = new Reading(fighters);
        var name = head.Head.Trim();
        if (name.Length == 0) Add(problems, head, NoName);
        else if (name.Length > MaxName) Add(problems, head, LongName);
        else if (reading.Secret(name)) Add(problems, head, SecretName);
        if (head.Body.Length > 0) Add(problems, head, TextUnder);

        string? end = null;
        foreach (var block in blocks.Where(b => b.Tag is StoryTag.Round or StoryTag.End))
        {
            if (block.Tag == StoryTag.Round)
            {
                Round(block, reading, problems);
                continue;
            }

            var text = string.Join('\n', new[] { block.Head, block.Body }.Where(t => t.Length > 0));
            if (text.Length == 0) continue;
            end = text;
            if (text.Length > MaxText) Add(problems, block, LongText);
            else if (reading.Secret(text)) Add(problems, block, SecretEnd);
            else if (!reading.Line(new FightLine(0, 0, FightLineKind.Text, null, null, Text: text)))
                Add(problems, block, TooManyLines);
        }

        return new StoryFight(
            head.Line, name, [.. fighters.Select(f => f.Name)], reading.Lines, end, reading.HeroSteps);
    }

    private static List<Fighter> Fighters(
        StoryBlock block, IReadOnlyList<StoryHero> heroes, Dictionary<int, List<string>> problems)
    {
        var fighters = new List<Fighter>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (block.Body.Length > 0) Add(problems, block, TextUnder);
        var written = StoryParser.ReadNames(block.Head);
        if (written.Count == 0) Add(problems, block, NoFighters);

        foreach (var entry in written)
        {
            var name = entry;
            var hidden = CutHidden(ref name);
            var counted = Counted().Match(name);
            int? count = null;
            if (counted.Success)
            {
                // Too long for an int is too many.
                count = int.TryParse(counted.Groups["n"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var n)
                    ? n
                    : int.MaxValue;
                name = counted.Groups["name"].Value.TrimEnd();
                hidden |= CutHidden(ref name);
            }

            if (count == 0) Add(problems, block, CountRange);
            if (count > MaxFighters - fighters.Count || fighters.Count >= MaxFighters)
            {
                Add(problems, block, TooManyFighters);
                continue;
            }

            if (name.Length is 0 or > MaxName)
            {
                Add(problems, block, FighterName);
                continue;
            }

            if (Hidden().IsMatch(name))
            {
                Add(problems, block, HiddenWord);
                continue;
            }

            var isHero = heroes.Any(h => string.Equals(h.Name.Trim(), name, StringComparison.OrdinalIgnoreCase));
            if (!isHero && name.Any(char.IsNumber) && (count is not null || !EndsInCount(name)))
            {
                Add(problems, block, NameNumber);
                continue;
            }

            if (count is not null
                && heroes.Any(h => string.Equals(h.Name.Trim(), name, StringComparison.OrdinalIgnoreCase)))
            {
                Add(problems, block, $"{name} is one hero: no count.");
                continue;
            }

            var made = count is { } times
                ? Enumerable.Range(1, times).Select(i => $"{name} {i}").ToList()
                : [name];
            foreach (var one in made)
            {
                var named = heroes.Where(h => string.Equals(h.Name.Trim(), one, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                var hero = named.Count == 1 ? named[0] : null;
                var spelled = hero?.Name.Trim() ?? one;
                if (named.Count > 1) Add(problems, block, $"More than one hero is named {one}.");
                else if (hero is not null && count is not null) Add(problems, block, $"{spelled} is one hero: no count.");
                else if (hero is not null && hidden) Add(problems, block, $"{spelled} is a hero and can't be hidden.");

                if (!names.Add(spelled))
                {
                    Add(problems, block, $"{spelled} is named twice.");
                    continue;
                }

                fighters.Add(new Fighter(
                    new FightLineName(null, spelled, null, hidden, hero is not null), hero?.Id,
                    count is null ? null : name));
            }
        }

        return fighters;
    }

    private static bool CutHidden(ref string name)
    {
        const string mark = "(hidden)";
        var trimmed = name.TrimEnd(' ', '\t', '.');
        if (!trimmed.EndsWith(mark, StringComparison.OrdinalIgnoreCase)) return false;
        name = trimmed[..^mark.Length].TrimEnd();
        return true;
    }

    /// <summary>Whether the name's only number is one at its end that counts fighters, not hit points or the like.</summary>
    private static bool EndsInCount(string name)
    {
        var match = CountAtEnd().Match(name);
        return match.Success && !StatWord().IsMatch(match.Groups["rest"].Value)
            && int.TryParse(match.Groups["n"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var n)
            && n <= MaxFighters;
    }

    private static void Round(StoryBlock block, Reading reading, Dictionary<int, List<string>> problems)
    {
        if (int.TryParse(block.Head, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            && number > reading.Round)
        {
            reading.Round = number;
        }
        else
        {
            Add(problems, block, RoundNumber);
        }

        foreach (var line in block.Body.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            // Parts that are no event are kept together as they were written, commas and all.
            var words = new List<string>();
            foreach (var part in line.Split(','))
            {
                var said = Unit().Replace(part.Trim().TrimEnd('.', '!').TrimEnd(), "");
                if (Event(said, reading) is not { } make)
                {
                    words.Add(part);
                    continue;
                }

                // The words before it first, so the lines keep the order of the text.
                Words(block, reading, words, problems);
                if (make() is { } problem) Add(problems, block, problem);
            }

            Words(block, reading, words, problems);
        }
    }

    private static void Words(
        StoryBlock block, Reading reading, List<string> words, Dictionary<int, List<string>> problems)
    {
        var text = string.Join(',', words).Trim();
        words.Clear();
        if (text.Length == 0) return;
        if (text.Length > MaxText) Add(problems, block, LongText);
        // Words that may be a hit or a heal written another way: a hero's would be lost without a word.
        else if (HurtWords().IsMatch(text) && reading.Counts(text)) Add(problems, block, OneThing);
        else if (!reading.Line(new FightLine(0, 0, FightLineKind.Text, null, null, Text: text, DmOnly: reading.Secret(text))))
            Add(problems, block, TooManyLines);
    }

    /// <summary>
    /// Reads one part as one of the four forms. Null: no event, the words are kept as text. Else what adds the line, or
    /// says why not.
    /// </summary>
    private static Func<string?>? Event(string part, Reading reading)
    {
        var hit = HitLine().Match(part);
        if (hit.Success)
        {
            var pair = hit.Groups["pair"].Value;
            var (target, by) = reading.After(pair, "hits");
            if (target is not null) return Amounted(FightLineKind.Hurt, target, by, hit.Groups["n"].Value, reading);
            var other = HitsSomeone().Match(pair);
            if (other.Success) return () => reading.Unknown(other.Groups["b"].Value);
        }

        // Before the amount: the number at the end may be part of the name, and then how much is not said.
        if (reading.After(part, "heals").Target is not null) return () => NoAmount;
        var heal = HealLine().Match(part);
        if (heal.Success)
        {
            var pair = heal.Groups["pair"].Value;
            var (target, by) = reading.After(pair, "heals");
            if (target is not null) return Amounted(FightLineKind.Healed, target, by, heal.Groups["n"].Value, reading);
            var other = HealsSomeone().Match(pair);
            if (other.Success) return () => reading.Unknown(other.Groups["b"].Value);
        }

        var missed = reading.After(part, "misses");
        if (missed.Target is not null)
            return () => reading.Event(FightLineKind.Missed, missed.Target, missed.By, null);
        var miss = MissesSomeone().Match(part);
        if (miss.Success) return () => reading.Unknown(miss.Groups["b"].Value);

        var down = DownLine().Match(part);
        if (!down.Success) return null;
        var fallen = down.Groups["b"].Value;
        return reading.Named(fallen) is { } fighter
            ? () => reading.Event(FightLineKind.Down, fighter, "", null)
            : () => reading.Unknown(fallen);
    }

    private static Func<string?> Amounted(
        FightLineKind kind, Fighter target, string by, string digits, Reading reading) =>
        int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var amount)
        && amount is > 0 and <= State.HeroStateRules.MaxAmount
            ? () => reading.Event(kind, target, by, amount)
            : () => AmountRange;

    /// <summary>
    /// Says whether words may tell a secret: a number that is no part of a fighter's own name, or a hidden fighter's
    /// name, or a word of it that is no word of a shown fighter's name.
    /// </summary>
    private sealed class Secrets
    {
        private static readonly HashSet<string> SmallWords =
            new(StringComparer.OrdinalIgnoreCase) { "of", "the", "a", "an", "and" };

        private readonly (string Name, bool Hidden)[] _names;
        private readonly Regex? _hidden;

        public Secrets(IReadOnlyList<Fighter> fighters)
        {
            _names =
            [
                .. fighters.SelectMany(f => new[] { f.Name.Name, f.Group }.OfType<string>()
                        .Select(n => (Name: n, f.Name.Hidden)))
                    .Distinct()
                    // The longest first; of two as long, the hidden one.
                    .OrderByDescending(n => n.Name.Length).ThenByDescending(n => n.Hidden),
            ];
            var shown = _names.Where(n => !n.Hidden).SelectMany(n => Parts(n.Name))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var hidden = _names.Where(n => n.Hidden).Select(n => n.Name).ToList();
            List<string> terms =
            [
                .. hidden, .. hidden.SelectMany(Parts)
                    .Where(w => !SmallWords.Contains(w) && !w.All(char.IsNumber) && !shown.Contains(w)),
            ];
            // As whole words, also in the plural.
            if (terms.Count > 0)
            {
                _hidden = new Regex(
                    $@"(?<![\p{{L}}\p{{N}}])(?:{string.Join('|', terms.Select(Regex.Escape))})(?:e?s)?(?![\p{{L}}\p{{N}}])",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            }
        }

        public bool In(string text)
        {
            var rest = Without(text, hiddenToo: false);
            return rest.Any(char.IsNumber) || _hidden?.IsMatch(rest) == true;
        }

        public bool Number(string text) => Without(text, hiddenToo: true).Any(char.IsNumber);

        private static IEnumerable<string> Parts(string name) => Word().Matches(name).Select(m => m.Value);

        /// <summary>The text with the whole names of fighters blanked: the shown ones, or all of them.</summary>
        private string Without(string text, bool hiddenToo)
        {
            var left = text.ToCharArray();
            for (var i = 0; i < text.Length; i++)
            {
                if (i > 0 && char.IsLetterOrDigit(text[i - 1])) continue;
                var (name, hidden) = _names.FirstOrDefault(n => Stands(text, i, n.Name));
                if (name is null) continue;
                if (hiddenToo || !hidden) Array.Fill(left, ' ', i, name.Length);
                i += name.Length - 1;
            }

            return new string(left);
        }

        private static bool Stands(string text, int at, string name) =>
            at + name.Length <= text.Length
            && string.Compare(text, at, name, 0, name.Length, StringComparison.OrdinalIgnoreCase) == 0
            && (at + name.Length == text.Length || !char.IsLetterOrDigit(text[at + name.Length]));
    }

    [GeneratedRegex(@"\b(?:hits|heals|misses)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SecondVerb();

    [GeneratedRegex(@"\b(?:hits|heals|loses|takes|regains)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex HurtWords();

    [GeneratedRegex(@"(?<=[0-9])\s*(?:damage|hp|hit\s+points)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Unit();

    [GeneratedRegex(@"\bhidden\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Hidden();

    [GeneratedRegex(@"^(?<rest>[^0-9]*[^0-9\s])\s+(?<n>[0-9]+)$")]
    private static partial Regex CountAtEnd();

    [GeneratedRegex(@"(?<!\p{L})(?:hp|ac|cr)[\s:.=]*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex StatWord();

    [GeneratedRegex(@"[\p{L}\p{N}]+")]
    private static partial Regex Word();

    [GeneratedRegex(@"^(?<name>.*?)(?:^|\s+)x(?<n>[0-9]+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Counted();

    [GeneratedRegex(@"^(?<pair>.+?)\s+for\s+(?<n>[0-9]+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex HitLine();

    [GeneratedRegex(@"^(?<pair>.+?)\s+(?<n>[0-9]+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex HealLine();

    [GeneratedRegex(@"^.+?\s+hits\s+(?<b>.+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex HitsSomeone();

    [GeneratedRegex(@"^.+?\s+heals\s+(?<b>.+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex HealsSomeone();

    [GeneratedRegex(@"^.+?\s+misses\s+(?<b>.+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex MissesSomeone();

    [GeneratedRegex(@"^(?<b>.+?)\s+down$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex DownLine();
}
