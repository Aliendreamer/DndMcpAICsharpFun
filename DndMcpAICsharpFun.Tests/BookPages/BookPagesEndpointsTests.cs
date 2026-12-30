using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.BookPages;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Library;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.BookPages;

public sealed class BookPagesEndpointsTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "book-pages-" + Path.GetRandomFileName());
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3];
    private readonly IBookLibrary _library = Substitute.For<IBookLibrary>();

    public BookPagesEndpointsTests() => Directory.CreateDirectory(_dir);
    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private sealed class TestAuth(IOptionsMonitor<AuthenticationSchemeOptions> o, ILoggerFactory l, UrlEncoder e)
        : AuthenticationHandler<AuthenticationSchemeOptions>(o, l, e)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("X-Test-User")) return Task.FromResult(AuthenticateResult.NoResult());
            var id = new ClaimsIdentity([new Claim(ClaimTypes.Name, "u")], "Test");
            return Task.FromResult(AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(id), "Test")));
        }
    }

    private async Task<HttpClient> BuildAsync(
        IBookFileLocator locator, IBookExtractorClient extractor, int globalLimit = 1000, int pageLimit = 1000,
        IBookLibrary? library = null, DbSessionContext? session = null)
    {
        session ??= new DbSessionContext(NullLogger<DbSessionContext>.Instance);
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(locator);
        builder.Services.AddSingleton(extractor);
        builder.Services.AddSingleton(library ?? _library);
        builder.Services.AddSingleton(session);
        builder.Services.Configure<IngestionOptions>(o => o.BooksPath = _dir);
        builder.Services.AddAuthentication("Test").AddScheme<AuthenticationSchemeOptions, TestAuth>("Test", _ => { });
        builder.Services.AddAuthorization();
        builder.Services.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = (int)HttpStatusCode.TooManyRequests;
            o.AddFixedWindowLimiter("global", l =>
            {
                l.PermitLimit = globalLimit;
                l.Window = TimeSpan.FromMinutes(1);
            });
            o.AddFixedWindowLimiter("bookPages", l =>
            {
                l.PermitLimit = pageLimit;
                l.Window = TimeSpan.FromMinutes(1);
            });
        });
        var app = builder.Build();
        app.UseAuthentication();
        app.UseRateLimiter();
        app.UseAuthorization();
        // As DbSessionMiddleware does: the request runs as its user.
        app.Use(async (ctx, next) =>
        {
            using (session.RunAsUser(1, isAdmin: ctx.Request.Headers.ContainsKey("X-Test-Admin")))
                await next(ctx);
        });
        app.MapBookPagesEndpoints();
        await app.StartAsync();
        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Add("X-Test-User", "1");
        return client;
    }

    private (IBookFileLocator, IBookExtractorClient) Fakes(string? pdf)
    {
        var loc = Substitute.For<IBookFileLocator>();
        loc.FindPdfAsync("PHB", Arg.Any<CancellationToken>()).Returns(pdf);
        var ex = Substitute.For<IBookExtractorClient>();
        ex.GetPageImageAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(Png);
        return (loc, ex);
    }

    private string MakePdf()
    {
        var p = Path.Combine(_dir, "phb.pdf");
        File.WriteAllBytes(p, [1, 2, 3, 4, 5]);
        return p;
    }

    [Fact]
    public async Task Image_ok()
    {
        var (loc, ex) = Fakes(MakePdf());
        var client = await BuildAsync(loc, ex);
        var r = await client.GetAsync("/books/PHB/pages/228/image", TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.OK);
        r.Content.Headers.ContentType!.MediaType.Should().Be("image/png");
        r.Headers.CacheControl!.Private.Should().BeTrue();
        r.Headers.CacheControl.MaxAge.Should().Be(TimeSpan.FromSeconds(86400));
        await ex.Received(1).GetPageImageAsync("phb.pdf", 229, Arg.Any<CancellationToken>());
    }

    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 9];

    [Fact]
    public async Task PdfPage_ok()
    {
        var (loc, ex) = Fakes(MakePdf());
        ex.GetPageJpegAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(Jpeg);
        var r = await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pdf-pages/1/image?size=cover", TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.OK);
        r.Content.Headers.ContentType!.MediaType.Should().Be("image/jpeg");
        r.Headers.CacheControl!.Private.Should().BeTrue();
        r.Headers.CacheControl.MaxAge.Should().Be(TimeSpan.FromSeconds(86400));
        await ex.Received(1).GetPageJpegAsync("phb.pdf", 1, "cover", Arg.Any<CancellationToken>());

        // No size asked: the page size.
        r = await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pdf-pages/3/image", TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.OK);
        await ex.Received(1).GetPageJpegAsync("phb.pdf", 3, "page", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task An_unknown_size_book_or_a_failing_extractor_is_404()
    {
        var (loc, ex) = Fakes(MakePdf());
        var r = await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pdf-pages/1/image?size=huge", TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.NotFound);
        await ex.DidNotReceiveWithAnyArgs().GetPageJpegAsync(default!, default, default!, TestContext.Current.CancellationToken);
        var client = await BuildAsync(loc, ex);
        (await client.GetAsync("/books/NOPE/pages/1/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        var (noPdf, _) = Fakes(null);
        (await (await BuildAsync(noPdf, ex)).GetAsync("/books/PHB/pdf", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);

        ex.GetPageJpegAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns<byte[]>(_ => throw new HttpRequestException("boom"));
        (await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pdf-pages/5/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PdfPage_has_its_own_limit()
    {
        var (loc, ex) = Fakes(MakePdf());
        ex.GetPageJpegAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(Jpeg);
        var client = await BuildAsync(loc, ex, globalLimit: 1);
        for (var i = 1; i <= 3; i++)
            (await client.GetAsync($"/books/PHB/pdf-pages/{i}/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task PdfPage_over_the_book_pages_limit_is_429()
    {
        var (loc, ex) = Fakes(MakePdf());
        ex.GetPageJpegAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(Jpeg);
        var client = await BuildAsync(loc, ex, pageLimit: 2);
        for (var i = 1; i <= 2; i++)
            (await client.GetAsync($"/books/PHB/pdf-pages/{i}/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync("/books/PHB/pdf-pages/3/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
    }

    [Fact]
    public async Task Pdf_ok()
    {
        var (loc, ex) = Fakes(MakePdf());
        var r = await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pdf", TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.OK);
        r.Content.Headers.ContentType!.MediaType.Should().Be("application/pdf");
        (await r.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).Should().Equal(1, 2, 3, 4, 5);
    }

    [Fact]
    public async Task A_Cosmere_book_gives_its_page_pictures_to_a_signed_in_user_and_nothing_else()
    {
        var ct = TestContext.Current.CancellationToken;
        var (loc, ex) = Fakes(null);
        loc.FindCosmerePdfAsync("some-world", Arg.Any<CancellationToken>()).Returns(MakePdf());
        ex.GetPageJpegAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(Jpeg);
        var client = await BuildAsync(loc, ex);

        _library.FindAsync("some-world", Arg.Any<CancellationToken>())
            .Returns(new LibraryBook("some-world", "Some World", LibraryGroup.Cosmere, 4));

        (await client.GetAsync("/books/some-world/pdf-pages/1/image", ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        // A printed page, as the chat links it: the book's offset is added.
        var printed = await client.GetAsync("/books/some-world/pages/7/image", ct);
        printed.StatusCode.Should().Be(HttpStatusCode.OK);
        printed.Content.Headers.ContentType!.MediaType.Should().Be("image/jpeg");
        await ex.Received(1).GetPageJpegAsync(Arg.Any<string>(), 11, "page", Arg.Any<CancellationToken>());
        (await client.GetAsync("/books/other-world/pages/7/image", ct)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        // The whole PDF stays D&D.
        (await client.GetAsync("/books/some-world/pdf", ct)).StatusCode.Should().Be(HttpStatusCode.NotFound);

        client.DefaultRequestHeaders.Remove("X-Test-User");
        (await client.GetAsync("/books/some-world/pdf-pages/1/image", ct)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task The_pictures_of_an_adventure_and_of_a_magazines_adventure_pages_are_for_admins_and_never_kept()
    {
        var ct = TestContext.Current.CancellationToken;
        var (loc, ex) = Fakes(null);
        ex.GetPageJpegAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(Jpeg);
        var tracker = Substitute.For<IIngestionTracker>();
        var books = new[] { ("Made Plot", true), ("Chasmfiend Magazine 2", false) }
            .Select((b, i) => new IngestionRecord
            {
                Id = i + 1,
                DisplayName = b.Item1,
                IsAdventure = b.Item2,
                GameSystem = GameSystem.Cosmere,
                FilePath = "x.pdf",
            })
            .ToList();
        tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(books);
        foreach (var slug in new[] { "made-plot", "chasmfiend-magazine-2" })
            loc.FindCosmerePdfAsync(
                    Arg.Is<string>(k => k.Equals(slug, StringComparison.OrdinalIgnoreCase)), Arg.Any<CancellationToken>())
                .Returns(MakePdf());
        var session = new DbSessionContext(NullLogger<DbSessionContext>.Instance);
        var library = new BookLibrary(
            loc, ex, tracker, Options.Create(new IngestionOptions { BooksPath = _dir }),
            Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }),
            Substitute.For<ICosmereRecordStore>(), new FusionCache(new FusionCacheOptions()), session);
        var client = await BuildAsync(loc, ex, library: library, session: session);

        using var rows = new AssertionScope();
        // Admin first, so that the list a player gets is the one an admin filled.
        foreach (var admin in new[] { true, false })
        {
            client.DefaultRequestHeaders.Remove("X-Test-Admin");
            if (admin) client.DefaultRequestHeaders.Add("X-Test-Admin", "1");
            foreach (var (path, hidden) in new[]
            {
                ("made-plot/pdf-pages/1/image?size=cover", true),
                ("MADE-PLOT/pdf-pages/3/image", true),
                ("made-plot/pages/3/image", true),
                ("chasmfiend-magazine-2/pdf-pages/1/image?size=cover", false),
                ("chasmfiend-magazine-2/pdf-pages/17/image", false),
                ("chasmfiend-magazine-2/pdf-pages/18/image", true),
                ("Chasmfiend-Magazine-2/pages/21/image", true),
                ("chasmfiend-magazine-2/pages/22/image", false),
            })
            {
                var r = await client.GetAsync("/books/" + path, ct);
                r.StatusCode.Should().Be(admin || !hidden ? HttpStatusCode.OK : HttpStatusCode.NotFound, $"{path}, admin {admin}");
                if (r.StatusCode == HttpStatusCode.OK)
                    (r.Headers.CacheControl?.NoStore ?? false).Should().Be(hidden, $"kept by the browser: {path}");
            }
        }
    }

    [Fact]
    public async Task Not_signed_in_rejected()
    {
        var (loc, ex) = Fakes(MakePdf());
        var client = await BuildAsync(loc, ex);
        client.DefaultRequestHeaders.Remove("X-Test-User");
        (await client.GetAsync("/books/PHB/pdf", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await client.GetAsync("/books/PHB/pages/5/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await client.GetAsync("/books/PHB/pdf-pages/1/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}