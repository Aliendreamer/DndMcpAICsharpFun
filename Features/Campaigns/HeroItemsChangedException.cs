namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>An edit of the equipment was refused: items were given or taken since the editor opened, and saving the edited
/// list would undo that. Nothing was saved.</summary>
public sealed class HeroItemsChangedException() : ArgumentException(Text)
{
    public const string Text =
        "Items were given or taken while you were editing. Reload the hero to see them, then change the items again.";
}