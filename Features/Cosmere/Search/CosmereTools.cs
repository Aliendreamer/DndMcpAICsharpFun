using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <summary>One entry as the model gets it.</summary>
public sealed record CosmereAnswer(
    string Id, string Name, string Kind, string Place, string? World, int? Era, string SourceBook, int Page,
    IReadOnlyList<string> AlsoIn, string Text, bool Cut);

public sealed record CosmereLine(string Name, string Id, string? World, string SourceBook, int Page, string? Field);

public sealed record CosmereList(
    int Total, int Shown, IReadOnlyList<CosmereLine> Entries,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Note = null);

/// <summary>An entry that did not fit an answer whole.</summary>
public sealed record CosmereRef(string Name, string Kind, string Place, string Id);

public sealed record CosmereNote(string Note);

/// <summary>The chat's three lookups in the Cosmere books. They write nothing and take no user.</summary>
public sealed class CosmereTools(CosmereSearch search, ICosmereCatalog catalog)
{
    public const string SearchName = "search_cosmere";
    public const string GetName = "get_cosmere_entry";
    public const string ListName = "list_cosmere_entries";

    // The text of one answer, so that it leaves the model room for the question and its own words.
    private const int AnswerChars = 14000;
    private const int NoteChars = 600;
    private const int FieldChars = 200;
    private const int Lines = 80;
    private const int FewValues = 12;
    private const string NothingFound = "Nothing was found in the Cosmere books.";

    private const string Kinds =
        "rule, term, talent, table, equipment, stat-block, weapon, armor, action, trait, skill, reward, condition, " +
        "culture, fabrial, specialty, injury, attribute, singer-form, vehicle, expertise, path, ancestry, order, surge, " +
        "hero (a ready-made character), summary (an adventure's chapter on one page)";

    /// <param name="question">What the player asked: a call without search words, or one that finds nothing, uses it.</param>
    public IReadOnlyList<AIFunction> Create(string question = "") =>
    [
        new WithSearchWords(AIFunctionFactory.Create(
            ([Description("A question or a name")] string query,
             [Description($"Optional kind of entry: {Kinds}")] string? kind = null,
             [Description("Optional world: " + CosmereWorlds.Choices)] string? world = null,
             CancellationToken ct = default) => SearchAsync(question, query, kind, world, ct), SearchName,
            "Search the Cosmere RPG books (rules, talents, gear, creatures, worlds) with a question or a name. " +
            "Returns the matching entries with their text, book and printed page."), question),
        AIFunctionFactory.Create(GetAsync, GetName,
            "Get one Cosmere entry whole, by the id a search gave or by its exact name."),
        AIFunctionFactory.Create(
            ([Description($"The kind of entry: {Kinds}")] string kind,
             [Description("Optional world: " + CosmereWorlds.Choices)] string? world = null,
             [Description("Optional field of the kind; a part of a field follows a dot")] string? field = null,
             [Description("Optional text the field has to hold")] string? value = null,
             CancellationToken ct = default) => ListAsync(question, kind, world, field, value, ct), ListName,
            "List all entries of one kind and say how many there are. Use it for 'which' and 'how many' questions. " +
            "With field, lists the entries that have it; with value too, those whose field holds the value. " +
            "Fields: talent: activation, prerequisites.skills, prerequisites.talents; weapon: damage, range, traits, " +
            "price, weight; stat-block: tier, role, type, size; action: cost; skill: attribute."),
    ];

    private async Task<object> SearchAsync(
        string question, string query, string? kind, string? world, CancellationToken ct)
    {
        // A kind or a world the books don't have is only a wrong guess: the search goes on without it.
        Narrow(await catalog.AllAsync(ct), kind, world, out var askedKind, out var askedWorld);
        var hits = await search.SearchAsync(query, askedKind, askedWorld, question, ct);
        return hits.Count == 0 ? NothingFound : Found(hits, null);
    }

    // A model that got a list wrong seldom asks again, so a list with nothing to show is searched for at once: by the
    // value when it names an entry, else by what the player asked.
    private async Task<object> InsteadAsync(
        object nothing, string note, string question, string? value, IReadOnlyList<CosmereEntry> all, string? kind,
        string? world, CancellationToken ct)
    {
        var words = value is not null && CosmereNames.Find(value, all, 1).Count > 0 ? value : question;
        if (string.IsNullOrWhiteSpace(words)) return nothing;
        var hits = await search.SearchAsync(words, kind, world, question, ct);
        return hits.Count == 0 ? nothing : Found(hits, new CosmereNote($"{note} A search found these instead."));
    }

    private static List<object> Found(IReadOnlyList<CosmereHit> hits, CosmereNote? before)
    {
        var answers = hits.Select(h => Answer(h.Entry, h.AlsoIn, h.Shown)).ToList();
        var fit = Fitting(answers, AnswerChars - NoteChars - (before?.Note.Length ?? 0));
        List<object> given = [.. answers.Take(fit)];
        if (before is not null) given.Insert(0, before);
        if (fit < answers.Count)
            given.Add(new CosmereNote(
                $"{answers.Count - fit} more entries did not fit. Get one with {GetName} by its id: " +
                $"{string.Join(", ", answers.Skip(fit).Select(a => a.Id))}."));
        return given;
    }

    private async Task<object> GetAsync(
        [Description("The id of an entry, or its exact name")] string id, CancellationToken ct = default)
    {
        var all = await SearchableAsync(ct);
        IReadOnlyList<CosmereEntry> found = [.. all.Where(e => string.Equals(e.Record.Id, id, StringComparison.OrdinalIgnoreCase))];
        if (found.Count == 0) found = CosmereNames.Exactly(id, all);
        // A cut or wrong id still ends in the entry's name: "kind.some-name".
        if (found.Count == 0) found = CosmereNames.Exactly(NameIn(id), all);
        if (found.Count == 0) return "That entry was not found. Search for it with search_cosmere.";

        var entries = found.GroupBy(CosmereSearch.Identity)
            .Select(copies =>
            {
                var entry = copies.First();
                return (Entry: entry, AlsoIn: (IReadOnlyList<string>)
                    [.. copies.Select(e => e.Book).Where(b => b != entry.Book).Distinct()]);
            })
            .ToList();
        return Whole(entries);
    }

    // As many whole entries as fit, then only the names and ids of the others, so that each can be asked for.
    private static List<object> Whole(IReadOnlyList<(CosmereEntry Entry, IReadOnlyList<string> AlsoIn)> entries)
    {
        var refs = entries
            .Select(e => new CosmereRef(
                e.Entry.Record.Name, e.Entry.Record.Kind, string.Join(" > ", e.Entry.Record.Place), e.Entry.Record.Id))
            .ToList();
        var sizes = refs.Select(r => TextLength(r)).ToList();
        var rest = sizes.Skip(1).Sum();
        var (first, alsoIn) = entries[0];
        // The first one is always there, cut to what the others' names leave.
        var room = AnswerChars - NoteChars - rest - TextLength(Answer(first, alsoIn, ""));
        var shown = Answer(first, alsoIn, EntityTextPieces.Window(first.Text, new TextPiece(0, ""), Math.Max(room - 2, FieldChars)));

        List<object> given = [shown];
        var used = TextLength(shown);
        var at = 1;
        for (; at < entries.Count; at++)
        {
            rest -= sizes[at];
            var next = Answer(entries[at].Entry, entries[at].AlsoIn, entries[at].Entry.Text);
            var size = TextLength(next);
            if (used + size + rest > AnswerChars - NoteChars) break;
            given.Add(next);
            used += size;
        }

        if (at == entries.Count) return given;
        var names = Fitting(refs.Skip(at), AnswerChars - NoteChars - used);
        given.AddRange(refs.Skip(at).Take(names));
        given.Add(new CosmereNote(
            $"{entries.Count - at} more entries have this name and did not fit whole. Get one with {GetName} by its id."));
        return given;
    }

    private async Task<object> ListAsync(
        string question, string kind, string? world, string? field, string? value, CancellationToken ct)
    {
        var all = await SearchableAsync(ct);
        var wanted = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (Narrow(all, kind, world, out var askedKind, out var askedWorld) is { } refusal)
            return await InsteadAsync(refusal, refusal, question, wanted, all, askedKind, askedWorld, ct);
        var ofKind = all.Where(e => e.Record.Kind == askedKind).ToList();

        string[] path = [];
        if (!string.IsNullOrWhiteSpace(field))
        {
            var fields = ofKind.SelectMany(e => Paths(e.Record.Fields, "")).Distinct(StringComparer.OrdinalIgnoreCase).Order().ToList();
            var asked = field.StartsWith(RecordFields.Prefix, StringComparison.OrdinalIgnoreCase)
                ? field[RecordFields.Prefix.Length..]
                : field;
            if (!fields.Contains(asked, StringComparer.OrdinalIgnoreCase))
            {
                var unknown = $"No field '{field}' for {askedKind}. The fields are: {string.Join(", ", fields)}.";
                return await InsteadAsync(unknown, unknown, question, wanted, all, askedKind, askedWorld, ct);
            }
            path = asked.Split('.');
        }

        var filled = ofKind
            .Where(e => askedWorld is null || e.World is null || e.World == askedWorld)
            .DistinctBy(CosmereSearch.Identity)
            .Select(e => (Entry: e, Field: path.Length == 0 ? null : At(e.Record.Fields, path)))
            .Where(x => path.Length == 0 || x.Field is { } found && IsFilled(found))
            .Select(x => (x.Entry, Text: x.Field is { } found ? CosmereText.FieldText(found) : null))
            .ToList();
        var lines = filled
            .Where(x => wanted is null || x.Text?.Contains(wanted, StringComparison.OrdinalIgnoreCase) == true)
            .OrderBy(x => x.Entry.Record.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var made = lines.Take(Lines)
            .Select(x => new CosmereLine(
                x.Entry.Record.Name, x.Entry.Record.Id, x.Entry.World, x.Entry.Book, x.Entry.PrintedPage,
                x.Text is null ? null : Cut(x.Text, wanted)))
            .ToList();
        var shown = made.Take(Fitting(made, AnswerChars - NoteChars)).ToList();

        string? note = null;
        if (shown.Count < lines.Count)
            note = $"{lines.Count - shown.Count} more did not fit. Narrow the list by world, field or value, " +
                   $"or get one with {GetName} by its id.";
        else if (lines.Count == 0 && wanted is not null)
        {
            // "Tier 2" where the field holds "2" must not read as "there are none".
            var values = filled.Where(x => x.Text is not null).Select(x => x.Text!)
                .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToList();
            if (values.Count is > 0 and <= FewValues)
                note = $"No entry's {field} holds that. It holds: {string.Join("; ", values.Select(v => Cut(v, null)))}.";
        }

        var list = new CosmereList(lines.Count, shown.Count, shown, note);
        return lines.Count > 0
            ? list
            : await InsteadAsync(
                list, note ?? "The list has 0 entries.", question, wanted, all, askedKind, askedWorld, ct);
    }

    // The model sometimes leaves out the one argument the search needs; what the player asked stands in for it.
    private sealed class WithSearchWords(AIFunction search, string question) : DelegatingAIFunction(search)
    {
        protected override ValueTask<object?> InvokeCoreAsync(AIFunctionArguments arguments, CancellationToken cancellationToken)
        {
            if (question.Length > 0 && string.IsNullOrWhiteSpace(arguments.GetValueOrDefault("query")?.ToString()))
                arguments["query"] = question;
            return base.InvokeCoreAsync(arguments, cancellationToken);
        }
    }

    private async Task<IReadOnlyList<CosmereEntry>> SearchableAsync(CancellationToken ct) =>
        CosmereCatalog.Searchable(await catalog.AllAsync(ct));

    // How many of these, from the first, fit into so many characters of text.
    private static int Fitting<T>(IEnumerable<T> items, int room) where T : notnull =>
        items.TakeWhile(item => (room -= TextLength(item)) >= 0).Count();

    private static int TextLength<T>(T item) => Strings(JsonSerializer.SerializeToElement(item));

    private static int Strings(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString()!.Length,
        JsonValueKind.Array => value.EnumerateArray().Sum(Strings),
        JsonValueKind.Object => value.EnumerateObject().Sum(p => Strings(p.Value)),
        _ => 0,
    };

    // A long field is shown around the value that was asked for, with "…" where it was cut.
    private static string Cut(string text, string? value)
    {
        if (text.Length <= FieldChars) return text;
        const int Room = FieldChars - 2;
        var at = value is null ? 0 : Math.Max(0, text.IndexOf(value, StringComparison.OrdinalIgnoreCase));
        var before = Math.Max(0, (Room - (value?.Length ?? 0)) / 2);
        var start = Math.Clamp(at - before, 0, text.Length - Room);
        return (start > 0 ? "…" : "") + text.Substring(start, Room) + (start + Room < text.Length ? "…" : "");
    }

    private static CosmereAnswer Answer(CosmereEntry entry, IReadOnlyList<string> alsoIn, string shown) => new(
        entry.Record.Id, entry.Record.Name, entry.Record.Kind, string.Join(" > ", entry.Record.Place), entry.World,
        entry.Era, entry.Book, entry.PrintedPage, alsoIn, shown, shown != entry.Text);

    /// <summary>Reads the kind and the world a call asks for; a refusal when the books have no such one.</summary>
    private static string? Narrow(
        IReadOnlyList<CosmereEntry> all, string? kind, string? world, out string? askedKind, out string? askedWorld)
    {
        askedKind = null;
        askedWorld = null;
        string? noWorld = null;
        if (!string.IsNullOrWhiteSpace(world))
        {
            askedWorld = CosmereWorlds.OfOne.FirstOrDefault(w => w.Equals(world.Trim(), StringComparison.OrdinalIgnoreCase));
            if (askedWorld is null) noWorld = $"No world '{world}'. The worlds are: {string.Join(", ", CosmereWorlds.OfOne)}.";
        }

        if (string.IsNullOrWhiteSpace(kind)) return noWorld;
        var kinds = all.Select(e => e.Record.Kind).Distinct().Order().ToList();
        var wanted = kind.Trim().ToLowerInvariant().Replace(' ', '-');
        string[] singulars =
        [
            wanted,
            wanted.EndsWith("ies", StringComparison.Ordinal) ? wanted[..^3] + "y" : wanted,
            wanted.TrimEnd('s'),
        ];
        askedKind = singulars.FirstOrDefault(kinds.Contains);
        return askedKind is null ? $"No kind '{kind}'. The kinds are: {string.Join(", ", kinds)}." : noWorld;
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