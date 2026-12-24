using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Admin;

namespace DndMcpAICsharpFun.Tests.Admin;

public class CanonicalSidecarFilesTests
{
    [Fact]
    public void Sidecar_files_are_recognised()
    {
        using var _ = new AssertionScope();
        foreach (var path in new[]
        {
            "phb14.errors.json",
            "phb14.warnings.json",
            "phb14.declined.json",          // the regression: declined.json must be excluded
            "phb14.progress.json",
            "phb14.progress.errors.json",
            "/books/canonical/mm.declined.json",
        })
            CanonicalSidecarFiles.IsSidecar(path).Should().BeTrue("{0}", path);
    }

    [Theory]
    [InlineData("phb14.json")]
    [InlineData("/books/canonical/mm.json")]
    [InlineData("system-reference-document.json")]
    public void Canonical_entity_files_are_not_sidecars(string path) =>
        CanonicalSidecarFiles.IsSidecar(path).Should().BeFalse();
}