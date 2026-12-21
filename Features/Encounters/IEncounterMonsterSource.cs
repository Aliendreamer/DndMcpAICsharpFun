using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// Retrieves monster candidates for encounter building: filtered by edition, a CR range, an
/// optional theme, and (when true) restricted to SRD-only content. Backed by the structured
/// entity store in production; a hand-written fake stands in for it in
/// <c>EncounterGeneratorTests</c>.
/// </summary>
public interface IEncounterMonsterSource
{
    Task<IReadOnlyList<MonsterRef>> FindAsync(
        DndVersion ed,
        double crGte,
        double crLte,
        string? theme,
        bool srdOnly,
        int limit,
        CancellationToken ct,
        string? environment = null);

    /// <summary>
    /// Every monster of the edition with a usable CR, with its environments: the list the manual picker offers.
    /// The default asks <see cref="FindAsync"/> for a large unthemed set; the production source lists the store.
    /// </summary>
    Task<IReadOnlyList<MonsterRef>> ListAllAsync(DndVersion ed, CancellationToken ct) =>
        FindAsync(ed, 0, 30, null, false, 5000, ct);
}
