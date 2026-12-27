using System.Security.Claims;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Library;
using DndMcpAICsharpFun.Features.Library;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Components;

public sealed class ReaderPageTests : IDisposable
{
    private readonly BunitContext _ctx = new();

    public void Dispose() => _ctx.Dispose();

    // A Cosmere book is in no catalog: its printed page numbers come from the book the Library gives.
    [Fact]
    public void A_printed_page_is_found_by_the_book_s_own_offset()
    {
        var books = Substitute.For<IBookLibrary>();
        books.FindAsync("some-world", Arg.Any<CancellationToken>())
            .Returns(new LibraryBook("some-world", "Some World", LibraryGroup.Cosmere, 4));
        books.PageCountAsync("some-world", Arg.Any<CancellationToken>()).Returns(20);
        books.ChaptersAsync("some-world", Arg.Any<CancellationToken>()).Returns([]);
        books.EntriesAsync("some-world", Arg.Any<CancellationToken>()).Returns([new BookEntry("Some Name", "rule", 9)]);
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("reader");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "1"));
        _ctx.Services.AddSingleton(books);
        _ctx.Services.AddSingleton(Substitute.For<IReadingPositionRepository>());
        _ctx.Services.AddSingleton(TimeProvider.System);
        _ctx.Services.AddSingleton(new DbSessionContext(NullLogger<DbSessionContext>.Instance));

        _ctx.Services.GetRequiredService<Bunit.TestDoubles.BunitNavigationManager>()
            .NavigateTo("/library/some-world?page=3");
        var cut = _ctx.Render<Reader>(p => p.Add(r => r.Key, "some-world"));

        cut.WaitForAssertion(() => cut.Find(".bookreader-current img")
            .GetAttribute("src").Should().Be("/books/some-world/pdf-pages/7/image"), TimeSpan.FromSeconds(10));
        cut.Find(".bookreader-pagebox").GetAttribute("value").Should().Be("3");

        // The search names the page as the page box will, not by the PDF's count.
        cut.Find("button[aria-label=Contents]").Click();
        cut.Find(".bookreader-search").Input("some");
        cut.Find(".bookreader-contents-page").TextContent.Should().Be("p. 5");
    }
}