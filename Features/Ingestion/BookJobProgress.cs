namespace DndMcpAICsharpFun.Features.Ingestion;

/// <summary>Progress of a long book job: pages (or steps) done of total; <c>Total</c> is 0 while unknown.</summary>
public sealed record BookJobProgress(int Done, int Total, string? Note);
