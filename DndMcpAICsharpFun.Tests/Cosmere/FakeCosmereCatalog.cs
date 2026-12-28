using System.Text.Json;

using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Tests.Cosmere;

/// <summary>Four made-up books, given out as the real catalog does: the adventure only to an admin.</summary>
public sealed class FakeCosmereCatalog(DbSessionContext session) : ICosmereCatalog
{
    public const string Handbook = "stormlight-handbook";
    public const string Guide = "stormlight-world-guide";
    public const string OtherWorld = "mistborn-handbook";
    public const string Adventure = "the-made-up-road";

    private static CosmereEntry Of(string slug, string world, bool adventure = false) => new(
        slug, slug, world, null,
        new CosmereRecord("r", "rule", "Made up", [], 1, [], JsonDocument.Parse("{}").RootElement, "", []),
        "", "", 1, adventure);

    private static readonly CosmereEntry[] Books =
        [Of(Handbook, "Stormlight"), Of(Guide, "Stormlight"), Of(OtherWorld, "Mistborn"), Of(Adventure, "Stormlight", adventure: true)];

    public Task<IReadOnlyList<CosmereEntry>> AllAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<CosmereEntry>>(
        [.. Books.Where(b => !b.IsAdventure || CosmereAdventures.VisibleTo(session.Current))]);

    public Task<IReadOnlyList<CosmereEntry>> AllForTheFillAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<CosmereEntry>>(Books);
}