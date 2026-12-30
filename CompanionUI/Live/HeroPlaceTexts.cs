using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>What the pages say about who is the hero a person plays: the signs, the reasons and the refusals.</summary>
public static class HeroPlaceTexts
{
    public const string DeadSign = "Dead";
    public const string FormerSign = "Former";
    public const string FormerHeading = "Former heroes";
    public const string AddText = "+ Add hero";
    public const string ChangeText = "Change hero";
    public const string PlayAgainText = "Play again";
    public const string AllowText = "Allow";
    public const string RefuseText = "Refuse";
    public const string MarkDeadText = "Mark dead";
    public const string MarkAliveText = "Mark alive";
    public const string CreateNewText = "Create a new hero";
    public const string NeedsYesLine = "The DM has to allow your next hero.";
    public const string AfterFightLine = "You can add a new hero when the fight is over.";
    public const string DeadHeroText = "This hero is dead. The DM can mark it alive.";
    public const string WillDieText = "will be marked dead";
    public const string DeadInFightText = "A fight is running. A hero at 0 hit points is marked dead when it ends, unless it is stable.";
    public const string AliveInFightText = "A fight is running. Mark the hero alive when it is over.";
    public const string DeleteNeedsYesText = "The DM has to allow your next hero in this campaign.";
    public const string FailedText = "That couldn't be saved. Try again.";

    public static string Waiting(string name) => $"Waiting for the DM: {name}";

    public static string Refused(string name) => $"The DM did not allow {name}";

    public static string MarkQuestion(string name) =>
        $"Mark {name} dead? No fights, sessions or rests until the hero is marked alive.";

    /// <summary>The sentence for a change that did not happen; null when it did, or was asked.</summary>
    public static string? Refusal(HeroChangeResult result) => result switch
    {
        HeroChangeResult.Changed or HeroChangeResult.Asked => null,
        HeroChangeResult.InFight => "A fight is running. Try again when it is over.",
        HeroChangeResult.EditionMismatch => "That hero is made for other rules than this campaign's. Pick another one.",
        HeroChangeResult.Gone => "That hero changed meanwhile. Reload and try again.",
        _ => "You can't do that in this campaign any more. Reload the page.",
    };

    public const string RequestChangedText = "That request changed or was answered already.";

    public const string PlayerHasActiveText = "Its player has an active hero now.";

    /// <summary>What happens to a hero created for a campaign, by the place it has there.</summary>
    public static string NewHeroLine(HeroPlace place, bool runsCampaign, bool fightRuns) => place switch
    {
        HeroPlace.Free => "It joins the campaign when it is created.",
        HeroPlace.AfterFight =>
            "A fight is running there, so it is saved as a practice hero: pick it after the fight.",
        HeroPlace.Taken when fightRuns => NewHeroLine(HeroPlace.AfterFight, runsCampaign, fightRuns),
        _ when runsCampaign => "It takes the place of your active hero there when it is created.",
        _ => "The DM has to allow it before it joins.",
    };

    /// <summary>Why a campaign can't take a new hero now; null when it can.</summary>
    public static string? PlaceReason(HeroPlace place) => place switch
    {
        HeroPlace.Free => null,
        HeroPlace.Taken => "you have an active hero there",
        HeroPlace.NeedsYes => "the DM has to allow your next hero there",
        HeroPlace.AfterFight => "wait until the fight there is over",
        _ => "you can't bring a hero there",
    };
}