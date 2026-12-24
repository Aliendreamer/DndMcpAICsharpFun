using System.Collections.Concurrent;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

/// <summary>The multiclass fields of a class exactly as 5etools has them (what the field-fill copies onto the
/// canonical Class entity): <c>multiclassing</c> and, for 2024, <c>primaryAbility</c>.</summary>
internal static class MulticlassFixtures
{
    private static string Root()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "5etools", "class"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("5etools/class not found");
    }

    /// <summary>The class's 5etools fields for the edition (PHB 2014, XPHB 2024; Artificer is TCE), or null when 5etools has none.</summary>
    public static ClassFields? Fields(string className, DndVersion edition) =>
        Read.GetOrAdd((className, edition), static k => new(() => ReadFields(k.Class, k.Edition))).Value;

    // Read once per test run: many tests build their class data anew.
    private static readonly ConcurrentDictionary<(string Class, DndVersion Edition), Lazy<ClassFields?>> Read = new();

    private static ClassFields? ReadFields(string className, DndVersion edition)
    {
        var source = edition == DndVersion.Edition2024 ? "XPHB" : className == "Artificer" ? "TCE" : "PHB";
        var path = Path.Combine(Root(), "5etools", "class", $"class-{className.ToLowerInvariant()}.json");
        if (!File.Exists(path)) return null;
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        foreach (var c in doc.RootElement.GetProperty("class").EnumerateArray())
        {
            if (c.GetProperty("name").GetString() != className || c.GetProperty("source").GetString() != source) continue;
            return new ClassFields(null, null, null, null,
                c.TryGetProperty("multiclassing", out var m) ? m.Clone() : null,
                null, null,
                PrimaryAbility: c.TryGetProperty("primaryAbility", out var p) ? p.Clone() : null);
        }
        return null;
    }

    public static MulticlassRules.MulticlassInfo? Info(string className, DndVersion edition) =>
        MulticlassRules.Parse(Fields(className, edition), edition);

    /// <summary>A class data source whose classes carry only the multiclass fields, from the real 5etools data.</summary>
    internal sealed class FixtureClassData : DndMcpAICsharpFun.Features.LevelUp.IClassDataSource
    {
        public Task<DndMcpAICsharpFun.Features.LevelUp.ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<DndMcpAICsharpFun.Features.LevelUp.ClassData?>(Fields(className, edition) is { } f
                ? new DndMcpAICsharpFun.Features.LevelUp.ClassData(className, edition, f, [])
                : null);

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public Task<IReadOnlyList<DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption>> OptionsAsync(
            DndMcpAICsharpFun.Features.LevelUp.ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption>>([]);
    }

    /// <summary>The lookup the rules take, backed by the real 5etools data of the edition.</summary>
    public static Func<string, MulticlassRules.MulticlassInfo?> Rules(DndVersion edition) => name => Info(name, edition);
}
