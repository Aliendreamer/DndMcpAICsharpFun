using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;

/// <summary>What the dice of a Cosmere table say when they refuse.</summary>
public static class CosmereDiceText
{
    /// <summary>Null when it was done.</summary>
    public static string? Of(TestRefusal refusal) => refusal switch
    {
        TestRefusal.None => null,
        TestRefusal.NotAllowed => "You can't do that at this table.",
        TestRefusal.NotYourHero => "That isn't your active hero in this campaign.",
        TestRefusal.Invalid => "That can't be rolled. Look at what is picked.",
        TestRefusal.LookOnly => LookOnlyException.Text,
        TestRefusal.NoBook => CosmereHeroes.NoBook,
        TestRefusal.Gone => "That is done already, or the roll isn't there any more.",
        _ => throw new ArgumentOutOfRangeException(nameof(refusal), refusal, null),
    };
}