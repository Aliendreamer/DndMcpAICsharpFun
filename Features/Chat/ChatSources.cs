using System.Text.Json;

using Microsoft.Extensions.AI;

using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>A book page behind an answer: the catalog key and the page printed in the book.</summary>
public sealed record ChatSource(string Book, int Page);

/// <summary>Picks the book pages to link under a chat answer from the turn's tool results.</summary>
public static class ChatSources
{
    private const int FallbackCount = 3;

    /// <summary>The <see cref="ChatMessage.AdditionalProperties"/> key holding a message's sources.</summary>
    public const string SourcesKey = "sources";

    public static IReadOnlyList<ChatSource> Of(ChatMessage m) =>
        m.AdditionalProperties?.TryGetValue(SourcesKey, out var v) == true && v is IReadOnlyList<ChatSource> l ? l : [];

    public static IReadOnlyList<ChatSource> Pick(string answer, IReadOnlyList<ToolCallTrace> toolCalls)
    {
        var items = new List<(string? Name, ChatSource Source, string? Parent)>();
        foreach (var call in toolCalls)
        {
            if (call.Error is not null || string.IsNullOrWhiteSpace(call.Result)) continue;
            try
            {
                using var doc = JsonDocument.Parse(call.Result);
                var root = doc.RootElement;
                if (root.ValueKind == JsonValueKind.Array)
                {
                    foreach (var e in root.EnumerateArray()) Add(items, e);
                }
                else
                {
                    Add(items, root);
                }
            }
            catch (JsonException)
            {
                // plain text such as "No results found."
            }
        }

        var padded = $" {NamedEntityLookup.Normal(answer ?? "")} ";
        var named = items
            .Where(i => IsNamed(padded, i.Name) || IsNamed(padded, i.Parent))
            .Select(i => i.Source)
            .Distinct()
            .ToList();
        return named.Count > 0 ? named : [.. items.Select(i => i.Source).Distinct().Take(FallbackCount)];
    }

    public static string Label(ChatSource s) => $"📖 {s.Book} p. {s.Page}";

    public static int? PdfPage(ChatSource s) => BookCatalog.PdfPage(s.Book, s.Page);

    private static bool IsNamed(string paddedAnswer, string? name) =>
        !string.IsNullOrWhiteSpace(name)
        && NamedEntityLookup.Normal(name) is { Length: > 0 } n
        && paddedAnswer.Contains($" {n} ", StringComparison.Ordinal);

    private static void Add(List<(string? Name, ChatSource Source, string? Parent)> items, JsonElement e, string? parent = null)
    {
        if (e.ValueKind != JsonValueKind.Object) return;
        // get_entity with includeLore: the lore it returned sits on pages of its own, each one a source. Lore named
        // unlike its entity ("Beholders", "Demons") counts as named when the entity itself is.
        if (e.TryGetProperty("loreSources", out var lore) && lore.ValueKind == JsonValueKind.Array)
            foreach (var l in lore.EnumerateArray()) Add(items, l, Str(e, "name"));
        if (!e.TryGetProperty("page", out var p) || p.ValueKind != JsonValueKind.Number || !p.TryGetInt32(out var page)) return;
        if (!e.TryGetProperty("sourceBook", out var b) || b.ValueKind != JsonValueKind.String) return;
        var key = BookCatalog.ResolveKey(b.GetString());
        if (key is null) return;
        items.Add((Str(e, "name") ?? Str(e, "title"), new ChatSource(key, page), parent));
    }

    private static string? Str(JsonElement e, string prop) =>
        e.TryGetProperty(prop, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
