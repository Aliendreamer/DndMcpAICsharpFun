using System.ComponentModel;
using System.Text.Json;

using DndMcpAICsharpFun.Features.Entities.CanonicalText;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <summary>One entry as the model gets it.</summary>
public sealed record CosmereAnswer(
    string Id, string Name, string Kind, string Place, string? World, int? Era, string SourceBook, int Page,
    IReadOnlyList<string> AlsoIn, string Text, bool Cut);

public sealed record CosmereLine(string Name, string Id, string? World, int Page, string? Field);

public sealed record CosmereList(int Total, int Shown, IReadOnlyList<CosmereLine> Entries);

/// <summary>The chat's three lookups in the Cosmere books. They write nothing and take no user.</summary>
public sealed class CosmereTools(CosmereSearch search, ICosmereCatalog catalog)
{
    public const string SearchName = "search_cosmere";
    public const string GetName = "get_cosmere_entry";
    public const string ListName = "list_cosmere_entries";

    private const int WholeChars = 14000;
    private const int Lines = 80;
    private const string NothingFound = "Nothing was found in the Cosmere books.";

    private const string Kinds =
        "rule, term, talent, table, equipment, stat-block, weapon, armor, action, trait, skill, reward, condition, " +
        "culture, fabrial, specialty, injury, attribute, singer-form, vehicle, expertise, path, ancestry, order, surge";

    public IReadOnlyList<AIFunction> Create() =>
    [
        AIFunctionFactory.Create(SearchAsync, SearchName,
            "Search the Cosmere RPG books (rules, talents, gear, creatures, worlds) with a question or a name. " +
            "Returns the matching entries with their text, book and printed page."),
        AIFunctionFactory.Create(GetAsync, GetName,
            "Get one Cosmere entry whole, by the id a search gave or by its exact name."),
        AIFunctionFactory.Create(ListAsync, ListName,
            "List all entries of one kind and say how many there are. Use it for 'which' and 'how many' questions. " +
            "With field, lists the entries that have it; with value too, those whose field holds the value. " +
            "Fields: talent: activation, prerequisites.skills, prerequisites.talents; weapon: damage, range, traits, " +
            "price, weight; stat-block: tier, role, type, size; action: cost; skill: attribute."),
    ];

    private async Task<object> SearchAsync(
        [Description("A question or a name")] string query,
        [Description($"Optional kind of entry: {Kinds}")] string? kind = null,
        [Description("Optional world: Stormlight or Mistborn")] string? world = null,
        CancellationToken ct = default)
    {
        var all = await catalog.AllAsync(ct);
        if (Narrow(all, kind, world, out var askedKind, out var askedWorld) is { } refusal) return refusal;
        var hits = await search.SearchAsync(query, askedKind, askedWorld, ct);
        return hits.Count == 0
            ? NothingFound
            : hits.Select(h => Answer(h.Entry, h.AlsoIn, h.Shown)).ToList();
    }

    private async Task<object> GetAsync(
        [Description("The id of an entry, or its exact name")] string id, CancellationToken ct = default)
    {
        var all = await catalog.AllAsync(ct);
        IReadOnlyList<CosmereEntry> found = [.. all.Where(e => string.Equals(e.Record.Id, id, StringComparison.OrdinalIgnoreCase))];
        if (found.Count == 0) found = CosmereNames.Exactly(id, all);
        // A cut or wrong id still ends in the entry's name: "kind.some-name".
        if (found.Count == 0) found = CosmereNames.Exactly(NameIn(id), all);
        if (found.Count == 0) return "That entry was not found. Search for it with search_cosmere.";
        return found.GroupBy(CosmereSearch.Identity)
            .Select(copies =>
            {
                var entry = copies.First();
                return Answer(
                    entry, [.. copies.Select(e => e.Book).Where(b => b != entry.Book).Distinct()],
                    EntityTextPieces.Window(entry.Text, new TextPiece(0, ""), WholeChars));
            })
            .ToList();
    }

    private async Task<object> ListAsync(
        [Description($"The kind of entry: {Kinds}")] string kind,
        [Description("Optional world: Stormlight or Mistborn")] string? world = null,
        [Description("Optional field of the kind; a part of a field follows a dot")] string? field = null,
        [Description("Optional text the field has to hold")] string? value = null,
        CancellationToken ct = default)
    {
        var all = await catalog.AllAsync(ct);
        if (Narrow(all, kind, world, out var askedKind, out var askedWorld) is { } refusal) return refusal;
        var ofKind = all.Where(e => e.Record.Kind == askedKind).ToList();

        string[] path = [];
        if (!string.IsNullOrWhiteSpace(field))
        {
            var fields = ofKind.SelectMany(e => Paths(e.Record.Fields, "")).Distinct(StringComparer.OrdinalIgnoreCase).Order().ToList();
            var asked = field.StartsWith(RecordFields.Prefix, StringComparison.OrdinalIgnoreCase)
                ? field[RecordFields.Prefix.Length..]
                : field;
            if (!fields.Contains(asked, StringComparer.OrdinalIgnoreCase))
                return $"No field '{field}' for {askedKind}. The fields are: {string.Join(", ", fields)}.";
            path = asked.Split('.');
        }

        var lines = ofKind
            .Where(e => askedWorld is null || e.World == askedWorld)
            .DistinctBy(CosmereSearch.Identity)
            .Select(e => (Entry: e, Field: path.Length == 0 ? null : At(e.Record.Fields, path)))
            .Where(x => path.Length == 0 || x.Field is { } found && IsFilled(found))
            .Select(x => (x.Entry, Text: x.Field is { } found ? CosmereText.FieldText(found) : null))
            .Where(x => string.IsNullOrWhiteSpace(value)
                        || x.Text?.Contains(value.Trim(), StringComparison.OrdinalIgnoreCase) == true)
            .OrderBy(x => x.Entry.Record.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var shown = lines.Take(Lines)
            .Select(x => new CosmereLine(x.Entry.Record.Name, x.Entry.Record.Id, x.Entry.World, x.Entry.Record.Page, x.Text))
            .ToList();
        return new CosmereList(lines.Count, shown.Count, shown);
    }

    private static CosmereAnswer Answer(CosmereEntry entry, IReadOnlyList<string> alsoIn, string shown) => new(
        entry.Record.Id, entry.Record.Name, entry.Record.Kind, string.Join(" > ", entry.Record.Place), entry.World,
        entry.Era, entry.Book, entry.Record.Page, alsoIn, shown, shown != entry.Text);

    /// <summary>Reads the kind and the world a call asks for; a refusal when the books have no such one.</summary>
    private static string? Narrow(
        IReadOnlyList<CosmereEntry> all, string? kind, string? world, out string? askedKind, out string? askedWorld)
    {
        askedKind = null;
        askedWorld = null;
        if (!string.IsNullOrWhiteSpace(world))
        {
            askedWorld = new[] { "Stormlight", "Mistborn" }
                .FirstOrDefault(w => w.Equals(world.Trim(), StringComparison.OrdinalIgnoreCase));
            if (askedWorld is null) return $"No world '{world}'. The worlds are: Stormlight, Mistborn.";
        }

        if (string.IsNullOrWhiteSpace(kind)) return null;
        var kinds = all.Select(e => e.Record.Kind).Distinct().Order().ToList();
        var wanted = kind.Trim().ToLowerInvariant().Replace(' ', '-');
        string[] singulars =
        [
            wanted,
            wanted.EndsWith("ies", StringComparison.Ordinal) ? wanted[..^3] + "y" : wanted,
            wanted.TrimEnd('s'),
        ];
        askedKind = singulars.FirstOrDefault(kinds.Contains);
        return askedKind is null ? $"No kind '{kind}'. The kinds are: {string.Join(", ", kinds)}." : null;
    }

    private static string NameIn(string id)
    {
        var last = id[(id.LastIndexOf('.') + 1)..];
        if (RecordOverlay.IsTwin(last)) last = last[..last.LastIndexOf('-')];
        return last.Replace('-', ' ');
    }

    private static IEnumerable<string> Paths(JsonElement fields, string prefix) =>
        fields.EnumerateObject().SelectMany(f => f.Value.ValueKind == JsonValueKind.Object
            ? Paths(f.Value, prefix + f.Name + ".").Prepend(prefix + f.Name)
            : [prefix + f.Name]);

    private static JsonElement? At(JsonElement fields, IReadOnlyList<string> path)
    {
        var at = fields;
        foreach (var part in path)
        {
            if (at.ValueKind != JsonValueKind.Object) return null;
            var next = at.EnumerateObject().FirstOrDefault(f => f.Name.Equals(part, StringComparison.OrdinalIgnoreCase));
            if (next.Value.ValueKind == JsonValueKind.Undefined) return null;
            at = next.Value;
        }
        return at;
    }

    // An empty list, also inside an object, is not a filled field.
    private static bool IsFilled(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => !string.IsNullOrWhiteSpace(value.GetString()),
        JsonValueKind.Array => value.EnumerateArray().Any(IsFilled),
        JsonValueKind.Object => value.EnumerateObject().Any(f => IsFilled(f.Value)),
        JsonValueKind.Null or JsonValueKind.Undefined => false,
        _ => true,
    };
}