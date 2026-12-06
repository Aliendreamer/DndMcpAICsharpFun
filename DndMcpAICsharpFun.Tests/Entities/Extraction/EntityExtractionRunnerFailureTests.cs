using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Infrastructure.Ollama;
using DndMcpAICsharpFun.Tests;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Entities.Extraction;

/// <summary>
/// Pins the failure outcomes of <see cref="EntityExtractionRunner.ExtractOneAsync"/> for both the
/// content-first union path and the forced-type path (the extraction_failure error kind and text).
/// </summary>
public sealed class EntityExtractionRunnerFailureTests
{
    private static EntityExtractionRunner BuildRunner(IEntityExtractionLlmClient llm, EntityNameMatcher? matcher = null) =>
        new(
            candidateExtractor: new CandidateExtractor(
                llm: llm,
                promptBuilder: new ExtractionPromptBuilder(),
                chunker: new SemanticChunker(),
                merger: new EntityFieldMerger(),
                retry: new ExtractionRetryPolicy { MaxAttempts = 1 },
                options: Options.Create(new EntityExtractionOptions { MaxOutputTokensPerEntity = 4096 }),
                ollamaOpts: Options.Create(new OllamaOptions()),
                logger: NullLogger<CandidateExtractor>.Instance),
            logger: NullLogger<EntityExtractionRunner>.Instance,
            cascade: GroundingCascadeTestFactory.Inert(),
            matcher: matcher);

    private static DndMcpAICsharpFun.Domain.IngestionRecord Record() => new()
    {
        Id = 1,
        FilePath = "/dev/null",
        FileName = "test.pdf",
        FileHash = "h",
        Version = "5e",
        DisplayName = "Test Book",
    };

    private static IEntityExtractionLlmClient Failing(string? message)
    {
        var llm = Substitute.For<IEntityExtractionLlmClient>();
        llm.ExtractAsync(Arg.Any<ExtractionRequest>(), Arg.Any<CancellationToken>())
           .Returns(new ExtractionResponse(
               Success: false, ToolInput: null, StopReason: "error",
               InputTokens: 0, OutputTokens: 0, ErrorMessage: message, RawJson: null));
        return llm;
    }

    [Theory]
    [InlineData("timeout", "timeout")]
    [InlineData(null, "union extraction failed")]
    public async Task Union_failure_records_extraction_failure_with_the_error_text(string? llmError, string expectedDetail)
    {
        var candidate = new EntityCandidate(
            Type: EntityType.Item, DisplayName: "Ballista", Text: "A Large object with AC and HP.",
            Page: 1, TypePrior: new[] { EntityType.Item });
        var schemas = new Dictionary<EntityType, JsonElement> { [EntityType.Item] = JsonDocument.Parse("{}").RootElement.Clone() };

        var (envelope, error) = await BuildRunner(Failing(llmError)).ExtractOneAsync(
            Record(), candidate, id: "test.item.ballista", sourceBook: "Test", edition: "5e",
            schemas: schemas, ct: CancellationToken.None);

        envelope.Should().BeNull();
        error.Should().NotBeNull();
        error!.ErrorKind.Should().Be("extraction_failure");
        error.FieldPath.Should().Be("(extraction)");
        error.Detail.Should().Be(expectedDetail);
    }

    [Theory]
    [InlineData("timeout", "timeout")]
    [InlineData(null, "all chunks failed")]
    public async Task Forced_type_failure_records_extraction_failure_with_the_error_text(string? llmError, string expectedDetail)
    {
        // "Fireball" + Spell prior resolves to a forced Spell extraction via the real 5etools index.
        var matcher = new EntityNameMatcher(new EntityNameIndex(TestPaths.RepoFile("5etools")));
        var candidate = new EntityCandidate(
            Type: EntityType.Spell, DisplayName: "Fireball",
            Text: "A bright streak flashes to a point you choose, then blossoms into flame.",
            Page: 1, TypePrior: new[] { EntityType.Spell });
        var schemas = new Dictionary<EntityType, JsonElement> { [EntityType.Spell] = JsonDocument.Parse("{}").RootElement.Clone() };

        var (envelope, error) = await BuildRunner(Failing(llmError), matcher).ExtractOneAsync(
            Record(), candidate, id: "test.spell.fireball", sourceBook: "Test", edition: "5e",
            schemas: schemas, ct: CancellationToken.None);

        envelope.Should().BeNull();
        error.Should().NotBeNull();
        error!.ErrorKind.Should().Be("extraction_failure");
        error.FieldPath.Should().Be("(extraction)");
        error.Detail.Should().Be(expectedDetail);
    }
}