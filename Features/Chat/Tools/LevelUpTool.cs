using DndMcpAICsharpFun.Features.CharacterAdvice;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class LevelUpTool(LevelUpAdviceService levelUpService) : ICompanionTool
{
    public const string Name = "plan_level_up";

    public const string Description = "Plan the next level-up for a hero snapshot the signed-in user owns. " +
        "Omit heroSnapshotId unless the user's own saved hero id is known; for a level/class the " +
        "user just told you, pass className and currentLevel (1-19). Returns, " +
        "for each way to advance (each existing class, plus legal new-class dips when considerDip " +
        "is true), the rule-grounded delta (HP, proficiency bonus, spell-slot change, features " +
        "gained) and the real cited options for each open choice (ability-score-or-feat, subclass, " +
        "new spells). RECOMMEND a specific pick with reasons that reference the character's own " +
        "sheet, but ONLY from the options returned here — never invent a feat, subclass, or spell. " +
        "targetClass (optional) limits advice to one class.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        async (long? heroSnapshotId = null, string? className = null, int? currentLevel = null,
            string? subclass = null, string? targetClass = null, bool? considerDip = null,
            CancellationToken toolCt = default) =>
            await InvokeAsync(
                ctx, heroSnapshotId, className, currentLevel, subclass, targetClass, considerDip, toolCt),
        name: Name,
        description: Description);

    /// <summary>The plan, or a sentence that tells the model what is missing.</summary>
    public async Task<object> InvokeAsync(
        CompanionToolContext ctx, long? heroSnapshotId, string? className, int? currentLevel, string? subclass,
        string? targetClass, bool? considerDip, CancellationToken ct)
    {
        string? notFoundNote = null;
        // Without a hero, the class the model names as targetClass IS the class being levelled
        // (the 8B model sends "level 2 rogue" as targetClass instead of className).
        if (string.IsNullOrWhiteSpace(className) && !string.IsNullOrWhiteSpace(targetClass))
            className = targetClass;
        if (heroSnapshotId is { } hid)
        {
            try
            {
                return await levelUpService.PlanForUserAsync(
                    hid, ctx.UserId, targetClass, considerDip ?? false, ct);
            }
            catch (UnauthorizedAccessException)
            {
                // Not found or not owned (the model often invents an id). Nothing of that hero was read;
                // fall back to the class/level plan, announced, or guide the model to supply them.
                if (string.IsNullOrWhiteSpace(className) || currentLevel is null)
                    return $"No saved hero with id {hid}. Call plan_level_up again with className and currentLevel (and subclass if known), without heroSnapshotId.";
                notFoundNote = $"Hero snapshot {hid} was not found among your heroes, so this plan uses only the class and level.";
            }
        }

        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(className)) missing.Add("className");
        if (currentLevel is null) missing.Add("currentLevel");
        if (missing.Count > 0)
            return $"plan_level_up needs a heroSnapshotId, or both className and currentLevel. Missing: {string.Join(", ", missing)}.";
        if (currentLevel is < 1 or > 19)
            return "currentLevel must be between 1 and 19.";
        return await levelUpService.PlanForClassAsync(
            className!, currentLevel!.Value, subclass, ctx.Edition, targetClass, considerDip ?? false, ct,
            notFoundNote);
    }
}
