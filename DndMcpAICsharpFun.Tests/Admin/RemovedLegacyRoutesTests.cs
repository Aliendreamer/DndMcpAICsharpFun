using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Admin;

/// <summary>The legacy LLM-extraction and canonical-repair admin routes are gone and answer 404.</summary>
public sealed class RemovedLegacyRoutesTests
{
    private const string AdminKey = "test-key";

    [Theory]
    [InlineData("/admin/books/1/extract-entities")]
    [InlineData("/admin/books/1/reground-entities")]
    [InlineData("/admin/books/1/backfill-entities")]
    [InlineData("/admin/books/1/backfill-entities?type=Spell")]
    [InlineData("/admin/books/1/flag-unknown-entities")]
    [InlineData("/admin/canonical/fix-types")]
    [InlineData("/admin/canonical/normalize")]
    public async Task Removed_route_answers_404_with_a_valid_admin_key(string url)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(Substitute.For<IIngestionTracker>());
        builder.Services.AddSingleton(Substitute.For<IBookExtractorClient>());
        builder.Services.AddSingleton(Substitute.For<IIngestionQueue>());
        builder.Services.AddSingleton(Substitute.For<IBookDeletionService>());
        builder.Services.AddSingleton(new BookSourceRegistry(TestPaths.RepoFile("5etools/books.json")));
        builder.Services.AddSingleton(DndMcpAICsharpFun.Tests.Library.TestLibraryInvalidator.Create());
        builder.Services.AddScoped<BookRegistrationService>();
        builder.Services.Configure<AdminOptions>(o => o.ApiKey = AdminKey);
        builder.Services.Configure<IngestionOptions>(o => o.BooksPath = Path.GetTempPath());
        await using var app = builder.Build();
        app.MapGroup("/admin").MapBooksAdmin();
        await app.StartAsync(TestContext.Current.CancellationToken);

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("X-Admin-Api-Key", AdminKey);
        var response = await app.GetTestClient().SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
