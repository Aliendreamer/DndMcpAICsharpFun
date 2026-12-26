using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Days;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.Stash;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>A log entry's words: its title (the label, or a fight's name; may be empty) and what happened.</summary>
public sealed record LogText(string Title, string Detail)
{
    /// <summary>An ended fight's rounds, as everyone who reads the log may read them; null without any.</summary>
    public IReadOnlyList<CombatRoundLog>? Rounds { get; init; }

    /// <summary>The one line the log shows.</summary>
    public string Line => string.IsNullOrWhiteSpace(Title) ? Detail : $"{Title} · {Detail}";
}

/// <summary>The words of the campaign's log, shared by the log and the session journal.</summary>
public static class CampaignLogTexts
{
    /// <summary>"1 round", "2 rounds".</summary>
    public static string Counted(int n, string word) => n == 1 ? $"1 {word}" : $"{n} {word}s";

    public const string DayTitle = "The day";

    /// <summary>Null for a malformed or partial entry: it is left out rather than allowed to break the page.</summary>
    /// <param name="movers">Who a move of the day can name; without the mover's name it names nobody.</param>
    public static LogText? Read(CampaignLogEntry e, IReadOnlyDictionary<long, string>? movers = null)
    {
        try
        {
            if (e.Kind == CampaignLogKind.Day)
            {
                var move = JsonSerializer.Deserialize<DayLogPayload>(e.PayloadJson);
                if (move is null) return null;
                return new LogText(DayTitle, movers?.GetValueOrDefault(e.UserId) is { } mover
                    ? $"{mover} moved it from {move.From} to {move.To}"
                    : $"Moved from {move.From} to {move.To}");
            }

            if (e.Kind == CampaignLogKind.Roll)
            {
                var payload = JsonSerializer.Deserialize<RollLogPayload>(e.PayloadJson);
                if (payload is null) return null;
                // A roll typed into a story was made for a hero, and the entry is the DM's: say whose it is.
                if (payload is { FromStory: true, Roller: { } roller })
                    return new LogText(e.Label ?? "", $"{roller}'s roll of {payload.Total}");
                // The breakdown already ends with the total.
                var roll = string.IsNullOrWhiteSpace(payload.Breakdown) ? payload.Total.ToString() : payload.Breakdown;
                return new LogText(e.Label ?? "", roll);
            }

            if (e.Kind == CampaignLogKind.Combat)
            {
                var payload = JsonSerializer.Deserialize<CombatLogPayload>(e.PayloadJson);
                if (payload is null) return null;
                var count = payload.Combatants?.Count ?? 0;
                return new LogText(
                    payload.CombatName ?? "", $"{Counted(payload.Rounds, "round")} · {Counted(count, "combatant")}")
                {
                    Rounds = payload.RoundLog?.Where(r => r?.Lines is not null).ToList(),
                };
            }

            if (e.Kind == CampaignLogKind.Rest)
            {
                var payload = RestLog.Read(e.PayloadJson);
                if (payload?.Heroes is null) return null;
                return new LogText(RestLog.Title(payload.Kind), RestLog.Detail(payload.Heroes));
            }

            if (e.Kind == CampaignLogKind.Gift) return MagicItemGifts.Read(e.PayloadJson);

            if (e.Kind == CampaignLogKind.Reward) return RewardLog.Read(e.PayloadJson);

            if (e.Kind == CampaignLogKind.HandOver) return HandOverLog.Read(e.PayloadJson);

            if (e.Kind == CampaignLogKind.Experience) return ExperienceLog.Read(e.PayloadJson);

            if (e.Kind == CampaignLogKind.Stash) return StashLog.Read(e.PayloadJson);

            var encounter = JsonSerializer.Deserialize<EncounterLogPayload>(e.PayloadJson);
            if (encounter is null || encounter.Monsters is null) return null;
            var names = string.Join(", ", encounter.Monsters.Select(m => m?.Name ?? "?"));
            return new LogText(e.Label ?? "", $"{encounter.Difficulty} · {names}");
        }
        catch (Exception)
        {
            // Bad JSON, an unexpected shape or a null field.
            return null;
        }
    }
}