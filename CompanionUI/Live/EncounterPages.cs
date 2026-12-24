using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>
/// The user's saved encounters one page at a time, narrowed by a search text and an environment: what "My encounters" and
/// the campaign's picker share. A read that started later wins, however the two finish.
/// </summary>
public sealed class EncounterPages(Func<string, string, int, Task<EncounterPage>> read, Action<Exception> failed) : IDisposable
{
    private const int DebounceMs = 300;

    private readonly LatestRead _reads = new();
    private CancellationTokenSource? _debounce;
    private bool _disposed;
    private int _page = 1;

    public IReadOnlyList<SavedEncounterView> Items { get; private set; } = [];

    public int Total { get; private set; }

    public string Search { get; private set; } = "";

    /// <summary>The chosen environment; empty is any.</summary>
    public string Environment { get; private set; } = "";

    public bool Loaded { get; private set; }

    public bool ReadFailed { get; private set; }

    public bool HasSearch => !string.IsNullOrWhiteSpace(Search) || Environment.Length > 0;

    /// <summary>
    /// False only for a user who has saved nothing yet. Changed by a finished read, never by typing: clearing a search that
    /// found nothing must not take the box away under the cursor.
    /// </summary>
    public bool ShowBar { get; private set; }

    public bool CanPrevious => _page > 1;

    public bool CanNext => _page * EncounterLibraryRepository.PageSize < Total;

    public string Range => EncounterLibraryRules.PageRange((_page - 1) * EncounterLibraryRepository.PageSize, Items.Count, Total);

    public async Task LoadAsync()
    {
        if (_disposed) return;
        var ticket = _reads.Begin();
        var wanted = _page;
        try
        {
            var page = await read(Search, Environment, wanted);
            if (page.Items.Count == 0 && wanted > 1 && page.Total > 0)
            {
                // The last row of this page went away: step back to the last page that exists.
                wanted = (page.Total + EncounterLibraryRepository.PageSize - 1) / EncounterLibraryRepository.PageSize;
                page = await read(Search, Environment, wanted);
            }

            if (!_reads.Accept(ticket)) return;
            _page = wanted;
            Items = page.Items;
            Total = page.Total;
            ReadFailed = false;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            failed(ex);
            if (!_reads.Accept(ticket)) return;
            Items = [];
            Total = 0;
            ReadFailed = true;
        }

        ShowBar = Total > 0 || HasSearch;
        Loaded = true;
    }

    /// <summary>Typing narrows the list from the first page, after a short pause so each key is not a query.</summary>
    public async Task SearchAsync(string? text)
    {
        Search = text ?? "";
        _debounce?.Cancel();
        _debounce?.Dispose();
        var cts = _debounce = new CancellationTokenSource();
        try
        {
            await Task.Delay(DebounceMs, cts.Token);
        }
        catch (OperationCanceledException)
        {
            return; // a newer keystroke took over
        }

        _page = 1;
        await LoadAsync();
    }

    public Task PickEnvironmentAsync(string environment)
    {
        Environment = environment;
        _page = 1;
        return LoadAsync();
    }

    public Task PreviousAsync()
    {
        if (!CanPrevious) return Task.CompletedTask;
        _page--;
        return LoadAsync();
    }

    public Task NextAsync()
    {
        if (!CanNext) return Task.CompletedTask;
        _page++;
        return LoadAsync();
    }

    public void Dispose()
    {
        _disposed = true;
        _debounce?.Cancel();
        _debounce?.Dispose();
        _debounce = null;
    }
}
