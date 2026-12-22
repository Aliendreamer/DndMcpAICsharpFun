using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

/// <summary>One companion tool: makes the function the model is offered, bound to a caller.</summary>
public interface ICompanionTool
{
    AIFunction Create(CompanionToolContext ctx);
}
