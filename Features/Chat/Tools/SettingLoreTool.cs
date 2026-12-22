using DndMcpAICsharpFun.Features.Lore;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class SettingLoreTool(SettingLoreService settingLoreService) : ICompanionTool
{
    public const string Name = "ask_setting_lore";

    public const string Description = "Answer a lore/worldbuilding question about a SETTING (e.g. Eberron, Ravenloft) " +
        "from its source books. Pass the question, and the setting name if the question names " +
        "one. Pass campaignId ONLY when the user gave you the id of a campaign they run or play in — never " +
        "make one up. Returns cited passages. Compose your answer STRICTLY from the returned " +
        "passages and CITE each (source book + section); if no passages are returned, say the " +
        "sources don't cover it — never invent world lore.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        async (string question, string? setting = null, long? campaignId = null,
            CancellationToken toolCt = default) =>
            await InvokeAsync(ctx, question, setting, campaignId, toolCt),
        name: Name,
        description: Description);

    public async Task<SettingLoreResult> InvokeAsync(
        CompanionToolContext ctx, string question, string? setting, long? campaignId, CancellationToken ct)
    {
        if (campaignId is not { } id)
            return await settingLoreService.AskAsync(setting, question, ct);
        try
        {
            return await settingLoreService.AskForUserAsync(ctx.UserId, id, question, version: null, ct);
        }
        catch (UnauthorizedAccessException)
        {
            // Not the caller's campaign (the model often makes an id up): answer from the books
            // alone. Nothing of any campaign is read.
            return await settingLoreService.AskAsync(setting, question, ct);
        }
    }
}
