using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Admin.Review;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class EntityReviewServiceTests : IDisposable
{
    private const string Slug = "t14-book";
    private const string Goblin = "t14-book.monster.goblin";
    private const string Orc = "t14-book.monster.orc";
    private static readonly DateTimeOffset At = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly string _dir = Path.Combine(Path.GetTempPath(), "review-" + Guid.NewGuid().ToString("N"));
    private IIngestionTracker _tracker = null!;
    private IEntityIngestionOrchestrator _ingestion = Substitute.For<IEntityIngestionOrchestrator>();
    private readonly IBookExtractorClient _client = Substitute.For<IBookExtractorClient>();
    private readonly CanonicalJsonLoader _loader = new();
    private readonly CanonicalJsonWriter _writer = new();

    public EntityReviewServiceTests()
    {
        Directory.CreateDirectory(_dir);
        _tracker = NewTracker();
    }

    private static IIngestionTracker NewTracker()
    {
        var tracker = Substitute.For<IIngestionTracker>();
        var record = new IngestionRecord
        {
            Id = 1,
            DisplayName = Slug,
            FilePath = "/books/t14.pdf",
            FileName = "t14.pdf",
            FileHash = "h",
            Version = "Edition2014",
        };
        tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new List<IngestionRecord> { record });
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(record);
        return tracker;
    }

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
    }

    private static JsonElement J(string json) => JsonDocument.Parse(json).RootElement.Clone();

    private static EntityEnvelope Ent(string id, string name, IReadOnlyList<EntityCheck>? checks = null,
        EntityDisposition disp = EntityDisposition.Accepted, string cr = "\"1\"") => new(
        id, EntityType.Monster, name, "T14", "Edition2014", 7,
        new FirstAppearance("T14", "Edition2014", 7), [], [], name + " text",
        J($$"""{"cr":{{cr}},"ac":[{"ac":12}]}"""),
        DataSource: DataSources.Programmatic, Authority: "book",
        NeedsReview: disp != EntityDisposition.Accepted, Disposition: disp, Checks: checks!,
        Provenance: new EntityProvenance([new ProvenancePage(7, [new PageBox(10, 20, 110, 220)])]));

    private static EntityCheck Failed(string reason = "hp mismatch") => new("hp-sane", false, reason);

    private async Task Seed(string schema = "2", params EntityEnvelope[] entities)
    {
        var file = new CanonicalJsonFile(schema, new CanonicalBookMetadata("T14", "Edition2014", "h", Slug), entities);
        await _writer.WriteAsync(Path.Combine(_dir, Slug + ".json"), file, CancellationToken.None);
    }

    private Task SeedDefault() => Seed("2",
        Ent(Goblin, "Goblin"),
        Ent(Orc, "Orc", [Failed()], EntityDisposition.NeedsReview));

    private EntityReviewService Svc(TimeProvider? time = null)
    {
        var eo = Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir });
        return new EntityReviewService(_loader, _writer, new OverridesStore(eo), _reindexQueue, _client, _tracker,
            eo, Options.Create(new IngestionOptions { BooksPath = "/books" }), _locks, time ?? TimeProvider.System);
    }

    private ReviewReindexQueue _reindexQueue = new();

    // Stands in for ReviewReindexWorker: runs every queued background re-index now, so the
    // assertions below see the same ReindexEntityAsync calls the worker would make.
    private async Task DrainReindexAsync()
    {
        while (_reindexQueue.Reader.TryRead(out var job))
            await _ingestion.ReindexEntityAsync(job.BookId, job.EntityId, CancellationToken.None);
    }

    private readonly CanonicalBookLocks _locks = new();

    private OverridesStore Store() =>
        new(Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }));

    private async Task<EntityEnvelope> FromFile(string id)
    {
        var f = await _loader.LoadAsync(Path.Combine(_dir, Slug + ".json"), CancellationToken.None);
        return f.Entities.Single(e => e.Id == id);
    }

    /// <summary>Runs each part on its own directory, tracker, re-index queue and re-index double.</summary>
    private async Task EachOnItsOwnAsync(params Func<Task>[] parts)
    {
        foreach (var part in parts)
        {
            Dispose();
            Directory.CreateDirectory(_dir);
            _reindexQueue = new();
            _ingestion = Substitute.For<IEntityIngestionOrchestrator>();
            _tracker = NewTracker();
            await part();
        }
    }

    [Fact]
    public Task The_review_list_shows_programmatic_entities_their_checks_and_their_own_pages() => EachOnItsOwnAsync(
        List_flagged_only,
        List_ignores_non_programmatic_files,
        () => { VisibleChecks_include_passed_repairs_and_failures_but_not_silent_passes(); return Task.CompletedTask; },
        PageImage_returns_data_uri_for_a_provenance_page,
        PageImage_rejects_a_page_outside_the_entity_provenance,
        GetOverrides_lists_only_the_entitys_overrides);

    [Fact]
    public Task An_approval_or_decline_needs_a_reason_and_is_kept_across_a_new_extraction() => EachOnItsOwnAsync(
        Approve_makes_entity_accepted_and_reindexes,
        Approve_keeps_declines_and_a_declined_entity_stays_declined,
        Decline_records_the_decline_sets_declined_and_reindexes,
        Decline_again_replaces_the_earlier_decline,
        Decline_requires_a_reason,
        Approve_empty_reason_throws,
        Approval_waives_only_the_checks_failing_at_approval_time,
        Approval_does_not_record_override_checks_as_waived,
        Approve_rebases_override_baseline_and_clears_drift,
        Record_is_matched_by_file_hash_when_several_share_the_slug,
        Ambiguous_slug_without_a_hash_match_is_refused,
        Review_save_waits_for_a_held_book_lock);

    [Fact]
    public Task An_override_is_saved_whole_or_not_at_all_and_can_be_removed() => EachOnItsOwnAsync(
        Override_on_accepted_entity_updates_file_and_point,
        Override_may_set_a_field_to_json_null,
        Override_invalid_path_throws,
        () => Override_empty_reason_throws(""),
        () => Override_empty_reason_throws("   "),
        Override_with_a_different_json_kind_throws_unless_current_is_null,
        OverrideMany_with_one_invalid_field_writes_nothing,
        OverrideMany_writes_all_fields_with_one_reindex,
        Resaving_an_override_clears_drift,
        Remove_unapplied_override_unblocks_entity,
        Remove_applied_override_restores_extracted_value,
        Remove_override_on_an_absent_key_deletes_the_key,
        Remove_override_on_a_json_null_baseline_restores_null,
        Remove_unknown_override_throws);

    [Fact]
    public Task The_older_triage_routes_leave_programmatic_entities_alone() => EachOnItsOwnAsync(
        Legacy_resolve_refuses_programmatic_entities,
        Legacy_bulk_accept_skips_and_reports_programmatic_entities,
        Legacy_list_excludes_programmatic_entities);

    private async Task List_flagged_only()
    {
        await SeedDefault();

        var all = await Svc().ListAsync(null, false, CancellationToken.None);
        var flagged = await Svc().ListAsync(Slug, true, CancellationToken.None);

        all.Should().HaveCount(2);
        flagged.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            Id = Orc,
            Name = "Orc",
            BookSlug = Slug,
            Page = 7,
            Flagged = true,
            FailedReasons = new[] { "hp mismatch" },
        });
    }

    private async Task List_ignores_non_programmatic_files()
    {
        await Seed("1", Ent("old.monster.x", "X", [Failed()], EntityDisposition.NeedsReview));

        (await Svc().ListAsync(null, false, CancellationToken.None)).Should().BeEmpty();
    }

    private async Task Approve_makes_entity_accepted_and_reindexes()
    {
        await SeedDefault();

        await Svc().ApproveAsync(Orc, "reviewed against page", CancellationToken.None);

        var e = await FromFile(Orc);
        e.Disposition.Should().Be(EntityDisposition.Accepted);
        e.NeedsReview.Should().BeFalse();
        var approval = (await Store().LoadAsync(Slug, CancellationToken.None)).Approvals
            .Should().ContainSingle(a => a.EntityId == Orc && a.Reason == "reviewed against page").Subject;
        approval.WaivedChecks.Should().Equal("hp-sane");
        await DrainReindexAsync(); await _ingestion.Received(1).ReindexEntityAsync(1, Orc, Arg.Any<CancellationToken>());
    }

    private async Task Approve_keeps_declines_and_a_declined_entity_stays_declined()
    {
        await SeedDefault();
        var decline = new Decline(Goblin, "junk", At);
        await Store().SaveAsync(Slug, new EntityOverrides([], [], [decline]), CancellationToken.None);

        await Svc().ApproveAsync(Orc, "fine", CancellationToken.None);
        (await Store().LoadAsync(Slug, CancellationToken.None)).Declines.Should().Equal(decline);

        var e = await Svc().ApproveAsync(Goblin, "fine", CancellationToken.None);
        e.Disposition.Should().Be(EntityDisposition.Declined);
        (await Store().LoadAsync(Slug, CancellationToken.None)).Declines.Should().Equal(decline);
    }

    private async Task Decline_records_the_decline_sets_declined_and_reindexes()
    {
        await SeedDefault();
        var keep = new Decline(Goblin, "junk", At);
        await Store().SaveAsync(Slug, new EntityOverrides([], [], [keep]), CancellationToken.None);
        await Svc().ApproveAsync(Goblin, "earlier approval", CancellationToken.None);

        var e = await Svc().DeclineAsync(Orc, " art caption ", CancellationToken.None);

        e.Disposition.Should().Be(EntityDisposition.Declined);
        e.NeedsReview.Should().BeFalse();
        (await FromFile(Orc)).Disposition.Should().Be(EntityDisposition.Declined);
        var saved = await Store().LoadAsync(Slug, CancellationToken.None);
        saved.Declines.Should().HaveCount(2);
        saved.Declines.Should().Contain(keep);
        saved.Declines.Should().ContainSingle(d => d.EntityId == Orc && d.Reason == "art caption");
        saved.Approvals.Should().ContainSingle(a => a.EntityId == Goblin);
        (await Svc().ListAsync(Slug, true, CancellationToken.None)).Should().NotContain(i => i.Id == Orc);
        await DrainReindexAsync(); await _ingestion.Received(1).ReindexEntityAsync(1, Orc, Arg.Any<CancellationToken>());
    }

    private async Task Decline_again_replaces_the_earlier_decline()
    {
        await SeedDefault();

        await Svc().DeclineAsync(Orc, "first", CancellationToken.None);
        await Svc().DeclineAsync(Orc, "second", CancellationToken.None);

        (await Store().LoadAsync(Slug, CancellationToken.None)).Declines
            .Should().ContainSingle().Which.Reason.Should().Be("second");
    }

    private async Task Decline_requires_a_reason()
    {
        await SeedDefault();

        var act = () => Svc().DeclineAsync(Orc, "  ", CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
        (await Store().LoadAsync(Slug, CancellationToken.None)).Declines.Should().BeEmpty();
    }

    private async Task Approval_waives_only_the_checks_failing_at_approval_time()
    {
        await Seed("2", Ent(Orc, "Orc",
            [new EntityCheck("hp-matches-dice", false, "hp 45 vs 10d8"), new EntityCheck("ac-sane", true, "")],
            EntityDisposition.NeedsReview));

        await Svc().ApproveAsync(Orc, "page says 45", CancellationToken.None);
        var saved = await Store().LoadAsync(Slug, CancellationToken.None);
        saved.Approvals.Single().WaivedChecks.Should().Equal("hp-matches-dice");

        // Re-run: same failure stays accepted; a new failing check sends it back to review.
        OverrideMerger.Apply([Ent(Orc, "Orc", [new EntityCheck("hp-matches-dice", false, "hp 45 vs 10d8")])], saved)
            .Entities[0].Disposition.Should().Be(EntityDisposition.Accepted);
        OverrideMerger.Apply([Ent(Orc, "Orc",
                [new EntityCheck("hp-matches-dice", false, "hp 45 vs 10d8"), new EntityCheck("ability-modifiers", false, "STR")])],
                saved)
            .Entities[0].Disposition.Should().Be(EntityDisposition.NeedsReview);
    }

    private async Task Approval_does_not_record_override_checks_as_waived()
    {
        await Seed("2", Ent(Orc, "Orc",
            [Failed(), new EntityCheck(OverrideMerger.UnappliedCheck, false, "override at fields.gone.x could not be applied: nope")],
            EntityDisposition.NeedsReview));

        var e = await Svc().ApproveAsync(Orc, "ok", CancellationToken.None);

        (await Store().LoadAsync(Slug, CancellationToken.None)).Approvals.Single().WaivedChecks.Should().Equal("hp-sane");
        e.Disposition.Should().Be(EntityDisposition.NeedsReview);
    }

    private async Task Override_may_set_a_field_to_json_null()
    {
        await SeedDefault();

        await Svc().OverrideAsync(Goblin, "fields.ac", J("null"), "AC not printed on the page", CancellationToken.None);

        (await FromFile(Goblin)).Fields.GetProperty("ac").ValueKind.Should().Be(JsonValueKind.Null);
    }

    private async Task Record_is_matched_by_file_hash_when_several_share_the_slug()
    {
        static IngestionRecord Rec(int id, string hash) => new()
        {
            Id = id,
            DisplayName = Slug,
            FilePath = $"/books/t14-{id}.pdf",
            FileName = "t14.pdf",
            FileHash = hash,
            Version = "Edition2014",
        };
        _tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new List<IngestionRecord> { Rec(9, "dup"), Rec(1, "h"), Rec(8, "dup2") });
        await SeedDefault(); // canonical file's book.fileHash is "h"

        await Svc().ApproveAsync(Orc, "ok", CancellationToken.None);

        await DrainReindexAsync(); await _ingestion.Received(1).ReindexEntityAsync(1, Orc, Arg.Any<CancellationToken>());
        await DrainReindexAsync(); await _ingestion.DidNotReceive().ReindexEntityAsync(9, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    private async Task Ambiguous_slug_without_a_hash_match_is_refused()
    {
        static IngestionRecord Rec(int id, string hash) => new()
        {
            Id = id,
            DisplayName = Slug,
            FilePath = "/books/t14.pdf",
            FileName = "t14.pdf",
            FileHash = hash,
            Version = "Edition2014",
        };
        _tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new List<IngestionRecord> { Rec(9, "dup"), Rec(8, "dup2") });
        await SeedDefault();

        var act = () => Svc().ApproveAsync(Orc, "ok", CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*No ingestion record*");
    }

    private async Task Review_save_waits_for_a_held_book_lock()
    {
        await SeedDefault();
        var held = await _locks.AcquireAsync(Slug, CancellationToken.None);

        var save = Svc().ApproveAsync(Orc, "ok", CancellationToken.None);
        await Task.Delay(200, TestContext.Current.CancellationToken);

        save.IsCompleted.Should().BeFalse();
        (await Store().LoadAsync(Slug, CancellationToken.None)).Approvals.Should().BeEmpty();
        await DrainReindexAsync(); await _ingestion.DidNotReceiveWithAnyArgs().ReindexEntityAsync(default, default!, TestContext.Current.CancellationToken);

        held.Dispose();
        await save;
        (await Store().LoadAsync(Slug, CancellationToken.None)).Approvals.Should().ContainSingle();
    }

    private async Task Override_on_accepted_entity_updates_file_and_point()
    {
        await SeedDefault();

        await Svc().OverrideAsync(Goblin, "fields.cr", J("\"2\""), "misread digit", CancellationToken.None);

        (await FromFile(Goblin)).Fields.GetProperty("cr").GetString().Should().Be("2");
        var ov = (await Store().LoadAsync(Slug, CancellationToken.None)).Overrides.Should().ContainSingle().Subject;
        ov.Field.Should().Be("fields.cr");
        ov.Extracted!.Value.GetString().Should().Be("1", "the extractor's value is the baseline");
        await DrainReindexAsync(); await _ingestion.Received(1).ReindexEntityAsync(1, Goblin, Arg.Any<CancellationToken>());
    }

    private async Task Override_invalid_path_throws()
    {
        await SeedDefault();

        var act = () => Svc().OverrideAsync(Goblin, "fields.nope.x", J("1"), "r", CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
        await DrainReindexAsync(); await _ingestion.DidNotReceiveWithAnyArgs().ReindexEntityAsync(default, default!, TestContext.Current.CancellationToken);
    }

    private async Task Override_empty_reason_throws(string reason)
    {
        await SeedDefault();

        var act = () => Svc().OverrideAsync(Goblin, "fields.cr", J("\"2\""), reason, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
        File.Exists(Path.Combine(_dir, Slug + ".overrides.json")).Should().BeFalse();
    }

    private async Task Approve_empty_reason_throws()
    {
        await SeedDefault();

        var act = () => Svc().ApproveAsync(Orc, " ", CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    private async Task Approve_rebases_override_baseline_and_clears_drift()
    {
        // The file holds an entity whose override (cr 3) was applied over a re-extraction that now reads "5".
        var driftReason = "extraction changed under your override at fields.cr: was \"2\", now \"5\"";
        await Seed("2", Ent(Orc, "Orc", [new EntityCheck(OverrideMerger.DriftCheck, false, driftReason)],
            EntityDisposition.NeedsReview, cr: "\"3\""));
        await Store().SaveAsync(Slug, new EntityOverrides(
            [new FieldOverride(Orc, "fields.cr", J("\"3\""), J("\"2\""), "fix", At)], []), CancellationToken.None);

        await Svc().ApproveAsync(Orc, "yes, mine is right", CancellationToken.None);

        var saved = await Store().LoadAsync(Slug, CancellationToken.None);
        saved.Overrides.Single().Extracted!.Value.GetString().Should().Be("5");
        var e = await FromFile(Orc);
        e.Checks.Should().NotContain(c => c.Name == OverrideMerger.DriftCheck);
        e.Disposition.Should().Be(EntityDisposition.Accepted);
        e.Fields.GetProperty("cr").GetString().Should().Be("3");

        // A later re-extraction that reads "5" again must not drift any more.
        var again = OverrideMerger.Apply([Ent(Orc, "Orc", cr: "\"5\"")], saved).Entities[0];
        again.Checks.Should().BeEmpty();
    }

    private async Task Resaving_an_override_clears_drift()
    {
        var driftReason = "extraction changed under your override at fields.cr: was \"2\", now \"5\"";
        await Seed("2", Ent(Orc, "Orc", [new EntityCheck(OverrideMerger.DriftCheck, false, driftReason)],
            EntityDisposition.NeedsReview, cr: "\"3\""));
        await Store().SaveAsync(Slug, new EntityOverrides(
            [new FieldOverride(Orc, "fields.cr", J("\"3\""), J("\"2\""), "fix", At)], []), CancellationToken.None);

        await Svc().OverrideAsync(Orc, "fields.cr", J("\"4\""), "still wrong", CancellationToken.None);

        var saved = await Store().LoadAsync(Slug, CancellationToken.None);
        var ov = saved.Overrides.Should().ContainSingle().Subject;
        ov.Value.GetString().Should().Be("4");
        ov.Extracted!.Value.GetString().Should().Be("5");
        var e = await FromFile(Orc);
        e.Checks.Should().BeEmpty();
        e.Disposition.Should().Be(EntityDisposition.Accepted);
        e.Fields.GetProperty("cr").GetString().Should().Be("4");
    }

    private async Task Remove_unapplied_override_unblocks_entity()
    {
        await Seed("2", Ent(Orc, "Orc",
            [new EntityCheck(OverrideMerger.UnappliedCheck, false, "override at fields.gone.x could not be applied: nope")],
            EntityDisposition.NeedsReview));
        await Store().SaveAsync(Slug, new EntityOverrides(
            [new FieldOverride(Orc, "fields.gone.x", J("1"), null, "fix", At)],
            [new Approval(Orc, "ok", At)]), CancellationToken.None);

        await Svc().RemoveOverrideAsync(Orc, "fields.gone.x", CancellationToken.None);

        (await Store().LoadAsync(Slug, CancellationToken.None)).Overrides.Should().BeEmpty();
        var e = await FromFile(Orc);
        e.Checks.Should().BeEmpty();
        e.Disposition.Should().Be(EntityDisposition.Accepted);
        await DrainReindexAsync(); await _ingestion.Received(1).ReindexEntityAsync(1, Orc, Arg.Any<CancellationToken>());
    }

    private async Task Remove_applied_override_restores_extracted_value()
    {
        await Seed("2", Ent(Goblin, "Goblin", cr: "\"3\""));
        await Store().SaveAsync(Slug, new EntityOverrides(
            [new FieldOverride(Goblin, "fields.cr", J("\"3\""), J("\"1\""), "fix", At)], []), CancellationToken.None);

        await Svc().RemoveOverrideAsync(Goblin, "fields.cr", CancellationToken.None);

        (await FromFile(Goblin)).Fields.GetProperty("cr").GetString().Should().Be("1");
        (await Store().LoadAsync(Slug, CancellationToken.None)).Overrides.Should().BeEmpty();
    }

    private async Task Remove_override_on_an_absent_key_deletes_the_key()
    {
        await SeedDefault();

        await Svc().OverrideAsync(Goblin, "fields.senses", J("\"darkvision\""), "missing", CancellationToken.None);
        (await FromFile(Goblin)).Fields.TryGetProperty("senses", out _).Should().BeTrue();
        (await Store().LoadAsync(Slug, CancellationToken.None)).Overrides.Single().ExtractedAbsent.Should().BeTrue();

        await Svc().RemoveOverrideAsync(Goblin, "fields.senses", CancellationToken.None);

        (await FromFile(Goblin)).Fields.TryGetProperty("senses", out _).Should().BeFalse();
    }

    private async Task Remove_override_on_a_json_null_baseline_restores_null()
    {
        await Seed("2", Ent(Goblin, "Goblin") with { Fields = J("""{"cr":"1","note":null}""") });

        await Svc().OverrideAsync(Goblin, "fields.note", J("\"x\""), "r", CancellationToken.None);
        var saved = (await Store().LoadAsync(Slug, CancellationToken.None)).Overrides.Single();
        saved.ExtractedAbsent.Should().BeFalse();
        saved.Extracted.Should().BeNull("a JSON null baseline round-trips as null, distinct from ExtractedAbsent");

        await Svc().RemoveOverrideAsync(Goblin, "fields.note", CancellationToken.None);

        var note = (await FromFile(Goblin)).Fields.GetProperty("note");
        note.ValueKind.Should().Be(JsonValueKind.Null);
    }

    private async Task OverrideMany_with_one_invalid_field_writes_nothing()
    {
        await SeedDefault();

        var act = () => Svc().OverrideManyAsync(Goblin,
            [("fields.cr", J("\"2\"")), ("fields.nope.x", J("1"))], "r", CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
        File.Exists(Path.Combine(_dir, Slug + ".overrides.json")).Should().BeFalse();
        (await FromFile(Goblin)).Fields.GetProperty("cr").GetString().Should().Be("1");
        await DrainReindexAsync(); await _ingestion.DidNotReceiveWithAnyArgs().ReindexEntityAsync(default, default!, TestContext.Current.CancellationToken);
    }

    private async Task OverrideMany_writes_all_fields_with_one_reindex()
    {
        await SeedDefault();

        await Svc().OverrideManyAsync(Goblin,
            [("fields.cr", J("\"2\"")), ("name", J("\"Goblin Boss\""))], "r", CancellationToken.None);

        var e = await FromFile(Goblin);
        e.Fields.GetProperty("cr").GetString().Should().Be("2");
        e.Name.Should().Be("Goblin Boss");
        (await Store().LoadAsync(Slug, CancellationToken.None)).Overrides.Should().HaveCount(2);
        await DrainReindexAsync(); await _ingestion.Received(1).ReindexEntityAsync(1, Goblin, Arg.Any<CancellationToken>());
    }

    private async Task Override_with_a_different_json_kind_throws_unless_current_is_null()
    {
        await Seed("2", Ent(Goblin, "Goblin") with { Fields = J("""{"cr":"1","ac":[{"ac":12}],"note":null}""") });

        var act = () => Svc().OverrideAsync(Goblin, "fields.ac", J("\"12\""), "r", CancellationToken.None);
        (await act.Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Contain("array").And.Contain("string");

        await Svc().OverrideAsync(Goblin, "fields.note", J("\"fine\""), "r", CancellationToken.None);
        (await FromFile(Goblin)).Fields.GetProperty("note").GetString().Should().Be("fine");
    }

    private async Task Remove_unknown_override_throws()
    {
        await SeedDefault();

        var act = () => Svc().RemoveOverrideAsync(Goblin, "fields.cr", CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    private void VisibleChecks_include_passed_repairs_and_failures_but_not_silent_passes()
    {
        var e = Ent(Goblin, "Goblin",
        [
            new EntityCheck("ability-repaired", true, "STR 1O read as 10"),
            new EntityCheck("name-repaired", true, "Gob1in -> Goblin"),
            new EntityCheck("hp-sane", false, "hp mismatch"),
            new EntityCheck("silent", true, ""),
        ]);

        EntityReviewService.VisibleChecks(e).Select(c => c.Name)
            .Should().Equal("ability-repaired", "name-repaired", "hp-sane");
    }

    private async Task PageImage_returns_data_uri_for_a_provenance_page()
    {
        await SeedDefault();
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3];
        _client.GetPageImageAsync("t14.pdf", 7, Arg.Any<CancellationToken>()).Returns(png);

        var uri = await Svc().GetPageImageDataUriAsync(Orc, 7, CancellationToken.None);

        uri.Should().Be("data:image/png;base64," + Convert.ToBase64String(png));
    }

    private async Task GetOverrides_lists_only_the_entitys_overrides()
    {
        await SeedDefault();
        await Svc().OverrideAsync(Goblin, "fields.cr", J("\"2\""), "r", CancellationToken.None);

        (await Svc().GetOverridesAsync(Goblin, CancellationToken.None)).Should().ContainSingle();
        (await Svc().GetOverridesAsync(Orc, CancellationToken.None)).Should().BeEmpty();
    }

    private async Task PageImage_rejects_a_page_outside_the_entity_provenance()
    {
        await SeedDefault();

        var act = () => Svc().GetPageImageDataUriAsync(Orc, 99, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    // ── R20: the legacy HTTP triage skips programmatic entities ────────────────

    private NeedsReviewService Legacy() => new(_loader, _writer, _ingestion, _tracker, _locks,
        Options.Create(new EntityExtractionOptions { CanonicalDirectory = _dir }));

    private async Task Legacy_resolve_refuses_programmatic_entities()
    {
        await SeedDefault();

        var act = () => Legacy().ResolveAsync(Orc, "accept", null, null, CancellationToken.None);

        await act.Should().ThrowAsync<ProgrammaticEntityReviewException>();
        (await FromFile(Orc)).Disposition.Should().Be(EntityDisposition.NeedsReview);
        await DrainReindexAsync(); await _ingestion.DidNotReceiveWithAnyArgs().ReindexEntityAsync(default, default!, TestContext.Current.CancellationToken);
    }

    private async Task Legacy_bulk_accept_skips_and_reports_programmatic_entities()
    {
        await SeedDefault();

        var result = await Legacy().BulkAcceptAsync(null, null, CancellationToken.None);

        result.Cleared.Should().Be(0);
        result.Skipped.Should().Be(1);
        (await FromFile(Orc)).Disposition.Should().Be(EntityDisposition.NeedsReview);
        await DrainReindexAsync(); await _ingestion.DidNotReceiveWithAnyArgs().ReindexEntityAsync(default, default!, TestContext.Current.CancellationToken);
    }

    private async Task Legacy_list_excludes_programmatic_entities()
    {
        await SeedDefault();

        (await Legacy().ListAsync(null, null, 0, 50, CancellationToken.None)).Total.Should().Be(0);
    }
}