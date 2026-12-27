using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using static DndMcpAICsharpFun.Tests.Cosmere.CosmereSample;

namespace DndMcpAICsharpFun.Tests.Cosmere;

public sealed class CosmereRecordStoreTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("cosmere-records-").FullName;
    private readonly IIngestionTracker _tracker = Substitute.For<IIngestionTracker>();
    private readonly CanonicalBookLocks _locks = new();
    private readonly DbSessionContext _session = new(NullLogger<DbSessionContext>.Instance);
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    public CosmereRecordStoreTests() =>
        _tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(new List<IngestionRecord>
        {
            new() { Id = 1, DisplayName = "Some World", GameSystem = GameSystem.Cosmere, FilePath = "/books/w.pdf" },
            new() { Id = 2, DisplayName = "Other Game", FilePath = "/books/d.pdf" },
        });

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private CosmereRecordStore Store() => new(
        Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }), _tracker, _locks, _session, TimeProvider.System);

    private Task ReadAsync(params CosmereRecord[] records) => CosmereReading.WriteAsync(_dir, Slug, Reading(records), _ct);

    private string Overrides => CosmereReading.OverridesPath(_dir, Slug);

    [Fact]
    public async Task A_correction_and_an_approval_survive_a_new_reading()
    {
        await ReadAsync(Record(questions: [new CosmereQuestion("complete", 7, "made up")]));
        await Store().CorrectAsync(Slug, Id, "fields.price", Json("\"5 mk\""), "misread", _ct);
        await Store().ApproveAsync(Slug, Id, "looked", _ct);
        var saved = System.IO.File.ReadAllText(Overrides);

        await ReadAsync(Record(price: "3 mk"));

        System.IO.File.ReadAllText(Overrides).Should().Be(saved, "a reading never writes what people decided");
        var record = (await Store().LoadAsync(Slug, _ct))!.Records.Single();
        record.Record.Fields.GetProperty("price").GetString().Should().Be("5 mk");
        record.Record.Questions.Select(q => q.Check).Should().Contain(RecordChecks.Changed);
        record.Corrections.Single().Read.GetString().Should().Be("2 mk");

        await Store().RemoveCorrectionAsync(Slug, Id, "fields.price", _ct);
        (await Store().LoadAsync(Slug, _ct))!.Records.Single().Record.Fields.GetProperty("price").GetString().Should().Be("3 mk");
    }

    [Fact]
    public async Task A_save_that_is_not_allowed_writes_nothing()
    {
        await ReadAsync(Record());
        var store = Store();

        using (var _ = new AssertionScope())
        {
            foreach (var (why, save) in new (string, Func<Task>)[]
            {
                ("no reason", () => store.CorrectAsync(Slug, Id, "fields.price", Json("\"5 mk\""), " ", _ct)),
                ("approval without a reason", () => store.ApproveAsync(Slug, Id, "", _ct)),
                ("unknown field", () => store.CorrectAsync(Slug, Id, "fields.cost", Json("\"5 mk\""), "r", _ct)),
                ("unknown part", () => store.CorrectAsync(Slug, Id, "page", Json("9"), "r", _ct)),
                ("another shape", () => store.CorrectAsync(Slug, Id, "fields.ranks", Json("\"two\""), "r", _ct)),
                ("no whole number", () => store.CorrectAsync(Slug, Id, "fields.ranks", Json("2.5"), "r", _ct)),
                ("nothing", () => store.CorrectAsync(Slug, Id, "fields.price", Json("null"), "r", _ct)),
                ("an empty name", () => store.CorrectAsync(Slug, Id, "name", Json("\" \""), "r", _ct)),
                ("unknown record", () => store.ApproveAsync(Slug, "some-world.weapon.no", "r", _ct)),
                ("a D&D book", () => store.ApproveAsync("other-game", Id, "r", _ct)),
                ("a path", () => store.ApproveAsync("../cosmere/some-world", Id, "r", _ct)),
                ("no correction to remove", () => store.RemoveCorrectionAsync(Slug, Id, "fields.price", _ct)),
            })
                await save.Should().ThrowAsync<Exception>(why);

            using (_session.RunAsUser(3, readOnly: true))
            {
                var lookOnly = () => store.ApproveAsync(Slug, Id, "r", _ct);
                await lookOnly.Should().ThrowAsync<LookOnlyException>();
            }
        }

        System.IO.File.Exists(Overrides).Should().BeFalse();
    }

    [Fact]
    public async Task A_save_waits_for_a_reading_of_the_same_book_and_neither_is_lost()
    {
        await ReadAsync(Record());
        Task save;
        using (await _locks.AcquireAsync(CosmereReading.LockKey(Slug), _ct))
        {
            save = Store().CorrectAsync(Slug, Id, "fields.price", Json("\"5 mk\""), "misread", _ct);
            save.IsCompleted.Should().BeFalse();
            await ReadAsync(Record(page: 9));
        }
        await save;

        var record = (await Store().LoadAsync(Slug, _ct))!.Records.Single().Record;
        record.Page.Should().Be(9);
        record.Fields.GetProperty("price").GetString().Should().Be("5 mk");
    }
}