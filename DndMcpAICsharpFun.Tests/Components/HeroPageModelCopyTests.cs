using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>"Copy to campaign" on the hero page, over a fake source.</summary>
public sealed class HeroPageModelCopyTests
{
    private const long Target = 9, CopyId = 77;

    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly HeroPageStep Stay = new HeroPageStep.Stay();

    private static readonly HeroSnapshotMeta[] Versions =
    [
        new(11, HeroId, 1, "", 3, new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc)),
        new(12, HeroId, 2, "After the crypt", 5, new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc)),
    ];

    private readonly FakeHeroPageSource _source = new();
    private readonly ListLogger _log = new();

    private void Lists(params long[] campaigns) =>
        _source.Campaigns.MovableTargetsAsync(Arg.Any<long>(), DndVersion.Edition2014, Arg.Any<CancellationToken>())
            .Returns([.. campaigns.Select(id => new CampaignSummary(id, Owner, $"World {id}", "", DateTime.UnixEpoch, 0))]);

    private void Answers(Task<HeroCopyResult> answer) =>
        _source.Campaigns.CopyHeroInAsync(default, default, default!, default, Ct).ReturnsForAnyArgs(answer);

    private async Task<HeroPageModel> OpenedAsync(long reader = Owner, CampaignAccessInfo? access = null)
    {
        var rights = access ?? AccessFor(reader);
        _source.Access = rights;
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, rights) with { Snapshots = Versions });
        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Owner, rights) with { Snapshots = Versions });
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), reader, _log);
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    private async Task<HeroPageModel> FormOpenAsync()
    {
        Lists(CampaignId, Target);
        var model = await OpenedAsync();
        await model.StartCopyAsync();
        return model;
    }

    [Fact]
    public async Task The_form_opens_with_the_newest_version_the_name_and_the_other_campaigns()
    {
        var model = await FormOpenAsync();

        var form = model.CopyForm!;
        (form.SnapshotId, form.Name, form.CampaignId, form.Ready).Should().Be((12L, $"Hero {HeroId}", 0L, false));
        form.Targets!.Select(c => c.Id).Should().Equal(Target);
        model.CopyError.Should().BeNull();
    }

    [Fact]
    public async Task A_copy_leads_to_the_new_hero()
    {
        var model = await FormOpenAsync();
        Answers(Task.FromResult(new HeroCopyResult(CopyId, HeroCopyRefusal.None)));
        model.CopyForm!.CampaignId = Target;
        model.CopyForm.SnapshotId = 11;
        model.CopyForm.Name = "Young";

        var step = await model.CopyAsync();

        step.Should().Be(new HeroPageStep.GoTo($"/campaigns/{Target}/heroes/{CopyId}", ForceLoad: true));
        await _source.Campaigns.Received(1).CopyHeroInAsync(11, Target, "Young", Owner, Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(0L, "Mira")]
    [InlineData(Target, "  ")]
    public async Task Without_a_campaign_or_a_name_nothing_is_copied(long campaign, string name)
    {
        var model = await FormOpenAsync();
        model.CopyForm!.CampaignId = campaign;
        model.CopyForm.Name = name;

        (await model.CopyAsync()).Should().Be(Stay);

        await _source.Campaigns.DidNotReceiveWithAnyArgs().CopyHeroInAsync(default, default, default!, default, Ct);
    }

    [Fact]
    public async Task A_refused_copy_stays_open_and_says_why()
    {
        var model = await FormOpenAsync();
        Answers(Task.FromResult(new HeroCopyResult(null, HeroCopyRefusal.Frozen)));
        model.CopyForm!.CampaignId = Target;

        (await model.CopyAsync()).Should().Be(Stay);

        model.CopyForm.Should().NotBeNull();
        model.CopyError.Should().Be("That campaign is archived.");
    }

    [Fact]
    public async Task A_failed_copy_and_a_failed_list_are_logged_and_told()
    {
        var model = await FormOpenAsync();
        _source.Campaigns.CopyHeroInAsync(default, default, default!, default, Ct)
            .ThrowsAsyncForAnyArgs(new InvalidOperationException("down"));
        model.CopyForm!.CampaignId = Target;

        await model.CopyAsync();
        model.CopyError.Should().Be(HeroCopyForm.FailureNotice);

        model.CancelCopy();
        _source.Campaigns.MovableTargetsAsync(default, default, Ct).ThrowsAsyncForAnyArgs(new InvalidOperationException("down"));
        await model.StartCopyAsync();
        model.CopyError.Should().Be(HeroCopyForm.ListFailedText);
        _log.Entries.Should().HaveCount(2);
    }

    [Fact]
    public async Task A_second_press_while_it_copies_does_nothing()
    {
        var model = await FormOpenAsync();
        var held = new TaskCompletionSource<HeroCopyResult>();
        Answers(held.Task);
        model.CopyForm!.CampaignId = Target;

        var first = model.CopyAsync();
        var second = model.CopyAsync();
        model.CancelCopy();

        second.IsCompleted.Should().BeTrue();
        model.CopyForm.Should().NotBeNull();
        held.SetResult(new HeroCopyResult(CopyId, HeroCopyRefusal.None));
        await first;
        await _source.Campaigns.ReceivedWithAnyArgs(1).CopyHeroInAsync(default, default, default!, default, Ct);
    }

    [Fact]
    public async Task A_copy_that_ends_after_another_hero_was_opened_leads_nowhere()
    {
        var model = await FormOpenAsync();
        var held = new TaskCompletionSource<HeroCopyResult>();
        Answers(held.Task);
        model.CopyForm!.CampaignId = Target;
        var copying = model.CopyAsync();

        await model.OpenAsync(OtherHeroId, Ct);
        held.SetResult(new HeroCopyResult(CopyId, HeroCopyRefusal.None));

        (await copying).Should().Be(Stay);
        model.CopyForm.Should().BeNull();
    }

    [Fact]
    public async Task Only_the_heros_owner_may_copy_also_from_an_archived_campaign()
    {
        (await OpenedAsync(CoDm)).CanCopy.Should().BeFalse();
        var archived = await OpenedAsync(Owner, AccessFor(Owner, archived: true));

        archived.CanEdit.Should().BeFalse();
        archived.CanCopy.Should().BeTrue();
    }

    [Fact]
    public void A_version_is_named_by_level_label_and_day()
    {
        HeroCopyForm.VersionText(Versions[1]).Should().Be("Level 5 · After the crypt · 2026-12-20");
        HeroCopyForm.VersionText(Versions[0]).Should().Be("Level 3 · 2026-12-01");
    }
}
