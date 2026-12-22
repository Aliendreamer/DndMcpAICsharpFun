using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

/// <summary>
/// Who a tool works for and in which edition. <see cref="ExplicitEdition"/>: the caller (MCP) named the edition itself.
/// Never a tool parameter: the model must not be able to name another user.
/// </summary>
public sealed record CompanionToolContext(long UserId, DndVersion Edition, bool ExplicitEdition);
