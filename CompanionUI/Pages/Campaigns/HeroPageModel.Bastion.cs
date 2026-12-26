using DndMcpAICsharpFun.Features.Campaigns.Rests;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

// "Rested in the Bastion" on the hero's own rests. Off at first, and it counts only while the rest can give something.
public sealed partial class HeroPageModel
{
    public bool AsksLongInBastion => LongRead?.BastionGivesLong == true;

    public bool AsksShortInBastion => Now?.Rest?.BastionGivesShort == true;

    public bool LongInBastion { get; private set; }

    public bool ShortInBastion { get; private set; }

    public void SetLongInBastion(bool value) => LongInBastion = value;

    public void SetShortInBastion(bool value) => ShortInBastion = value;

    private bool RestsThereLong => LongInBastion && AsksLongInBastion;

    private bool RestsThereShort => ShortInBastion && AsksShortInBastion;

    /// <summary>What the long rest form lists, with both ticks as they are.</summary>
    public RestGains? LongGains => (RestsThereLong ? LongRead?.LongThere : null) ?? LongRead?.LongPreview;

    public RestGains? ShortGains => (RestsThereShort ? Now?.Rest?.ShortThere : null) ?? Now?.Rest?.ShortPreview;
}