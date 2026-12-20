using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using AwesomeAssertions;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Ingestion;

public sealed class BlockSourceRegistrationTests
{
    private static ServiceProvider Build(string? blockSource)
    {
        var values = new Dictionary<string, string?>();
        if (blockSource is not null)
            values["Ingestion:BlockSource"] = blockSource;
        var config = new ConfigurationBuilder().AddInMemoryCollection(values).Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(config);
        services.AddLogging();
        services.AddOptions<DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.EntityExtractionOptions>();
        services.AddIngestionPipeline();
        return services.BuildServiceProvider();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("MinerU")]
    public void MinerU_or_unset_resolves_the_cached_converter(string? value)
    {
        using var sp = Build(value);
        sp.GetRequiredService<IPdfStructureConverter>().Should().BeOfType<PdfConversionDiskCache>();
    }

    [Fact]
    public void BookExtractor_resolves_the_uncached_extractor_converter()
    {
        using var sp = Build("BookExtractor");
        sp.GetRequiredService<IPdfStructureConverter>().Should().BeOfType<BookExtractorStructureConverter>();
    }

    [Fact]
    public void Unknown_value_fails_options_validation()
    {
        using var sp = Build("Docling");
        var act = () => sp.GetRequiredService<IOptions<IngestionOptions>>().Value;
        act.Should().Throw<Exception>();
    }
}
