using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The level-up planner and its step panel.</summary>
[Collection("postgres")]
public sealed class LevelComponentTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private const long Owner = 1;

    private readonly BunitContext _ctx = new();
    private readonly MulticlassEngineTests.FakeClassData _data = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task A_restarted_planner_reads_the_class_choices_of_a_taken_level_again()
    {
        using var _ = pg.Session.RunAsUser(Owner);
        var heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var engine = new LevelUpEngine(_data, new LevelUpPlanner());
        var start = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 13, 14, 10, 10, 10),
            Origin = new HeroOrigin { Species = "Human", Background = "Soldier" },
        };
        var one = (await engine.ApplyStepAsync(start,
            new LevelStep { Class = "Fighter", Choices = new() { ["skills"] = "Athletics,Perception", ["fightingStyle"] = "Defense" } },
            DndVersion.Edition2014, Ct)).Sheet;
        var plan = await engine.PlanStepAsync(one, "Fighter", DndVersion.Edition2014, Ct);
        var step = new LevelStep { Class = "Fighter" };
        foreach (var c in plan.Choices) step.Choices[c.Key] = "x";
        var two = (await engine.ApplyStepAsync(one, step, DndVersion.Edition2014, Ct)).Sheet;
        var id = await heroes.CreatePracticeAsync(Owner, "Restart", DndVersion.Edition2014, two, "Level 2");
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HeroLevelUpService(engine, _data, heroes));
        _ctx.Services.AddSingleton(new BuildFollowService(heroes, new PopularBuildRepository(new TestDb(pg))));
        var cut = _ctx.Render<LevelUpWizard>(p => p
            .Add(c => c.HeroId, id).Add(c => c.UserId, Owner).Add(c => c.Sheet, two).Add(c => c.Edition, DndVersion.Edition2014));
        AngleSharp.Dom.IElement Sorcerer() => cut.Find("select[aria-label='Change the class of level 2'] option[value=Sorcerer]");
        void Focus() => cut.Find("select[aria-label='Change the class of level 2']").Focus();

        cut.WaitForAssertion(Focus, TimeSpan.FromSeconds(10));
        cut.WaitForAssertion(() => Sorcerer().TextContent.Should().Contain("Charisma"), TimeSpan.FromSeconds(10));

        // the hero changed elsewhere: Charisma is high enough now
        two.BaseScores = new AbilityScores(15, 13, 14, 10, 10, 16);
        two.Charisma = 17;
        await heroes.SaveSnapshotAsync(Owner, id, 1, "Raised", two);
        await cut.InvokeAsync(() => cut.Instance.RestartAsync(two));
        cut.WaitForAssertion(Focus, TimeSpan.FromSeconds(10));

        cut.WaitForAssertion(() => Sorcerer().TextContent.Trim().Should().Be("Sorcerer"), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void Every_level_choice_field_has_a_name()
    {
        CitedOption[] feats = [new("alert", "Alert", "PHB"), new("lucky", "Lucky", "PHB")];
        var plan = new StepPlan(4, "Fighter", 4, 6, [],
        [
            new StepChoice(ChoiceKeys.Asi, OpenChoiceKind.ClassSpecific, "Ability score improvement", 1, feats, false),
            new StepChoice("epicBoon", OpenChoiceKind.ClassSpecific, "Epic boon", 1, feats, false),
            new StepChoice("style", OpenChoiceKind.ClassSpecific, "Fighting style", 1, feats, false),
            new StepChoice("typed", OpenChoiceKind.ClassSpecific, "Subclass", 1, [], true),
        ], [], HitDie: 10);

        var cut = _ctx.Render<LevelStepPanel>(p => p
            .Add(c => c.Plan, plan)
            .Add(c => c.Answers, new Dictionary<string, string> { [ChoiceKeys.Asi] = "STR+1,DEX+1" }));

        cut.FindAll("input, select").Should().NotBeEmpty()
            .And.OnlyContain(f => f.HasAttribute("aria-label") || f.Closest("label") != null);
    }
}