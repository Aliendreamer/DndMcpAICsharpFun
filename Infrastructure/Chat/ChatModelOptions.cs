using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Infrastructure.Chat;

/// <summary>Which kind of server the chat model runs on.</summary>
public enum ChatProvider
{
    /// <summary>Ollama's own API (today's behaviour, the default).</summary>
    Ollama,

    /// <summary>Any OpenAI-compatible server (<c>/v1/chat/completions</c> with tools), e.g. Strata.</summary>
    OpenAI,
}

/// <summary>
/// The chat model and where it runs. Section <c>ChatModel</c>; each value that is absent falls back to the older
/// <c>Ollama:*</c> keys, so existing configuration keeps working. Sampling stays in <c>Ollama:Chat*</c> and applies to both
/// providers where the provider supports it. Embeddings and ingestion always stay on Ollama.
/// </summary>
public sealed class ChatModelOptions
{
    public const string SectionName = "ChatModel";

    public ChatProvider Provider { get; set; } = ChatProvider.Ollama;
    public string BaseUrl { get; set; } = "http://ollama:11434";
    public string Model { get; set; } = "qwen3:8b";

    /// <summary>OpenAI provider only; may be empty. Never logged.</summary>
    public string? ApiKey { get; set; }

    public int ContextTokens { get; set; } = 12288;

    /// <summary>OpenAI provider only: sent as <c>reasoning_effort</c> on every chat request. Empty sends nothing.</summary>
    public string? ReasoningEffort { get; set; }

    public static readonly string[] ReasoningEfforts = ["none", "minimal", "low", "medium", "high", "xhigh"];

    /// <summary>The unparsed <c>ChatModel:Provider</c> text when it is not a known provider; the validator reports it.</summary>
    internal string? InvalidProviderText { get; set; }

    /// <summary>Reads the section with the <c>Ollama:*</c> keys as fallback. The provider is parsed once, here.</summary>
    public static ChatModelOptions FromConfiguration(IConfiguration config)
    {
        var section = config.GetSection(SectionName);
        var o = new ChatModelOptions
        {
            BaseUrl = Pick(section["BaseUrl"], config["Ollama:BaseUrl"]) ?? "http://ollama:11434",
            Model = Pick(section["Model"], config["Ollama:ChatModel"]) ?? "qwen3:8b",
            ApiKey = section["ApiKey"],
            ReasoningEffort = section["ReasoningEffort"]?.Trim(),
            ContextTokens = int.TryParse(section["ContextTokens"], out var ctx) && ctx > 0
                ? ctx
                : config.GetValue("Ollama:ChatContextTokens", 12288),
        };
        var text = section["Provider"];
        if (!string.IsNullOrWhiteSpace(text))
        {
            if (Enum.TryParse<ChatProvider>(text.Trim(), ignoreCase: true, out var p) && Enum.IsDefined(p))
                o.Provider = p;
            else
                o.InvalidProviderText = text;
        }
        return o;
    }

    private static string? Pick(string? first, string? second) =>
        !string.IsNullOrWhiteSpace(first) ? first : !string.IsNullOrWhiteSpace(second) ? second : null;
}

public sealed class ChatModelOptionsValidator : IValidateOptions<ChatModelOptions>
{
    public ValidateOptionsResult Validate(string? name, ChatModelOptions options)
    {
        var errors = new List<string>();
        if (options.InvalidProviderText is not null)
            errors.Add($"ChatModel:Provider '{options.InvalidProviderText}' is not one of: {string.Join(", ", Enum.GetNames<ChatProvider>())}.");
        if (!Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _))
            errors.Add("ChatModel:BaseUrl must be an absolute URL.");
        if (string.IsNullOrWhiteSpace(options.Model))
            errors.Add("ChatModel:Model is required.");
        if (!string.IsNullOrWhiteSpace(options.ReasoningEffort)
            && !ChatModelOptions.ReasoningEfforts.Contains(options.ReasoningEffort.Trim(), StringComparer.OrdinalIgnoreCase))
            errors.Add($"ChatModel:ReasoningEffort '{options.ReasoningEffort}' is not one of: {string.Join(", ", ChatModelOptions.ReasoningEfforts)} (or empty).");
        if (options.ContextTokens is < 2048 or > 1_048_576)
            errors.Add("ChatModel:ContextTokens must be between 2048 and 1048576.");
        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
