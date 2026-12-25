using System.Text.Json;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories;

public sealed record ExperienceLogHero(long HeroId, string Hero, int Xp);

/// <summary>What experience handed out leaves in the campaign's log.</summary>
public sealed record ExperienceLogPayload(IReadOnlyList<ExperienceLogHero> Heroes, bool FromStory = false);

/// <summary>An experience entry in words. Pure.</summary>
public static class ExperienceLog
{
    /// <summary>Null, or an exception as the other log payloads throw, when the entry can't be read.</summary>
    public static LogText? Read(string payloadJson) =>
        JsonSerializer.Deserialize<ExperienceLogPayload>(payloadJson) is { Heroes: { Count: > 0 } heroes }
            ? new LogText("Experience", string.Join(" · ", heroes.Select(h => $"{h.Hero} +{h.Xp} XP")))
            : null;
}