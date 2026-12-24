using System.Net;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Retrieval;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public sealed class RetrievalEndpointsTests : IAsyncLifetime
{
    private const string ValidApiKey = "test-key";

    private WebApplication _app = null!;
    private HttpClient _client = null!;
    private IRagRetrievalService _retrievalService = null!;

    private static ChunkMetadata MakeMetadata() => new(
        SourceBook: "PHB",
        Version: DndVersion.Edition2024,
        Category: ContentCategory.Spell,
        EntityName: "Fireball",
        Chapter: "Spells",
        PageNumber: 42,
        ChunkIndex: 0);

    public async ValueTask InitializeAsync()
    {
        _retrievalService = Substitute.For<IRagRetrievalService>();

        _retrievalService
            .SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IList<RetrievalResult>>(
                [new RetrievalResult("Some text", MakeMetadata(), 0.9f)]));

        _retrievalService
            .SearchDiagnosticAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IList<RetrievalDiagnosticResult>>(
                [new RetrievalDiagnosticResult("Some text", MakeMetadata(), 0.9f, "point-1")]));

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(_retrievalService);
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.Configure<AdminOptions>(o => o.ApiKey = ValidApiKey);

        _app = builder.Build();

        _app.UseWhen(
            ctx => ctx.Request.Path.StartsWithSegments("/admin"),
            adminApp => adminApp.UseMiddleware<AdminApiKeyMiddleware>()
        );

        _app.MapRetrievalEndpoints();

        await _app.StartAsync();
        _client = _app.GetTestClient();
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
    }

    [Fact]
    public async Task Search_needs_a_query_parses_its_filters_and_the_diagnostic_search_needs_the_key()
    {
        var response = await _client.GetAsync("/retrieval/search", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        response = await _client.GetAsync("/retrieval/search?q=fireball&version=Edition2024&category=Spell", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.NotEmpty(body);
        await _retrievalService.Received(1).SearchAsync(
            Arg.Is<RetrievalQuery>(q =>
                q.QueryText == "fireball" &&
                q.Version == DndVersion.Edition2024 &&
                q.Category == ContentCategory.Spell),
            Arg.Any<CancellationToken>());

        _retrievalService.ClearReceivedCalls();
        response = await _client.GetAsync("/retrieval/search?q=fireball&version=invalid&category=invalid", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _retrievalService.Received(1).SearchAsync(
            Arg.Is<RetrievalQuery>(q =>
                q.QueryText == "fireball" &&
                q.Version == null &&
                q.Category == null),
            Arg.Any<CancellationToken>());

        response = await _client.GetAsync("/admin/retrieval/search?q=fireball", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        await _retrievalService.DidNotReceive().SearchDiagnosticAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>());

        var request = new HttpRequestMessage(HttpMethod.Get, "/admin/retrieval/search?q=fireball");
        request.Headers.Add("X-Admin-Api-Key", ValidApiKey);
        response = await _client.SendAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _retrievalService.Received(1).SearchDiagnosticAsync(
            Arg.Any<RetrievalQuery>(),
            Arg.Any<CancellationToken>());
    }
}