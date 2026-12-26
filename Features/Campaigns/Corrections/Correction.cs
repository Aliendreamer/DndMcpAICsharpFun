namespace DndMcpAICsharpFun.Features.Campaigns.Corrections;

/// <summary>How a correction ended. <c>app_correct_hero</c> answers with these names too.</summary>
public enum CorrectionResult
{
    Changed, NothingChanged, NotAllowed, InSession, InFight, Stale, Gone, Dead, Unreadable, BadHp,
}

/// <summary>The hit points the DM was shown and what the fields hold now; a field left alone is equal.</summary>
public sealed record HpCorrection(int SeenHp, int SeenTempHp, int Hp, int TempHp);

public static class CorrectionMessages
{
    /// <summary>What the page says; null when the correction was saved.</summary>
    public static string? Of(CorrectionResult result) => result switch
    {
        CorrectionResult.Changed => null,
        CorrectionResult.NothingChanged => "Nothing changed, so nothing was saved.",
        CorrectionResult.InSession => "A session is open, so nothing was saved. End it first.",
        CorrectionResult.InFight => "A fight is running, so nothing was saved. Try again when it is over.",
        CorrectionResult.Stale => "The hero changed meanwhile, so nothing was saved.",
        CorrectionResult.Gone => "This hero is not in the campaign any more.",
        CorrectionResult.Dead => "A dead hero's hit points can't be corrected. Use Mark alive.",
        CorrectionResult.Unreadable => UnreadableSheetException.Text,
        CorrectionResult.BadHp => "Hit points can't be below 0 or over the hero's maximum.",
        _ => "You can't correct this hero.",
    };
}
