using DndMcpAICsharpFun.Infrastructure.Ollama;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Maps.Generation;

public sealed record MapNotDrawn(string Reason);

public readonly union MapDrawing(MapPicture, MapNotDrawn);

public interface IMapGenerator
{
    bool Configured { get; }

    /// <summary>Never throws for a failed or stopped drawing; throws <c>LookOnlyException</c> in a look-only view.</summary>
    Task<MapDrawing> DrawAsync(long userId, long campaignId, MapRequest request, CancellationToken ct);
}

/// <summary>
/// Draws one map at a time on the card that the chat model otherwise holds. Nothing is saved, and the description is
/// neither stored nor logged.
/// </summary>
public sealed partial class MapGenerator(
    IMapService maps, ComfyUiClient comfy, GpuTurn turn, IOllamaModels ollama, MapImages images, Func<bool> evalRunning,
    IOptions<MapGenerationOptions> options, TimeProvider time, ILogger<MapGenerator> log) : IMapGenerator
{
    public const string NoDescription = "Describe the map first.";
    public const string DescriptionTooLong = "Keep the description to 500 characters.";
    public const string Busy = "Another map is being made. Try again in a minute.";
    public const string EvalRunning = "A chat-quality eval is running. Try again when it is done.";
    public const string ServerDown = "The image server is not running, so no map can be made.";
    public const string Failed = "The map could not be made. Try again.";
    public const string TooSlow = "The map took too long. Try again.";
    public const string Stopped = "Stopped.";

    public const int MaxDescription = 500;

    private static readonly TimeSpan CleanUpLimit = TimeSpan.FromSeconds(15);

    private readonly SemaphoreSlim _oneDrawing = new(1, 1);

    public bool Configured => options.Value.Server is not null;

    public async Task<MapDrawing> DrawAsync(long userId, long campaignId, MapRequest request, CancellationToken ct)
    {
        try
        {
            if (await maps.WhyNotAddAsync(userId, campaignId, ct) is { } refusal) return new MapNotDrawn(refusal);
            var description = request.Description?.Trim() ?? "";
            if (description.Length == 0) return new MapNotDrawn(NoDescription);
            if (description.Length > MaxDescription) return new MapNotDrawn(DescriptionTooLong);
            if (evalRunning()) return new MapNotDrawn(EvalRunning);
            if (!_oneDrawing.Wait(0, CancellationToken.None)) return new MapNotDrawn(Busy);
            try
            {
                return await DrawWithinLimitAsync(request with { Description = description }, ct);
            }
            finally
            {
                _oneDrawing.Release();
            }
        }
        catch (LookOnlyException)
        {
            throw;
        }
        catch (Exception) when (ct.IsCancellationRequested)
        {
            return new MapNotDrawn(Stopped);
        }
        catch (Exception e)
        {
            LogFailed(log, e.GetType().Name);
            return new MapNotDrawn(Failed);
        }
    }

    private async Task<MapDrawing> DrawWithinLimitAsync(MapRequest request, CancellationToken ct)
    {
        using var limit = new CancellationTokenSource(options.Value.Limit, time);
        using var both = CancellationTokenSource.CreateLinkedTokenSource(ct, limit.Token);
        try
        {
            if (!Configured || !await comfy.IsUpAsync(both.Token)) return new MapNotDrawn(ServerDown);
            if (await DrawOnTheCardAsync(request, both.Token) is not { } file)
            {
                LogFailed(log, "the image server reported an error");
                return new MapNotDrawn(Failed);
            }

            // The card is given back by now; only the caller can stop this part.
            switch (await images.ReadAsync(file, ct))
            {
                case MapPicture picture:
                    return picture;
                default:
                    LogFailed(log, nameof(PictureRefused));
                    return new MapNotDrawn(Failed);
            }
        }
        catch (Exception e) when (limit.IsCancellationRequested && !ct.IsCancellationRequested)
        {
            LogFailed(log, e.GetType().Name);
            return new MapNotDrawn(TooSlow);
        }
    }

    /// <summary>Takes the card from the chat, draws, and gives it back whatever happens.</summary>
    /// <returns>The picture's file, or null when the image server reports a failure.</returns>
    private async Task<byte[]?> DrawOnTheCardAsync(MapRequest request, CancellationToken ct)
    {
        using var card = await turn.CloseAsync(ct);
        await ollama.UnloadAllAsync(ct);
        var freeBefore = await comfy.FreeMemoryAsync(ct);

        var promptId = Guid.NewGuid().ToString();
        var ended = false;
        try
        {
            var (width, height) = request.Shape.Size();
            promptId = await comfy.QueueAsync(
                promptId, MapPrompt.Build(request), Random.Shared.NextInt64(), width, height, ct);
            var image = await comfy.WaitAsync(promptId, ct);
            ended = true;
            return image is null ? null : await comfy.ReadAsync(image, ct);
        }
        finally
        {
            await CleanUpAsync(promptId, ended, freeBefore);
        }
    }

    /// <summary>Never throws, and does not listen to the caller: the card must be free before the chat gets it back.</summary>
    private async Task CleanUpAsync(string promptId, bool ended, long freeBefore)
    {
        using var limit = new CancellationTokenSource(CleanUpLimit, time);
        if (!ended) await TryAsync("stop", () => comfy.StopAsync(promptId, limit.Token));
        await TryAsync("forget", () => comfy.ForgetAsync(promptId, limit.Token));
        await TryAsync("free", async () =>
        {
            if (!await comfy.FreeAsync(freeBefore, limit.Token)) LogStillHeld(log);
        });
        // A stopped drawing reaches the history only when it has ended, which can be after the first time.
        if (!ended) await TryAsync("forget", () => comfy.ForgetAsync(promptId, limit.Token));
    }

    private async Task TryAsync(string step, Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception e)
        {
            LogStepFailed(log, step, e.GetType().Name);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "A map was not drawn ({Error})")]
    private static partial void LogFailed(ILogger logger, string error);

    [LoggerMessage(Level = LogLevel.Warning, Message = "After a drawing the step {Step} failed ({Error})")]
    private static partial void LogStepFailed(ILogger logger, string step, string error);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The image server still holds the graphics card's memory")]
    private static partial void LogStillHeld(ILogger logger);
}
