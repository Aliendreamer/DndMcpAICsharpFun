using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using static DndMcpAICsharpFun.Tests.Cosmere.CosmereSample;

namespace DndMcpAICsharpFun.Tests.Cosmere;

public sealed class CosmereRecordStoreTests : IDisposable
{
    private const string Twin = "some-world.weapon.stick-2";

    private readonly string _dir = Directory.CreateTempSubdirectory("cosmere-records-").FullName;
    private readonly IIngestionTracker _tracker = Substitute.For<IIngestionTracker>();
    private readonly CanonicalBookLocks _locks = new();
    private readonly DbSessionContext _session = new(NullLogger<DbSessionContext>.Instance);
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;
    private readonly IIngestionQueue _queue = Substitute.For<IIngestionQueue>();

    public CosmereRecordStoreTests() =>
        _tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(new List<IngestionRecord>
        {
            new() { Id = 1, DisplayName = "Some World", GameSystem = GameSystem.Cosmere, FilePath = "/books/w.pdf" },
            new() { Id = 2, DisplayName = "Other Game", FilePath = "/books/d.pdf" },
        });

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private CosmereRecordStore Store() => new(
        Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }), _tracker, _locks, _session,
        TimeProvider.System, _queue);

    // The text of an answer is right at once; the search's vectors are worked out again in the queue.
    [Fact]
    public async Task A_correction_that_is_saved_or_removed_puts_the_book_in_the_queue_and_an_approval_does_not()
    {
        await ReadAsync(Record());
        await ApproveAsync();
        _queue.DidNotReceiveWithAnyArgs().TryEnqueue(default!);

        await CorrectAsync("fields.price", "\"5 mk\"");
        await RemoveAsync("fields.price");

        _queue.Received(2).TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestEntities, 1, Correction: true));
    }

    private Task ReadAsync(params CosmereRecord[] records) => CosmereReading.WriteAsync(_dir, Slug, Reading(records), _ct);

    private string Overrides => CosmereReading.OverridesPath(_dir, Slug);

    private async Task<ReviewedRecord> ShownAsync(string id = Id) =>
        (await Store().LoadAsync(Slug, _ct))!.Records.Single(r => r.Record.Id == id);

    private async Task CorrectAsync(string field, string json, string id = Id) =>
        await Store().CorrectAsync(Slug, id, (await ShownAsync(id)).Shown, One(field, json), "misread", _ct);

    private async Task ApproveAsync() => await Store().ApproveAsync(Slug, Id, (await ShownAsync()).Shown, "looked", _ct);

    private async Task RemoveAsync(string field) =>
        await Store().RemoveCorrectionAsync(Slug, Id, (await ShownAsync()).Shown, field, _ct);

    private static Dictionary<string, JsonElement> One(string field, string json) => new() { [field] = Json(json) };

    [Fact]
    public async Task A_correction_and_an_approval_survive_a_new_reading()
    {
        await ReadAsync(Record(questions: [new CosmereQuestion("complete", 7, "made up")]));
        await CorrectAsync("fields.price", "\"5 mk\"");
        await ApproveAsync();
        var saved = System.IO.File.ReadAllText(Overrides);

        await ReadAsync(Record(price: "3 mk"));

        System.IO.File.ReadAllText(Overrides).Should().Be(saved, "a reading never writes what people decided");
        var record = await ShownAsync();
        record.Record.Fields.GetProperty("price").GetString().Should().Be("5 mk");
        record.Record.Questions.Select(q => q.Check).Should().Contain(RecordChecks.Changed);
        record.Corrections.Single().Read.GetString().Should().Be("2 mk");

        await RemoveAsync("fields.price");
        (await ShownAsync()).Record.Fields.GetProperty("price").GetString().Should().Be("3 mk");
    }

    [Fact]
    public async Task A_correction_that_is_saved_or_removed_takes_the_approval_with_it()
    {
        await ReadAsync(Record());
        await ApproveAsync();
        await CorrectAsync("fields.price", "\"5 mk\"");
        (await ShownAsync()).Approval.Should().BeNull("what was approved is no longer shown");

        await ApproveAsync();
        await RemoveAsync("fields.price");
        (await ShownAsync()).Approval.Should().BeNull();
    }

    [Fact]
    public async Task A_field_the_reader_left_out_is_filled_in_from_the_shape_the_others_have()
    {
        var bare = Record() with { Fields = Json("""{"ranks":2}""") };
        var other = Record("some-world.weapon.other");
        var rule = Record("some-world.rule.a", kind: "rule") with { Fields = Json("""{"only":"rules"}""") };
        await ReadAsync(bare, other, rule);

        using (var _ = new AssertionScope())
        {
            foreach (var (why, field, json) in new[]
            {
                ("another shape", "fields.price", "4"),
                ("a field nothing has", "fields.weight", "\"1 lb\""),
                ("a field of another kind", "fields.only", "\"x\""),
            })
                await ((Func<Task>)(() => CorrectAsync(field, json))).Should().ThrowAsync<ArgumentException>(why);
        }

        await CorrectAsync("fields.price", "\"5 mk\"");
        var added = await ShownAsync();
        added.Record.Fields.GetProperty("price").GetString().Should().Be("5 mk");
        added.Record.Questions.Should().BeEmpty("still missing is unchanged");
        added.Corrections.Single().Read.ValueKind.Should().Be(JsonValueKind.Null);

        // A later reading that finds the field itself.
        foreach (var (price, asked) in new[] { ("5 mk", 0), ("3 mk", 1) })
        {
            await ReadAsync(Record(price: price), other, rule);
            (await ShownAsync()).Record.Questions.Should().HaveCount(asked, price);
        }
    }

    // Twins are numbered by order, so the same id may be another record after a new reading.
    [Fact]
    public async Task A_correction_of_a_numbered_record_asks_again_when_anything_of_the_record_changes()
    {
        await ReadAsync(Record(Twin));
        await CorrectAsync("name", "\"Staff\"", Twin);
        (await ShownAsync(Twin)).Record.Questions.Should().BeEmpty();

        await ReadAsync(Record(Twin, page: 9));

        (await ShownAsync(Twin)).Record.Questions.Should().ContainSingle().Which.Check.Should().Be(RecordChecks.Changed);
    }

    [Fact]
    public async Task A_save_over_something_newer_than_was_shown_is_refused()
    {
        await ReadAsync(Record());
        var shown = (await ShownAsync()).Shown;
        await CorrectAsync("fields.price", "\"5 mk\"");
        var saved = System.IO.File.ReadAllText(Overrides);

        using var _ = new AssertionScope();
        foreach (var (why, save) in new (string, Func<Task>)[]
        {
            ("approval", () => Store().ApproveAsync(Slug, Id, shown, "looked", _ct)),
            ("correction", () => Store().CorrectAsync(Slug, Id, shown, One("fields.price", "\"9 mk\""), "r", _ct)),
            ("removal", () => Store().RemoveCorrectionAsync(Slug, Id, shown, "fields.price", _ct)),
        })
            await save.Should().ThrowAsync<RecordChangedException>(why);
        System.IO.File.ReadAllText(Overrides).Should().Be(saved);
    }

    [Fact]
    public async Task Only_a_decision_whose_record_is_gone_can_be_removed_by_itself()
    {
        await ReadAsync(Record());
        await CorrectAsync("fields.price", "\"5 mk\"");
        await ApproveAsync();
        var existing = () => Store().RemoveGoneAsync(Slug, Id, "fields.price", _ct);
        await existing.Should().ThrowAsync<ArgumentException>("its record is there");

        await ReadAsync(Record("some-world.weapon.other"));
        await Store().RemoveGoneAsync(Slug, Id, "fields.price", _ct);
        await Store().RemoveGoneAsync(Slug, Id, null, _ct);

        (await Store().LoadAsync(Slug, _ct))!.Gone.Should().BeEmpty();
    }

    [Fact]
    public async Task An_overrides_file_of_a_wrong_shape_is_refused_and_left_as_it_is()
    {
        await ReadAsync(Record());
        const string at = "\"reason\":\"r\",\"at\":\"2026-01-01T00:00:00Z\"";
        static string Correction(string field, string value, string id = Id) =>
            $$"""{"recordId":"{{id}}","field":"{{field}}","read":"x","value":{{value}},{{at}}}""";
        var approval = $$"""{"recordId":"{{Id}}","seen":"s",{{at}}}""";

        using var _ = new AssertionScope();
        foreach (var (why, corrections, approvals) in new[]
        {
            ("two approvals of one record", "", approval + "," + approval),
            ("two corrections of one field", Correction("name", "\"a\"") + "," + Correction("name", "\"b\""), ""),
            ("a name that is a number", Correction("name", "4"), ""),
            ("an empty name", Correction("name", "\"\""), ""),
            ("a text that is null", Correction("text", "null"), ""),
            ("no record id", Correction("name", "\"a\"", ""), ""),
            ("no such part", Correction("page", "4"), ""),
            ("nothing in the list", "null", ""),
        })
        {
            var broken = $$"""{"corrections":[{{corrections}}],"approvals":[{{approvals}}]}""";
            await System.IO.File.WriteAllTextAsync(Overrides, broken, _ct);

            var load = () => Store().LoadAsync(Slug, _ct);
            await load.Should().ThrowAsync<JsonException>(why);
            var save = () => Store().ApproveAsync(Slug, Id, "", "looked", _ct);
            await save.Should().ThrowAsync<JsonException>(why);
            System.IO.File.ReadAllText(Overrides).Should().Be(broken, why);
        }
    }

    [Fact]
    public async Task A_save_that_is_not_allowed_writes_nothing()
    {
        await ReadAsync(Record());
        var store = Store();
        var shown = (await ShownAsync()).Shown;
        Task Correct(string field, string json, string reason = "r") =>
            store.CorrectAsync(Slug, Id, shown, One(field, json), reason, _ct);

        using (var _ = new AssertionScope())
        {
            foreach (var (why, save) in new (string, Func<Task>)[]
            {
                ("no reason", () => Correct("fields.price", "\"5 mk\"", " ")),
                ("approval without a reason", () => store.ApproveAsync(Slug, Id, shown, "", _ct)),
                ("unknown field", () => Correct("fields.cost", "\"5 mk\"")),
                ("unknown part", () => Correct("page", "9")),
                ("another shape", () => Correct("fields.ranks", "\"two\"")),
                ("no whole number", () => Correct("fields.ranks", "2.5")),
                ("nothing", () => Correct("fields.price", "null")),
                ("an empty name", () => Correct("name", "\" \"")),
                ("unknown record", () => store.ApproveAsync(Slug, "some-world.weapon.no", shown, "r", _ct)),
                ("a D&D book", () => store.ApproveAsync("other-game", Id, shown, "r", _ct)),
                ("a path", () => store.ApproveAsync("../cosmere/some-world", Id, shown, "r", _ct)),
                ("no correction to remove", () => store.RemoveCorrectionAsync(Slug, Id, shown, "fields.price", _ct)),
            })
                await save.Should().ThrowAsync<Exception>(why);

            using (_session.RunAsUser(3, readOnly: true))
            {
                var lookOnly = () => store.ApproveAsync(Slug, Id, shown, "r", _ct);
                await lookOnly.Should().ThrowAsync<LookOnlyException>();
                var gone = () => store.RemoveGoneAsync(Slug, "some-world.weapon.no", null, _ct);
                await gone.Should().ThrowAsync<LookOnlyException>();
            }
        }

        System.IO.File.Exists(Overrides).Should().BeFalse();
    }

    [Fact]
    public async Task A_save_waits_for_a_reading_of_the_same_book_and_neither_is_lost()
    {
        await ReadAsync(Record());
        var shown = (await ShownAsync()).Shown;
        Task save;
        using (await _locks.AcquireAsync(CosmereReading.LockKey(Slug), _ct))
        {
            save = Store().CorrectAsync(Slug, Id, shown, One("fields.price", "\"5 mk\""), "misread", _ct);
            save.IsCompleted.Should().BeFalse();
            await ReadAsync(Record(), Record("some-world.weapon.new"));
        }
        await save;

        (await Store().LoadAsync(Slug, _ct))!.Records.Should().HaveCount(2);
        (await ShownAsync()).Record.Fields.GetProperty("price").GetString().Should().Be("5 mk");
    }
}