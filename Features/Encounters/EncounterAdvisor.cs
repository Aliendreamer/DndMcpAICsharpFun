using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>Everything the advisor is told about the encounter being built.</summary>
public sealed record AdvisorContext(
    IReadOnlyList<int> Party,
    DndVersion Edition,
    string? Environment,
    string? Theme,
    Difficulty Target,
    IReadOnlyList<EncounterMonster> Monsters,
    LiveRating Rating,
    IReadOnlyList<string>? PartyDetails = null,
    FightEstimate? Estimate = null,
    GroupSize Size = GroupSize.Any);

/// <summary>A comment, or the reason there is none.</summary>
public sealed record AdvisorComment(string? Text, string? Error);

/// <summary>Checked proposals, or the reason there are none.</summary>
public sealed record AdvisorSuggestions(IReadOnlyList<EncounterProposal> Proposals, string? Error);

/// <summary>
/// The model as advisor of the encounter builder. It comments on the encounter and suggests two or three changes;
/// it never does the math: every rating comes from <see cref="LiveRating"/>, and a suggested monster must exist in the
/// filtered list (<see cref="ProposalResolver"/>). One small dedicated prompt on the app's chat client, no tools, no persona.
/// The prompt and the answer are never logged.
/// </summary>
public sealed partial class EncounterAdvisor(IChatClient chat, ILogger<EncounterAdvisor>? log = null, TimeSpan? timeout = null)
{
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(120);
    public const string Unavailable = "The advisor is not available right now. Try again in a moment.";
    public const string TooSlow = "The advisor took too long. Try again.";
    public const string Unreadable = "The advisor's answer could not be used. Try again, or word the request differently.";
    public const string NothingUsable = "The advisor had no usable suggestion for that. Try wording the request differently.";
    public const string NeedMonsters = "Add a monster first.";

    /// <summary>The most candidate names shown to the model; a longer list is thinned evenly.</summary>
    internal const int MaxCandidates = 150;
    private const int MaxCommentChars = 1000;

    internal const string CommentSystem =
        "You advise a D&D dungeon master on one encounter. Use only the numbers you are given; never calculate XP or difficulty yourself. " +
        "Write 2 to 4 plain sentences about tactics, how the encounter fits the party's level, their armor class, hit points, weapon attacks and spell save DCs, any buffs or concentration, the fight estimate when given, and the theme or environment. No lists, no markdown.";

    internal const string SuggestSystem =
        "You advise a D&D dungeon master on one encounter. Propose 2 or 3 different changes to the monster list that fit the request. " +
        "Use only monster names from the candidate list or from the current encounter; when the encounter has no monsters yet, every proposal adds some. Take the party's armor class, hit points, attacks and buffs into account. Never calculate XP or difficulty. " +
        "Answer with JSON only, in this shape: " +
        "{\"proposals\":[{\"title\":\"short title\",\"note\":\"one sentence on why\",\"changes\":[{\"op\":\"add\",\"monster\":\"Name\",\"count\":2},{\"op\":\"remove\",\"monster\":\"Name\"},{\"op\":\"set\",\"monster\":\"Name\",\"count\":3}]}]}";

    public async Task<AdvisorComment> CommentAsync(AdvisorContext ctx, CancellationToken ct)
    {
        if (ctx.Monsters.Count == 0) return new AdvisorComment(null, NeedMonsters);
        var prompt = new StringBuilder().Append(Describe(ctx));
        var (text, error) = await AskAsync(CommentSystem, prompt.ToString(), json: false, ct);
        if (error is not null) return new AdvisorComment(null, error);
        var clean = Clean(text!);
        if (clean.Length == 0) return new AdvisorComment(null, NothingUsable);
        if (clean.Length > MaxCommentChars) clean = clean[..MaxCommentChars].TrimEnd() + "…";
        return new AdvisorComment(clean, null);
    }

    public async Task<AdvisorSuggestions> SuggestAsync(
        AdvisorContext ctx, string request, IReadOnlyList<MonsterRef> pool, CancellationToken ct)
    {
        var ask = (request ?? "").Trim();
        if (ask.Length > 300) ask = ask[..300];
        var prompt = new StringBuilder().Append(Describe(ctx))
            .Append("\nRequest: ").Append(ask.Length == 0 ? "suggest better options" : ask)
            .Append("\nCandidate monsters (name, CR):\n").Append(Candidates(pool, ctx));
        var (text, error) = await AskAsync(SuggestSystem, prompt.ToString(), json: true, ct);
        if (error is not null) return new AdvisorSuggestions([], error);

        var raw = Parse(text!);
        if (raw is null) return new AdvisorSuggestions([], Unreadable);
        var proposals = ProposalResolver.Resolve(raw, ctx.Monsters, pool, ctx.Party, ctx.Edition, ctx.Target)
            .Select(p => TargetFit.Fit(p, ctx.Party, ctx.Edition, ctx.Target, ctx.Size)).ToList();
        return proposals.Count == 0 ? new AdvisorSuggestions([], NothingUsable) : new AdvisorSuggestions(proposals, null);
    }

    private async Task<(string? Text, string? Error)> AskAsync(string system, string user, bool json, CancellationToken ct)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeout ?? DefaultTimeout);
        try
        {
            var options = new ChatOptions { ResponseFormat = json ? ChatResponseFormat.Json : null };
            var response = await chat.GetResponseAsync(
                [new ChatMessage(ChatRole.System, system), new ChatMessage(ChatRole.User, user)], options, cts.Token);
            return (response.Text ?? "", null);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return (null, TooSlow);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // The type only: a provider's message can quote the request.
            log?.LogWarning("The encounter advisor's model call failed ({ExceptionType})", ex.GetType().Name);
            return (null, Unavailable);
        }
    }

    internal static string Describe(AdvisorContext c)
    {
        var sb = new StringBuilder();
        sb.Append("Rules: ").Append(c.Edition == DndVersion.Edition2024 ? "2024" : "2014").Append('\n');
        sb.Append("Party: ").Append(c.Party.Count).Append(" heroes, levels ").Append(string.Join(", ", c.Party)).Append('\n');
        if (c.PartyDetails is { Count: > 0 })
            foreach (var line in c.PartyDetails) sb.Append("- ").Append(line).Append('\n');
        sb.Append("Environment: ").Append(string.IsNullOrWhiteSpace(c.Environment) ? "any" : c.Environment).Append('\n');
        if (!string.IsNullOrWhiteSpace(c.Theme)) sb.Append("Theme: ").Append(c.Theme.Trim()).Append('\n');
        sb.Append("Target difficulty: ").Append(DifficultyNames.Of(c.Target, c.Edition)).Append('\n');
        if (Aim(c) is { } aim) sb.Append(aim).Append('\n');
        if (SizeText(c.Size) is { } size) sb.Append(size).Append('\n');
        sb.Append(c.Monsters.Count == 0 ? "Monsters: none yet\n" : "Monsters:\n");
        foreach (var m in c.Monsters)
        {
            sb.Append("- ").Append(m.Count).Append("x ").Append(m.Name).Append(", CR ").Append(MonsterGrouping.CrText(m.Cr))
                .Append(", ").Append(m.Xp).Append(" XP each");
            if (m.Ac is { } ac) sb.Append(", AC ").Append(ac);
            if (m.AverageHp > 0) sb.Append(", HP ").Append(m.AverageHp);
            sb.Append('\n');
        }
        var r = c.Rating;
        if (c.Monsters.Count == 0)
        {
            sb.Append(BandsLabel(c.Edition)).Append(" for this party (computed by the app, adjusted XP): ").Append(r.BoundaryText).Append('\n');
            return sb.ToString();
        }
        sb.Append("Rating (computed by the app): ").Append(r.BandName).Append("; total ").Append(r.TotalXp).Append(" XP, multiplier ")
            .Append(r.Multiplier.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)).Append(", adjusted ")
            .Append(r.AdjustedXp).Append(" XP; ").Append(BandsLabel(c.Edition).ToLowerInvariant()).Append(" for this party: ")
            .Append(r.BoundaryText).Append('\n');
        if (r.Assessment.XpOverBudget is { } over) sb.Append("Over the highest budget by ").Append(over).Append(" XP\n");
        if (c.Estimate is { } e) sb.Append(e.AdvisorText).Append('\n');
        return sb.ToString();
    }

    /// <summary>"Aim for adjusted XP 4800 to 7599 (Medium). Sizes that fit: 1 × CR 8 · 2 × CR 4 · 4 × CR 2": the target in numbers.</summary>
    internal static string? Aim(AdvisorContext c)
    {
        var bands = PartyBudgetGuide.For(c.Party, c.Edition);
        var i = bands.ToList().FindIndex(b => b.Band == c.Rating.Target);
        if (i < 0) return null;
        // 2014: from the band's start to the next one's. 2024: above the budget below, up to the band's own.
        var range = c.Edition == DndVersion.Edition2024
            ? i == 0 ? $"up to {bands[i].Xp}" : $"{bands[i - 1].Xp + 1} to {bands[i].Xp}"
            : $"{bands[i].Xp}" + (i + 1 < bands.Count ? $" to {bands[i + 1].Xp - 1}" : " or more");
        var sizes = bands[i].Examples.Count > 0 ? ". Sizes that fit: " + string.Join(" · ", bands[i].Examples.Select(e => e.Text)) : "";
        return $"Aim for adjusted XP {range} ({DifficultyNames.Of(c.Rating.Target, c.Edition)}){sizes}. Pick monsters strong enough for that; the app sets the final counts.";
    }

    private static string BandsLabel(DndVersion ed) => ed == DndVersion.Edition2024 ? "Band budgets" : "Band starts";

    internal static string? SizeText(GroupSize size) => size switch
    {
        GroupSize.Few => $"Group size: few strong monsters, {TargetFit.FewMax} at most in total (one big creature rather than a crowd).",
        GroupSize.Many => $"Group size: many weaker monsters, {TargetFit.ManyMin} or more in total (a pack or a horde).",
        _ => null,
    };

    /// <summary>The fewest candidates worth narrowing to; below this the wider list is kept.</summary>
    private const int MinCandidates = 10;

    /// <summary>
    /// The candidate names: monsters that fit the target and group size (any: a quarter of the 4-monster example's XP up
    /// to the 1-monster CR; few: half the 2-monster example's XP up to the 1-monster CR; many: an eighth of the 4-monster
    /// example's XP up to its CR), else every monster the party could face; thinned evenly if too many.
    /// </summary>
    internal static string Candidates(IReadOnlyList<MonsterRef> pool, AdvisorContext ctx)
    {
        var top = ctx.Rating.Boundaries.Count > 0 ? ctx.Rating.Boundaries[^1].Xp : int.MaxValue;
        var cap = EncounterMath.HighestCrAtOrBelowXp(top);
        var usable = pool.Where(m => m.Cr <= cap).ToList();
        var band = PartyBudgetGuide.For(ctx.Party, ctx.Edition).FirstOrDefault(b => b.Band == ctx.Rating.Target);
        if (band is { Examples.Count: > 0 })
        {
            double ExampleCr(int count) => (band.Examples.FirstOrDefault(e => e.Count == count) ?? band.Examples[^1]).Cr;
            var (hi, minXp) = ctx.Size switch
            {
                GroupSize.Few => (ExampleCr(1), EncounterMath.CrToXp(ExampleCr(2)) / 2),
                GroupSize.Many => (ExampleCr(4), EncounterMath.CrToXp(ExampleCr(4)) / 8),
                _ => (band.Examples.Max(e => e.Cr), EncounterMath.CrToXp(band.Examples.Min(e => e.Cr)) / 4),
            };
            var fitting = usable.Where(m => m.Cr <= hi && m.Xp >= minXp).ToList();
            if (fitting.Count >= MinCandidates) usable = fitting;
        }
        if (usable.Count == 0) usable = [.. pool];
        if (usable.Count > MaxCandidates)
        {
            var step = (double)usable.Count / MaxCandidates;
            usable = [.. Enumerable.Range(0, MaxCandidates).Select(i => usable[(int)(i * step)])];
        }
        return string.Join("\n", usable.Select(m => $"{m.Name} ({MonsterGrouping.CrText(m.Cr)})"));
    }

    [GeneratedRegex(@"<think>.*?</think>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex ThinkBlock();

    private static string Clean(string text) => ThinkBlock().Replace(text, "").Trim();

    /// <summary>Reads the model's JSON (also inside a code fence or after some words); null when it cannot be read.</summary>
    internal static IReadOnlyList<RawProposal>? Parse(string text)
    {
        var s = Clean(text);
        var start = s.IndexOfAny(['{', '[']);
        if (start < 0) return null;
        var end = Math.Max(s.LastIndexOf('}'), s.LastIndexOf(']'));
        if (end <= start) return null;
        try
        {
            using var doc = JsonDocument.Parse(s[start..(end + 1)]);
            var root = doc.RootElement;
            JsonElement list;
            if (root.ValueKind == JsonValueKind.Array) list = root;
            else if (root.ValueKind == JsonValueKind.Object && Prop(root, "proposals") is { ValueKind: JsonValueKind.Array } p) list = p;
            else return null;

            var result = new List<RawProposal>();
            foreach (var item in list.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object || Prop(item, "changes") is not { ValueKind: JsonValueKind.Array } changes) continue;
                var cs = new List<ProposedChange>();
                foreach (var c in changes.EnumerateArray())
                {
                    if (c.ValueKind != JsonValueKind.Object) continue;
                    var op = Str(Prop(c, "op") ?? Prop(c, "action"));
                    var monster = Str(Prop(c, "monster") ?? Prop(c, "name"));
                    if (op is null || monster is null) continue;
                    cs.Add(new ProposedChange(op, monster, Int(Prop(c, "count"))));
                }
                result.Add(new RawProposal(Str(Prop(item, "title")) ?? "", Str(Prop(item, "note")) ?? "", cs));
            }
            return result;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static JsonElement? Prop(JsonElement o, string name)
    {
        foreach (var p in o.EnumerateObject())
            if (p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return p.Value;
        return null;
    }

    private static string? Str(JsonElement? e) =>
        e is { ValueKind: JsonValueKind.String } v && !string.IsNullOrWhiteSpace(v.GetString()) ? v.GetString() : null;

    private static int? Int(JsonElement? e) => e switch
    {
        { ValueKind: JsonValueKind.Number } n when n.TryGetInt32(out var i) => i,
        { ValueKind: JsonValueKind.String } s when int.TryParse(s.GetString(), out var i) => i,
        _ => null,
    };
}
