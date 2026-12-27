using System.Text.Encodings.Web;
using System.Text.Json;

using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Review;

/// <summary>A record's mark on a page picture, in percent of the page.</summary>
public sealed record CosmereBox(double Left, double Top, double Width, double Height);

/// <summary>
/// What the Cosmere review shows and saves. A save returns null when it saved, else the sentence to show; typed text is
/// kept until it is saved or another record is opened.
/// </summary>
public sealed class CosmereReviewModel(
    ICosmereRecordStore store, IIngestionTracker tracker, IBookExtractorClient extractor, string booksPath)
{
    private const string NoReason = "A reason is required.";
    private const string ChangedMeanwhile =
        "The book was read again since you opened this record. It now shows what was read: look, and save once more.";

    private static readonly JsonSerializerOptions Readable = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private OverlayResult? _loaded;
    private string? _selectedId;
    private readonly Dictionary<string, string> _originals = [];
    private int _load;

    public IReadOnlyList<CosmereBook> Books { get; private set; } = [];
    public string Book { get; private set; } = "";

    /// <summary>Empty for every kind.</summary>
    public string Kind { get; set; } = "";

    public bool OnlyQuestions { get; set; } = true;

    /// <summary>Why nothing can be shown of the chosen book.</summary>
    public string? Problem { get; private set; }

    public IReadOnlyList<ReviewedRecord> Items =>
    [
        .. All.Where(r => (Kind == "" || r.Record.Kind == Kind) && (!OnlyQuestions || r.Record.Questions.Count > 0))
            .OrderByDescending(r => r.Record.Questions.Count > 0)
            .ThenBy(r => r.Record.Page),
    ];

    public IReadOnlyList<string> Kinds => [.. All.Select(r => r.Record.Kind).Distinct().Order(StringComparer.Ordinal)];

    public IReadOnlyList<GoneOverride> Gone => _loaded?.Gone ?? [];

    public ReviewedRecord? Selected => All.FirstOrDefault(r => r.Record.Id == _selectedId);

    public IReadOnlyList<int> Pages => Selected is { Record: var r }
        ? [.. r.Marks.Select(m => m.Page).Append(r.Page).Distinct().Order()]
        : [];

    /// <summary>The selected record's parts, by field, as typed: text as it is, anything else as JSON.</summary>
    public Dictionary<string, string> Edits { get; } = [];

    private IReadOnlyList<ReviewedRecord> All => _loaded?.Records ?? [];

    public async Task OpenAsync(CancellationToken ct)
    {
        Books = await CosmereBooks.ListAsync(tracker, ct);
        if (Books.Count > 0) await ChooseBookAsync(Books[0].Slug, ct);
    }

    public async Task ChooseBookAsync(string slug, CancellationToken ct)
    {
        Book = slug;
        Kind = "";
        _loaded = null;
        ClearSelection();
        await LoadAsync(ct);
    }

    public void Select(string id)
    {
        ClearSelection();
        _selectedId = id;
        Fill();
    }

    public IReadOnlyList<CosmereBox> BoxesOn(int page)
    {
        if (Selected is null || _loaded?.Read.PageSize is not [var width, var height] || width <= 0 || height <= 0) return [];
        return
        [
            .. Selected.Record.Marks.Where(m => m.Page == page && m.Box.Count == 4)
                .Select(m => new CosmereBox(
                    m.Box[0] * 100 / width, m.Box[1] * 100 / height,
                    (m.Box[2] - m.Box[0]) * 100 / width, (m.Box[3] - m.Box[1]) * 100 / height)),
        ];
    }

    /// <summary>The picture of one of the selected record's pages, as a data URI.</summary>
    public async Task<string> PictureAsync(int page, CancellationToken ct)
    {
        if (!Pages.Contains(page)) throw new ArgumentException("Not a page of this record.", nameof(page));
        var book = Books.First(b => b.Slug == Book);
        var bytes = await extractor.GetPageImageAsync(Path.GetRelativePath(booksPath, book.PdfPath), page, ct);
        var mime = bytes is [0xFF, 0xD8, ..] ? "image/jpeg" : "image/png";
        return $"data:{mime};base64,{Convert.ToBase64String(bytes)}";
    }

    public Task<string?> ApproveAsync(string reason, CancellationToken ct) =>
        SaveAsync(reason, [], (book, id) => store.ApproveAsync(book, id, reason, ct), ct);

    public Task<string?> RemoveAsync(string field, CancellationToken ct) =>
        SaveAsync(null, [field], (book, id) => store.RemoveCorrectionAsync(book, id, field, ct), ct);

    public Task<string?> CorrectAsync(string reason, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(reason)) return Task.FromResult<string?>(NoReason);
        var changed = Edits.Where(e => e.Value != _originals[e.Key]).ToList();
        if (changed.Count == 0) return Task.FromResult<string?>("Nothing changed.");

        // Every value is read before the first is saved, so one wrong value saves nothing.
        var values = new List<(string Field, JsonElement Value)>();
        foreach (var (field, typed) in changed)
        {
            var current = RecordOverlay.Value(Selected!.Record, field)!.Value;
            JsonElement value;
            if (current.ValueKind == JsonValueKind.String)
                value = JsonSerializer.SerializeToElement(typed);
            else if (!TryParse(typed, out value) || !CosmereRecordStore.SameShape(field, current, value))
                return Task.FromResult<string?>($"{field} can't be read as the same kind of value as before.");
            values.Add((field, value));
        }

        return SaveAsync(reason, [.. changed.Select(c => c.Key)], async (book, id) =>
        {
            foreach (var (field, value) in values)
                await store.CorrectAsync(book, id, field, value, reason, ct);
        }, ct);
    }

    private static bool TryParse(string json, out JsonElement value)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            value = document.RootElement.Clone();
            return true;
        }
        catch (JsonException)
        {
            value = default;
            return false;
        }
    }

    /// <param name="reason">Null for a save that takes none.</param>
    /// <param name="saved">The fields whose typed text is now stored, or given up.</param>
    private async Task<string?> SaveAsync(
        string? reason, IReadOnlyList<string> saved, Func<string, string, Task> save, CancellationToken ct)
    {
        if (reason is not null && string.IsNullOrWhiteSpace(reason)) return NoReason;
        if (Selected is null || _loaded is null) return "Open a record first.";
        var (book, id) = (Book, Selected.Record.Id);
        var seen = SeenIn(_loaded, id);
        string? refusal = null;
        var stored = false;
        try
        {
            // The admin decides about what is on the screen, not about what a reading made meanwhile.
            if (await store.LoadAsync(book, ct) is not { } now || SeenIn(now, id) != seen) refusal = ChangedMeanwhile;
            else
            {
                await save(book, id);
                stored = true;
            }
        }
        catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException or InvalidOperationException
                                       && ex is not LookOnlyException)
        {
            refusal = ex.Message;
        }

        // What was typed and not stored stays on the screen; another record opened meanwhile keeps all of its own.
        await LoadAsync(ct, stored && _selectedId == id ? saved : []);
        return refusal;
    }

    private static string? SeenIn(OverlayResult loaded, string id) =>
        loaded.Read.Records.FirstOrDefault(r => r.Id == id) is { } record ? RecordOverlay.Seen(record) : null;

    private async Task LoadAsync(CancellationToken ct, IReadOnlyList<string>? saved = null)
    {
        var load = ++_load;
        var book = Book;
        OverlayResult? loaded = null;
        string? problem = null;
        try
        {
            loaded = await store.LoadAsync(book, ct);
            if (loaded is null) problem = "This book has no records yet. Press Read the book on the Books page.";
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            problem = "This book's records can't be read.";
        }

        // Another book was chosen while this one was read.
        if (load != _load) return;
        var unsaved = saved is null ? [] : Unsaved(saved);
        _loaded = loaded;
        Problem = problem;
        Fill();
        foreach (var (field, typed) in unsaved.Where(u => Edits.ContainsKey(u.Key)))
            Edits[field] = typed;
    }

    private Dictionary<string, string> Unsaved(IReadOnlyList<string> saved) =>
        Edits.Where(e => !saved.Contains(e.Key) && e.Value != _originals[e.Key]).ToDictionary();

    private void ClearSelection()
    {
        _selectedId = null;
        Edits.Clear();
        _originals.Clear();
    }

    private void Fill()
    {
        Edits.Clear();
        _originals.Clear();
        if (Selected is not { Record: var record }) return;
        string[] fields =
        [
            RecordFields.Name,
            .. record.Fields.EnumerateObject().Select(p => RecordFields.Prefix + p.Name),
            RecordFields.Text,
        ];
        foreach (var field in fields)
        {
            var value = RecordOverlay.Value(record, field)!.Value;
            Edits[field] = _originals[field] = value.ValueKind == JsonValueKind.String
                ? value.GetString()!
                : JsonSerializer.Serialize(value, Readable);
        }
    }
}