using System.Collections.Concurrent;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Puts together and caches the persona of a game: <c>&lt;Persona&gt;/base.md</c>, whose places (<c>{{name}}</c>) are
/// filled from the <c>## name</c> parts of <c>&lt;Persona&gt;/&lt;game&gt;.md</c>. Falls back to a built-in text when the
/// basic file is absent or empty, so chat never runs without a system prompt.
/// </summary>
public sealed partial class PersonaProvider
{
    private readonly ChatPersonaOptions _options;
    private readonly ConcurrentDictionary<GameSystem, string> _texts = new();

    public PersonaProvider(IOptions<ChatPersonaOptions> options)
    {
        _options = options.Value;
    }

    /// <summary>Built-in fallback used when the basic persona file is missing or empty.</summary>
    public static string DefaultTextOf(GameSystem game) => game switch
    {
        GameSystem.Dnd =>
            "You are a knowledgeable D&D 5e companion. Help the user with rules, lore, " +
            "character building, and encounter advice. Always base rules answers on the " +
            "official source books when possible, and clearly state when you are unsure.",
        GameSystem.Cosmere =>
            "You are a knowledgeable Cosmere RPG companion. Help the user with rules, lore and " +
            "character building. Always base answers on the official source books, look them up " +
            "first, and clearly state when you are unsure.",
        _ => throw new ArgumentOutOfRangeException(nameof(game), game, "Unknown game."),
    };

    public string GetPersonaText(GameSystem game) => _texts.GetOrAdd(game, PutTogether);

    private string PutTogether(GameSystem game)
    {
        var folder = Path.Combine(_options.PersonasDirectory, _options.Persona);
        var basic = ReadOrEmpty(Path.Combine(folder, "base.md"));
        if (basic.Length == 0) return DefaultTextOf(game);

        var parts = Parts(ReadOrEmpty(Path.Combine(folder, $"{game.WireName()}.md")));
        return Place().Replace(basic, place => parts.TryGetValue(place.Groups[1].Value, out var part) && part.Length > 0
            ? part
            : throw new InvalidOperationException(
                $"The persona's {game.WireName()} part has no text for the place '{place.Groups[1].Value}'."));
    }

    private static string ReadOrEmpty(string path) =>
        File.Exists(path) ? File.ReadAllText(path).ReplaceLineEndings("\n").Trim() : string.Empty;

    private static Dictionary<string, string> Parts(string text)
    {
        // Split keeps the captured heading names: [before the first, name, text, name, text ...].
        var pieces = Heading().Split(text);
        var parts = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var i = 1; i + 1 < pieces.Length; i += 2)
            parts[pieces[i]] = pieces[i + 1].Trim();
        return parts;
    }

    [GeneratedRegex(@"\{\{([a-z-]+)\}\}")]
    private static partial Regex Place();

    [GeneratedRegex(@"^## +([a-z-]+) *$", RegexOptions.Multiline)]
    private static partial Regex Heading();
}