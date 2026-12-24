using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.TestDoubles;

/// <summary>The book list of use counts as a test gives it, the same for both editions.</summary>
public sealed class FixedFeatureUses(params FeatureUse[] uses) : IFeatureUseSource
{
    public Task<IReadOnlyList<FeatureUse>> ListAsync(DndVersion edition, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<FeatureUse>>(uses);
}
