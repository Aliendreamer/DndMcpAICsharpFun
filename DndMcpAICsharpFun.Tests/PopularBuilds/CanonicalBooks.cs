using System.Collections.Concurrent;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.PopularBuilds;

/// <summary>Reads the real books/canonical files for tests (found by walking up from the test binaries).</summary>
internal static class CanonicalBooks
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    public static string Dir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "books", "canonical"))) dir = dir.Parent;
        return Path.Combine(dir!.FullName, "books", "canonical");
    }

    private static readonly ConcurrentDictionary<string, Lazy<IReadOnlyDictionary<string, ClassFields>>> Classes = new();

    /// <summary>The class entities of one book by name, e.g. "phb14". A book is several MB: it is read once per test run.</summary>
    public static IReadOnlyDictionary<string, ClassFields> ClassesOf(string book) =>
        Classes.GetOrAdd(book, static b => new(() => ReadClasses(b))).Value;

    private static Dictionary<string, ClassFields> ReadClasses(string book)
    {
        using var doc = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Dir(), $"{book}.json")));
        return doc.RootElement.GetProperty("entities").EnumerateArray()
            .Where(e => e.GetProperty("type").GetString() == "Class")
            .ToDictionary(e => e.GetProperty("name").GetString()!, e => e.GetProperty("fields").Deserialize<ClassFields>()!);
    }

    /// <summary>The Fighter class entity of one book, e.g. "phb14".</summary>
    public static ClassData LoadFighter(string book, DndVersion edition) => new("Fighter", edition, ClassesOf(book)["Fighter"], []);

    /// <summary>One subclass entity of one book, e.g. "xge" and "Cavalier".</summary>
    public static SubclassFields LoadSubclass(string book, string name)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(Dir(), $"{book}.json")));
        var e = doc.RootElement.GetProperty("entities").EnumerateArray()
            .First(x => x.GetProperty("type").GetString() == "Subclass" && x.GetProperty("name").GetString() == name);
        return e.GetProperty("fields").Deserialize<SubclassFields>()!;
    }

    /// <summary>Subclass and feat names of every book, read the way the app's option lists read them.</summary>
    public sealed class OptionData : IClassDataSource
    {
        private readonly Dictionary<(DndVersion, string), HashSet<string>> _subclasses = [];
        private readonly Dictionary<DndVersion, HashSet<string>> _feats = [];

        public OptionData()
        {
            foreach (var path in Directory.GetFiles(Dir(), "*.json"))
            {
                var file = Path.GetFileName(path);
                if (file.EndsWith(".report.json") || file.EndsWith(".overrides.json") || file.Contains(".progress")) continue;
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.ValueKind != JsonValueKind.Object
                    || !doc.RootElement.TryGetProperty("entities", out var entities)) continue;
                foreach (var e in entities.EnumerateArray())
                {
                    var type = e.GetProperty("type").GetString();
                    if (type is not ("Subclass" or "Feat")) continue;
                    var edition = Enum.Parse<DndVersion>(e.GetProperty("edition").GetString()!);
                    var name = e.GetProperty("name").GetString()!;
                    var fields = e.GetProperty("fields");
                    if (type == "Subclass")
                    {
                        var cls = fields.GetProperty("className").GetString()!.ToLowerInvariant();
                        if (!_subclasses.TryGetValue((edition, cls), out var set))
                            _subclasses[(edition, cls)] = set = new(StringComparer.OrdinalIgnoreCase);
                        set.Add(name);
                    }
                    else
                    {
                        var category = fields.TryGetProperty("category", out var c) && c.ValueKind == JsonValueKind.String
                            ? c.GetString() : null;
                        // Same filter as the app's ASI feat list: general and origin feats, never the ASI itself.
                        if (category is not (null or "G" or "O") || name.Equals("Ability Score Improvement", StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (!_feats.TryGetValue(edition, out var set))
                            _feats[edition] = set = new(StringComparer.OrdinalIgnoreCase);
                        set.Add(name);
                    }
                }
            }
        }

        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<ClassData?>(null);

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
        {
            IEnumerable<string> names = kind switch
            {
                ChoiceListKind.Subclass => _subclasses.GetValueOrDefault((edition, className.ToLowerInvariant())) ?? [],
                ChoiceListKind.Feat => _feats.GetValueOrDefault(edition) ?? [],
                _ => [],
            };
            return Task.FromResult<IReadOnlyList<CitedOption>>([.. names.Select(n => new CitedOption(n, n, "book"))]);
        }
    }
}
