using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Writes;

/// <summary>For a write that has no answer of its own to a broken foreign key or uniqueness rule: it fails.</summary>
public static class WriteRejected
{
    public static DbUpdateException By(string? constraint) =>
        new($"The database rejected the write (constraint {constraint ?? "unknown"}).");
}
