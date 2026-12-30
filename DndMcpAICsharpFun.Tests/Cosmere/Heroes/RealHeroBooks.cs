using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

/// <summary>
/// The real, encrypted books. A test that asks for them is skipped where they are locked, and says nothing of what
/// stands in them: an entry is named by its number in the file.
/// </summary>
internal static class RealHeroBooks
{
    private const string Locked = "The books are locked (git-crypt).";

    /// <summary>The entries with the questions of the reading, answered ones too.</summary>
    public static IReadOnlyList<CosmereRecord> AsRead(string slug) => File(slug).Records;

    public static IReadOnlyList<CosmereRecord> Records(string slug)
    {
        var read = File(slug);
        var decided = Parse<RecordOverrides>("books", "canonical", "cosmere", slug + ".overrides.json") ?? RecordOverrides.None;
        return [.. RecordOverlay.Apply(read, decided).Records.Select(r => r.Record)];
    }

    /// <summary>The entries of every book that was read, adventures too.</summary>
    public static IReadOnlyList<CosmereRecord> AllRecords()
    {
        const string ending = ".records.json";
        return
        [
            .. Directory.EnumerateFiles(Path.Combine(Root(), "books", "canonical", "cosmere"), "*" + ending)
                .Order(StringComparer.Ordinal).SelectMany(f => Records(Path.GetFileName(f)[..^ending.Length])),
        ];
    }

    public static HeroRules Rules(CosmereWorld world) => Parse<HeroRules>("Config", "cosmere", world.CoreBooks()[0] + ".hero-rules.json")!;

    public static HeroRulebook Rulebook(CosmereWorld world) => HeroRulebook.Of(Rules(world), Records(world.CoreBooks()[0]));

    private static CosmereRecordsFile File(string slug) =>
        Parse<CosmereRecordsFile>("books", "canonical", "cosmere", slug + ".records.json")!;

    private static string Root()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !System.IO.File.Exists(Path.Combine(root.FullName, "global.json"))) root = root.Parent;
        return root!.FullName;
    }

    private static T? Parse<T>(params string[] path) where T : class
    {
        var file = Path.Combine([Root(), .. path]);
        if (!System.IO.File.Exists(file)) return null;
        var bytes = System.IO.File.ReadAllBytes(file);
        Assert.SkipWhen(bytes.AsSpan().StartsWith("\0GITCRYPT"u8), Locked);
        return JsonSerializer.Deserialize<T>(bytes, CosmereJson.Options);
    }
}