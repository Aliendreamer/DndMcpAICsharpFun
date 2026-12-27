namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// Which admin action fits which game. The Books tab, its service, the routes and the queue worker all ask here, so what
/// is not offered is not accepted either.
/// </summary>
public static class BookActions
{
    private static readonly IReadOnlySet<BookAction> Dnd = new HashSet<BookAction>(Enum.GetValues<BookAction>());

    // ExtractEntities is shown as "Read the book" for a Cosmere book: it writes the reading, never entities.
    // ReembedEntities is "Put into the search": its entries go to the Cosmere search, never to the D&D one.
    private static readonly IReadOnlySet<BookAction> Cosmere = new HashSet<BookAction>
    {
        BookAction.ExtractEntities,
        BookAction.ReembedEntities,
        BookAction.RenderPages,
        BookAction.Delete,
    };

    public static IReadOnlySet<BookAction> For(GameSystem game) => game switch
    {
        GameSystem.Dnd => Dnd,
        GameSystem.Cosmere => Cosmere,
        _ => throw new ArgumentOutOfRangeException(nameof(game), game, "Unknown game."),
    };

    /// <summary>Whether books of the game are compared with 5etools (coverage and entity recall).</summary>
    public static bool ComparesWithFivetools(GameSystem game) => game switch
    {
        GameSystem.Dnd => true,
        GameSystem.Cosmere => false,
        _ => throw new ArgumentOutOfRangeException(nameof(game), game, "Unknown game."),
    };

    public static string Refusal(GameSystem game) => $"A {game.Title()} book can't do this.";
}