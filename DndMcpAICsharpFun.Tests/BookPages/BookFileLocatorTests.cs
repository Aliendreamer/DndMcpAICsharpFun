using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.BookPages;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

namespace DndMcpAICsharpFun.Tests.BookPages;

public sealed class BookFileLocatorTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "book-locator-" + Path.GetRandomFileName());

    public BookFileLocatorTests() => Directory.CreateDirectory(_dir);
    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private string File_(string name)
    {
        var p = Path.Combine(_dir, name);
        File.WriteAllText(p, "pdf");
        return p;
    }

    private static BookFileLocator Build(params IngestionRecord[] records)
    {
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(records.ToList());
        return new BookFileLocator(tracker);
    }

    private static IngestionRecord Rec(string path, string? key = null, string display = "x",
        IngestionStatus status = IngestionStatus.EntitiesIngested) => new()
        {
            FilePath = path,
            FileName = "a.pdf",
            FileHash = "h",
            Version = "5e",
            DisplayName = display,
            FivetoolsSourceKey = key,
            Status = status,
        };

    [Fact]
    public async Task Known_key_by_fivetools_key()
    {
        var f = File_("a.pdf");
        (await Build(Rec(f, key: "PHB")).FindPdfAsync("PHB", TestContext.Current.CancellationToken)).Should().Be(f);
    }

    [Fact]
    public async Task Known_key_by_display_name()
    {
        var f = File_("a.pdf");
        (await Build(Rec(f, display: "PlayerHandbook 2014")).FindPdfAsync("PHB", TestContext.Current.CancellationToken)).Should().Be(f);
    }

    [Fact]
    public async Task Unknown_key_null() =>
        (await Build(Rec(File_("a.pdf"), key: "PHB")).FindPdfAsync("NOPE", TestContext.Current.CancellationToken)).Should().BeNull();

    [Fact]
    public async Task Failed_record_null() =>
        (await Build(Rec(File_("a.pdf"), key: "PHB", status: IngestionStatus.Failed)).FindPdfAsync("PHB", TestContext.Current.CancellationToken))
            .Should().BeNull();

    [Fact]
    public async Task Missing_file_null() =>
        (await Build(Rec(Path.Combine(_dir, "none.pdf"), key: "PHB")).FindPdfAsync("PHB", TestContext.Current.CancellationToken)).Should().BeNull();
}