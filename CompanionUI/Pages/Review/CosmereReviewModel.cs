using System.Text.Encodings.Web;
using System.Text.Json;

using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Library;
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

    /// <summary>A PDF page by the number printed on it, as in the Library and in the questions about the book.</summary>
    public string PageNumber(int pdfPage) => BookEntryText.PageNumber(pdfPage, _loaded?.Read.PageOffset);

    /// <summary>The selected record's parts, by field, as typed: text as it is, anything else as JSON.</summary>
    public Dictionary<string, string> Edits { get; } = [];

    /// <summary>The fields the selected record lacks and could be given, each with a value that shows its shape.</summary>
    public IReadOnlyDictionary<string, JsonElement> Missing { get; private set; } = new Dictionary<string, JsonElement>();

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
        SaveAsync(reason, [], (book, id, shown) => store.ApproveAsync(book, id, shown, reason, ct), ct);

    public Task<string?> RemoveAsync(string field, CancellationToken ct) =>
        SaveAsync(null, [field], (book, id, shown) => store.RemoveCorrectionAsync(book, id, shown, field, ct), ct);

    public Task<string?> RemoveGoneAsync(GoneOverride gone, CancellationToken ct)
    {
        var book = Book;
        return StoreAsync(() => store.RemoveGoneAsync(book, gone.RecordId, gone.Field, ct), _ => [], ct);
    }

    public Task<string?> CorrectAsync(string reason, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(reason)) return Task.FromResult<string?>(NoReason);
        var changed = Edits.Where(e => e.Value != _originals[e.Key]).ToList();
        if (changed.Count == 0) return Task.FromResult<string?>("Nothing changed.");

        // Every value is read before anything is saved, so one wrong value saves nothing.
        var values = new Dictionary<string, JsonElement>();
        foreach (var (field, typed) in changed)
        {
            var current = RecordOverlay.Value(Selected!.Record, field) ?? Missing[field];
            JsonElement value;
            if (current.ValueKind == JsonValueKind.String)
                value = JsonSerializer.SerializeToElement(typed);
            else if (!TryParse(typed, out value) || !CosmereRecordStore.SameShape(field, current, value))
                return Task.FromResult<string?>($"{field} can't be read as the same kind of value as before.");
            values[field] = value;
        }

        return SaveAsync(reason, [.. values.Keys],
            (book, id, shown) => store.CorrectAsync(book, id, shown, values, reason, ct), ct);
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
    private Task<string?> SaveAsync(
        string? reason, IReadOnlyList<string> saved, Func<string, string, string, Task> save, CancellationToken ct)
    {
        if (reason is not null && string.IsNullOrWhiteSpace(reason)) return Task.FromResult<string?>(NoReason);
        if (Selected is not { } selected) return Task.FromResult<string?>("Open a record first.");
        // The admin decides about what is on the screen: the store refuses when that has changed.
        var (book, id, shown) = (Book, selected.Record.Id, selected.Shown);
        return StoreAsync(() => save(book, id, shown), stored => stored && _selectedId == id ? saved : [], ct);
    }

    /// <param name="given">From whether it was stored: the fields whose typed text need not be kept.</param>
    private async Task<string?> StoreAsync(Func<Task> save, Func<bool, IReadOnlyList<string>> given, CancellationToken ct)
    {
        string? refusal = null;
        try
        {
            await save();
        }
        catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException or InvalidOperationException
                                       && ex is not LookOnlyException)
        {
            refusal = ex.Message;
        }

        // What was typed and not stored stays on the screen; another record opened meanwhile keeps all of its own.
        await LoadAsync(ct, given(refusal is null));
        return refusal;
    }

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
        Missing = new Dictionary<string, JsonElement>();
    }

    private void Fill()
    {
        Edits.Clear();
        _originals.Clear();
        Missing = new Dictionary<string, JsonElement>();
        if (Selected is not { Record: var record }) return;
        Missing = RecordOverlay.MissingFields(_loaded!.Read.Records, record);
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

        foreach (var field in Missing.Keys) Edits[field] = _originals[field] = "";
    }
}