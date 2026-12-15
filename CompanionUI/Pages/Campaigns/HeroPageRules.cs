namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>What the hero page shows. Delete, move and build link/unlink have owner-only server paths, so only the hero's
/// owner sees them; a Co-DM editing the Owner's hero keeps edit and level-up only.</summary>
public static class HeroPageRules
{
    public static bool ShowOwnerOnlyButtons(long heroUserId, long viewerId, bool canEdit) =>
        canEdit && heroUserId == viewerId;
}