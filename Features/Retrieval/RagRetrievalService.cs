using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Infrastructure.Qdrant;
using DndMcpAICsharpFun.Infrastructure.Search;

using Microsoft.Extensions.Options;

using Qdrant.Client.Grpc;

namespace DndMcpAICsharpFun.Features.Retrieval;

public sealed class RagRetrievalService(
    IQdrantSearchClient qdrant,
    [FromKeyedServices(EmbeddingServiceKeys.Query)] IEmbeddingService embedding,
    IOptions<QdrantOptions> qdrantOptions,
    IOptions<RetrievalOptions> retrievalOptions,
    QdrantSparseState sparseState,
    RerankingService rerankingService,
    IOptions<RerankerOptions> rerankerOptions) : IRagRetrievalService
{
    private readonly string _collectionName = qdrantOptions.Value.BlocksCollectionName;
    private readonly RetrievalOptions _options = retrievalOptions.Value;
    private readonly RerankerOptions _rerankerOpts = rerankerOptions.Value;

    public async Task<IList<RetrievalResult>> SearchAsync(RetrievalQuery query, CancellationToken ct = default)
    {
        var candidates = await FetchCandidatesAsync(query, ct);
        return await ApplyRerankerAsync(query, candidates, ct);
    }

    public async Task<IList<RetrievalDiagnosticResult>> SearchDiagnosticAsync(RetrievalQuery query, CancellationToken ct = default)
    {
        var points = await ExecuteSearchAsync(query, ct);
        return points
            .Select(static p => new RetrievalDiagnosticResult(
                QdrantPayloadMapper.GetText(p.Payload),
                QdrantPayloadMapper.ToChunkMetadata(p.Payload),
                p.Score,
                p.Id.Uuid))
            .ToList();
    }

    private async Task<IList<RetrievalResult>> FetchCandidatesAsync(RetrievalQuery query, CancellationToken ct)
    {
        bool shouldRerank = _rerankerOpts.Enabled && _rerankerOpts.RerankBlocks;
        var topK = shouldRerank
            ? (ulong)Math.Min(_options.MaxTopK, _rerankerOpts.CandidatePoolSize)
            : (ulong)Math.Min(query.TopK, _options.MaxTopK);

        var points = await ExecuteSearchAsync(query, ct, topK);
        return points
            .Select(static p => new RetrievalResult(
                QdrantPayloadMapper.GetText(p.Payload),
                QdrantPayloadMapper.ToChunkMetadata(p.Payload),
                p.Score))
            .ToList();
    }

    private async Task<IList<RetrievalResult>> ApplyRerankerAsync(
        RetrievalQuery query, IList<RetrievalResult> candidates, CancellationToken ct)
    {
        if (!_rerankerOpts.Enabled || !_rerankerOpts.RerankBlocks)
            return candidates.Take(query.TopK).ToList();

        var reranked = await rerankingService.RerankAsync(
            query.QueryText, (IReadOnlyList<RetrievalResult>)candidates,
            static r => r.Text, query.TopK, ct);
        return reranked.ToList();
    }

    private async Task<IReadOnlyList<ScoredPoint>> ExecuteSearchAsync(
        RetrievalQuery query, CancellationToken ct, ulong? overrideLimit = null)
    {
        var vectors = await embedding.EmbedAsync([query.QueryText], ct);
        var vector = vectors[0].AsMemory();
        var filter = BuildFilter(query);
        var limit = overrideLimit ?? (ulong)Math.Min(query.TopK, _options.MaxTopK);

        if (sparseState.SparseSupported)
        {
            var sparse = Bm25Vectorizer.ComputeQueryVector(query.QueryText);
            return await qdrant.QueryAsync(
                _collectionName,
                vector,
                sparse,
                filter: filter,
                limit: limit,
                cancellationToken: ct);
        }

        return await qdrant.SearchAsync(
            _collectionName,
            vector,
            filter: filter,
            limit: limit,
            scoreThreshold: _options.ScoreThreshold,
            cancellationToken: ct);
    }

    private static Filter? BuildFilter(RetrievalQuery query)
    {
        var conditions = new List<Condition>();

        if (query.Version.HasValue)
            conditions.Add(KeywordCondition(QdrantPayloadFields.Version, query.Version.Value.ToString()));

        if (query.Category.HasValue)
            conditions.Add(KeywordCondition(QdrantPayloadFields.Category, query.Category.Value.ToString()));

        if (!string.IsNullOrWhiteSpace(query.SourceBook))
            conditions.Add(KeywordCondition(QdrantPayloadFields.SourceBook, query.SourceBook));

        if (query.SourceKeys is { Count: > 0 })
        {
            // A setting maps to several books — match ANY of them (OR) as a single Must condition,
            // so the set composes with the other filters via AND.
            var anyBook = new Filter();
            foreach (var key in query.SourceKeys)
            {
                anyBook.Should.Add(KeywordCondition(QdrantPayloadFields.SourceKey, key));
            }

            conditions.Add(new Condition { Filter = anyBook });
        }

        if (!string.IsNullOrWhiteSpace(query.EntityName))
            conditions.Add(KeywordCondition(QdrantPayloadFields.EntityName, query.EntityName));

        if (query.BookType.HasValue)
            conditions.Add(KeywordCondition(QdrantPayloadFields.BookType, query.BookType.Value.ToString()));

        var filter = new Filter();
        foreach (var c in conditions)
            filter.Must.Add(c);
        // A book's index lines ("Quickened Spell (sorcerer). See Metamagic") match a question's words and hold no rule.
        filter.MustNot.Add(new Condition
        {
            Field = new FieldCondition
            {
                Key = QdrantPayloadFields.SectionTitle,
                Match = new Match { Keywords = new RepeatedStrings { Strings = { IndexSections } } },
            },
        });
        return filter;
    }

    private static readonly string[] IndexSections =
        ["Index", "Index\r", "Index of Stat Blocks", "Index of Monster Stat Blocks"];

    private static Condition KeywordCondition(string key, string value) =>
        new()
        {
            Field = new FieldCondition
            {
                Key = key,
                Match = new Match { Keyword = value }
            }
        };
}