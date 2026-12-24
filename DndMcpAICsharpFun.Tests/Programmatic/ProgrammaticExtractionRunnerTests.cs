using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Programmatic;

public class ProgrammaticExtractionRunnerTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "prun-" + Guid.NewGuid().ToString("N"));
    private readonly IIngestionTracker _tracker = Substitute.For<IIngestionTracker>();
    private readonly IBookExtractorClient _client = Substitute.For<IBookExtractorClient>();
    private readonly IEntityIngestionOrchestrator _ingestion = Substitute.For<IEntityIngestionOrchestrator>();
    private readonly RecordingEntityVectorStore _store = new();
    private readonly CanonicalBookLocks _locks = new();

    public ProgrammaticExtractionRunnerTests()
    {
        Directory.CreateDirectory(_dir);
        _tracker.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new IngestionRecord
        {
            Id = 1,
            FilePath = "/books/mm.pdf",
            FileName = "mm.pdf",
            FileHash = "hash1",
            Version = "Edition2014",
            DisplayName = "Monster Manual",
            FivetoolsSourceKey = "MM",
        });
        _client.SubmitAsync("mm.pdf", "mm14", Arg.Any<CancellationToken>()).Returns("job1");
        _client.GetStatusAsync("job1", Arg.Any<CancellationToken>())
            .Returns(new ExtractorJobStatus("done", 2, 2, null));
        _client.GetResultAsync("job1", Arg.Any<CancellationToken>()).Returns(Result());
    }

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
    }

    private static JsonElement J(string json) => JsonDocument.Parse(json).RootElement.Clone();

    private static ExtractedEntity Ent(string id, string name, bool pass) => new(
        id, EntityType.Monster, name, 10, name + " text", J("""{"cr":"1"}"""),
        [new EntityCheck("c", pass, pass ? "" : "bad")],
        new EntityProvenance([new ProvenancePage(10, [new PageBox(1, 2, 3, 4)])]));

    private static ExtractorResult Result() => new(
        [Ent("mm14.monster.goblin", "Goblin", true), Ent("mm14.monster.orc", "Orc", false)],
        J("""{"pages":2}"""));

    private ProgrammaticExtractionRunner Runner(
        TimeSpan? timeout = null, Action<string>? deleteFile = null, EntityFieldFillService? fill = null) => new(
        _tracker, _client, new OverridesStore(Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir })),
        _ingestion, new BookSourceRegistry("does-not-exist.json"),
        Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }),
        Options.Create(new IngestionOptions { BooksPath = "/books" }),
        Options.Create(new BookExtractorOptions
        {
            PollInterval = TimeSpan.FromMilliseconds(5),
            Timeout = timeout ?? TimeSpan.FromSeconds(30),
        }),
        new CanonicalJsonWriter(), new CanonicalJsonLoader(),
        fill ?? new EntityFieldFillService(new CanonicalJsonLoader(), new CanonicalJsonWriter(), _dir, Path.Combine(_dir, "5etools")),
        _store, _locks, NullLogger<ProgrammaticExtractionRunner>.Instance, deleteFile);

    private string P(string name) => Path.Combine(_dir, name);

    private void SeedOld()
    {
        File.WriteAllText(P("mm14.json"), "OLD");
        File.WriteAllText(P("mm14.errors.json"), "E");
        File.WriteAllText(P("mm14.warnings.json"), "W");
        File.WriteAllText(P("mm14.declined.json"), "D");
        File.WriteAllText(P("mm14.progress.json"), "P");
        File.WriteAllText(P("mm14.progress.errors.json"), "PE");
    }

    [Fact]
    public async Task Success_replaces_files_and_sidecars()
    {
        SeedOld();

        var r = await Runner().RunAsync(1, CancellationToken.None);

        r.Entities.Should().Be(2);
        r.Accepted.Should().Be(1);
        r.NeedsReview.Should().Be(1);
        foreach (var s in new[] { "errors", "warnings", "declined", "progress", "progress.errors" })
            File.Exists(P($"mm14.{s}.json")).Should().BeFalse(s);
        File.Exists(P("mm14.report.json")).Should().BeTrue();
        var doc = JsonDocument.Parse(File.ReadAllText(P("mm14.json"))).RootElement;
        doc.GetProperty("schemaVersion").GetString().Should().Be("2");
        doc.GetProperty("book").GetProperty("sourceBook").GetString().Should().Be("MM");
        doc.GetProperty("book").GetProperty("edition").GetString().Should().Be("Edition2014");
        doc.GetProperty("book").GetProperty("fileHash").GetString().Should().Be("hash1");
        var ents = doc.GetProperty("entities").EnumerateArray().ToList();
        ents.Select(e => e.GetProperty("disposition").GetString())
            .Should().Equal("Accepted", "NeedsReview");
        ents[0].GetProperty("dataSource").GetString().Should().Be("programmatic");
        ents[0].GetProperty("authority").GetString().Should().Be("book");
        ents[0].GetProperty("provenance").GetProperty("pages")[0].GetProperty("boxes")[0]
            .GetProperty("x1").GetDouble().Should().Be(3);
        await _ingestion.Received(1).IngestEntitiesAsync(1, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Success_fills_spell_progressions_before_ingesting()
    {
        Directory.CreateDirectory(Path.Combine(_dir, "5etools", "class"));
        File.WriteAllText(Path.Combine(_dir, "5etools", "class", "class-fighter.json"), """
            { "class": [], "subclass": [ { "name": "Eldritch Knight", "source": "MM", "className": "Fighter",
              "casterProgression": "1/3", "cantripProgression": [0, 0, 2], "spellsKnownProgression": [0, 0, 3] } ] }
            """);
        var knight = new ExtractedEntity("mm14.subclass.eldritch-knight", EntityType.Subclass, "Eldritch Knight", 10, "text",
            J("""{"className":"Fighter"}"""), [new EntityCheck("c", true, "")],
            new EntityProvenance([new ProvenancePage(10, [new PageBox(1, 2, 3, 4)])]));
        _client.GetResultAsync("job1", Arg.Any<CancellationToken>()).Returns(new ExtractorResult([knight], J("""{"pages":2}""")));
        string? atIngest = null;
        _ingestion.When(i => i.IngestEntitiesAsync(1, Arg.Any<CancellationToken>()))
            .Do(_ => atIngest = File.ReadAllText(P("mm14.json")));

        await Runner().RunAsync(1, TestContext.Current.CancellationToken);

        atIngest.Should().NotBeNull();
        var fields = JsonDocument.Parse(atIngest!).RootElement.GetProperty("entities")[0].GetProperty("fields");
        fields.GetProperty("cantripProgression")[2].GetInt32().Should().Be(2);
        fields.GetProperty("spellsKnownProgression")[2].GetInt32().Should().Be(3);
        fields.GetProperty("casterProgression").GetString().Should().Be("1/3");
    }

    [Fact]
    public async Task Fill_failure_is_reported_in_the_result_and_the_run_still_ingests()
    {
        // The fill service reads a different canonical directory whose file is not valid JSON, so FillAsync throws.
        var brokenDir = Path.Combine(_dir, "broken");
        Directory.CreateDirectory(brokenDir);
        File.WriteAllText(Path.Combine(brokenDir, "mm14.json"), "not json");
        var fill = new EntityFieldFillService(new CanonicalJsonLoader(), new CanonicalJsonWriter(), brokenDir, _dir);

        var r = await Runner(fill: fill).RunAsync(1, TestContext.Current.CancellationToken);

        r.Warnings.Should().ContainSingle().Which.Should().Contain("field-fill failed").And.Contain("fill-fields");
        await _ingestion.Received(1).IngestEntitiesAsync(1, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Fill_without_a_source_key_is_reported_as_a_warning()
    {
        _tracker.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new IngestionRecord
        {
            Id = 1, FilePath = "/books/mm.pdf", FileName = "mm.pdf", FileHash = "hash1", Version = "Edition2014",
            DisplayName = "Monster Manual", FivetoolsSourceKey = null,
        });
        _client.SubmitAsync("mm.pdf", Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns("job1");

        var r = await Runner().RunAsync(1, TestContext.Current.CancellationToken);

        r.Warnings.Should().ContainSingle().Which.Should().Contain("no 5etools source key");
    }

    [Fact]
    public async Task Failure_keeps_old_files()
    {
        SeedOld();
        _client.GetResultAsync("job1", Arg.Any<CancellationToken>())
            .Returns<ExtractorResult>(_ => throw new HttpRequestException("boom"));

        var act = () => Runner().RunAsync(1, CancellationToken.None);

        await act.Should().ThrowAsync<HttpRequestException>();
        File.ReadAllText(P("mm14.json")).Should().Be("OLD");
        File.ReadAllText(P("mm14.errors.json")).Should().Be("E");
        File.ReadAllText(P("mm14.declined.json")).Should().Be("D");
        File.Exists(P("mm14.report.json")).Should().BeFalse();
        await _ingestion.DidNotReceiveWithAnyArgs().IngestEntitiesAsync(default, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Failed_job_keeps_old_files()
    {
        SeedOld();
        _client.GetStatusAsync("job1", Arg.Any<CancellationToken>())
            .Returns(new ExtractorJobStatus("failed", 0, 2, "ocr crashed"));

        var act = () => Runner().RunAsync(1, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*ocr crashed*");
        File.ReadAllText(P("mm14.json")).Should().Be("OLD");
        await _ingestion.DidNotReceiveWithAnyArgs().IngestEntitiesAsync(default, TestContext.Current.CancellationToken);
    }

    private sealed class Recorder : IProgress<DndMcpAICsharpFun.Features.Ingestion.BookJobProgress>
    {
        public List<DndMcpAICsharpFun.Features.Ingestion.BookJobProgress> Items { get; } = [];
        public void Report(DndMcpAICsharpFun.Features.Ingestion.BookJobProgress value) => Items.Add(value);
    }

    [Fact]
    public async Task Each_status_read_reports_pages()
    {
        _client.GetStatusAsync("job1", Arg.Any<CancellationToken>())
            .Returns(new ExtractorJobStatus("running", 1, 2, null), new ExtractorJobStatus("done", 2, 2, null));
        var progress = new Recorder();

        await Runner().RunAsync(1, CancellationToken.None, progress);

        progress.Items.Should().Equal(
            new DndMcpAICsharpFun.Features.Ingestion.BookJobProgress(1, 2, null),
            new DndMcpAICsharpFun.Features.Ingestion.BookJobProgress(2, 2, null));
    }

    [Fact]
    public async Task Timeout_keeps_old_files()
    {
        SeedOld();
        _client.GetStatusAsync("job1", Arg.Any<CancellationToken>())
            .Returns(new ExtractorJobStatus("running", 1, 2, null));

        var act = () => Runner(TimeSpan.FromMilliseconds(60)).RunAsync(1, CancellationToken.None);

        await act.Should().ThrowAsync<TimeoutException>();
        File.ReadAllText(P("mm14.json")).Should().Be("OLD");
        File.ReadAllText(P("mm14.errors.json")).Should().Be("E");
        await _ingestion.DidNotReceiveWithAnyArgs().IngestEntitiesAsync(default, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Overrides_applied_before_write()
    {
        var store = new OverridesStore(Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }));
        await store.SaveAsync("mm14", new EntityOverrides(
            [new FieldOverride("mm14.monster.goblin", "fields.cr", J("\"2\""), J("\"1\""), "fix", DateTimeOffset.UnixEpoch)],
            [new Approval("mm14.monster.orc", "ok", DateTimeOffset.UnixEpoch, ["c"])]), CancellationToken.None);

        var r = await Runner().RunAsync(1, CancellationToken.None);

        r.Accepted.Should().Be(2);
        r.NeedsReview.Should().Be(0);
        var ents = JsonDocument.Parse(File.ReadAllText(P("mm14.json"))).RootElement
            .GetProperty("entities").EnumerateArray().ToList();
        ents[0].GetProperty("fields").GetProperty("cr").GetString().Should().Be("2");
        File.Exists(P("mm14.overrides.json")).Should().BeTrue();
    }

    [Fact]
    public async Task Orphaned_overrides_reported()
    {
        var store = new OverridesStore(Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }));
        await store.SaveAsync("mm14", new EntityOverrides([], [new Approval("mm14.monster.gone", "x", DateTimeOffset.UnixEpoch)]),
            CancellationToken.None);

        var r = await Runner().RunAsync(1, CancellationToken.None);

        r.Orphans.Should().Equal("mm14.monster.gone");
    }

    [Fact]
    public async Task Ingestion_failure_after_swap_keeps_new_file_and_says_to_retry_ingest()
    {
        SeedOld();
        _ingestion.IngestEntitiesAsync(1, Arg.Any<CancellationToken>())
            .Returns<Task<EntityIngestionResult>>(_ => throw new InvalidOperationException("qdrant down"));

        var act = () => Runner().RunAsync(1, CancellationToken.None);

        var ex = (await act.Should().ThrowAsync<PostSwapIngestionException>()).Which;
        ex.Message.Should().Contain("ingest-entities").And.Contain("new canonical file is in place");
        ex.InnerException!.Message.Should().Be("qdrant down");
        File.ReadAllText(P("mm14.json")).Should().NotBe("OLD");
        File.Exists(P("mm14.errors.json")).Should().BeFalse();
        File.Exists(P("mm14.report.json")).Should().BeTrue();
    }

    [Fact]
    public async Task Sidecar_delete_failure_is_a_post_swap_error_not_untouched()
    {
        SeedOld();

        var act = () => Runner(deleteFile: _ => throw new IOException("locked")).RunAsync(1, CancellationToken.None);

        var ex = (await act.Should().ThrowAsync<PartialSwapException>()).Which;
        ex.Should().BeAssignableTo<PostSwapException>();
        ex.Message.Should().Contain("extract-programmatic").And.NotContain("untouched");
        File.ReadAllText(P("mm14.json")).Should().NotBe("OLD");
        await _ingestion.DidNotReceiveWithAnyArgs().IngestEntitiesAsync(default, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Report_write_failure_leaves_files_untouched_and_no_tmp()
    {
        SeedOld();
        Directory.CreateDirectory(P("mm14.report.json")); // moving the report onto a directory fails

        var act = () => Runner().RunAsync(1, CancellationToken.None);

        var thrown = (await act.Should().ThrowAsync<Exception>()).Which;
        thrown.Should().NotBeAssignableTo<PostSwapException>();
        File.ReadAllText(P("mm14.json")).Should().Be("OLD");
        File.Exists(P("mm14.report.json.tmp")).Should().BeFalse();
    }

    [Fact]
    public async Task Legacy_approval_without_waived_checks_waives_nothing()
    {
        var store = new OverridesStore(Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }));
        await store.SaveAsync("mm14", new EntityOverrides([],
            [new Approval("mm14.monster.orc", "ok", DateTimeOffset.UnixEpoch)]), CancellationToken.None);

        var r = await Runner().RunAsync(1, CancellationToken.None);

        r.Accepted.Should().Be(1);
        r.NeedsReview.Should().Be(1);
    }

    [Fact]
    public async Task Entity_without_checks_fails_closed_as_checks_missing()
    {
        _client.GetResultAsync("job1", Arg.Any<CancellationToken>()).Returns(new ExtractorResult(
            [new ExtractedEntity("mm14.monster.imp", EntityType.Monster, "Imp", 10, "Imp text", J("{}"), [])],
            J("{}")));

        var r = await Runner().RunAsync(1, CancellationToken.None);

        r.Accepted.Should().Be(0);
        r.NeedsReview.Should().Be(1);
        var ent = JsonDocument.Parse(File.ReadAllText(P("mm14.json"))).RootElement.GetProperty("entities")[0];
        ent.GetProperty("disposition").GetString().Should().Be("NeedsReview");
        var check = ent.GetProperty("checks")[0];
        check.GetProperty("name").GetString().Should().Be(ProgrammaticExtractionRunner.ChecksMissing);
        check.GetProperty("passed").GetBoolean().Should().BeFalse();
        check.GetProperty("reason").GetString().Should().Be("extractor returned no checks");
    }

    [Fact]
    public async Task Success_purges_prior_5etools_import_points_for_the_book()
    {
        static EntityPoint Pt(string id, string hash) => new(new EntityEnvelope(id, EntityType.Monster, id, hash.EndsWith("PHB") ? "PHB" : "MM",
            "Edition2014", null, new FirstAppearance("MM", "Edition2014"), [], [], "", default,
            hash == "hash1" ? "programmatic" : "5etools"), new float[4], hash);
        await _store.UpsertAsync([
            Pt("mm14.monster.orc", "5etools:MM"),     // flagged programmatic entity: stale 5etools point must go
            Pt("mm14.monster.kobold", "5etools:MM"),
            Pt("phb14.spell.fireball", "5etools:PHB"), // another book: untouched
            Pt("mm14.monster.goblin", "hash1"),       // programmatic point: untouched
        ], TestContext.Current.CancellationToken);

        await Runner().RunAsync(1, CancellationToken.None);

        _store.Ids.Should().BeEquivalentTo(["phb14.spell.fireball", "mm14.monster.goblin"]);
    }

    private static EntityPoint StalePt(string id, string book, string hash, string dataSource) => new(
        new EntityEnvelope(id, EntityType.Monster, id, book, "Edition2014", null,
            new FirstAppearance(book, "Edition2014"), [], [], "", default, dataSource), new float[4], hash);

    [Fact]
    public async Task Success_purges_stale_non_programmatic_points_of_the_book_by_source_key()
    {
        await _store.UpsertAsync([
            StalePt("mm14.monster.old-llm", "MM", "", "llm"),                  // empty hash, old extraction
            StalePt("mm14.monster.other-hash", "MM", "oldhash", "programmatic"), // different hash
            StalePt("mm14.monster.goblin", "MM", "hash1", "programmatic"),      // this run's point: kept
            StalePt("phb14.spell.fireball", "PHB", "", "llm"),                  // other book: kept
        ], TestContext.Current.CancellationToken);

        await Runner().RunAsync(1, CancellationToken.None);

        _store.DeleteStaleForBookCalls.Should().Equal(("MM", "hash1"));
        _store.Ids.Should().BeEquivalentTo(["mm14.monster.goblin", "phb14.spell.fireball"]);
    }

    [Fact]
    public async Task Ingestion_failure_does_not_purge_stale_points()
    {
        _ingestion.IngestEntitiesAsync(1, Arg.Any<CancellationToken>())
            .Returns<Task<EntityIngestionResult>>(_ => throw new InvalidOperationException("qdrant down"));
        await _store.UpsertAsync([StalePt("mm14.monster.old-llm", "MM", "", "llm")], TestContext.Current.CancellationToken);

        var act = () => Runner().RunAsync(1, CancellationToken.None);

        await act.Should().ThrowAsync<PostSwapIngestionException>();
        _store.DeleteStaleForBookCalls.Should().BeEmpty();
        _store.Ids.Should().Contain("mm14.monster.old-llm");
    }

    [Fact]
    public async Task Swap_waits_for_the_shared_book_lock()
    {
        SeedOld();
        var held = await _locks.AcquireAsync("mm14", CancellationToken.None);

        var run = Runner().RunAsync(1, CancellationToken.None);
        await Task.Delay(200, TestContext.Current.CancellationToken);

        run.IsCompleted.Should().BeFalse();
        File.ReadAllText(P("mm14.json")).Should().Be("OLD");
        held.Dispose();
        await run;
        File.ReadAllText(P("mm14.json")).Should().NotBe("OLD");
    }

    private OverridesStore Store() => new(Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }));

    private static FieldOverride CrOverride(string id, string value, string extracted) =>
        new(id, "fields.cr", J($"\"{value}\""), J($"\"{extracted}\""), "fix", DateTimeOffset.UnixEpoch);

    [Fact]
    public async Task Run_retires_matching_override_in_the_file()
    {
        // The extractor now produces cr "1" itself, so the override of "1" is redundant and must leave the file.
        await Store().SaveAsync("mm14", new EntityOverrides(
            [CrOverride("mm14.monster.goblin", "1", "0")],
            [new Approval("mm14.monster.orc", "ok", DateTimeOffset.UnixEpoch, ["c"])]), CancellationToken.None);

        var r = await Runner().RunAsync(1, CancellationToken.None);

        r.Retired.Should().Be(1);
        var saved = await Store().LoadAsync("mm14", CancellationToken.None);
        saved.Overrides.Should().BeEmpty();
        saved.Approvals.Should().ContainSingle().Which.EntityId.Should().Be("mm14.monster.orc");
    }

    [Fact]
    public async Task Run_moves_renamed_override_in_the_file()
    {
        static EntityEnvelope Prev(string id) => new(id, EntityType.Monster, id, "MM", "Edition2014", 10,
            new FirstAppearance("MM", "Edition2014", 10), [], [], "t", J("{}"));
        await new CanonicalJsonWriter().WriteAsync(P("mm14.json"), new CanonicalJsonFile(
            CanonicalJsonSchema.CurrentVersion, new CanonicalBookMetadata("MM", "Edition2014", "old", "Monster Manual"),
            [Prev("mm14.monster.gobblin")]), CancellationToken.None);
        await Store().SaveAsync("mm14", new EntityOverrides(
            [CrOverride("mm14.monster.gobblin", "9", "1")],
            [new Approval("mm14.monster.gobblin", "ok", DateTimeOffset.UnixEpoch, ["c"])]), CancellationToken.None);

        var r = await Runner().RunAsync(1, CancellationToken.None);

        r.Moved.Should().Equal("mm14.monster.gobblin -> mm14.monster.goblin");
        r.Orphans.Should().BeEmpty();
        var saved = await Store().LoadAsync("mm14", CancellationToken.None);
        saved.Overrides.Should().ContainSingle().Which.EntityId.Should().Be("mm14.monster.goblin");
        saved.Approvals.Should().ContainSingle().Which.EntityId.Should().Be("mm14.monster.goblin");
        var ents = JsonDocument.Parse(File.ReadAllText(P("mm14.json"))).RootElement.GetProperty("entities").EnumerateArray().ToList();
        ents[0].GetProperty("fields").GetProperty("cr").GetString().Should().Be("9");
    }

    [Fact]
    public async Task Run_keeps_an_override_saved_during_the_run()
    {
        // An admin save lands after extraction but before the run holds the book lock.
        var held = await _locks.AcquireAsync("mm14", CancellationToken.None);
        var run = Runner().RunAsync(1, CancellationToken.None);
        await Task.Delay(200, TestContext.Current.CancellationToken);
        await Store().SaveAsync("mm14", new EntityOverrides([CrOverride("mm14.monster.orc", "7", "1")], []), CancellationToken.None);
        held.Dispose();

        await run;

        var saved = await Store().LoadAsync("mm14", CancellationToken.None);
        saved.Overrides.Should().ContainSingle().Which.EntityId.Should().Be("mm14.monster.orc");
        var ents = JsonDocument.Parse(File.ReadAllText(P("mm14.json"))).RootElement.GetProperty("entities").EnumerateArray().ToList();
        ents[1].GetProperty("fields").GetProperty("cr").GetString().Should().Be("7");
    }

    [Fact]
    public async Task Run_failing_swap_leaves_overrides_file_unchanged()
    {
        await Store().SaveAsync("mm14", new EntityOverrides([CrOverride("mm14.monster.goblin", "1", "0")], []), CancellationToken.None);
        var before = await File.ReadAllBytesAsync(P("mm14.overrides.json"), TestContext.Current.CancellationToken);
        SeedOld();
        Directory.CreateDirectory(P("mm14.report.json")); // moving the report onto a directory fails

        var act = () => Runner().RunAsync(1, CancellationToken.None);

        await act.Should().ThrowAsync<Exception>();
        (await File.ReadAllBytesAsync(P("mm14.overrides.json"), TestContext.Current.CancellationToken)).Should().Equal(before);
        File.ReadAllText(P("mm14.json")).Should().Be("OLD");
    }

    [Fact]
    public async Task Run_keeps_an_override_saved_during_the_run_alongside_a_retirement()
    {
        var retirable = CrOverride("mm14.monster.goblin", "1", "0");
        await Store().SaveAsync("mm14", new EntityOverrides([retirable], []), CancellationToken.None);
        var held = await _locks.AcquireAsync("mm14", CancellationToken.None);
        var run = Runner().RunAsync(1, CancellationToken.None);
        await Task.Delay(200, TestContext.Current.CancellationToken);
        await Store().SaveAsync("mm14", new EntityOverrides([retirable, CrOverride("mm14.monster.orc", "7", "1")], []), CancellationToken.None);
        held.Dispose();

        var r = await run;

        r.Retired.Should().Be(1);
        var saved = await Store().LoadAsync("mm14", CancellationToken.None);
        saved.Overrides.Should().ContainSingle().Which.EntityId.Should().Be("mm14.monster.orc");
    }

    private static CanonicalFeatureUse Feature(string key, string entityId, string? changes = null) => new(
        key, entityId, "F", 1, changes is null ? FeatureUseKind.Counter : FeatureUseKind.Change, ["goblin text"],
        changes is null ? new UseCount(Number: 1) : null, Changes: changes);

    private Task WriteOldAsync(params CanonicalFeatureUse[] uses)
    {
        static EntityEnvelope Prev(string id) => new(id, EntityType.Monster, id, "MM", "Edition2014", 10,
            new FirstAppearance("MM", "Edition2014", 10), [], [], "t", J("{}"));
        return new CanonicalJsonWriter().WriteAsync(P("mm14.json"), new CanonicalJsonFile(
            CanonicalJsonSchema.CurrentVersion, new CanonicalBookMetadata("MM", "Edition2014", "old", "Monster Manual"),
            [Prev("mm14.monster.goblin"), Prev("mm14.monster.gone")], FeatureUses: uses),
            TestContext.Current.CancellationToken).AsTask();
    }

    [Fact]
    public async Task Re_extraction_keeps_the_feature_uses_of_entities_that_still_exist()
    {
        await WriteOldAsync(
            Feature("goblin.nimble", "mm14.monster.goblin"),
            Feature("gone.trick", "mm14.monster.gone"),
            Feature("goblin.more-trick", "mm14.monster.goblin", changes: "gone.trick"));

        var r = await Runner().RunAsync(1, TestContext.Current.CancellationToken);

        var file = await new CanonicalJsonLoader().LoadAsync(P("mm14.json"), TestContext.Current.CancellationToken);
        file.FeatureUses.Select(u => u.Key).Should().Equal("goblin.nimble");
        r.Warnings.Should().ContainSingle(w => w.Contains("featureUses"))
            .Which.Should().Contain("mm14.monster.gone").And.Contain("goblin.more-trick");
    }

    [Fact]
    public async Task Re_extraction_that_keeps_every_feature_use_does_not_warn()
    {
        await WriteOldAsync(Feature("goblin.nimble", "mm14.monster.goblin"));

        var r = await Runner().RunAsync(1, TestContext.Current.CancellationToken);

        r.Warnings.Should().NotContain(w => w.Contains("featureUses"));
        File.ReadAllText(P("mm14.json")).Should().Contain("goblin.nimble");
    }

    [Fact]
    public async Task Re_extraction_over_an_unreadable_file_says_that_feature_uses_are_not_kept()
    {
        SeedOld();

        var r = await Runner().RunAsync(1, TestContext.Current.CancellationToken);

        r.Warnings.Should().ContainSingle(w => w.Contains("featureUses"));
    }
}