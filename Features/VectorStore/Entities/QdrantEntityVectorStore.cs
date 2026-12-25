using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Infrastructure.Qdrant;

using Microsoft.Extensions.Options;

using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace DndMcpAICsharpFun.Features.VectorStore.Entities;

[ExcludeFromCodeCoverage]
public sealed class QdrantEntityVectorStore(
    QdrantClient client,
    IOptions<QdrantOptions> options) : IEntityVectorStore
{
    private const int UpsertBatchSize = 200;

    private readonly string _collection = options.Value.EntitiesCollectionName;

    /// <summary>The entities collection's vectors: several per point, the one closest to the query decides (MaxSim).</summary>
    public static VectorParams VectorParams(int size, QuantizationConfig? quantization = null) => new()
    {
        Size = (ulong)size,
        Distance = Distance.Cosine,
        QuantizationConfig = quantization,
        MultivectorConfig = new MultiVectorConfig { Comparator = MultiVectorComparator.MaxSim },
    };

    public async Task UpsertAsync(IList<EntityPoint> points, CancellationToken ct = default)
    {
        if (points.Count == 0) return;
        foreach (var batch in points.Chunk(UpsertBatchSize))
            await client.UpsertAsync(_collection, batch.Select(ToPoint).ToList(), cancellationToken: ct);
    }

    public Task<int> SetRelatedLoreAsync(
        IReadOnlyDictionary<string, IReadOnlyList<string>> byEntityId, CancellationToken ct = default) =>
        SetListAsync(EntityPayloadFields.RelatedLore, byEntityId, ct);

    public async Task<int> SetTagsAsync(IReadOnlyCollection<EntityEnvelope> entities, CancellationToken ct = default)
    {
        await SetListAsync(EntityPayloadFields.Keywords, entities.ToDictionary(e => e.Id, e => e.Keywords), ct);
        return await SetListAsync(
            EntityPayloadFields.DamageType, entities.ToDictionary(e => e.Id, e => EntityTags.DamageTypes(e.Type, e.Fields)), ct);
    }

    // Writes one list of the payload; vectors stay as they are and an id without a point is skipped.
    private async Task<int> SetListAsync(
        string field, IReadOnlyDictionary<string, IReadOnlyList<string>> byEntityId, CancellationToken ct)
    {
        var updated = 0;
        foreach (var batch in byEntityId.Chunk(UpsertBatchSize))
        {
            var ids = batch.ToDictionary(kv => PointUuid(kv.Key), kv => kv.Value);
            var found = await client.RetrieveAsync(
                _collection, [.. ids.Keys], withPayload: false, withVectors: false, cancellationToken: ct);
            // Points sharing one list (most have none) take a single SetPayload call between them.
            var groups = new Dictionary<string, (IReadOnlyList<string> Values, List<Guid> Points)>(StringComparer.Ordinal);
            foreach (var point in found)
            {
                if (!Guid.TryParse(point.Id.Uuid, out var uuid) || !ids.TryGetValue(uuid, out var values)) continue;
                var key = string.Join('\u001f', values);
                if (!groups.TryGetValue(key, out var g)) groups[key] = g = (values, []);
                g.Points.Add(uuid);
            }
            foreach (var (values, points) in groups.Values)
            {
                await client.SetPayloadAsync(
                    _collection,
                    new Dictionary<string, Value> { [field] = StringList(values) },
                    points,
                    cancellationToken: ct);
                updated += points.Count;
            }
        }
        return updated;
    }

    public async Task DeleteByFileHashAsync(string fileHash, CancellationToken ct = default)
    {
        var filter = MatchKeyword(EntityPayloadFields.FileHash, fileHash);
        await client.DeleteAsync(_collection, filter, cancellationToken: ct);
    }

    public async Task DeleteByFileHashExceptAsync(
        string fileHash, IReadOnlyCollection<string> keepEntityIds, CancellationToken ct = default)
    {
        var filter = new Filter();
        filter.Must.Add(KW(EntityPayloadFields.FileHash, fileHash));
        if (keepEntityIds.Count > 0)
        {
            var keep = new Match { Keywords = new RepeatedStrings() };
            keep.Keywords.Strings.AddRange(keepEntityIds);
            filter.MustNot.Add(new Condition { Field = new FieldCondition { Key = EntityPayloadFields.Id, Match = keep } });
        }
        await client.DeleteAsync(_collection, filter, cancellationToken: ct);
    }

    public async Task DeleteStaleForBookAsync(string sourceBook, string keepFileHash, CancellationToken ct = default)
    {
        // source_book == X AND NOT (file_hash == keep AND data_source == "programmatic")
        var current = new Filter();
        current.Must.Add(KW(EntityPayloadFields.FileHash, keepFileHash));
        current.Must.Add(KW(EntityPayloadFields.DataSource, DataSources.Programmatic));
        var filter = new Filter();
        filter.Must.Add(KW(EntityPayloadFields.SourceBook, sourceBook));
        filter.MustNot.Add(new Condition { Filter = current });
        await client.DeleteAsync(_collection, filter, cancellationToken: ct);
    }

    public async Task<EntityEnvelope?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var filter = MatchKeyword(EntityPayloadFields.Id, id);
        var results = await client.ScrollAsync(_collection, filter, limit: 1, payloadSelector: true, cancellationToken: ct);
        var first = results.Result.FirstOrDefault();
        return first is null ? null : ToEnvelope(first.Payload);
    }

    public async Task<IList<EntitySearchHit>> SearchAsync(float[] queryVector, EntityFilters filters, int topK, CancellationToken ct = default)
    {
        var filter = BuildFilter(filters);
        float[][] query = [queryVector];
        var results = await client.QueryAsync(
            _collection,
            query,
            filter: filter,
            limit: (ulong)topK,
            payloadSelector: true,
            vectorsSelector: true,
            cancellationToken: ct);
        return results
            .Select(p => ToEnvelope(p.Payload) is { } env ? new EntitySearchHit(env, p.Score, p.Id.Uuid, PieceVectors(p.Vectors)) : null)
            .Where(h => h is not null)
            .Select(h => h!)
            .ToList();
    }


    /// <summary>A point's piece vectors in stored order, or null when the point carries none.</summary>
    private static IReadOnlyList<float[]>? PieceVectors(VectorsOutput? vectors)
    {
        var v = vectors?.Vector;
        if (v is null) return null;
        if (v.MultiDense is { Vectors.Count: > 0 } multi)
            return [.. multi.Vectors.Select(d => d.Data.ToArray())];
#pragma warning disable CS0612 // the server still sends a multivector flattened, with its count
        if (v.Data.Count == 0) return null;
        var count = v.HasVectorsCount && v.VectorsCount > 0 ? (int)v.VectorsCount : 1;
        var data = v.Data.ToArray();
#pragma warning restore CS0612
        var size = data.Length / count;
        return [.. Enumerable.Range(0, count).Select(i => data[(i * size)..((i + 1) * size)])];
    }

    public async Task<IReadOnlyDictionary<string, EntityEnvelope>> GetByIdsAsync(
        IReadOnlyList<string> entityIds, CancellationToken ct = default)
    {
        if (entityIds.Count == 0) return new Dictionary<string, EntityEnvelope>();

        var filter = IdIn(entityIds);

        const uint PageSize = 1000;
        var result = new Dictionary<string, EntityEnvelope>(entityIds.Count);
        PointId? offset = null;
        do
        {
            var page = await client.ScrollAsync(
                _collection, filter,
                offset: offset,
                limit: PageSize,
                payloadSelector: true,
                cancellationToken: ct);
            foreach (var p in page.Result)
            {
                var envelope = ToEnvelope(p.Payload);
                if (envelope is not null)
                    result[envelope.Id] = envelope;
            }
            offset = page.NextPageOffset;
        } while (offset is not null);

        return result;
    }

    public async Task<IReadOnlyList<EntitySearchHit>> ScrollAllAsync(CancellationToken ct = default)
    {
        const uint PageSize = 1000;
        var result = new List<EntitySearchHit>();
        PointId? offset = null;
        do
        {
            var page = await client.ScrollAsync(
                _collection,
                filter: null,
                offset: offset,
                limit: PageSize,
                payloadSelector: true,
                cancellationToken: ct);
            foreach (var p in page.Result)
            {
                var env = ToEnvelope(p.Payload);
                if (env is not null) result.Add(new EntitySearchHit(env, 0f, p.Id.Uuid));
            }
            offset = page.NextPageOffset;
        } while (offset is not null);

        return result;
    }

    public async Task<(int Total, IReadOnlyList<EntitySearchHit> Rows)> ListByFilterAsync(
        EntityFilters filters, int cap, CancellationToken ct = default)
    {
        var filter = BuildFilter(filters);
        // Exact match count from the index (not a full scan); the returned rows are capped separately.
        var total = await client.CountAsync(_collection, filter, cancellationToken: ct);

        var rows = new List<EntitySearchHit>();
        // Read in pages: one reply holding thousands of entity texts would pass the gRPC message limit.
        PointId? offset = null;
        var left = cap;
        while (left > 0)
        {
            var page = await client.ScrollAsync(
                _collection, filter, offset: offset, limit: (uint)Math.Min(left, 1000),
                payloadSelector: true, cancellationToken: ct);
            foreach (var p in page.Result)
            {
                var env = ToEnvelope(p.Payload);
                if (env is not null) rows.Add(new EntitySearchHit(env, 0f, p.Id.Uuid));
            }
            left -= page.Result.Count;
            offset = page.NextPageOffset;
            if (offset is null) break;
        }

        return ((int)total, rows);
    }

    public async Task DeleteByIdsAsync(IReadOnlyCollection<string> entityIds, CancellationToken ct = default)
    {
        if (entityIds.Count == 0) return;

        await client.DeleteAsync(_collection, IdIn(entityIds), cancellationToken: ct);
    }

    /// <summary>One match-any condition: a condition per id makes Qdrant time out on a book's thousand ids.</summary>
    private static Filter IdIn(IEnumerable<string> entityIds)
    {
        var match = new Match { Keywords = new RepeatedStrings() };
        match.Keywords.Strings.AddRange(entityIds);
        var filter = new Filter();
        filter.Must.Add(new Condition { Field = new FieldCondition { Key = EntityPayloadFields.Id, Match = match } });
        return filter;
    }

    public async Task<IReadOnlyDictionary<string, string>> GetDataSourcesAsync(
        IReadOnlyList<string> entityIds, CancellationToken ct = default)
    {
        if (entityIds.Count == 0) return new Dictionary<string, string>();
        var filter = IdIn(entityIds);

        const uint PageSize = 1000;
        var sources = new Dictionary<string, string>();
        PointId? offset = null;
        do
        {
            var page = await client.ScrollAsync(
                _collection, filter,
                offset: offset,
                limit: PageSize,
                payloadSelector: true,
                cancellationToken: ct);
            foreach (var p in page.Result.Where(p => p.Payload.ContainsKey(EntityPayloadFields.Id)))
                sources[p.Payload[EntityPayloadFields.Id].StringValue] =
                    p.Payload.TryGetValue(EntityPayloadFields.DataSource, out var ds) ? ds.StringValue : "";
            offset = page.NextPageOffset;
        } while (offset is not null);

        return sources;
    }

    private static readonly Guid s_entityNs = new("6ba7b810-9dad-11d1-80b4-00c04fd430c8");

    private static Guid PointUuid(string entityId) =>
        Guid.Parse(UuidV5.Create(s_entityNs, System.Text.Encoding.UTF8.GetBytes(entityId)).ToString());

    private static PointStruct ToPoint(EntityPoint p)
    {
        var payload = new Dictionary<string, Value>
        {
            [EntityPayloadFields.Id] = p.Envelope.Id,
            [EntityPayloadFields.Type] = p.Envelope.Type.ToString(),
            [EntityPayloadFields.Name] = p.Envelope.Name,
            [EntityPayloadFields.SourceBook] = p.Envelope.SourceBook,
            [EntityPayloadFields.Edition] = p.Envelope.Edition,
            [EntityPayloadFields.CanonicalText] = p.Envelope.CanonicalText,
            [EntityPayloadFields.FirstBook] = p.Envelope.FirstAppearedIn.Book,
            [EntityPayloadFields.FirstEdition] = p.Envelope.FirstAppearedIn.Edition,
            [EntityPayloadFields.FileHash] = p.FileHash,
            [EntityPayloadFields.DataSource] = p.Envelope.DataSource,
            [EntityPayloadFields.Authority] = p.Envelope.Authority,
            [EntityPayloadFields.Srd] = p.Envelope.Srd ? "true" : "false",
            [EntityPayloadFields.Srd52] = p.Envelope.Srd52 ? "true" : "false",
            [EntityPayloadFields.BasicRules2024] = p.Envelope.BasicRules2024 ? "true" : "false",
            [EntityPayloadFields.NeedsReview] = p.Envelope.NeedsReview ? "true" : "false",
            [EntityPayloadFields.SettingTags] = StringList(p.Envelope.SettingTags),
            [EntityPayloadFields.FieldsJson] = p.Envelope.Fields.GetRawText(),
        };
        if (p.Envelope.Page is { } page) payload[EntityPayloadFields.Page] = page;
        if (p.Envelope.Keywords.Count > 0)
            payload[EntityPayloadFields.Keywords] = StringList(p.Envelope.Keywords);
        if (p.Envelope.RelatedLore is { } relatedLore)
            payload[EntityPayloadFields.RelatedLore] = StringList(relatedLore);
        if (p.Envelope.Notes is { Count: > 0 } notes)
        {
            payload[EntityPayloadFields.Notes] = string.Join("\n", notes.Select(n => string.IsNullOrWhiteSpace(n.By) ? n.Text : $"{n.Text} —{n.By}"));
            payload[EntityPayloadFields.NotesJson] = JsonSerializer.Serialize(notes);
        }

        FlattenIndexedFields(p.Envelope, payload);

        var point = new PointStruct
        {
            Id = new PointId { Uuid = PointUuid(p.Envelope.Id).ToString() },
            Vectors = p.Vectors.ToArray(),
        };
        foreach (var (k, v) in payload) point.Payload[k] = v;
        return point;
    }

    private static void FlattenIndexedFields(EntityEnvelope envelope, Dictionary<string, Value> payload)
    {
        if (envelope.Type == EntityType.Monster && envelope.Fields.TryGetProperty("cr", out var cr))
        {
            double? crNumeric = null;
            if (cr.ValueKind == JsonValueKind.String && TryParseCr(cr.GetString(), out var n1)) crNumeric = n1;
            else if (cr.ValueKind == JsonValueKind.Object && cr.TryGetProperty("cr", out var crInner)
                     && TryParseCr(crInner.GetString(), out var n2)) crNumeric = n2;
            if (crNumeric.HasValue) payload[EntityPayloadFields.CrNumeric] = crNumeric.Value;
        }

        if (envelope.Type == EntityType.Spell && envelope.Fields.TryGetProperty("level", out var lvl)
            && lvl.TryGetInt32(out var lvlInt))
            payload[EntityPayloadFields.SpellLevel] = lvlInt;

        if (EntityTags.DamageTypes(envelope.Type, envelope.Fields) is { Count: > 0 } damage)
            payload[EntityPayloadFields.DamageType] = StringList(damage);
    }

    private static Value StringList(IEnumerable<string> values)
    {
        var list = new ListValue();
        foreach (var v in values) list.Values.Add(v);
        return new Value { ListValue = list };
    }

    private static EntityEnvelope? ToEnvelope(Google.Protobuf.Collections.MapField<string, Value> p)
    {
        if (!p.TryGetValue(EntityPayloadFields.Id, out var idV) ||
            !p.TryGetValue(EntityPayloadFields.Type, out var typeV) ||
            !p.TryGetValue(EntityPayloadFields.Name, out var nameV) ||
            !p.TryGetValue(EntityPayloadFields.SourceBook, out var sbV) ||
            !p.TryGetValue(EntityPayloadFields.Edition, out var edV) ||
            !p.TryGetValue(EntityPayloadFields.CanonicalText, out var ctV))
            return null;

        if (!Enum.TryParse<EntityType>(typeV.StringValue, out var entityType))
            return null;

        var fieldsJson = p.TryGetValue(EntityPayloadFields.FieldsJson, out var fv) ? fv.StringValue : "{}";
        JsonElement fields;
        try
        {
            using var doc = JsonDocument.Parse(fieldsJson);
            fields = doc.RootElement.Clone();
        }
        catch (JsonException)
        {
            return null;
        }

        var firstBook = p.TryGetValue(EntityPayloadFields.FirstBook, out var fb) ? fb.StringValue : string.Empty;
        var firstEdition = p.TryGetValue(EntityPayloadFields.FirstEdition, out var fe) ? fe.StringValue : string.Empty;

        return new EntityEnvelope(
            Id: idV.StringValue,
            Type: entityType,
            Name: nameV.StringValue,
            SourceBook: sbV.StringValue,
            Edition: edV.StringValue,
            Page: p.TryGetValue(EntityPayloadFields.Page, out var pp) ? (int?)pp.IntegerValue : null,
            FirstAppearedIn: new FirstAppearance(firstBook, firstEdition),
            RevisedIn: Array.Empty<Revision>(),
            SettingTags: p.TryGetValue(EntityPayloadFields.SettingTags, out var st) && st.ListValue is { } stList
                ? stList.Values.Select(v => v.StringValue).ToList()
                : (IReadOnlyList<string>)Array.Empty<string>(),
            CanonicalText: ctV.StringValue,
            Fields: fields,
            DataSource: p.TryGetValue(EntityPayloadFields.DataSource, out var ds) ? ds.StringValue : "",
            Authority: p.TryGetValue(EntityPayloadFields.Authority, out var auth) ? auth.StringValue : "",
            Srd: p.TryGetValue(EntityPayloadFields.Srd, out var srdV) && srdV.StringValue == "true",
            Srd52: p.TryGetValue(EntityPayloadFields.Srd52, out var srd52V) && srd52V.StringValue == "true",
            BasicRules2024: p.TryGetValue(EntityPayloadFields.BasicRules2024, out var brV) && brV.StringValue == "true",
            NeedsReview: p.TryGetValue(EntityPayloadFields.NeedsReview, out var nrV) && nrV.StringValue == "true",
            Keywords: p.TryGetValue(EntityPayloadFields.Keywords, out var kw) && kw.ListValue is { } kwList
                ? kwList.Values.Select(v => v.StringValue).ToList()
                : (IReadOnlyList<string>)Array.Empty<string>(),
            Notes: ReadNotes(p),
            RelatedLore: p.TryGetValue(EntityPayloadFields.RelatedLore, out var rl) && rl.ListValue is { } rlList
                ? rlList.Values.Select(v => v.StringValue).ToList()
                : null);
    }

    private static IReadOnlyList<EntityNote>? ReadNotes(Google.Protobuf.Collections.MapField<string, Value> p)
    {
        if (!p.TryGetValue(EntityPayloadFields.NotesJson, out var nj)) return null;
        try { return JsonSerializer.Deserialize<List<EntityNote>>(nj.StringValue); }
        catch (JsonException) { return null; }
    }

    private static Filter MatchKeyword(string field, string value)
    {
        var filter = new Filter();
        filter.Must.Add(KW(field, value));
        return filter;
    }

    private static readonly string[] ItemTypes =
        [nameof(EntityType.Item), nameof(EntityType.MagicItem), nameof(EntityType.Weapon), nameof(EntityType.Armor)];

    private static Filter? BuildFilter(EntityFilters f)
    {
        var must = new List<Condition>();
        if (f.Type is EntityType.Item)
            // A player's "item" is any carried thing: the model asks for Item when it means a magic item.
            must.Add(new Condition
            {
                Field = new FieldCondition
                {
                    Key = EntityPayloadFields.Type,
                    Match = new Match
                    {
                        Keywords = new RepeatedStrings { Strings = { ItemTypes } },
                    }
                }
            });
        else if (f.Type is { } t)
            must.Add(KW(EntityPayloadFields.Type, t.ToString()));
        if (!string.IsNullOrEmpty(f.Name)) must.Add(KW(EntityPayloadFields.Name, f.Name));
        if (!string.IsNullOrEmpty(f.SourceBook))
        {
            var names = new RepeatedStrings();
            names.Strings.AddRange(BookCatalog.StoredNames(f.SourceBook));
            must.Add(new Condition { Field = new FieldCondition { Key = EntityPayloadFields.SourceBook, Match = new Match { Keywords = names } } });
        }
        if (!string.IsNullOrEmpty(f.Edition)) must.Add(KW(EntityPayloadFields.Edition, f.Edition));
        if (!string.IsNullOrWhiteSpace(f.Keyword))
        {
            var forms = new RepeatedStrings();
            forms.Strings.AddRange(EntityTags.KeywordForms(f.Keyword));
            must.Add(new Condition { Field = new FieldCondition { Key = EntityPayloadFields.Keywords, Match = new Match { Keywords = forms } } });
        }
        if (!string.IsNullOrWhiteSpace(f.DamageType)) must.Add(KW(EntityPayloadFields.DamageType, EntityTags.DamageTypeKey(f.DamageType)));
        if (f.SpellLevel is { } sl)
            must.Add(new Condition { Field = new FieldCondition { Key = EntityPayloadFields.SpellLevel, Match = new Match { Integer = sl } } });
        if (f.CrNumericLte is not null || f.CrNumericGte is not null)
        {
            var range = new Qdrant.Client.Grpc.Range();
            if (f.CrNumericLte is { } v1) range.Lte = v1;
            if (f.CrNumericGte is { } v2) range.Gte = v2;
            must.Add(new Condition { Field = new FieldCondition { Key = EntityPayloadFields.CrNumeric, Range = range } });
        }
        if (f.Srd == true) must.Add(KW(EntityPayloadFields.Srd, "true"));
        if (f.Srd52 == true) must.Add(KW(EntityPayloadFields.Srd52, "true"));
        if (f.BasicRules2024 == true) must.Add(KW(EntityPayloadFields.BasicRules2024, "true"));
        if (must.Count == 0) return null;
        var filter = new Filter();
        foreach (var c in must) filter.Must.Add(c);
        return filter;
    }

    private static Condition KW(string field, string value) =>
        new() { Field = new FieldCondition { Key = field, Match = new Match { Keyword = value } } };

    private static bool TryParseCr(string? cr, out double value)
    {
        if (cr is null) { value = 0; return false; }
        if (cr == "1/8") { value = 0.125; return true; }
        if (cr == "1/4") { value = 0.25; return true; }
        if (cr == "1/2") { value = 0.5; return true; }
        if (double.TryParse(cr, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out value)) return true;
        value = 0; return false;
    }

}