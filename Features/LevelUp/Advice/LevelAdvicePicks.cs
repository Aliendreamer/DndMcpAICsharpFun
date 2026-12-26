using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;

namespace DndMcpAICsharpFun.Features.LevelUp.Advice;

/// <summary>
/// The rules of the picks a chat gives back, all pure. The model only proposes: a pick counts when the level asks for it,
/// it is one of the level's options, the hero may take it and the conversation names it. Nothing is guessed.
/// </summary>
public static partial class LevelAdvicePicks
{
    /// <summary>The most of a conversation the model reads; the newest text is kept.</summary>
    public const int ConversationMax = 12_000;

    private static readonly (string Short, string Long)[] Abilities =
    [
        ("STR", "Strength"), ("DEX", "Dexterity"), ("CON", "Constitution"),
        ("INT", "Intelligence"), ("WIS", "Wisdom"), ("CHA", "Charisma"),
    ];

    /// <summary>The name as whole words, in any case, and not only as a part of a longer known name ("Shield" in
    /// "Shield of Faith").</summary>
    public static bool Names(string text, string name, IReadOnlyCollection<string>? known = null)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        name = name.Trim();
        foreach (var longer in known ?? [])
            if (longer.Length > name.Length && longer.Contains(name, StringComparison.OrdinalIgnoreCase))
                text = Regex.Replace(text, Words(longer), "|", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        return Regex.IsMatch(text, Words(name), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private static string Words(string name) => $@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(name)}(?![\p{{L}}\p{{N}}])";

    /// <summary>The part of the chat that is about this hero: from the player's last message with the app's opening for
    /// it, without one from the player's first message that names it, and in both up to the app's opening for another
    /// hero. An opening is this hero's when its snapshot is one of the hero's (a copy has the same name). When too long,
    /// the oldest messages go, whole; only a newest message too long by itself is cut.</summary>
    /// <returns>No text when the chat has nothing on this hero; <c>CutAway</c> when the length limit is why.</returns>
    public static (string? Text, bool CutAway) Conversation(
        IReadOnlyList<(string Role, string Text)> turns, string heroName, IReadOnlyCollection<long> snapshots,
        int max = ConversationMax)
    {
        // Per message: null no opening, true this hero's, false another's.
        var openings = turns.Select(t => t.Role == "user" && LevelChatOpening.Read(t.Text) is { } o
            ? (bool?)(o.Snapshot is { } s ? snapshots.Contains(s) : Same(o.Hero, heroName))
            : null).ToList();
        var from = openings.LastIndexOf(true);
        for (var i = 0; from < 0 && i < turns.Count; i++)
        {
            if (openings[i] == false)
            {
                // After a namesake's opening the name no longer says which of the two is meant.
                if (Same(LevelChatOpening.Read(turns[i].Text)!.Value.Hero, heroName)) break;
                continue;
            }

            if (turns[i].Role == "user" && Names(turns[i].Text, heroName)) from = i;
        }

        if (from < 0) return (null, false);
        var end = openings.IndexOf(false, from + 1);
        var lines = turns.Take(end < 0 ? turns.Count : end).Skip(from)
            .Select(t => $"{(t.Role == "user" ? "Player" : "Assistant")}: {t.Text.Trim()}").ToList();
        var first = lines.Count - 1;
        var length = lines[first].Length;
        while (first > 0 && length + lines[first - 1].Length + 1 <= max) length += lines[--first].Length + 1;
        var text = string.Join('\n', lines.Skip(first));
        if (text.Length > max) text = text[^max..];
        return first > 0 && !Names(text, heroName) ? (null, true) : (text, false);
    }

    private const int ScoreCap = 20;
    private const int BoonCap = 30;

    /// <summary>The answer would push a score past its cap (20; a boon's increase 30).</summary>
    public static bool OverCap(StepChoice choice, string value, IReadOnlyDictionary<string, int> scores)
    {
        if (choice.Key is not (ChoiceKeys.Asi or ChoiceKeys.EpicBoon)) return false;
        var fields = AsiAnswer.Read(choice.Key, value);
        var gains = new List<(string Ability, int Amount)>();
        if (fields.Mode == AsiValue.ModeAbilities2) gains.Add((fields.First, 2));
        else if (fields.Mode == AsiValue.ModeAbilities11) gains.AddRange([(fields.First, 1), (fields.Second, 1)]);
        else if (choice.Options.FirstOrDefault(o => Same(o.Name, fields.Feat))?.Abilities is { Count: > 0 } alternatives)
        {
            var chosen = alternatives[Math.Clamp(fields.Alternative, 1, alternatives.Count) - 1];
            gains.AddRange(chosen.Fixed.Select(f => (f.Key, f.Value)));
            gains.AddRange((fields.Picks ?? []).Take(chosen.ChooseCount).Select(p => (p, chosen.ChooseAmount)));
        }
        else if (fields.FeatAbility.Length > 0) gains.Add((fields.FeatAbility, 1));

        var cap = choice.Key == ChoiceKeys.EpicBoon
                  && choice.Boons?.Contains(fields.Feat, StringComparer.OrdinalIgnoreCase) == true ? BoonCap : ScoreCap;
        return gains.Any(g => scores.TryGetValue(g.Ability, out var score) && score + g.Amount > cap);
    }

    /// <summary>The options of a choice that could be picked: named in the conversation and not on the hero.</summary>
    public static IReadOnlyList<CitedOption> Candidates(
        StepChoice choice, string conversation, IReadOnlyCollection<string>? known = null) =>
        [.. choice.Options.Where(o => !Taken(choice, o.Name) && Names(conversation, o.Name, known))];

    /// <summary>Whether the model has anything to choose from for this choice.</summary>
    public static bool Askable(StepChoice choice, string conversation, IReadOnlyCollection<string>? known = null) =>
        Candidates(choice, conversation, known).Count > 0
        || (choice.Key == ChoiceKeys.Asi && Abilities.Any(a => NamesAbility(conversation, a.Short)));

    public static IReadOnlyDictionary<string, int> Scores(CharacterSheet sheet) => new Dictionary<string, int>
    {
        ["STR"] = sheet.Strength, ["DEX"] = sheet.Dexterity, ["CON"] = sheet.Constitution,
        ["INT"] = sheet.Intelligence, ["WIS"] = sheet.Wisdom, ["CHA"] = sheet.Charisma,
    };

    /// <summary>The answer to store for what the model said about one choice; null leaves it open.</summary>
    public static string? Check(StepChoice choice, IReadOnlyList<string> said, string conversation, IReadOnlyCollection<string>? known = null)
    {
        if (choice.Key is ChoiceKeys.Asi or ChoiceKeys.EpicBoon) return CheckAsi(choice, said, conversation, known);

        var names = said.Select(s => s.Trim()).Where(s => s.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (names.Count > choice.Count) return null;
        var candidates = Candidates(choice, conversation, known);
        var picks = names
            .Select(n => candidates.FirstOrDefault(o => Same(o.Name, n))?.Name)
            .OfType<string>().ToList();
        return picks.Count == 0 ? null : string.Join(",", picks);
    }

    private static string? CheckAsi(
        StepChoice choice, IReadOnlyList<string> said, string conversation, IReadOnlyCollection<string>? known)
    {
        var feats = new List<string>();
        var increases = new List<(string Ability, int? Amount)>();
        // The model often writes a feat as the list shows it: "Name (CON +1)". An ability in brackets counts; other
        // words in brackets (the list's "choose 1 of …") are dropped.
        var plain = said.Select(s => BracketRegex().Replace(
            s, m => Increase(m.Groups["inside"].Value.Trim()) is null ? "" : "," + m.Groups["inside"].Value));
        foreach (var token in plain.SelectMany(s => s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)))
        {
            if (Increase(token) is { } increase) increases.Add(increase);
            else feats.Add(token.StartsWith(AsiValue.FeatPrefix, StringComparison.OrdinalIgnoreCase)
                ? token[AsiValue.FeatPrefix.Length..].Trim() : token);
        }

        if (increases.Any(i => !NamesAbility(conversation, i.Ability))) return null;

        if (feats.Count == 0)
        {
            if (choice.Key != ChoiceKeys.Asi) return null;
            // Exactly two points: one ability alone without "+2" could mean either, so it stays open.
            var totals = increases.GroupBy(i => i.Ability).Select(g => (Ability: g.Key, Amount: g.Sum(i => i.Amount ?? 1))).ToList();
            return totals switch
            {
                [{ Amount: 2 } one] => $"{one.Ability}+2",
                [{ Amount: 1 } first, { Amount: 1 } second] => $"{first.Ability}+1,{second.Ability}+1",
                _ => null,
            };
        }

        if (feats.Count > 1 || Candidates(choice, conversation, known).FirstOrDefault(o => Same(o.Name, feats[0])) is not { } feat)
            return null;

        var picks = increases.Select(i => i.Ability).Distinct().ToList();
        var alternative = 1;
        if (feat.Abilities is { Count: > 1 } alternatives)
        {
            var fitting = Enumerable.Range(1, alternatives.Count)
                .Where(n => alternatives[n - 1] is { ChooseCount: > 0 } a && picks.Count(a.ChooseFrom.Contains) == a.ChooseCount)
                .ToList();
            if (fitting is not [var only]) return null;
            alternative = only;
        }

        return AsiAnswer.Of(
            choice.Key,
            new AsiFields(AsiValue.ModeFeat, Feat: feat.Name, Alternative: alternative, Picks: picks),
            choice.Options);
    }

    /// <summary>"STR", "Strength +2", "CON +1" or "+1 Con"; null for anything else.</summary>
    private static (string Ability, int? Amount)? Increase(string token)
    {
        var m = IncreaseRegex().Match(token);
        if (!m.Success) return null;
        var word = m.Groups["ability"].Value;
        var ability = Abilities.FirstOrDefault(a => Same(a.Short, word) || Same(a.Long, word)).Short;
        if (ability is null) return null;
        var amount = m.Groups["before"].Success ? m.Groups["before"] : m.Groups["after"];
        return (ability, amount.Success ? int.Parse(amount.Value) : null);
    }

    /// <summary>The long name in any case; the short form only in capitals or next to a "+N" ("con" is a word).</summary>
    private static bool NamesAbility(string text, string ability) =>
        Abilities.Any(a => a.Short == ability
            && (Names(text, a.Long)
                || Regex.IsMatch(text, Words(a.Short), RegexOptions.CultureInvariant)
                || Regex.IsMatch(
                    text, $@"\+\s*\d\s*(?:to\s+)?{a.Short}(?![\p{{L}}])|(?<![\p{{L}}]){a.Short}\s*\+\s*\d",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)));

    /// <summary>A choice with nothing, or with fewer picks than the level asks.</summary>
    public static bool IsOpen(StepChoice choice, string? value) =>
        string.IsNullOrWhiteSpace(value)
        || (choice.Key is not (ChoiceKeys.Asi or ChoiceKeys.EpicBoon) && choice.Options.Count > 0
            && Split(value).Length < choice.Count);

    /// <summary>Whether an answer read earlier still suits the level as planned now (the hero may have changed).</summary>
    public static bool StillFits(StepChoice choice, string value)
    {
        bool Offered(string name) => choice.Options.Any(o => Same(o.Name, name)) && !Taken(choice, name);
        if (choice.Key is ChoiceKeys.Asi or ChoiceKeys.EpicBoon)
        {
            if (choice.Key == ChoiceKeys.Asi && AsiValue.AbilityIncreases(value) is { } increases) return increases.Count > 0;
            var name = AsiValue.TryFeatName(value, out var feat) ? feat : value.Split('|')[0];
            return Offered(name);
        }

        var picks = Split(value);
        return picks.Length <= choice.Count && picks.All(Offered);
    }

    /// <summary>The class of each level: the one the model says, when it is a class of the edition that the conversation
    /// names; else the class of the level before.</summary>
    public static IReadOnlyDictionary<int, string> Classes(
        IReadOnlyDictionary<int, string> said, string last, IReadOnlyList<string> known, string conversation,
        int from, int to)
    {
        var classes = new Dictionary<int, string>();
        for (var level = from; level <= to; level++)
        {
            if (said.TryGetValue(level, out var name)
                && known.FirstOrDefault(k => Same(k, name.Trim())) is { } real
                && (Same(real, last) || Names(conversation, real)))
                last = real;
            classes[level] = last;
        }

        return classes;
    }

    /// <summary>A stored answer in words: "feat:Skill Expert|STR+1" reads "Skill Expert, STR+1".</summary>
    public static string Text(string value)
    {
        var text = value.StartsWith(AsiValue.FeatPrefix, StringComparison.OrdinalIgnoreCase)
            ? value[AsiValue.FeatPrefix.Length..] : value;
        return string.Join(", ", AlternativeMark().Replace(text, "").Split([',', '|'], StringSplitOptions.RemoveEmptyEntries));
    }

    private static string[] Split(string value) =>
        value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static bool Taken(StepChoice choice, string name) =>
        choice.Taken?.Contains(name, StringComparer.OrdinalIgnoreCase) == true;

    private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    [GeneratedRegex(@"^(?:\+\s*(?<before>\d)\s*)?(?<ability>[A-Za-z]+)(?:\s*\+\s*(?<after>\d))?$")]
    private static partial Regex IncreaseRegex();

    [GeneratedRegex(@"\s*\((?<inside>[^()]*)\)")]
    private static partial Regex BracketRegex();

    [GeneratedRegex(@"#\d+:")]
    private static partial Regex AlternativeMark();
}
