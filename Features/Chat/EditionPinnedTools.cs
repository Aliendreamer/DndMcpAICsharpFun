using DndMcpAICsharpFun.Domain;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Wraps the three search tools so every call carries the chat's edition, whatever the model passed: the chat
/// decides the edition, not the model.
/// </summary>
public static class EditionPinnedTools
{
    private static readonly HashSet<string> Pinned = new(StringComparer.Ordinal) { "search_entities", "search_lore", "search_dnd" };

    public static IReadOnlyList<AITool> Pin(IReadOnlyList<AITool> tools, DndVersion edition) =>
        [.. tools.Select(t => t is AIFunction f && Pinned.Contains(f.Name) ? new PinnedFunction(f, ChatEdition.Year(edition)) : t)];

    private sealed class PinnedFunction(AIFunction inner, string year) : DelegatingAIFunction(inner)
    {
        protected override ValueTask<object?> InvokeCoreAsync(AIFunctionArguments arguments, CancellationToken cancellationToken)
        {
            var copy = new AIFunctionArguments(arguments) { Services = arguments.Services, Context = arguments.Context };
            copy["edition"] = year;
            return base.InvokeCoreAsync(copy, cancellationToken);
        }
    }
}
