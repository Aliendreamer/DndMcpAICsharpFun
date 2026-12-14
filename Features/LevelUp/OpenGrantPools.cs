using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>The names an open Tool or Language grant is picked from, chosen by its <see cref="OpenGrantPool"/>.</summary>
public static class OpenGrantPools
{
    private const string Artisans = "Artisan's Tools";
    private const string Gaming = "Gaming Set";
    private const string Instrument = "Instrument";

    /// <summary>Tool names of the catalog items that fit the pool; any tool takes every tool.</summary>
    public static IReadOnlyList<string> Tools(OpenGrantPool pool, IEnumerable<CatalogItem> items)
    {
        var all = items.ToList();
        var allowed = ProficiencyOptions.Tools(all);
        string? category = pool switch
        {
            OpenGrantPool.ArtisansTool => Artisans,
            OpenGrantPool.GamingSet => Gaming,
            OpenGrantPool.MusicalInstrument => Instrument,
            _ => null,
        };
        if (category is null) return allowed;
        var names = all.Where(i => !i.Magic && string.Equals(i.Category, category, StringComparison.OrdinalIgnoreCase))
            .Select(i => i.Name);
        return [.. names.Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>The standard languages when the pool says so and the file marks any; otherwise every language.</summary>
    public static IReadOnlyList<string> Languages(OpenGrantPool pool, IReadOnlyList<string> all, IReadOnlyList<string> standard) =>
        pool == OpenGrantPool.StandardLanguage && standard.Count > 0 ? standard : all;
}
