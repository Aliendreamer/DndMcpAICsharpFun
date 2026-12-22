using DndMcpAICsharpFun.Features.Downtime;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class DowntimeTool(DowntimeService downtimeService) : ICompanionTool
{
    public const string Name = "plan_downtime";

    public const string Description = "Plan a D&D DOWNTIME activity (crafting an item, training, carousing, running a " +
        "business, scribing a spell scroll, research, etc.). Pass the activity as free text (e.g. " +
        "'craft plate armor', 'run a tavern for a month'). Returns cited rule passages retrieved ONLY " +
        "from the downtime rulebooks (Xanathar's + DMG). Compose a downtime plan STRICTLY from the " +
        "returned passages — the activity's TIME cost, GOLD cost, and outcome — and CITE each (source " +
        "book + section); if no passages are returned, say the rules don't detail this activity — never " +
        "invent times or costs. Not tied to any campaign or character.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        (string activity, CancellationToken toolCt = default) => InvokeAsync(ctx, activity, toolCt),
        name: Name,
        description: Description);

    // Planned from both editions' books, whatever the context's edition.
    public Task<DowntimePlanResult> InvokeAsync(CompanionToolContext ctx, string activity, CancellationToken ct) =>
        downtimeService.PlanAsync(activity, null, ct);
}
