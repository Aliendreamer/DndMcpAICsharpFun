using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

public enum ReviewOutcome { Show, HeroChanged, Failed }

/// <summary>What the hero page shows. Delete, move and build link/unlink have owner-only server paths, so only the hero's
/// owner sees them.</summary>
public static class HeroPageRules
{
    public const string ReviewHeroChangedText = "The hero changed while the review ran, so its result was dropped. Review again.";

    /// <summary>What a repair did; null: someone else had repaired the hero already.</summary>
    public static string RepairText(SheetRepair? repair) => repair switch
    {
        null => "This hero is already repaired.",
        { From: { } day } => $"Repaired: the hero is back to its version of {day:yyyy-MM-dd} (level {repair.Level}).",
        _ => "No older version could be read, so the hero has an empty sheet now. Press Edit to fill it in.",
    };

    /// <summary>A change by someone else (a rename, a move, the edition) is taken into the page only when nothing is open.</summary>
    public static bool TakesOutsideChange(bool editing, bool planning, bool saving) => !editing && !planning && !saving;

    /// <summary>What a finished build review does: show, say it was dropped because the hero changed, or say it failed.</summary>
    public static ReviewOutcome ReviewOutcomeFor(long? startedFor, long? current, bool failed) =>
        startedFor != current ? ReviewOutcome.HeroChanged : failed ? ReviewOutcome.Failed : ReviewOutcome.Show;

    /// <summary>The spells the loadouts panel offers: always the latest sheet's, also while an old snapshot is viewed.</summary>
    public static IReadOnlyList<string> LoadoutKnownSpells(CharacterSheet? latest) => latest?.SpellsKnown ?? [];

    /// <summary>Loadouts are written only by the owner and only against the latest sheet, never while an old snapshot is shown.</summary>
    public static bool CanWriteLoadouts(bool ownerButtons, bool viewingOldSnapshot) => ownerButtons && !viewingOldSnapshot;

    public static bool ShowOwnerOnlyButtons(long heroUserId, long viewerId, bool canEdit) =>
        canEdit && heroUserId == viewerId;

    /// <summary>May the viewer edit this hero of a campaign with the normal editor? By the permission matrix: their own;
    /// false when the campaign is archived or the viewer sees nothing.</summary>
    public static bool CanEditHero(DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo? access, long heroUserId, long viewerId)
    {
        if (access is null) return false;
        var owner = heroUserId == viewerId
            ? DndMcpAICsharpFun.Features.Campaigns.Access.RowOwner.Self
            : heroUserId == access.OwnerUserId
                ? DndMcpAICsharpFun.Features.Campaigns.Access.RowOwner.CampaignOwner
                : DndMcpAICsharpFun.Features.Campaigns.Access.RowOwner.OtherMember;
        return access.CanEdit(DndMcpAICsharpFun.Features.Campaigns.Access.CampaignTable.Heroes, owner);
    }
}