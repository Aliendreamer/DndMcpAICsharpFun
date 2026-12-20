using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;

using AwesomeAssertions;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Ingestion;

public sealed class StructureConverterRegistrationTests
{
    [Fact]
    public void Structure_converter_is_the_book_extractor()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(config);
        services.AddLogging();
        services.AddOptions<DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.EntityExtractionOptions>();
        services.AddIngestionPipeline();
        using var sp = services.BuildServiceProvider();

        sp.GetRequiredService<IPdfStructureConverter>().Should().BeOfType<BookExtractorStructureConverter>();
    }
}
