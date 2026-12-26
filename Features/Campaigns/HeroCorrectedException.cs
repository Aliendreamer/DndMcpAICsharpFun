namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>An editor's save over a version the DM corrected after the editor was opened: the History would then say
/// something that is no longer true.</summary>
public sealed class HeroCorrectedException() : ArgumentException(Text)
{
    public const string Text =
        "The DM corrected this hero meanwhile, so nothing was saved. Note your changes, press Cancel and edit the new version.";
}
