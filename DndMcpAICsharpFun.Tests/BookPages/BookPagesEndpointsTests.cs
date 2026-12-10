using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.BookPages;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.BookPages;

public sealed class BookPagesEndpointsTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "book-pages-" + Path.GetRandomFileName());
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3];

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

    private async Task<HttpClient> BuildAsync(IBookFileLocator locator, IBookExtractorClient extractor, int globalLimit = 1000, int pageLimit = 1000)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(locator);
        builder.Services.AddSingleton(extractor);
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

    [Fact]
    public async Task Image_unknown_book_404()
    {
        var (loc, ex) = Fakes(MakePdf());
        (await (await BuildAsync(loc, ex)).GetAsync("/books/NOPE/pages/1/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Image_page_zero_404()
    {
        var (loc, ex) = Fakes(MakePdf());
        (await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pages/0/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Image_extractor_failure_404()
    {
        var (loc, ex) = Fakes(MakePdf());
        ex.GetPageImageAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns<byte[]>(_ => throw new HttpRequestException("boom"));
        (await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pages/5/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);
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
    }

    [Fact]
    public async Task PdfPage_defaults_to_page_size()
    {
        var (loc, ex) = Fakes(MakePdf());
        ex.GetPageJpegAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(Jpeg);
        var r = await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pdf-pages/3/image", TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.OK);
        await ex.Received(1).GetPageJpegAsync("phb.pdf", 3, "page", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PdfPage_unknown_size_404()
    {
        var (loc, ex) = Fakes(MakePdf());
        var r = await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pdf-pages/1/image?size=huge", TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.NotFound);
        await ex.DidNotReceiveWithAnyArgs().GetPageJpegAsync(default!, default, default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task PdfPage_unknown_book_404()
    {
        var (loc, ex) = Fakes(MakePdf());
        (await (await BuildAsync(loc, ex)).GetAsync("/books/NOPE/pdf-pages/1/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PdfPage_zero_404()
    {
        var (loc, ex) = Fakes(MakePdf());
        (await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pdf-pages/0/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PdfPage_extractor_failure_404()
    {
        var (loc, ex) = Fakes(MakePdf());
        ex.GetPageJpegAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns<byte[]>(_ => throw new HttpRequestException("boom"));
        (await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pdf-pages/5/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PdfPage_not_signed_in_rejected()
    {
        var (loc, ex) = Fakes(MakePdf());
        var client = await BuildAsync(loc, ex);
        client.DefaultRequestHeaders.Remove("X-Test-User");
        (await client.GetAsync("/books/PHB/pdf-pages/1/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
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
    public async Task Pdf_unknown_404()
    {
        var (loc, ex) = Fakes(null);
        (await (await BuildAsync(loc, ex)).GetAsync("/books/PHB/pdf", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Not_signed_in_rejected()
    {
        var (loc, ex) = Fakes(MakePdf());
        var client = await BuildAsync(loc, ex);
        client.DefaultRequestHeaders.Remove("X-Test-User");
        (await client.GetAsync("/books/PHB/pdf", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await client.GetAsync("/books/PHB/pages/5/image", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}