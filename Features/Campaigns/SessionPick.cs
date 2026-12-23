namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>
/// The session a saved text goes into (null = none), stored together with the text. Passing no pick leaves the session to
/// the database: the open one on adding, unchanged on editing.
/// </summary>
public sealed record SessionPick(long? SessionId);
