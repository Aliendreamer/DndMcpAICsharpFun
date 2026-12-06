using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.Authority;
using DndMcpAICsharpFun.Infrastructure.Ollama;
using DndMcpAICsharpFun.Tests;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Entities.Extraction;

public sealed class EntityExtractionRunnerDeclineTests
{
    private static EntityExtractionRunner BuildRunner(
        IEntityExtractionLlmClient llm, GroundingCascade? cascade = null, EntityNameMatcher? matcher = null,
        IWebAuthorityReferee? referee = null) =>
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
            cascade: cascade ?? GroundingCascadeTestFactory.Inert(),
            matcher: matcher,
            referee: referee);

    private static DndMcpAICsharpFun.Domain.IngestionRecord Record() => new()
    {
        Id = 1,
        FilePath = "/dev/null",
        FileName = "test.pdf",
        FileHash = "h",
        Version = "5e",
        DisplayName = "Test Book",
    };

    private static void ReturnsToolInput(IEntityExtractionLlmClient llm, string json)
    {
        using var doc = JsonDocument.Parse(json);
        var clone = doc.RootElement.Clone();
        llm.ExtractAsync(Arg.Any<ExtractionRequest>(), Arg.Any<CancellationToken>())
           .Returns(new ExtractionResponse(
               Success: true, ToolInput: clone, StopReason: "tool_use",
               InputTokens: 0, OutputTokens: 0, ErrorMessage: null, RawJson: null));
    }

    [Fact]
    public async Task Model_decline_records_an_error_and_persists_no_entity()
    {
        // The model chose entityType:"none" and its `reason` is classification reasoning — exactly
        // the shape that used to be persisted as an empty Item shell with the reasoning as canonicalText.
        var llm = Substitute.For<IEntityExtractionLlmClient>();
        ReturnsToolInput(llm,
            """{"entityType":"none","reason":"the schema doesn't include an 'object' type, safer to classify as none"}""");

        var candidate = new EntityCandidate(
            Type: EntityType.Item, DisplayName: "Ballista", Text: "A Large object with AC and HP.",
            Page: 1, TypePrior: new[] { EntityType.Item });
        var schemas = new Dictionary<EntityType, JsonElement> { [EntityType.Item] = JsonDocument.Parse("{}").RootElement.Clone() };

        var (envelope, error) = await BuildRunner(llm).ExtractOneAsync(
            Record(), candidate, id: "test.item.ballista", sourceBook: "Test", edition: "5e",
            schemas: schemas, ct: CancellationToken.None);

        envelope.Should().BeNull("a declined candidate must NOT be persisted as an entity");
        error.Should().NotBeNull();
        error!.ErrorKind.Should().Be("extraction_declined");
        error.Detail.Should().Contain("object"); // the model reason is preserved for audit, not persisted as canonicalText
    }

    [Fact]
    public async Task Valid_typed_extraction_is_persisted_as_an_entity()
    {
        var llm = Substitute.For<IEntityExtractionLlmClient>();
        ReturnsToolInput(llm,
            """{"entityType":"Object","ac":[15],"hp":{"average":50,"formula":"unbroken"}}""");

        var candidate = new EntityCandidate(
            Type: EntityType.Object, DisplayName: "Ballista", Text: "A Large object. Armor Class 15. Hit Points 50.",
            Page: 1, TypePrior: new[] { EntityType.Object });
        var schemas = new Dictionary<EntityType, JsonElement> { [EntityType.Object] = JsonDocument.Parse("{}").RootElement.Clone() };

        var (envelope, error) = await BuildRunner(llm).ExtractOneAsync(
            Record(), candidate, id: "test.object.ballista", sourceBook: "Test", edition: "5e",
            schemas: schemas, ct: CancellationToken.None);

        error.Should().BeNull();
        envelope.Should().NotBeNull("a typed extraction with real fields must be persisted");
        envelope!.Type.Should().Be(EntityType.Object);
        envelope.Fields.TryGetProperty("ac", out _).Should().BeTrue();

        // Task 6: disposition now comes from the shared GroundingCascade (Tier 0 short-circuit) —
        // preserves the pre-cascade behavior for a Tier-0-grounded, confident, clean-named entity.
        envelope.Disposition.Should().Be(EntityDisposition.Accepted);
        envelope.NeedsReview.Should().BeFalse();

        // extraction-authority-ladder T3 chunk A: no matcher, isOfficial defaults false ->
        // a keyless-book admitted entity is labeled homebrew (the default until the Tier-3 web
        // referee, a later chunk, upgrades it to verified-thirdparty on a confirming hit).
        envelope.Authority.Should().Be("homebrew");
    }

    [Fact]
    public async Task Official_book_admitted_nonmatch_entity_has_canon_unindexed_authority()
    {
        // Same shape as the keyless case above, but isOfficial:true and no 5etools match ->
        // canon-unindexed (an official book's own book-derived admission, not a 5etools hit).
        var llm = Substitute.For<IEntityExtractionLlmClient>();
        ReturnsToolInput(llm,
            """{"entityType":"Object","ac":[15],"hp":{"average":50,"formula":"unbroken"}}""");

        var candidate = new EntityCandidate(
            Type: EntityType.Object, DisplayName: "Ballista", Text: "A Large object. Armor Class 15. Hit Points 50.",
            Page: 1, TypePrior: new[] { EntityType.Object });
        var schemas = new Dictionary<EntityType, JsonElement> { [EntityType.Object] = JsonDocument.Parse("{}").RootElement.Clone() };

        var (envelope, error) = await BuildRunner(llm).ExtractOneAsync(
            Record(), candidate, id: "test.object.ballista", sourceBook: "Test", edition: "5e",
            schemas: schemas, ct: CancellationToken.None, isOfficial: true);

        error.Should().BeNull();
        envelope.Should().NotBeNull();
        envelope!.Authority.Should().Be("canon-unindexed");
    }

    [Fact]
    public async Task Fivetools_matched_entity_has_canon_authority()
    {
        // A real matcher (the actual 5etools index) resolves "Fireball" + Spell prior to a
        // same-prior Force with a canonical name -> Matched5Etools -> Authority "canon", regardless
        // of isOfficial (a genuine 5etools hit is canon whether the source book is official or not).
        var matcher = new EntityNameMatcher(new EntityNameIndex(TestPaths.RepoFile("5etools")));
        var llm = Substitute.For<IEntityExtractionLlmClient>();
        ReturnsToolInput(llm, """{"level":3}""");

        var candidate = new EntityCandidate(
            Type: EntityType.Spell, DisplayName: "Fireball",
            Text: "A bright streak flashes to a point you choose, then blossoms into flame.",
            Page: 1, TypePrior: new[] { EntityType.Spell });
        var schemas = new Dictionary<EntityType, JsonElement> { [EntityType.Spell] = JsonDocument.Parse("{}").RootElement.Clone() };

        var (envelope, error) = await BuildRunner(llm, matcher: matcher).ExtractOneAsync(
            Record(), candidate, id: "test.spell.fireball", sourceBook: "Test", edition: "5e",
            schemas: schemas, ct: CancellationToken.None);

        error.Should().BeNull();
        envelope.Should().NotBeNull();
        envelope!.Authority.Should().Be("canon");
    }

    [Fact]
    public async Task Keyless_admitted_entity_confirmed_by_referee_is_verified_thirdparty()
    {
        // extraction-authority-ladder T3 chunk B: a keyless-book admitted entity (no 5etools match,
        // not official) whose name the web referee confirms on an authoritative hit is upgraded from
        // the homebrew default to verified-thirdparty. The entity is kept either way (never dropped).
        var llm = Substitute.For<IEntityExtractionLlmClient>();
        ReturnsToolInput(llm,
            """{"entityType":"Object","ac":[15],"hp":{"average":50,"formula":"unbroken"}}""");

        var referee = Substitute.For<IWebAuthorityReferee>();
        referee.IsAuthoritativeAsync(Arg.Any<string>(), Arg.Any<EntityType>(), Arg.Any<CancellationToken>())
               .Returns(true);

        var candidate = new EntityCandidate(
            Type: EntityType.Object, DisplayName: "Ballista", Text: "A Large object. Armor Class 15. Hit Points 50.",
            Page: 1, TypePrior: new[] { EntityType.Object });
        var schemas = new Dictionary<EntityType, JsonElement> { [EntityType.Object] = JsonDocument.Parse("{}").RootElement.Clone() };

        var (envelope, error) = await BuildRunner(llm, referee: referee).ExtractOneAsync(
            Record(), candidate, id: "test.object.ballista", sourceBook: "Test", edition: "5e",
            schemas: schemas, ct: CancellationToken.None);

        error.Should().BeNull();
        envelope.Should().NotBeNull("a confirmed keyless entity is kept");
        envelope!.Authority.Should().Be("verified-thirdparty");
    }

    [Fact]
    public async Task Keyless_admitted_entity_missed_by_referee_stays_homebrew_and_is_kept()
    {
        // A referee miss NEVER drops the entity — it just leaves the homebrew label.
        var llm = Substitute.For<IEntityExtractionLlmClient>();
        ReturnsToolInput(llm,
            """{"entityType":"Object","ac":[15],"hp":{"average":50,"formula":"unbroken"}}""");

        var referee = Substitute.For<IWebAuthorityReferee>();
        referee.IsAuthoritativeAsync(Arg.Any<string>(), Arg.Any<EntityType>(), Arg.Any<CancellationToken>())
               .Returns(false);

        var candidate = new EntityCandidate(
            Type: EntityType.Object, DisplayName: "Ballista", Text: "A Large object. Armor Class 15. Hit Points 50.",
            Page: 1, TypePrior: new[] { EntityType.Object });
        var schemas = new Dictionary<EntityType, JsonElement> { [EntityType.Object] = JsonDocument.Parse("{}").RootElement.Clone() };

        var (envelope, error) = await BuildRunner(llm, referee: referee).ExtractOneAsync(
            Record(), candidate, id: "test.object.ballista", sourceBook: "Test", edition: "5e",
            schemas: schemas, ct: CancellationToken.None);

        error.Should().BeNull();
        envelope.Should().NotBeNull("a referee miss labels, it does not drop");
        envelope!.Authority.Should().Be("homebrew");
    }

    [Fact]
    public async Task Ungrounded_fields_with_judge_off_are_NeedsReview_not_Ungrounded()
    {
        // The model fabricates fields with no support anywhere in the source prose. Extraction time
        // keeps the grounding judge disabled (Task 7 threads the real per-run flag through), so the
        // cascade can only reach GroundingStatus.Uncertain here — never a judge-confirmed Ungrounded.
        // This preserves the pre-cascade HasGroundedContent-era behavior: ungrounded -> NeedsReview.
        var llm = Substitute.For<IEntityExtractionLlmClient>();
        ReturnsToolInput(llm,
            """{"entityType":"Object","ac":[999],"hp":{"average":12345,"formula":"totally-fabricated"}}""");

        var candidate = new EntityCandidate(
            Type: EntityType.Object, DisplayName: "Ballista", Text: "A Large object with no stats given here.",
            Page: 1, TypePrior: new[] { EntityType.Object });
        var schemas = new Dictionary<EntityType, JsonElement> { [EntityType.Object] = JsonDocument.Parse("{}").RootElement.Clone() };

        var (envelope, error) = await BuildRunner(llm).ExtractOneAsync(
            Record(), candidate, id: "test.object.ballista", sourceBook: "Test", edition: "5e",
            schemas: schemas, ct: CancellationToken.None);

        error.Should().BeNull();
        envelope.Should().NotBeNull();
        envelope!.Disposition.Should().Be(EntityDisposition.NeedsReview);
        envelope.NeedsReview.Should().BeTrue();
    }


    [Fact]
    public async Task ExtractOneAsync_systemPromptOverride_threads_through_to_the_union_call()
    {
        // automatic-decline-recovery Task 1: ExtractOneAsync's optional trailing systemPromptOverride
        // must reach CandidateExtractor.ExtractUnionAsync's system prompt unchanged. Rule prior (not
        // gated, no object/monster/magic-item text signature) so DeterministicTypeResolver defers to
        // the content-first union call instead of a ForceType shortcut.
        var capturedSystemPrompts = new List<string>();
        var llm = Substitute.For<IEntityExtractionLlmClient>();
        using var resp = JsonDocument.Parse("""{"entityType":"Rule","name":"Grappling"}""");
        llm.ExtractAsync(Arg.Any<ExtractionRequest>(), Arg.Any<CancellationToken>())
           .Returns(ci =>
           {
               capturedSystemPrompts.Add(ci.Arg<ExtractionRequest>().SystemPrompt);
               return new ExtractionResponse(
                   Success: true, ToolInput: resp.RootElement.Clone(), StopReason: "tool_use",
                   InputTokens: 0, OutputTokens: 0, ErrorMessage: null, RawJson: null);
           });

        var candidate = new EntityCandidate(
            Type: EntityType.Rule, DisplayName: "Grappling",
            Text: "When you attempt to grapple a creature, you use your action and one of your free " +
                  "hands to make a grapple check contested by the target's ability check.",
            Page: 1, TypePrior: new[] { EntityType.Rule });
        var schemas = new Dictionary<EntityType, JsonElement> { [EntityType.Rule] = JsonDocument.Parse("{}").RootElement.Clone() };

        const string overridePrompt = "RECOVERY_OVERRIDE_MARKER: classify as Rule or Lore.";

        var (envelope, error) = await BuildRunner(llm).ExtractOneAsync(
            Record(), candidate, id: "test.rule.grappling", sourceBook: "Test", edition: "5e",
            schemas: schemas, ct: CancellationToken.None, systemPromptOverride: overridePrompt);

        error.Should().BeNull();
        envelope.Should().NotBeNull();
        capturedSystemPrompts.Should().ContainSingle().Which.Should().Be(overridePrompt);
    }
}