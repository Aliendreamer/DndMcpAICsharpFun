using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>
/// "Copy to campaign" on the page of an own hero: which campaign, which saved version and what name. Made anew each time
/// it is opened.
/// </summary>
public sealed class HeroCopyForm(ICampaignDetailSource source, long userId)
{
    public const int NameMax = HeroJson.MaxNameLength;
    public const string FailureNotice = "The hero couldn't be copied. Try again.";
    public const string ListFailedText = "Your campaigns couldn't be read. Close this and try again.";
    public const string FreshText = "The copy starts fresh: full HP, all slots and Hit Dice, no exhaustion. This hero stays as it is.";

    /// <summary>Null while they are being read.</summary>
    public IReadOnlyList<CampaignSummary>? Targets { get; private set; }

    public long CampaignId { get; set; }
    public long SnapshotId { get; set; }
    public string Name { get; set; } = "";

    public bool Ready =>
        CampaignId != 0 && SnapshotId != 0 && !string.IsNullOrWhiteSpace(Name) && Reason(CampaignId) is null;

    private HeroTargets _places = HeroTargets.None;

    /// <summary>Why the campaign can't be picked; null when it can.</summary>
    public string? Reason(long campaignId) => _places.Reason(campaignId);

    /// <summary>The user's campaigns of the hero's edition they may bring a hero into, without the one it is in.</summary>
    public async Task LoadAsync(DndVersion edition, long? inCampaign, CancellationToken ct)
    {
        var candidates = (await source.MovableTargetsAsync(userId, edition, ct)).Where(c => c.Id != inCampaign);
        _places = await HeroTargets.ReadAsync(source.PlaceAsync, [.. candidates], ct);
        Targets = _places.Campaigns;
    }

    public Task<HeroCopyResult> CopyAsync(CancellationToken ct) =>
        source.CopyHeroInAsync(SnapshotId, CampaignId, Name, userId, ct);

    public static string Message(HeroCopyRefusal refusal) => refusal switch
    {
        HeroCopyRefusal.BadName => $"The name must be 1 to {HeroJson.MaxNameLength} characters.",
        HeroCopyRefusal.EditionMismatch => "That campaign is for a different edition.",
        HeroCopyRefusal.Frozen => "That campaign is archived.",
        HeroCopyRefusal.Unreadable => "That version can't be read. Pick another one.",
        HeroCopyRefusal.PlaceTaken => "You can't add a hero there now: you have one, or the DM has to allow the next one.",
        _ => "The hero or campaign could not be found.",
    };

    /// <summary>A saved version in the list: "Level 5 · After the crypt · 2026-12-20".</summary>
    public static string VersionText(HeroSnapshotMeta version)
    {
        var day = version.CreatedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return string.IsNullOrWhiteSpace(version.SessionLabel)
            ? $"Level {version.Level} · {day}"
            : $"Level {version.Level} · {version.SessionLabel} · {day}";
    }
}