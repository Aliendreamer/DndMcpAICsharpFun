using System.ComponentModel.DataAnnotations;

namespace DndMcpAICsharpFun.Infrastructure.Ollama;

public sealed class OllamaOptions
{
    [Required]
    public string BaseUrl { get; set; } = "http://localhost:11434";
    [Required]
    public string EmbeddingModel { get; set; } = "mxbai-embed-large";
    [Required]
    public string ChatModel { get; set; } = "qwen3:8b";

    /// <summary>
    /// The chat model's context (num_ctx): persona, tools, history, tool results and the answer. Ollama's own default on
    /// an 8 GB GPU is 4096, which five long search results fill alone.
    /// </summary>
    [Range(2048, 131072)]
    public int ChatContextTokens { get; set; } = 8192;

    /// <summary>
    /// Per-call timeout (seconds) for a single chat generation (the chat client's resilience pipeline).
    /// Chat-only: the LLM entity-extraction path that once shared it was removed. Generous by default
    /// so a cold model load or a long answer is not cut off.
    /// </summary>
    [Range(30, 3600)]
    public int ChatTimeoutSeconds { get; set; } = 600;
}