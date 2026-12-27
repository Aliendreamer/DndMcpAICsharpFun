using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Cosmere;

using static DndMcpAICsharpFun.Tests.Cosmere.CosmereSample;

namespace DndMcpAICsharpFun.Tests.Cosmere;

public sealed class RecordOverlayTests
{
    [Fact]
    public void What_people_decided_stays_and_asks_again_when_the_book_reads_differently()
    {
        var at = DateTimeOffset.UnixEpoch;
        var asked = Record(questions: [new CosmereQuestion("complete", 7, "made up")]);
        var corrected = new RecordCorrection(Id, "fields.price", Json("\"2 mk\""), Json("\"5 mk\""), "r", at);
        var approved = new RecordApproval(Id, RecordOverlay.Seen(asked), "r", at);

        using var _ = new AssertionScope();
        // the price the reader gives now, what was decided, the price shown, the checks still asked
        foreach (var (why, read, overrides, price, checks) in new (string, CosmereRecord, RecordOverrides, string, string[])[]
        {
            ("read as before", asked, new([corrected], []), "5 mk", ["complete"]),
            ("read as corrected", Record(price: "5 mk"), new([corrected], []), "5 mk", []),
            ("read otherwise", Record(price: "3 mk"), new([corrected], []), "5 mk", [RecordChecks.Changed]),
            ("approved", asked, new([], [approved]), "2 mk", []),
            ("approved, then the text changes", asked with { Text = "Other words." }, new([], [approved]), "2 mk",
                ["complete", RecordChecks.Changed]),
            ("approved and corrected", asked, new([corrected], [approved]), "5 mk", []),
        })
        {
            var shown = RecordOverlay.Apply(File(read), overrides).Records.Single().Record;
            shown.Fields.GetProperty("price").GetString().Should().Be(price, why);
            shown.Questions.Select(q => q.Check).Should().Equal(checks, why);
        }

        var renamed = new RecordCorrection(Id, RecordFields.Name, Json("\"Stick\""), Json("\"Staff\""), "r", at);
        RecordOverlay.Apply(File(Record()), new([renamed], [])).Records.Single().Record.Name.Should().Be("Staff");

        var gone = RecordOverlay.Apply(File(Record("some-world.weapon.other")), new([corrected], [approved]));
        gone.Gone.Should().BeEquivalentTo([new GoneOverride(Id, "fields.price"), new GoneOverride(Id, null)]);
        gone.Records.Single().Record.Fields.GetProperty("price").GetString().Should().Be("2 mk");
    }
}