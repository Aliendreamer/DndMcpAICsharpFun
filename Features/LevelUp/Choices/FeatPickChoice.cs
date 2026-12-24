using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>A feat, or an ability increase: "STR+2", "STR+1,CON+1" or "feat:Name|CON+1" (at the Epic Boon level a boon or
/// feat is just "Name|CON+1").</summary>
/// <param name="epic">The Epic Boon level: a boon or any other feat; only a boon's increase can go past 20.</param>
internal abstract partial class FeatPickChoice(string key, ChoiceListKind list, bool epic) : ILevelChoice
{
    private const int ScoreCap = 20;
    private const int EpicBoonCap = 30;

    [GeneratedRegex(@"^(STR|DEX|CON|INT|WIS|CHA)\s*\+\s*(\d)$", RegexOptions.IgnoreCase)]
    private static partial Regex IncreaseRegex();

    public string Key => key;

    public async Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        if (Label(ctx) is not { } label) return ChoiceOffer.None;
        var options = await ctx.OptionsAsync(list, ct);
        IReadOnlyList<string>? boons = null;
        if (epic)
        {
            // The boons first, then every other feat.
            boons = [.. options.Select(o => o.Name)];
            options = [.. options, .. (await ctx.OptionsAsync(ChoiceListKind.Feat, ct))
                .Where(f => !boons.Contains(f.Name, StringComparer.OrdinalIgnoreCase))];
        }
        return new ChoiceOffer(
            new StepChoice(key, OpenChoiceKind.AbilityScoreOrFeat, label, 1, options, options.Count == 0, ctx.Owned(options), boons), []);
    }

    /// <summary>The label of this level's pick; null: this level does not ask.</summary>
    protected abstract string? Label(LevelChoiceContext ctx);

    // A feat the hero already has can only be picked again when the corpus says it is repeatable.
    public string? Refuse(StepChoice choice, string answer) =>
        choice.Taken is not null
        && TryParse(answer, out var feat, out _, out _, out _)
        && feat is not null && choice.Taken.Contains(feat, StringComparer.OrdinalIgnoreCase)
            ? $"{feat} is already on the hero and can't be taken again; pick another."
            : null;

    public Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct)
    {
        Apply(ctx, choice, answer);
        return Task.CompletedTask;
    }

    private void Apply(ApplyContext ctx, StepChoice choice, string answer)
    {
        void Drop(string reason) => ctx.Dropped.Add(new DroppedChoice(ctx.Level, key, answer, reason));

        if (!TryParse(answer, out var feat, out var incs, out var alt, out var error))
        {
            Drop(error);
            return;
        }
        // With no list on file a typed name at the Epic Boon level is taken for a boon.
        var boon = epic && feat is not null
            && (choice.Options.Count == 0 || choice.Boons?.Contains(feat, StringComparer.OrdinalIgnoreCase) == true);
        if (feat is not null)
        {
            // A feat from the books brings its own ability increases (the canonical ability field).
            var known = choice.Options.FirstOrDefault(o => string.Equals(o.Name, feat, StringComparison.OrdinalIgnoreCase));
            // With a feat list on file the pick must be on it: a feat the list lacks would be applied without
            // its ability increases. (With no list at all the form takes a typed name.)
            if (known is null && choice.Options.Count > 0)
            {
                Drop($"{feat} is not in the {ctx.Books} books on file");
                return;
            }
            if (!TryResolveFeatAbility(feat, known, alt, incs, out incs, out error))
            {
                Drop(error);
                return;
            }
            SheetEdits.AddFeature(ctx.Sheet, feat, $"{(boon ? "Epic Boon" : "Feat")}, {ctx.Source}");
            ctx.FeatsTaken.Add(feat);
        }
        foreach (var (ability, amount) in incs)
            ctx.Increases.Add((ctx.Level,
                new AbilityIncrease(ability, amount, boon ? EpicBoonCap : ScoreCap, feat is null ? "ASI" : $"{feat} feat")));
    }

    /// <summary>Reads an answer. Error text when invalid.</summary>
    private bool TryParse(
        string value, out string? feat, out List<(string Key, int Amount)> incs, out int? alt, out string error)
    {
        feat = null; incs = []; alt = null; error = "";
        var text = value.Trim();
        string? incText = text;
        // At the Epic Boon level anything that is not a list of increases names a boon or a feat.
        var increasesOnly = SheetEdits.Split(text).Any() && SheetEdits.Split(text).All(t => IncreaseRegex().IsMatch(t));
        if (text.StartsWith(AsiValue.FeatPrefix, StringComparison.OrdinalIgnoreCase) || (epic && !increasesOnly))
        {
            if (text.StartsWith(AsiValue.FeatPrefix, StringComparison.OrdinalIgnoreCase)) text = text[AsiValue.FeatPrefix.Length..];
            var parts = text.Split('|', 2);
            feat = parts[0].Trim();
            incText = parts.Length > 1 ? parts[1].Trim() : null;
            if (feat.Length == 0) { error = "No feat name given"; return false; }
            // "#2:" in front of the picks names which of the feat's ability alternatives was taken (1-based).
            if (incText is { Length: > 0 } && incText[0] == '#')
            {
                var colon = incText.IndexOf(':');
                if (colon < 2 || !int.TryParse(incText[1..colon], out var n) || n < 1)
                { error = "The ability alternative is not valid"; return false; }
                alt = n;
                incText = incText[(colon + 1)..];
            }
        }
        if (incText is not null)
            foreach (var token in SheetEdits.Split(incText))
            {
                var m = IncreaseRegex().Match(token);
                if (!m.Success) { error = $"'{token}' is not an ability increase like STR+2"; return false; }
                incs.Add((m.Groups[1].Value.ToUpperInvariant(), int.Parse(m.Groups[2].Value)));
            }
        if (feat is null && incs.Count == 0) { error = "No ability increase given"; return false; }
        if (feat is null && incs.Sum(i => i.Amount) > 2) { error = "At most +2 in total"; return false; }
        return true;
    }

    /// <summary>The ability increases a taken feat gives. A feat with ability data (its alternatives from the books)
    /// applies the chosen alternative: fixed increases, plus exactly <c>count</c> different picks from the
    /// <c>choose</c> list, each worth the block's amount. Any other feat keeps a typed pick of at most +1 in total.</summary>
    private static bool TryResolveFeatAbility(
        string feat, CitedOption? known, int? alt, List<(string Key, int Amount)> picked,
        out List<(string Key, int Amount)> result, out string error)
    {
        error = "";
        if (known?.Abilities is not { Count: > 0 } alternatives)
        {
            result = picked;
            if (picked.Sum(i => i.Amount) > 1) { error = "At most +1 in total"; return false; }
            return true;
        }
        result = [];
        if (alternatives.Count > 1 && alt is null)
        {
            error = $"{feat} needs a choice of ability increase: {string.Join(" / ", alternatives.Select(a => a.Describe()))}";
            return false;
        }
        var index = (alt ?? 1) - 1;
        if (index < 0 || index >= alternatives.Count)
        {
            error = $"{feat} has no ability alternative #{index + 1}";
            return false;
        }
        var chosen = alternatives[index];
        result.AddRange(chosen.Fixed.Select(kv => (kv.Key, kv.Value)));
        if (chosen.ChooseFrom.Count == 0) return true;

        var keys = picked.Select(p => p.Key).ToList();
        if (picked.Count != chosen.ChooseCount
            || keys.Distinct(StringComparer.OrdinalIgnoreCase).Count() != keys.Count
            || picked.Any(p => p.Amount != chosen.ChooseAmount || !chosen.ChooseFrom.Contains(p.Key, StringComparer.OrdinalIgnoreCase)))
        {
            error = $"{feat} needs {chosen.ChooseCount} different ability pick(s) from {string.Join(", ", chosen.ChooseFrom)}, +{chosen.ChooseAmount} each";
            return false;
        }
        result.AddRange(picked);
        return true;
    }
}

internal sealed class AsiChoice() : FeatPickChoice(ChoiceKeys.Asi, ChoiceListKind.Feat, epic: false)
{
    // The Epic Boon level asks its own pick, which offers the ability increase too.
    protected override string? Label(LevelChoiceContext ctx) =>
        ctx.EpicBoonDue ? null : ctx.Delta.OpenChoices.FirstOrDefault(o => o.Kind == OpenChoiceKind.AbilityScoreOrFeat)?.Label;
}

internal sealed class EpicBoonChoice() : FeatPickChoice(ChoiceKeys.EpicBoon, ChoiceListKind.EpicBoon, epic: true)
{
    protected override string? Label(LevelChoiceContext ctx) => ctx.EpicBoonDue ? "Choose an Epic Boon or a feat" : null;
}
