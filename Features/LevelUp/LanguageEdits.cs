using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>The rule for hand-edited languages: a language that is new compared with the saved sheet must be one of the
/// edition's book languages. Values the saved sheet already holds (an old free-text entry) stay allowed.</summary>
public static class LanguageEdits
{
    /// <summary>The first newly added language that is not on the edition's list, or null when every addition is allowed.</summary>
    public static string? FirstRefused(
        ILanguageCatalog catalog, DndVersion edition, IEnumerable<string>? saved, IEnumerable<string> edited)
    {
        var had = (saved ?? []).Select(l => l.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return edited.Select(l => l.Trim())
            .FirstOrDefault(l => l.Length > 0 && !had.Contains(l) && catalog.Canonical(edition, l) is null);
    }
}
