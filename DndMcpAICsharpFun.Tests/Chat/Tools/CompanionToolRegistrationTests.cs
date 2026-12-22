using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Chat.Tools;

public sealed class CompanionToolRegistrationTests
{
    [Fact]
    public async Task The_container_gives_the_14_tools_in_the_recorded_order()
    {
        var path = TestPaths.RepoFile("DndMcpAICsharpFun.Tests/Chat/Tools/Recorded/companion-tools.json");
        using var recorded = JsonDocument.Parse(await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken));
        var expected = recorded.RootElement.GetProperty(nameof(DndVersion.Edition2014)).EnumerateArray()
            .Select(t => t.GetProperty("Name").GetString()).ToList();
        await using var services = CompanionSet.Services(
            new NoOpDbFactory(), NoOpAccess.Gate, Substitute.For<IEntityRetrievalService>(),
            Substitute.For<IRagRetrievalService>(), Substitute.For<IEncounterMonsterSource>());
        using var scope = services.CreateScope();

        var context = new CompanionToolContext(1, DndVersion.Edition2014, ExplicitEdition: false);
        var names = scope.ServiceProvider.GetServices<ICompanionTool>().Select(t => t.Create(context).Name);

        expected.Should().HaveCount(14);
        names.Should().Equal(expected);
    }
}
