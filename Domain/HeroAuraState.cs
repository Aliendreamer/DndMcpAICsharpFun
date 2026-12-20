namespace DndMcpAICsharpFun.Domain;

/// <summary>A hero's aura state on the Game table: standing in a paladin's Aura of Protection, and (for a paladin) the aura
/// switched on. A hero without a row has the defaults (not in an aura, aura on).</summary>
public sealed class HeroAuraState
{
    public long HeroId { get; set; }
    public long CampaignId { get; set; }
    public bool InAura { get; set; }
    public bool AuraOn { get; set; } = true;
}
