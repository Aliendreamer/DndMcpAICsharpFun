namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>The hero is a fighter in a running fight, so nothing about it is changed from outside the fight. Nothing was
/// saved.</summary>
public sealed class HeroInFightException() : ArgumentException(Text)
{
    public const string Text = "This hero is in a fight, so nothing was saved. It can be changed when the fight is over.";

    /// <summary>The constraint the database's guard names.</summary>
    internal const string Constraint = "Hero_in_fight";
}