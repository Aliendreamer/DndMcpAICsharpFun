using System.Diagnostics.CodeAnalysis;
using System.Text;

using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Infrastructure.Qdrant;

using Microsoft.Extensions.Options;

using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <summary>One point per entry, with a vector for each piece of its text.</summary>
[ExcludeFromCodeCoverage]
public sealed class QdrantCosmereVectors(QdrantClient client, IOptions<QdrantOptions> options) : ICosmereVectors
{
    public const string RecordId = "record_id";
    public const string Slug = "slug";
    public const string Kind = "kind";
    public const string World = "world";
    // On an adventure's entries only: every other point has no such value.
    public const string Kept = "kept";
    private const string Adventure = "adventure";
    private const string Hash = "hash";

    private static readonly Guid Namespace = new("5a1f1d0c-6d3b-4a53-9a55-0a2f0c6b7e31");

    private readonly string _collection = options.Value.CosmereCollectionName;

    public async Task<IReadOnlyDictionary<string, string>> HashesAsync(string slug, CancellationToken ct)
    {
        var hashes = new Dictionary<string, string>(StringComparer.Ordinal);
        PointId? offset = null;
        do
        {
            var page = await client.ScrollAsync(
                _collection, BookFilter(slug), offset: offset, limit: 1000, payloadSelector: true, cancellationToken: ct);
            foreach (var point in page.Result)
                hashes[point.Payload[RecordId].StringValue] = point.Payload[Hash].StringValue;
            offset = page.NextPageOffset;
        } while (offset is not null);
        return hashes;
    }

    public async Task UpsertAsync(
        string slug, IReadOnlyList<(CosmereEntry Entry, IReadOnlyList<float[]> Vectors)> points, CancellationToken ct)
    {
        if (points.Count == 0) return;
        await client.UpsertAsync(_collection, points.Select(p =>
        {
            var point = new PointStruct
            {
                Id = new PointId { Uuid = PointUuid(p.Entry.Record.Id) },
                Vectors = p.Vectors.ToArray(),
                Payload =
                {
                    [RecordId] = p.Entry.Record.Id,
                    [Slug] = slug,
                    [Kind] = p.Entry.Record.Kind,
                    [Hash] = p.Entry.Hash,
                },
            };
            if (p.Entry.World is { } world) point.Payload[World] = world;
            if (p.Entry.IsAdventure) point.Payload[Kept] = Adventure;
            return point;
        }).ToList(), cancellationToken: ct);
    }

    public async Task DeleteAsync(string slug, IReadOnlyCollection<string>? recordIds, CancellationToken ct)
    {
        var filter = BookFilter(slug);
        if (recordIds is not null)
        {
            if (recordIds.Count == 0) return;
            var match = new Match { Keywords = new RepeatedStrings() };
            match.Keywords.Strings.AddRange(recordIds);
            filter.Must.Add(new Condition { Field = new FieldCondition { Key = RecordId, Match = match } });
        }
        await client.DeleteAsync(_collection, filter, cancellationToken: ct);
    }

    public async Task<IReadOnlyList<string>> SearchAsync(
        float[] query, IReadOnlyCollection<string> slugs, string? kind, string? world, bool adventures, int take,
        CancellationToken ct)
    {
        var books = new Match { Keywords = new RepeatedStrings() };
        books.Keywords.Strings.AddRange(slugs);
        var filter = new Filter();
        filter.Must.Add(new Condition { Field = new FieldCondition { Key = Slug, Match = books } });
        (adventures ? filter.Must : filter.MustNot).Add(Is(Kept, Adventure));
        if (kind is not null) filter.Must.Add(Is(Kind, kind));
        if (world is not null)
        {
            // An entry of a book of more than one world has no world and fits any.
            var fits = new Filter();
            fits.Should.Add(Is(World, world));
            fits.Should.Add(new Condition { IsEmpty = new IsEmptyCondition { Key = World } });
            filter.Must.Add(new Condition { Filter = fits });
        }
        float[][] vectors = [query];
        var results = await client.QueryAsync(
            _collection, vectors, filter: filter, limit: (ulong)take, payloadSelector: true, cancellationToken: ct);
        return [.. results.Select(p => p.Payload[RecordId].StringValue)];
    }

    private static Filter BookFilter(string slug)
    {
        var filter = new Filter();
        filter.Must.Add(Is(Slug, slug));
        return filter;
    }

    private static Condition Is(string key, string value) =>
        new() { Field = new FieldCondition { Key = key, Match = new Match { Keyword = value } } };

    private static string PointUuid(string recordId) =>
        UuidV5.Create(Namespace, Encoding.UTF8.GetBytes(recordId)).ToString()!;
}