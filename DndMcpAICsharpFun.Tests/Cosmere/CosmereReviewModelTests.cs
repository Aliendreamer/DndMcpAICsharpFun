using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Pages.Review;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using static DndMcpAICsharpFun.Tests.Cosmere.CosmereSample;

namespace DndMcpAICsharpFun.Tests.Cosmere;

public sealed class CosmereReviewModelTests : IDisposable
{
    private const string Plain = "some-world.weapon.plain";
    private const string Late = "some-world.rule.late";

    private readonly string _dir = Directory.CreateTempSubdirectory("cosmere-review-").FullName;
    private readonly IIngestionTracker _tracker = Substitute.For<IIngestionTracker>();
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    public CosmereReviewModelTests() =>
        _tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(new List<IngestionRecord>
        {
            new() { Id = 1, DisplayName = "Some World", GameSystem = GameSystem.Cosmere, FilePath = "/books/w.pdf" },
        });

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private CosmereRecordStore Store() => new(
        Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }), _tracker, new CanonicalBookLocks(),
        new DbSessionContext(NullLogger<DbSessionContext>.Instance), TimeProvider.System,
        Substitute.For<DndMcpAICsharpFun.Features.Ingestion.IIngestionQueue>());

    private async Task<CosmereReviewModel> OpenAsync(params CosmereRecord[] records)
    {
        await CosmereReading.WriteAsync(_dir, Slug, Reading(records), _ct);
        var model = new CosmereReviewModel(Store(), _tracker, Substitute.For<IBookExtractorClient>(), "/books");
        await model.OpenAsync(_ct);
        return model;
    }

    private static CosmereQuestion Question(int page) => new("complete", page, "made up");

    [Fact]
    public async Task Records_with_a_question_come_first_and_a_record_over_two_pages_offers_both()
    {
        var model = await OpenAsync(
            Record(Plain, "Plain", page: 3),
            Record(Late, "Late", page: 12, kind: "rule", questions: [Question(12)]),
            Record(page: 7, otherPages: [8], questions: [Question(7)]));

        model.Items.Select(i => i.Record.Id).Should().Equal(Id, Late);
        model.OnlyQuestions = false;
        model.Items.Select(i => i.Record.Id).Should().Equal(Id, Late, Plain);
        model.Kinds.Should().Equal("rule", "weapon");
        model.Kind = "weapon";
        model.Items.Select(i => i.Record.Id).Should().Equal(Id, Plain);

        model.Select(Id);
        model.Pages.Should().Equal(7, 8);
        var box = model.BoxesOn(8).Should().ContainSingle().Subject;
        // The sample box is a tenth of a 612 by 792 page in from the left and the top, and 40 % of each wide.
        box.Left.Should().BeApproximately(9.97, 0.01);
        box.Top.Should().BeApproximately(9.97, 0.01);
        box.Width.Should().BeApproximately(40.03, 0.01);
        box.Height.Should().BeApproximately(40.03, 0.01);
    }

    [Fact]
    public async Task A_save_needs_a_reason_and_shows_the_record_as_it_is_then()
    {
        var model = await OpenAsync(Record(questions: [Question(7)]));
        model.Select(Id);
        model.Edits["fields.price"] = "5 mk";

        using (var _ = new AssertionScope())
        {
            (await model.CorrectAsync(" ", _ct)).Should().NotBeNull();
            (await model.ApproveAsync("", _ct)).Should().NotBeNull();
            model.Edits["fields.ranks"] = "two";
            (await model.CorrectAsync("misread", _ct)).Should().NotBeNull("one value can't be read");
            model.Selected!.Corrections.Should().BeEmpty("nothing is saved when one value is wrong");
        }

        model.Edits["fields.ranks"] = "3";
        (await model.CorrectAsync("misread", _ct)).Should().BeNull();
        model.Selected!.Record.Fields.GetProperty("price").GetString().Should().Be("5 mk");
        model.Selected!.Record.Fields.GetProperty("ranks").GetInt32().Should().Be(3);

        model.Edits["text"] = "Typed, not saved yet.";
        (await model.RemoveAsync("fields.price", _ct)).Should().BeNull();
        model.Selected!.Record.Fields.GetProperty("price").GetString().Should().Be("2 mk");
        model.Edits["text"].Should().Be("Typed, not saved yet.", "unsaved text is never replaced");

        (await model.ApproveAsync("looked", _ct)).Should().BeNull();
        model.Selected!.Record.Questions.Should().BeEmpty();
    }

    [Fact]
    public async Task A_field_the_reader_left_out_is_offered_and_added()
    {
        var bare = Record() with { Fields = Json("""{"ranks":2}""") };
        var model = await OpenAsync(bare, Record("some-world.weapon.other"));
        model.Select(Id);

        model.Missing.Keys.Should().BeEquivalentTo("fields.price", "fields.traits");
        model.Edits["fields.traits"] = "none";
        (await model.CorrectAsync("misread", _ct)).Should().NotBeNull("a list is needed");
        model.Edits["fields.traits"] = "";
        model.Edits["fields.price"] = "5 mk";
        (await model.CorrectAsync("misread", _ct)).Should().BeNull();

        model.Selected!.Record.Fields.GetProperty("price").GetString().Should().Be("5 mk");
        model.Missing.Keys.Should().BeEquivalentTo("fields.traits");
    }

    // The admin approves what is on the screen, not what a reading made meanwhile.
    [Fact]
    public async Task A_record_that_was_read_again_meanwhile_is_not_approved_unseen()
    {
        var model = await OpenAsync(Record(questions: [Question(7)]));
        model.Select(Id);
        await CosmereReading.WriteAsync(_dir, Slug, Reading(Record(price: "3 mk")), _ct);

        (await model.ApproveAsync("looked", _ct)).Should().NotBeNull();

        System.IO.File.Exists(CosmereReading.OverridesPath(_dir, Slug)).Should().BeFalse();
    }
}