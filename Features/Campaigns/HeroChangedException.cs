namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>A new version made from an older one was refused: someone saved the hero in between, and storing this one
/// would have dropped that change. Nothing was saved.</summary>
public sealed class HeroChangedException() : ArgumentException(Text)
{
    public const string Text = "This hero was changed a moment ago, so nothing was saved. Please try again.";
}