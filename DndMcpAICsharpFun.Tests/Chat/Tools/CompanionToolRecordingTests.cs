using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Downtime;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Lore;
using DndMcpAICsharpFun.Features.Npc;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Features.Rules;
using DndMcpAICsharpFun.Features.SessionPrep;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Resolution;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Chat.Tools;

/// <summary>
/// The companion set as the app builds it, from a container: only the edges (database, search, monster source,
/// class data) are the test's. Both tool test files build it here and nowhere else.
/// </summary>
internal static class CompanionSet
{
    public static ServiceProvider Services(
        IDbContextFactory<AppDbContext> db, CampaignAccess gate, IEntityRetrievalService search,
        IRagRetrievalService rag, IEncounterMonsterSource monsters)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(db);
        services.AddSingleton(gate);
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(search);
        services.AddSingleton(rag);
        services.AddSingleton(monsters);
        services.AddSingleton<IClassDataSource>(new MulticlassFixtures.FixtureClassData());

        services.AddScoped<HeroRepository>();
        services.AddScoped<CampaignRepository>();
        services.AddScoped<CharacterResolutionService>();
        services.AddScoped<EncounterAssessor>();
        services.AddScoped<EncounterGenerator>();
        services.AddScoped<EncounterDesignService>();
        services.AddScoped<LevelUpPlanner>();
        services.AddScoped<EntityOptionProvider>();
        services.AddScoped<LevelUpAdviceService>();
        services.AddScoped<BuildRecommenderService>();
        services.AddScoped<BuildCritiqueService>();
        services.AddScoped<SettingLoreService>();
        services.AddScoped<RulesAdjudicationService>();
        services.AddScoped<DowntimeService>();
        services.AddScoped<NpcGenerationService>();
        services.AddScoped<SessionPrepService>();
        services.AddCompanionTools();
        services.AddScoped<CompanionToolset>();
        return services.BuildServiceProvider(validateScopes: true);
    }
}

/// <summary>
/// The model picks a tool by its name, text, parameters and place in the list, so none of them may change by
/// accident. They are compared with a recorded file. To record again, after a change that is meant and comes with a
/// chat eval: <c>UPDATE_RECORDING=1 dotnet test ... --filter ~CompanionToolRecording</c>.
/// </summary>
public sealed class CompanionToolRecordingTests : IDisposable
{
    private const string Recording = "DndMcpAICsharpFun.Tests/Chat/Tools/Recorded/companion-tools.json";

    private static readonly DndVersion[] Editions = [DndVersion.Edition2014, DndVersion.Edition2024];

    private static readonly JsonSerializerOptions Readable = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly IEntityRetrievalService _search = Substitute.For<IEntityRetrievalService>();
    private readonly IRagRetrievalService _rag = Substitute.For<IRagRetrievalService>();
    private readonly IEncounterMonsterSource _monsters = Substitute.For<IEncounterMonsterSource>();
    private readonly ServiceProvider _services;

    // The database factory throws on use, so a set that reads anything while it is made fails here.
    public CompanionToolRecordingTests() =>
        _services = CompanionSet.Services(new NoOpDbFactory(), NoOpAccess.Gate, _search, _rag, _monsters);

    public void Dispose() => _services.Dispose();

    private sealed record Tool(string Name, string Description, JsonElement Parameters);

    private List<AIFunction> Functions(DndVersion edition, bool explicitEdition = false)
    {
        using var scope = _services.CreateScope();
        return [.. scope.ServiceProvider.GetRequiredService<CompanionToolset>()
            .CompanionTools(1, edition, explicitEdition).Cast<AIFunction>()];
    }

    private string Render(bool explicitEdition = false) => JsonSerializer.Serialize(
        Editions.ToDictionary(
            e => e.ToString(),
            e => Functions(e, explicitEdition).Select(f => new Tool(f.Name, f.Description, f.JsonSchema)).ToList()),
        Readable) + "\n";

    [Fact]
    public async Task The_tools_the_model_sees_are_as_recorded()
    {
        var now = Render();

        var path = TestPaths.RepoFile(Recording);
        if (Environment.GetEnvironmentVariable("UPDATE_RECORDING") == "1")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, now, new UTF8Encoding(false), TestContext.Current.CancellationToken);
            Assert.Skip("Recorded again; nothing was compared. Read the file's diff.");
        }

        var recorded = (await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken)).ReplaceLineEndings("\n");
        FirstDifference(recorded, now).Should().BeEmpty();
        now.Should().Be(recorded);
    }

    [Fact]
    public void An_edition_named_by_the_caller_changes_nothing_the_model_sees() =>
        Render(explicitEdition: true).Should().Be(Render());

    [Fact]
    public void No_tool_lets_the_model_name_the_user_or_the_chats_edition()
    {
        var parameters = Editions.SelectMany(e => Functions(e))
            .SelectMany(f => f.JsonSchema.GetProperty("properties").EnumerateObject()
                .Select(p => (Tool: f.Name, Parameter: p.Name.ToLowerInvariant())))
            .ToList();

        parameters.Should().NotBeEmpty();
        parameters.Where(p => p.Parameter.Contains("user") || p.Parameter.Contains("edition")
                || p.Parameter is "uid" or "ctx" or "context")
            .Should().BeEmpty();
    }

    [Fact]
    public void The_container_gives_the_same_tools_in_the_same_order_every_time()
    {
        using var scope = _services.CreateScope();
        var first = scope.ServiceProvider.GetRequiredService<CompanionToolset>();
        var again = scope.ServiceProvider.GetRequiredService<CompanionToolset>();

        var names = Names(first);

        names.Should().HaveCount(14).And.OnlyHaveUniqueItems();
        Names(again).Should().Equal(names);
        Functions(DndVersion.Edition2014).Select(f => f.Name).Should().Equal(names);   // another scope

        static List<string> Names(CompanionToolset set) =>
            [.. set.CompanionTools(1, DndVersion.Edition2014).Cast<AIFunction>().Select(f => f.Name)];
    }

    [Fact]
    public void Making_the_set_calls_no_service()
    {
        Functions(DndVersion.Edition2024).Should().HaveCount(14);

        _search.ReceivedCalls().Should().BeEmpty();
        _rag.ReceivedCalls().Should().BeEmpty();
        _monsters.ReceivedCalls().Should().BeEmpty();
    }

    /// <summary>The first tool that is not as recorded and what of it differs; empty when all are.</summary>
    private static string FirstDifference(string recorded, string now)
    {
        var before = JsonSerializer.Deserialize<Dictionary<string, List<Tool>>>(recorded)!;
        var after = JsonSerializer.Deserialize<Dictionary<string, List<Tool>>>(now)!;
        foreach (var (edition, was) in before)
        {
            var tools = after[edition];
            for (var i = 0; i < Math.Max(was.Count, tools.Count); i++)
            {
                if (i >= tools.Count) return $"{edition}: tool '{was[i].Name}' is missing";
                if (i >= was.Count) return $"{edition}: tool '{tools[i].Name}' is not in the record";
                var (old, tool) = (was[i], tools[i]);
                if (old.Name != tool.Name)
                {
                    return was.Any(t => t.Name == tool.Name)
                        ? $"{edition}: the order differs at position {i + 1}: recorded '{old.Name}', now '{tool.Name}'"
                        : $"{edition}: the name of tool {i + 1} differs: recorded '{old.Name}', now '{tool.Name}'";
                }
                if (old.Description != tool.Description)
                    return $"{edition}: the description of '{tool.Name}' differs";
                if (old.Parameters.GetRawText() != tool.Parameters.GetRawText())
                    return $"{edition}: the schema of '{tool.Name}' differs";
            }
        }
        return "";
    }
}