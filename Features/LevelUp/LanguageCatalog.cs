using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Entities;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>The book languages of an edition, from <c>5etools/languages.json</c>.</summary>
public interface ILanguageCatalog
{
    /// <summary>The distinct language names of the edition, sorted; empty when the file is missing.</summary>
    IReadOnlyList<string> Names(DndVersion edition);

    /// <summary>The list's display name for a granted name (any case), or null when it is not a book language.</summary>
    string? Canonical(DndVersion edition, string name);
}

/// <summary>Read once, on first use. 2014 takes every source except the 2024 Player's Handbook (XPHB); 2024 takes every
/// source except the 2014 one (PHB); core-book duplicates collapse by name.</summary>
public sealed class LanguageCatalog : ILanguageCatalog
{
    private readonly Lazy<IReadOnlyDictionary<DndVersion, IReadOnlyList<string>>> _lists;

    private readonly ILogger<LanguageCatalog> _log;

    public LanguageCatalog(IOptions<EntityIngestionOptions> options, ILogger<LanguageCatalog> log)
        : this(options.Value.FivetoolsDirectory, log) { }

    public LanguageCatalog(string fivetoolsDirectory, ILogger<LanguageCatalog>? log = null)
    {
        _log = log ?? NullLogger<LanguageCatalog>.Instance;
        _lists = new(() => Load(Path.Combine(fivetoolsDirectory, "languages.json")));
    }

    public IReadOnlyList<string> Names(DndVersion edition) => _lists.Value[edition];

    public string? Canonical(DndVersion edition, string name)
    {
        var wanted = name?.Trim() ?? "";
        return Names(edition).FirstOrDefault(n => string.Equals(n, wanted, StringComparison.OrdinalIgnoreCase));
    }

    // A missing, empty or unreadable file gives empty lists (logged once); the failure is never cached as an exception.
    private IReadOnlyDictionary<DndVersion, IReadOnlyList<string>> Load(string path)
    {
        var old = new List<string>();
        var current = new List<string>();
        try
        {
            if (!File.Exists(path))
                _log.LogWarning("Language list not found at {Path}; the Languages tab will offer no choices", path);
            else
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.TryGetProperty("language", out var arr) && arr.ValueKind == JsonValueKind.Array)
                    foreach (var el in arr.EnumerateArray())
                    {
                        if (!el.TryGetProperty("name", out var n) || n.ValueKind != JsonValueKind.String) continue;
                        var name = n.GetString()!.Trim();
                        var source = el.TryGetProperty("source", out var s) && s.ValueKind == JsonValueKind.String ? s.GetString() : "";
                        if (!string.Equals(source, "XPHB", StringComparison.OrdinalIgnoreCase)) old.Add(name);
                        if (!string.Equals(source, "PHB", StringComparison.OrdinalIgnoreCase)) current.Add(name);
                    }
                if (old.Count == 0 && current.Count == 0)
                    _log.LogWarning("Language list at {Path} has no languages; the Languages tab will offer no choices", path);
            }
        }
        catch (Exception ex)
        {
            old.Clear();
            current.Clear();
            _log.LogError(ex, "Language list at {Path} can't be read; the Languages tab will offer no choices", path);
        }
        return new Dictionary<DndVersion, IReadOnlyList<string>>
        {
            [DndVersion.Edition2014] = Distinct(old),
            [DndVersion.Edition2024] = Distinct(current),
        };
    }

    private static IReadOnlyList<string> Distinct(List<string> names) =>
        [.. names.Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase)];
}
