using System.ClientModel;
using System.ClientModel.Primitives;

using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Downtime;
using DndMcpAICsharpFun.Features.Lore;
using DndMcpAICsharpFun.Features.Npc;
using DndMcpAICsharpFun.Features.Rules;
using DndMcpAICsharpFun.Features.SessionPrep;
using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Infrastructure.Chat;
using DndMcpAICsharpFun.Infrastructure.Http;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

using OllamaSharp;
using OllamaSharp.Models;

using OpenAI;

namespace DndMcpAICsharpFun.Extensions;

internal static class ChatExtensions
{
    internal static IServiceCollection AddDndChat(this IServiceCollection services, IConfiguration config)
    {
        // DndChatService depends on EncounterDesignService (and now SettingLoreService and
        // RulesAdjudicationService); pulling AddEncounters()/AddLore()/AddRules() in here keeps those
        // dependencies self-contained regardless of composition order/omission (idempotent — these
        // only register services, no options validation side effects).
        services.AddEncounters();
        services.AddCharacterAdvice();
        services.AddLore();
        services.AddRules();
        services.AddDowntime();
        services.AddNpc();
        services.AddSessionPrep();

        services.AddOptions<McpClientOptions>()
            .BindConfiguration("McpClient")
            // The chat calls this app's own MCP server: with another key every tool would fail, one question at a time.
            .Validate<IOptions<Features.Mcp.McpOptions>>(
                static (client, server) => client.ApiKey == server.Value.ApiKey,
                "McpClient:ApiKey and Mcp:ApiKey must be the same key.")
            .ValidateOnStart();

        // The chat provider (Ollama by default, or any OpenAI-compatible server) and model come from "ChatModel", falling
        // back to the older Ollama:* keys. Embeddings and ingestion stay on Ollama regardless.
        var chat = ChatModelOptions.FromConfiguration(config);
        services.AddOptions<ChatModelOptions>()
            .Configure(o =>
            {
                var r = ChatModelOptions.FromConfiguration(config);
                o.Provider = r.Provider;
                o.BaseUrl = r.BaseUrl;
                o.Model = r.Model;
                o.ApiKey = r.ApiKey;
                o.ReasoningEffort = r.ReasoningEffort;
                o.ContextTokens = r.ContextTokens;
                o.InvalidProviderText = r.InvalidProviderText;
            })
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<ChatModelOptions>, ChatModelOptionsValidator>();
        var baseUrl = chat.BaseUrl;
        services.AddOptions<ChatPersonaOptions>()
            .BindConfiguration("Chat");
        services.AddSingleton<PersonaProvider>();
        services.AddScoped<ChatCardLoader>();
        services.AddScoped<Features.Encounters.MonsterOffenceLoader>();
        services.AddHttpContextAccessor();
        services.AddSingleton<McpToolsProvider>();
        services.AddSingleton<IMcpToolsProvider>(sp => sp.GetRequiredService<McpToolsProvider>());
        var chatClient = services.AddHttpClient(ChatHttpClientName, c => c.BaseAddress = new Uri(baseUrl));
        // An Ollama chat model is on the same graphics card as a drawing, so it waits for its turn. Outermost:
        // before AddDndResilience. Another provider's server is not ours to hold back.
        if (chat.Provider == ChatProvider.Ollama)
        {
            services.TryAddSingleton<Infrastructure.Ollama.GpuTurn>();
            chatClient.AddHttpMessageHandler(static sp =>
                new Infrastructure.Ollama.GpuTurnHandler(sp.GetRequiredService<Infrastructure.Ollama.GpuTurn>()));
        }
        chatClient.AddDndResilience(TimeSpan.FromSeconds(config.GetValue("Ollama:ChatTimeoutSeconds", 600)))
            // After AddDndResilience on purpose: this sits inside the retry, so every failed try logs its body.
            .AddHttpMessageHandler(static sp => new Infrastructure.Http.ErrorBodyLoggingHandler(
                sp.GetRequiredService<Microsoft.Extensions.Logging.ILoggerFactory>()
                    .CreateLogger<Infrastructure.Http.ErrorBodyLoggingHandler>()));
        AddStoryTagging(services, chat.Provider, baseUrl);
        AddQuietChat(services, config, chat.Provider, baseUrl);
        services.AddHttpClient(McpToolsProvider.HttpClientName)
            .AddDndResilience(TimeSpan.FromSeconds(config.GetValue("McpClient:TimeoutSeconds", 600)));
        services.AddTransient<IChatClient>(sp =>
        {
            // OllamaSharp's OllamaApiClient (NOT MEAI.Ollama's OllamaChatClient) — only it can send
            // the top-level `think` field that DndChatService uses to run qwen3 think-off. It
            // implements MEAI IChatClient, so the FunctionInvocation stack wraps it identically.
            // The "ollama-chat" factory client: pooled handler (this lambda runs on every resolve, so it must not
            // build one), infinite HttpClient timeout, and the retry/breaker pipeline. The .NET default 100 s
            // timeout cut long tool-calling turns (the level-up coach) off mid-answer; the per-try timeout is
            // Ollama:ChatTimeoutSeconds.
            var chatHttp = sp.GetRequiredService<IHttpClientFactory>().CreateClient(ChatHttpClientName);
            var sampling = SamplingFrom(config);
            var lookup = sp.GetService<Features.Retrieval.Entities.NamedEntityLookup>();
            Func<string, CancellationToken, Task<IReadOnlyList<Features.Retrieval.Entities.NamedMatch>>>? namedEntityId = lookup is null ? null
                : async (q, t) =>
                {
                    // The whole list: the backstop skips rule and lore pages itself but still reads them for the edition check.
                    return await lookup.FindMatchesAsync(q, null, t, oneWordHeadings: false);
                };
            var chatOptions = sp.GetRequiredService<IOptions<ChatModelOptions>>().Value;
            return BuildChatClient(chatHttp, chatOptions.Model, chatOptions.ContextTokens, sampling,
                sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>(), namedEntityId,
                sp.GetService<Microsoft.Extensions.Options.IOptions<Features.Retrieval.RetrievalOptions>>()?.Value.EntityWholeMaxChars ?? 14000,
                config.GetSection("OpenTelemetry").Get<Infrastructure.OpenTelemetryOptions>()?.AiSensitiveData ?? false,
                chatOptions.Provider, chatOptions.ApiKey, chatOptions.BaseUrl, chatOptions.ReasoningEffort,
                lookup is null ? null : lookup.RuleIdAsync);
        });
        // chat-query-router: pre-LLM tool-set narrowing. Options bind from "ChatQueryRouter"
        // (env overrides live; appsettings git-crypt-masked). ExemplarIndex is a singleton so the
        // per-group exemplar centroids are embedded exactly once for the process.
        services.AddOptions<Features.Chat.Routing.QueryRouterOptions>()
            .BindConfiguration("ChatQueryRouter");
        services.AddSingleton<Features.Chat.Routing.IExemplarIndex, Features.Chat.Routing.ExemplarIndex>();
        services.AddScoped<Features.Chat.Routing.QueryRouter>();
        services.AddCompanionTools();
        services.AddScoped<CompanionToolset>();
        services.AddScoped<DndMcpAICsharpFun.Features.Mcp.ICompanionTools>(sp => sp.GetRequiredService<CompanionToolset>());
        services.AddSingleton<DndMcpAICsharpFun.Features.Mcp.McpEditionRules>();
        services.AddScoped<DndMcpAICsharpFun.Features.Mcp.McpRequestEdition>();
        services.AddScoped<Features.Chat.Systems.IChatSystem, Features.Chat.Systems.DndChatSystem>();
        services.AddScoped<Features.Cosmere.Search.CosmereSearch>();
        services.AddScoped<Features.Cosmere.Search.CosmereTools>();
        services.AddScoped<Features.Chat.Systems.IChatSystem, Features.Chat.Systems.CosmereChatSystem>();
        services.AddScoped<Features.Chat.Systems.ChatSystems>();
        services.AddScoped<DndChatService>();
        services.AddScoped<Features.Chat.ConversationNotesWriter>();
        services.AddScoped<Features.Admin.IEvalTurnRunner, Features.Admin.DndChatEvalTurnRunner>();
        services.AddScoped<Features.Admin.IEvalUserResolver, Features.Admin.RepositoryEvalUserResolver>();
        return services;
    }

    internal const string ChatHttpClientName = "ollama-chat";

    /// <summary>The key of the chat's model client that records and logs no text.</summary>
    internal const string QuietChatKey = "quiet-chat";

    internal const string QuietChatHttpClientName = "ollama-chat-quiet";

    private static ChatSampling SamplingFrom(IConfiguration config)
    {
        var defaults = new ChatSampling();
        return new ChatSampling(
            config.GetValue("Ollama:ChatTemperature", defaults.Temperature),
            config.GetValue("Ollama:ChatTopP", defaults.TopP),
            config.GetValue("Ollama:ChatTopK", defaults.TopK),
            config.GetValue("Ollama:ChatSeed", defaults.Seed),
            config.GetValue("Ollama:ChatMaxOutputTokens", defaults.MaxOutputTokens),
            config.GetValue("Ollama:ChatRepeatPenalty", defaults.RepeatPenalty));
    }

    /// <summary>
    /// The chat's client for a game whose text may not leave a trace: the same model, sampling, tool rounds, time limit
    /// and turn on the graphics card, over an HTTP client of its own without <see cref="ErrorBodyLoggingHandler"/>, with
    /// no logger, no sensitive data in its spans, no error text and no name lookups.
    /// </summary>
    private static void AddQuietChat(IServiceCollection services, IConfiguration config, ChatProvider provider, string baseUrl)
    {
        var http = services.AddHttpClient(QuietChatHttpClientName, c => c.BaseAddress = new Uri(baseUrl));
        if (provider == ChatProvider.Ollama)
        {
            http.AddHttpMessageHandler(static sp =>
                new Infrastructure.Ollama.GpuTurnHandler(sp.GetRequiredService<Infrastructure.Ollama.GpuTurn>()));
        }

        http.AddDndResilience(TimeSpan.FromSeconds(config.GetValue("Ollama:ChatTimeoutSeconds", 600)));
        services.AddKeyedTransient<IChatClient>(QuietChatKey, (sp, _) =>
        {
            var model = sp.GetRequiredService<IOptions<ChatModelOptions>>().Value;
            return BuildChatClient(
                sp.GetRequiredService<IHttpClientFactory>().CreateClient(QuietChatHttpClientName),
                model.Model, model.ContextTokens, SamplingFrom(config), aiSensitiveData: false,
                provider: model.Provider, apiKey: model.ApiKey, baseUrl: model.BaseUrl, reasoningEffort: model.ReasoningEffort,
                quietErrors: true);
        });
    }

    internal const string StoryHttpClientName = "ollama-story";

    /// <summary>
    /// Sorting a plain story into tags, and reading level picks out of a chat. Neither text may leave a trace, so both
    /// use an HTTP client of their own without <see cref="ErrorBodyLoggingHandler"/> (a failed answer can quote the
    /// request) and a bare model client: no telemetry, no logging, no tools, no persona and no name lookup.
    /// </summary>
    private static void AddStoryTagging(IServiceCollection services, ChatProvider provider, string baseUrl)
    {
        var http = services.AddHttpClient(StoryHttpClientName, c => c.BaseAddress = new Uri(baseUrl));
        // Waits for its turn on the graphics card like the chat: outermost, before AddDndResilience.
        if (provider == ChatProvider.Ollama)
        {
            http.AddHttpMessageHandler(static sp =>
                new Infrastructure.Ollama.GpuTurnHandler(sp.GetRequiredService<Infrastructure.Ollama.GpuTurn>()));
        }

        http.AddDndResilience(TimeSpan.FromMinutes(2));
        services.AddTransient(static sp => new Features.Campaigns.Stories.Tagging.StoryTaggingService(
            sp.GetRequiredService<Features.Campaigns.Stories.StoryRepository>(),
            sp.GetRequiredService<ChatRateLimiter>(),
            QuietClient(sp),
            sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<Features.Campaigns.Stories.Tagging.StoryTaggingService>>()));
        services.AddTransient(static sp => new Features.LevelUp.Advice.LevelAdviceService(
            sp.GetRequiredService<Features.Campaigns.HeroRepository>(),
            sp.GetRequiredService<Features.LevelUp.HeroLevelUpService>(),
            sp.GetRequiredService<Features.LevelUp.LevelUpEngine>(),
            sp.GetRequiredService<ChatRepository>(),
            sp.GetRequiredService<ChatRateLimiter>(),
            sp.GetRequiredService<Infrastructure.Persistence.DbSession.DbSessionContext>(),
            QuietClient(sp),
            sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<Features.LevelUp.Advice.LevelAdviceService>>()));
    }

    private static IChatClient QuietClient(IServiceProvider sp) => BuildStoryClient(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient(StoryHttpClientName),
        sp.GetRequiredService<IOptions<ChatModelOptions>>().Value);

    /// <summary>The model client of <see cref="AddStoryTagging"/>: JSON back, little chance, think off for Ollama.</summary>
    private static IChatClient BuildStoryClient(HttpClient http, ChatModelOptions model)
    {
        var openAi = model.Provider == ChatProvider.OpenAI;
        IChatClient inner = openAi
            ? BuildOpenAiClient(http, model.Model, model.ApiKey, model.BaseUrl)
            : new OllamaApiClient(http, model.Model);
        return inner.AsBuilder()
            .ConfigureOptions(o =>
            {
                o.ResponseFormat = ChatResponseFormat.Json;
                o.Temperature = 0.1f;
                o.Seed = 42;
                o.MaxOutputTokens = 2000;
                if (!openAi)
                {
                    // The chat's own context size, or Ollama would load the model again for each of the two.
                    o.AddOllamaOption(OllamaOption.NumCtx, model.ContextTokens);
                    o.RawRepresentationFactory = _ => new OllamaSharp.Models.Chat.ChatRequest { Think = false };
                }
                else if (!string.IsNullOrWhiteSpace(model.ReasoningEffort))
                {
                    var effort = model.ReasoningEffort.Trim().ToLowerInvariant();
#pragma warning disable OPENAI001 // reasoning_effort is marked evaluation-only in the OpenAI SDK; no stable alternative
                    o.RawRepresentationFactory = _ => new OpenAI.Chat.ChatCompletionOptions
                    {
                        ReasoningEffortLevel = new OpenAI.Chat.ChatReasoningEffortLevel(effort),
                    };
#pragma warning restore OPENAI001
                }
            })
            .Build();
    }

    /// <summary>
    /// Tool rounds per model call; real turns need at most 2-3. Without a cap the library allows 40.
    /// </summary>
    internal const int MaxToolRounds = 4;

    /// <summary>
    /// Sampling for qwen3 thinking mode, as its model card asks: temperature 0.6, top-p 0.95, top-k 20,
    /// min-p 0. Greedy decoding (temperature 0) made about 2% of calls repeat until the 5-minute timeout.
    /// A fixed seed keeps eval runs repeatable; MaxOutputTokens stops a runaway call. RepeatPenalty 1.1 was
    /// Ollama's default until 0.32.10; without it qwen3 answers took about twice as long (eval replay 412 s vs 231 s).
    /// </summary>
    internal sealed record ChatSampling(
        float Temperature = 0.6f, float TopP = 0.95f, int TopK = 20, long? Seed = 42, int MaxOutputTokens = 4096,
        float RepeatPenalty = 1.1f);

    /// <summary>
    /// The chat's model client: tool calls run in-process, and every request (tool rounds too) asks for
    /// <paramref name="contextTokens"/> of context instead of Ollama's GPU-based default.
    /// </summary>
    internal static IChatClient BuildChatClient(
        HttpClient http, string model, int contextTokens, ChatSampling? sampling = null,
        Microsoft.Extensions.Logging.ILoggerFactory? loggerFactory = null,
        Func<string, CancellationToken, Task<IReadOnlyList<Features.Retrieval.Entities.NamedMatch>>>? namedEntityId = null, int entityMaxChars = 14000,
        bool aiSensitiveData = false, ChatProvider provider = ChatProvider.Ollama, string? apiKey = null, string? baseUrl = null,
        string? reasoningEffort = null, Func<string, Domain.DndVersion, CancellationToken, Task<string?>>? namedRuleId = null,
        bool quietErrors = false)
    {
        var s = sampling ?? new ChatSampling();
        var openAi = provider == ChatProvider.OpenAI;
        IChatClient inner = openAi ? BuildOpenAiClient(http, model, apiKey, baseUrl ?? http.BaseAddress?.ToString()) : new OllamaApiClient(http, model);
        return inner.AsBuilder()
            // Outermost: FunctionInvokingChatClient invokes the functions in the options it receives, so pinning must
            // run before it for the pinned wrappers (not the raw tools) to be both offered and invoked on every round.
            .Use(c => new Features.Chat.EditionPinningChatClient(c))
            .Use(c => quietErrors ? new Features.Chat.QuietError.ToolsClient(c) : c)
            .UseFunctionInvocation(loggerFactory, f => f.MaximumIterationsPerRequest = MaxToolRounds)
            .ConfigureOptions(o =>
            {
                // num_ctx, min_p, repeat_penalty and top_k are Ollama request options; an OpenAI-compatible server sizes
                // its own context and has no such fields on /v1/chat/completions, so they are not sent there.
                if (!openAi)
                {
                    o.AddOllamaOption(OllamaOption.NumCtx, contextTokens);
                    o.AddOllamaOption(OllamaOption.MinP, 0f);
                    o.AddOllamaOption(OllamaOption.RepeatPenalty, s.RepeatPenalty);
                    o.TopK ??= s.TopK;
                }
                else if (!string.IsNullOrWhiteSpace(reasoningEffort))
                {
                    // `reasoning_effort` for every OpenAI-compatible request (chat and notes writer); a factory a caller set wins.
                    var effort = reasoningEffort.Trim().ToLowerInvariant();
#pragma warning disable OPENAI001 // reasoning_effort is marked evaluation-only in the OpenAI SDK; no stable alternative
                    o.RawRepresentationFactory ??= _ => new OpenAI.Chat.ChatCompletionOptions
                    {
                        ReasoningEffortLevel = new OpenAI.Chat.ChatReasoningEffortLevel(effort),
                    };
#pragma warning restore OPENAI001
                }
                o.Temperature ??= s.Temperature;
                o.TopP ??= s.TopP;
                o.Seed ??= s.Seed;
                o.MaxOutputTokens ??= s.MaxOutputTokens;
            })
            // Directly outside the closing message so that message stays last on the request.
            .Use(c => namedEntityId is null ? c : new NamedEntityBackstopChatClient(
                c, namedEntityId, entityMaxChars, loggerFactory?.CreateLogger<NamedEntityBackstopChatClient>(), aiSensitiveData, namedRuleId))
            // Innermost, so every request that ends in tool results (each tool round) carries the closing message.
            .Use(c => new Features.Chat.AnswerFromResultsChatClient(c))
            // Beneath function invocation on purpose: FunctionInvokingChatClient finds its ActivitySource through
            // this client, which is what gives every tool call its own span. Being innermost it also records the
            // final request (sampling options, closing message) per model call.
            .UseAiTelemetry(loggerFactory, aiSensitiveData)
            // Under the telemetry, which records the message of whatever reaches it.
            .Use(c => quietErrors ? new Features.Chat.QuietError.ModelClient(c) : c)
            .Build();
    }

    /// <summary>
    /// A client for any OpenAI-compatible server: <c>{baseUrl}/v1/chat/completions</c> over the pooled factory client, so the
    /// resilience pipeline and error-body logging apply. The key is optional (many local servers ignore it); it is never logged.
    /// </summary>
    internal static IChatClient BuildOpenAiClient(HttpClient http, string model, string? apiKey, string? baseUrl)
    {
        var root = (baseUrl ?? throw new InvalidOperationException("ChatModel:BaseUrl is required for the OpenAI provider.")).TrimEnd('/');
        if (root.EndsWith("/v1", StringComparison.OrdinalIgnoreCase)) root = root[..^3];
        var client = new OpenAIClient(
            new ApiKeyCredential(string.IsNullOrWhiteSpace(apiKey) ? "none" : apiKey),
            new OpenAIClientOptions { Endpoint = new Uri(root + "/v1"), Transport = new HttpClientPipelineTransport(http) });
        return client.GetChatClient(model).AsIChatClient();
    }
}