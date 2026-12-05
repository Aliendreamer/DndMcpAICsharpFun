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
        for (var i = 0; i < passages.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            scores[i] = ScorePair(query, passages[i]);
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

    private float ScorePair(string query, string passage)
    {
        var (combined, typeIds, mask) = Encode(_tokenizer!, query, passage);

        var seq = combined.Length;
        var inputIds = new DenseTensor<long>(seq);
        var attentionMask = new DenseTensor<long>(seq);
        var tokenTypeIds = new DenseTensor<long>(seq);

        for (var j = 0; j < seq; j++)
        {
            inputIds[j] = combined[j];
            attentionMask[j] = mask[j];
            tokenTypeIds[j] = typeIds[j];
        }

        var inputs = new List<NamedOnnxValue>
        {
            NamedOnnxValue.CreateFromTensor("input_ids",
                inputIds.Reshape([1, seq])),
            NamedOnnxValue.CreateFromTensor("attention_mask",
                attentionMask.Reshape([1, seq])),
            NamedOnnxValue.CreateFromTensor("token_type_ids",
                tokenTypeIds.Reshape([1, seq]))
        };

        using var results = _session!.Run(inputs);
        var outputList = results.ToList();
        if (outputList.Count == 0)
            throw new InvalidOperationException("ONNX reranker returned no output tensors.");
        var tensor = outputList[0].AsTensor<float>();
        var scores = tensor.ToArray();
        if (scores.Length == 0)
            throw new InvalidOperationException("ONNX reranker output tensor is empty.");
        return scores[0];
    }
}