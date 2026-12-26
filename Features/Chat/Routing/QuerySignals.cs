using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Chat.Routing;

/// <summary>
/// High-precision deterministic signal pass for the query router. Returns a tool group ONLY when
/// exactly one signal family matches — an ambiguous query (0 or ≥2 matches) returns null and defers
/// to the embedding backstop. This keeps the fast path precise: it fires on clear intent and stays
/// silent when unsure, rather than guessing.
/// </summary>
public static partial class QuerySignals
{
    /// <summary>The group when exactly one signal family matches; null when none or several do.</summary>
    public static string? Detect(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return null;

        string? hit = null;
        var count = 0;
        void Consider(bool matched, string group)
        {
            if (!matched) return;
            count++;
            hit = group;
        }

        // Order is irrelevant — a ≥2 match returns null regardless, so precision is order-free.
        Consider(GenerationSignal().IsMatch(query), ToolGroups.Generation);
        Consider(CharacterResolutionSignal().IsMatch(query), ToolGroups.CharacterResolution);
        Consider(StructuredLookupSignal().IsMatch(query), ToolGroups.StructuredLookup);

        return count == 1 ? hit : null;
    }

    // Imperative content-creation: "generate an NPC", "make me a villain", "prep a session",
    // "build me an encounter", "recommend a build", "critique my build".
    [GeneratedRegex(
        @"\b(generate|make me an?|build me an?|prep(are)?\s+(a\s+)?session|recommend\s+(a|an)\s+build|critique\s+(my\s+)?build|design\s+(a|an)\s+(npc|encounter|monster|villain))\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex GenerationSignal();

    // Character-referential: possessive "my", or first-person modal ("can I cast", "do I have",
    // "what do I get"). These are questions about THIS character → the resolution engine.
    [GeneratedRegex(
        @"\bmy\b|\b(can|do|will|should|could)\s+i\b|\bwhat\s+do\s+i\s+get\b|\bfor\s+my\s+(character|hero|pc)\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex CharacterResolutionSignal();

    /// <summary>
    /// True when the query is about levelling up a character ("reach level 5", "level up", "next level",
    /// "what should I take at level 4"). Not a routing family: it only decides whether <c>plan_level_up</c> is
    /// offered on top of the routed group, so ordinary "my …" questions keep the smaller tool set.
    /// </summary>
    public static bool IsLevelUp(string query) =>
        !string.IsNullOrWhiteSpace(query) && LevelUpSignal().IsMatch(query);

    [GeneratedRegex(
        @"\blevel(?:s|ing|led)?[\s-]+up\b|\b(?:reach|reaching|hit|hitting|get\s+to|getting\s+to|advance\s+to)\s+level\s+\d+|\bnext\s+level\b|\b(?:take|pick|choose|get|gain)\b[^.?!]{0,40}\bat\s+level\s+\d+",
        RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LevelUpSignal();

    /// <summary>
    /// True when the query asks to prep a game session ("prep my next game session", "prepare our session",
    /// "session prep"). Not a routing family: like <see cref="IsLevelUp"/> it only decides whether
    /// <c>prep_session</c> is offered on top of the routed group, because a DM's "my"/"our" sends the query to
    /// character resolution or the embedding backstop (roadmap 42, 2026-12-21).
    /// </summary>
    public static bool IsSessionPrep(string query) =>
        !string.IsNullOrWhiteSpace(query) && SessionPrepSignal().IsMatch(query);

    [GeneratedRegex(
        @"\bprep(?:are|aring|ping)?\s+(?:(?:a|an|the|my|our|this|tonight'?s|next|upcoming|game|weekly)\s+){0,3}sessions?\b|\bsession\s+prep\b",
        RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SessionPrepSignal();

    // Set / quantifier phrasing that wants a returned SET, not a passage.
    [GeneratedRegex(
        @"\b(all|every|list|how\s+many)\b|\bwhich\s+\w+.*\b(can|are|have|grant)\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex StructuredLookupSignal();
}