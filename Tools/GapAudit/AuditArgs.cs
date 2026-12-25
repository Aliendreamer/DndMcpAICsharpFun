using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Tools.GapAudit;

/// <param name="Sources">The given source folders, in the order of <see cref="SourceId"/>.</param>
/// <param name="Types">The types to report; empty = all.</param>
/// <param name="Fields">The fields to compare; empty = all.</param>
public sealed record AuditArgs(
    string Canonical,
    string Out,
    IReadOnlyList<(SourceId Source, string Directory)> Sources,
    IReadOnlySet<EntityType> Types,
    IReadOnlySet<string> Fields)
{
    private static readonly Dictionary<string, SourceId> SourceFlags = new(StringComparer.Ordinal)
    {
        ["--foundry"] = SourceId.Foundry,
        ["--aurora"] = SourceId.Aurora,
        ["--mpmb-imports"] = SourceId.MpmbImports,
        ["--mpmb-sheet"] = SourceId.MpmbSheet,
    };

    /// <summary>Throws <see cref="ArgumentException"/> with what is wrong.</summary>
    public static AuditArgs Parse(IReadOnlyList<string> args)
    {
        var canonical = "books/canonical";
        string? output = null;
        var sources = new SortedDictionary<SourceId, string>();
        var types = new HashSet<EntityType>();
        var fields = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < args.Count; i += 2)
        {
            var flag = args[i];
            if (i + 1 >= args.Count)
                throw new ArgumentException($"{flag} needs a value");

            var value = args[i + 1];
            if (SourceFlags.TryGetValue(flag, out var source))
                sources[source] = value;
            else if (flag == "--canonical")
                canonical = value;
            else if (flag == "--out")
                output = value;
            else if (flag == "--types")
                types.UnionWith(Parts(value).Select(Type));
            else if (flag == "--fields")
                fields.UnionWith(Parts(value));
            else
                throw new ArgumentException($"unknown argument {flag}");
        }

        if (output is null)
            throw new ArgumentException("--out is required");
        if (sources.Count == 0)
            throw new ArgumentException($"no source: give one of {string.Join(", ", SourceFlags.Keys)}");

        return new AuditArgs(canonical, output, [.. sources.Select(s => (s.Key, s.Value))], types, fields);
    }

    private static string[] Parts(string list) =>
        list.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static EntityType Type(string name) =>
        Enum.TryParse<EntityType>(name, ignoreCase: true, out var type) && Enum.IsDefined(type)
            ? type
            : throw new ArgumentException($"unknown type {name}");
}