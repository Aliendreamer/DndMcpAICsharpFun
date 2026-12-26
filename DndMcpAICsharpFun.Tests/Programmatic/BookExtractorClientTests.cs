using System.Net;
using System.Text;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Programmatic;

public class BookExtractorClientTests
{
    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<(HttpMethod Method, string Uri, string? Body)> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(ct);
            Requests.Add((request.Method, request.RequestUri!.PathAndQuery, body));
            return respond(request);
        }
    }

    private static HttpResponseMessage Json(HttpStatusCode code, string json) =>
        new(code) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private static BookExtractorClient Client(StubHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("http://extractor:8000") });

    [Fact]
    public async Task Client_parses_result()
    {
        const string result = """
        {"entities":[{"id":"mm14.monster.goblin","type":"Monster","name":"Goblin","page":166,
          "canonicalText":"Goblin text","fields":{"cr":"1/4"},
          "checks":[{"name":"hp-formula","passed":false,"reason":"mismatch"}],
          "provenance":{"pages":[{"page":166,"boxes":[{"x0":1.5,"y0":2.25,"x1":300.0,"y1":400.75}]}]}}],
         "report":{"pages":1}}
        """;
        var handler = new StubHandler(_ => Json(HttpStatusCode.OK, result));

        var r = await Client(handler).GetResultAsync("job1", CancellationToken.None);

        handler.Requests.Single().Uri.Should().Be("/jobs/job1/result");
        var e = r.Entities.Single();
        e.Id.Should().Be("mm14.monster.goblin");
        e.Type.Should().Be(EntityType.Monster);
        e.Page.Should().Be(166);
        e.Fields.GetProperty("cr").GetString().Should().Be("1/4");
        e.Checks.Single().Should().Be(new EntityCheck("hp-formula", false, "mismatch"));
        e.Provenance.Pages.Single().Boxes.Single().Should().Be(new PageBox(1.5, 2.25, 300.0, 400.75));
        r.Report.GetProperty("pages").GetInt32().Should().Be(1);
    }

    [Fact]
    public async Task Client_defaults_missing_checks_and_provenance()
    {
        var handler = new StubHandler(_ => Json(HttpStatusCode.OK, """
            {"entities":[{"id":"x","type":"Spell","name":"X","page":null,"canonicalText":"t","fields":{},
              "checks":null}],"report":{}}
            """));

        var e = (await Client(handler).GetResultAsync("j", CancellationToken.None)).Entities.Single();

        e.Checks.Should().BeEmpty();
        e.Provenance.Pages.Should().BeEmpty();
        OverrideMerger.Apply([], EntityOverrides.Empty).Entities.Should().BeEmpty();
    }

    [Fact]
    public async Task Client_page_calls_escape_the_path_and_return_what_came_back()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent([1, 2, 3]),
        });
        var bytes = await Client(handler).GetPageImageAsync("a b.pdf", 7, CancellationToken.None);
        bytes.Should().Equal(1, 2, 3);
        handler.Requests.Single().Uri.Should().Be("/page-image?pdfPath=a%20b.pdf&page=7");

        handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent([4, 5]),
        });
        bytes = await Client(handler).GetPageJpegAsync("a b.pdf", 2, "cover", CancellationToken.None);
        bytes.Should().Equal(4, 5);
        handler.Requests.Single().Uri.Should().Be("/page-image?pdfPath=a%20b.pdf&page=2&size=cover");

        handler = new StubHandler(_ => Json(HttpStatusCode.OK, """{"pages":321}"""));
        var n = await Client(handler).GetPageCountAsync("a b.pdf", CancellationToken.None);
        n.Should().Be(321);
        handler.Requests.Single().Uri.Should().Be("/page-count?pdfPath=a%20b.pdf");
    }

    [Fact]
    public async Task Client_submit_and_status()
    {
        var handler = new StubHandler(req => req.Method == HttpMethod.Post
            ? Json(HttpStatusCode.Accepted, """{"jobId":"abc"}""")
            : Json(HttpStatusCode.OK, """{"status":"running","pagesDone":3,"pagesTotal":10}"""));
        var client = Client(handler);

        var id = await client.SubmitAsync("mm.pdf", "mm14", CancellationToken.None);
        var status = await client.GetStatusAsync(id, CancellationToken.None);

        id.Should().Be("abc");
        handler.Requests[0].Body.Should().Contain("\"pdfPath\":\"mm.pdf\"").And.Contain("\"bookSlug\":\"mm14\"");
        status.Status.Should().Be("running");
        status.PagesDone.Should().Be(3);
        status.PagesTotal.Should().Be(10);
        status.Error.Should().BeNull();
    }

    // The extractor refuses a job that names no game, and reads a Cosmere book only as a "reading".
    [Fact]
    public async Task Every_job_names_its_game_and_a_reading_has_its_own_kind()
    {
        var handler = new StubHandler(_ => Json(HttpStatusCode.Accepted, "{\"jobId\":\"j9\"}"));
        var client = Client(handler);

        await client.SubmitAsync("mm.pdf", "mm14", TestContext.Current.CancellationToken);
        await client.SubmitBlocksAsync("mm.pdf", TestContext.Current.CancellationToken);
        await client.SubmitReadingAsync("w.pdf", "some-world", TestContext.Current.CancellationToken);

        handler.Requests[0].Body.Should().Contain("\"game\":\"dnd\"");
        handler.Requests[1].Body.Should().Contain("\"game\":\"dnd\"");
        handler.Requests[2].Body.Should().Contain("\"game\":\"cosmere\"").And.Contain("\"kind\":\"reading\"").And.NotContain("types");
    }

    [Fact]
    public async Task SubmitBlocks_sends_blocks_kind_and_slug()
    {
        var handler = new StubHandler(_ => Json(HttpStatusCode.Accepted, "{\"jobId\":\"j9\"}"));

        var id = await Client(handler).SubmitBlocksAsync("x/xge.pdf", CancellationToken.None);

        id.Should().Be("j9");
        var req = handler.Requests.Single();
        req.Uri.Should().Be("/jobs");
        req.Body.Should().Contain("\"kind\":\"blocks\"").And.Contain("\"bookSlug\":\"xge\"").And.Contain("\"pdfPath\":\"x/xge.pdf\"");
    }

    [Fact]
    public async Task Either_job_refused_with_409_says_the_extractor_is_busy()
    {
        var handler = new StubHandler(_ => Json(HttpStatusCode.Conflict, "{\"detail\":\"a job is already running\"}"));
        var client = Client(handler);

        foreach (var submit in new Func<Task<string>>[]
                 {
                     () => client.SubmitBlocksAsync("xge.pdf", CancellationToken.None),
                     () => client.SubmitAsync("xge.pdf", "xge", CancellationToken.None),
                 })
            await submit.Should().ThrowAsync<BookExtractorBusyException>();
    }

    [Fact]
    public async Task GetBlocksResult_parses_items()
    {
        var handler = new StubHandler(_ => Json(HttpStatusCode.OK,
            "{\"items\":[{\"type\":\"section_header\",\"text\":\"A\",\"page\":2,\"level\":1},{\"type\":\"text\",\"text\":\"b\",\"page\":2,\"level\":null}]}"));

        var r = await Client(handler).GetBlocksResultAsync("j9", CancellationToken.None);

        handler.Requests.Single().Uri.Should().Be("/jobs/j9/result");
        r.Items.Should().Equal(new ExtractorBlockItem("section_header", "A", 2, 1), new ExtractorBlockItem("text", "b", 2, null));
    }

    [Fact]
    public async Task GetBlocksResult_null_items_throws_clear_error()
    {
        var handler = new StubHandler(_ => Json(HttpStatusCode.OK, "{}"));

        var act = () => Client(handler).GetBlocksResultAsync("j9", CancellationToken.None);

        (await act.Should().ThrowAsync<InvalidOperationException>()).WithMessage("Extractor returned no blocks result.");
    }
}