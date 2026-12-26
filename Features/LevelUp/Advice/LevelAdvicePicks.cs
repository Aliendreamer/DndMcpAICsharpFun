using System.Text.RegularExpressions;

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

    /// <summary>The name as whole words, in any case.</summary>
    public static bool Names(string text, string name) =>
        !string.IsNullOrWhiteSpace(name)
        && Regex.IsMatch(
            text, $@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(name.Trim())}(?![\p{{L}}\p{{N}}])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>From the player's last message with the app's opening for this hero to the end; without one, from the
    /// player's first message that names the hero; null when there is neither. When too long, the oldest messages go,
    /// whole; only a newest message that is too long by itself is cut.</summary>
    public static string? Conversation(
        IReadOnlyList<(string Role, string Text)> turns, string heroName, int max = ConversationMax)
    {
        var said = turns.ToList();
        var from = said.FindLastIndex(t => t.Role == "user" && LevelChatOpening.IsIn(t.Text, heroName));
        if (from < 0) from = said.FindIndex(t => t.Role == "user" && Names(t.Text, heroName));
        if (from < 0) return null;

        var lines = said.Skip(from).Select(t => $"{(t.Role == "user" ? "Player" : "Assistant")}: {t.Text.Trim()}").ToList();
        var first = lines.Count - 1;
        var length = lines[first].Length;
        while (first > 0 && length + lines[first - 1].Length + 1 <= max) length += lines[--first].Length + 1;
        var text = string.Join('\n', lines.Skip(first));
        return text.Length <= max ? text : text[^max..];
    }

    /// <summary>The options of a choice that could be picked: named in the conversation and not on the hero.</summary>
    public static IReadOnlyList<CitedOption> Candidates(StepChoice choice, string conversation) =>
        [.. choice.Options.Where(o => !Taken(choice, o.Name) && Names(conversation, o.Name))];

    /// <summary>Whether the model has anything to choose from for this choice.</summary>
    public static bool Askable(StepChoice choice, string conversation) =>
        Candidates(choice, conversation).Count > 0
        || (choice.Key == ChoiceKeys.Asi && Abilities.Any(a => NamesAbility(conversation, a.Short)));

    /// <summary>The answer to store for what the model said about one choice; null leaves it open.</summary>
    public static string? Check(StepChoice choice, IReadOnlyList<string> said, string conversation)
    {
        if (choice.Key is ChoiceKeys.Asi or ChoiceKeys.EpicBoon) return CheckAsi(choice, said, conversation);

        var names = said.Select(s => s.Trim()).Where(s => s.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (names.Count > choice.Count) return null;
        var candidates = Candidates(choice, conversation);
        var picks = names
            .Select(n => candidates.FirstOrDefault(o => Same(o.Name, n))?.Name)
            .OfType<string>().ToList();
        return picks.Count == 0 ? null : string.Join(",", picks);
    }

    private static string? CheckAsi(StepChoice choice, IReadOnlyList<string> said, string conversation)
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

        if (feats.Count > 1 || Candidates(choice, conversation).FirstOrDefault(o => Same(o.Name, feats[0])) is not { } feat)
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

    private static bool NamesAbility(string text, string ability) =>
        Abilities.Any(a => a.Short == ability && (Names(text, a.Short) || Names(text, a.Long)));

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
