using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using Microsoft.ML.Tokenizers;

namespace DndMcpAICsharpFun.Features.Retrieval;

public sealed class CrossEncoderReranker(
    RerankerOptions opts,
    IHttpClientFactory httpClientFactory,
    ILogger<CrossEncoderReranker> logger) : IReranker, IDisposable
{
    private const int MaxTokens = 512;
    private const int BatchSize = 8;

    private InferenceSession? _session;
    private BertTokenizer? _tokenizer;
    private bool _enabled;

    public bool Enabled => _enabled;

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        if (!opts.Enabled)
        {
            logger.LogInformation("Reranker disabled via configuration.");
            return;
        }

        using var httpClient = httpClientFactory.CreateClient("reranker");
        var ready = await ModelDownloader.EnsureModelAsync(opts, httpClient, logger, ct);
        if (!ready)
        {
            _enabled = false;
            return;
        }

        var modelPath = Path.Combine(opts.ModelPath, "model.onnx");
        var vocabPath = Path.Combine(opts.ModelPath, "vocab.txt");

        _session = new InferenceSession(modelPath);
        _tokenizer = CreateTokenizer(vocabPath);

        _enabled = true;
        logger.LogInformation("Reranker initialised from {Path}", modelPath);
    }

    public Task<float[]> RerankAsync(
        string query, IReadOnlyList<string> passages, CancellationToken ct)
    {
        if (!_enabled || _session is null || _tokenizer is null)
            return Task.FromResult(new float[passages.Count]);

        var scores = new float[passages.Count];
        var encoded = passages.Select(p => Encode(_tokenizer, query, p)).ToArray();
        // Passages of about the same length go together: each group is padded to its longest one.
        foreach (var group in Enumerable.Range(0, passages.Count).OrderBy(i => encoded[i].InputIds.Length).Chunk(BatchSize))
        {
            ct.ThrowIfCancellationRequested();
            var result = ScoreGroup([.. group.Select(i => encoded[i])]);
            for (var j = 0; j < group.Length; j++) scores[group[j]] = result[j];
        }
        return Task.FromResult(scores);
    }

    public void Dispose() => _session?.Dispose();

    internal static BertTokenizer CreateTokenizer(string vocabPath) =>
        BertTokenizer.Create(vocabPath, new BertOptions
        {
            LowerCaseBeforeTokenization = true,
            ApplyBasicTokenization = true,
            RemoveNonSpacingMarks = true // HF strip_accents=null + do_lower_case=true => accents stripped
        });

    // Pair encoding fed to the ONNX model: [CLS] query [SEP] passage [SEP], truncated to MaxTokens (no padding).
    internal static (int[] InputIds, int[] TypeIds, long[] AttentionMask) Encode(BertTokenizer tokenizer, string query, string passage)
    {
        var queryIds = tokenizer.EncodeToIds(query, addSpecialTokens: false,
            considerPreTokenization: true, considerNormalization: true);
        var passageIds = tokenizer.EncodeToIds(passage, addSpecialTokens: false,
            considerPreTokenization: true, considerNormalization: true);

        var combined = tokenizer.BuildInputsWithSpecialTokens(queryIds, passageIds).ToArray();
        var typeIds = tokenizer.CreateTokenTypeIdsFromSequences(queryIds, passageIds).ToArray();

        if (combined.Length > MaxTokens)
        {
            combined = combined[..MaxTokens];
            typeIds = typeIds[..MaxTokens];
        }
        // Single unpadded sequence: every position is a real token.
        var attentionMask = new long[combined.Length];
        Array.Fill(attentionMask, 1L);
        return (combined, typeIds, attentionMask);
    }

    // One run of the model for several pairs. A shorter pair is filled up with [PAD] (id 0) that the attention mask hides,
    // so its score is the one it has alone.
    private float[] ScoreGroup((int[] InputIds, int[] TypeIds, long[] AttentionMask)[] pairs)
    {
        var width = pairs.Max(p => p.InputIds.Length);
        int[] shape = [pairs.Length, width];
        var inputIds = new DenseTensor<long>(shape);
        var attentionMask = new DenseTensor<long>(shape);
        var tokenTypeIds = new DenseTensor<long>(shape);

        for (var i = 0; i < pairs.Length; i++)
        {
            for (var j = 0; j < pairs[i].InputIds.Length; j++)
            {
                inputIds[i, j] = pairs[i].InputIds[j];
                attentionMask[i, j] = pairs[i].AttentionMask[j];
                tokenTypeIds[i, j] = pairs[i].TypeIds[j];
            }
        }

        using var results = _session!.Run(
        [
            NamedOnnxValue.CreateFromTensor("input_ids", inputIds),
            NamedOnnxValue.CreateFromTensor("attention_mask", attentionMask),
            NamedOnnxValue.CreateFromTensor("token_type_ids", tokenTypeIds),
        ]);
        var scores = results.FirstOrDefault()?.AsTensor<float>().ToArray()
            ?? throw new InvalidOperationException("ONNX reranker returned no output tensors.");
        return scores.Length == pairs.Length
            ? scores
            : throw new InvalidOperationException($"ONNX reranker returned {scores.Length} scores for {pairs.Length} passages.");
    }
}