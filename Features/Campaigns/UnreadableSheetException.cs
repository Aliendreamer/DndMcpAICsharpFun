namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>The hero's newest saved sheet can't be read, so nothing may be worked out from it or saved over it.</summary>
public sealed class UnreadableSheetException() : ArgumentException(Text)
{
    public const string Text =
        "This hero's newest saved sheet can't be read, so it can't be changed. Whoever may edit the hero can repair it on the hero's page.";
}