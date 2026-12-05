using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.Authority;

namespace DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

/// <summary>
/// Runs the LLM-backed extraction for a SINGLE candidate: deterministic type resolution,
/// forced-type or content-first union extraction, envelope construction, and Tier-0 grounding.
/// Shared by the orchestrator's full and errors-only run modes; produces exactly one of an
/// <see cref="EntityEnvelope"/> or an <see cref="ExtractionErrorEntry"/> per candidate.
/// </summary>
public sealed class EntityExtractionRunner(
    CandidateExtractor candidateExtractor,
    ILogger<EntityExtractionRunner> logger,
    IGroundingCascade cascade,
    EntityNameMatcher? matcher = null,
    IWebAuthorityReferee? referee = null)
{
    private readonly EntityNameMatcher? _matcher = matcher;
    private readonly IWebAuthorityReferee? _referee = referee;

    /// <summary>
    /// Shared per-candidate extraction pipeline used by both full and errors-only run modes.
    /// Returns either a successfully built <see cref="EntityEnvelope"/> or an <see cref="ExtractionErrorEntry"/>;
    /// exactly one of the two tuple members is non-null. The <paramref name="id"/> must have been
    /// computed via <see cref="ExtractionEntityIds.RecordedEntityId"/> so it matches the id used for
    /// checkpoint/retry membership tests.
    /// </summary>
    public async Task<(EntityEnvelope? Envelope, ExtractionErrorEntry? Error)> ExtractOneAsync(
        DndMcpAICsharpFun.Domain.IngestionRecord record,
        EntityCandidate candidate,
        string id,
        string sourceBook,
        string edition,
        Dictionary<EntityType, JsonElement> schemas,
        CancellationToken ct,
        bool isOfficial = false,
        string? systemPromptOverride = null)
    {
        // Offer only prior types that actually have a schema. If none do, it is a configuration
        // problem (no_schema), recorded without an LLM call.
        var availablePrior = candidate.TypePrior.Where(schemas.ContainsKey).ToList();
        if (availablePrior.Count == 0)
        {
            logger.LogWarning(
                "No schema for any prior type of candidate {Name}; recording no_schema",
                candidate.DisplayName);
            return (null, new ExtractionErrorEntry(
                SourceEntityId: id,
                FieldPath: "(type)",
                MissingTargetId: string.Empty,
                ErrorKind: "no_schema",
                Detail: $"No JSON schema for any prior type of {candidate.DisplayName}"));
        }

        var displayName = NormalizeDisplayName(candidate.DisplayName);

        // Deterministic type resolution before the content-first union. Drop/Decline candidates are
        // handled upstream; only ForceType/Defer reach here. A forced type extracts with that
        // type's schema directly; Defer uses the union below.
        var resolution = DeterministicTypeResolver.Resolve(candidate, _matcher, isOfficial);

        // When the 5etools matcher supplies a canonical name, use it for both the entity's
        // display name and ID so the canonical JSON reflects the authoritative 5etools spelling
        // rather than the raw (often all-caps) heading text.
        if (resolution.Outcome == DeterministicOutcome.ForceType && resolution.CanonicalName is { } cn)
        {
            displayName = NormalizeDisplayName(cn);
            id = EntityIdSlug.For(ExtractionEntityIds.BookKey(record), resolution.ForcedType, cn);
        }

        if (resolution.Outcome == DeterministicOutcome.ForceType &&
            schemas.TryGetValue(resolution.ForcedType, out var forcedSchema))
        {
            var forced = await candidateExtractor.ExtractFieldsAsync(
                record, candidate with { Type = resolution.ForcedType }, forcedSchema, ct);

            // No catch-all arm: FieldsExtraction is a union, so the compiler proves both cases are handled.
            return forced switch
            {
                FieldsExtractionFailed failed => ForcedFailure(failed, candidate, resolution.ForcedType, id),
                ExtractedFields extracted => (await BuildTypedEnvelope(
                    id, resolution.ForcedType, displayName, sourceBook, edition, candidate,
                    CandidateExtractor.StripConfidence(extracted.Fields), ConfidenceOf(extracted.Fields),
                    resolution.Matched5Etools, isOfficial, ct), null),
            };
        }

        var result = await candidateExtractor.ExtractUnionAsync(record, candidate, availablePrior, schemas, ct, systemPromptOverride);

        // No catch-all arm: UnionExtraction is a union, so the compiler proves every case is handled.
        return result switch
        {
            FailedExtraction failed => UnionFailure(failed, candidate, id),
            DeclinedExtraction declined => UnionDecline(declined, id),
            TypedExtraction typed => (await BuildTypedEnvelope(id, typed.Type, displayName, sourceBook, edition, candidate, typed.Fields, typed.Confidence, resolution.Matched5Etools, isOfficial, ct), null),
        };
    }

    private (EntityEnvelope? Envelope, ExtractionErrorEntry? Error) ForcedFailure(
        FieldsExtractionFailed failed, EntityCandidate candidate, EntityType forcedType, string id)
    {
        logger.LogWarning(
            "Forced {Type} extraction failed for '{Name}' (page {Page}): {Error}",
            forcedType, candidate.DisplayName, candidate.Page, failed.Error);
        return (null, new ExtractionErrorEntry(
            SourceEntityId: id, FieldPath: "(extraction)", MissingTargetId: string.Empty,
            ErrorKind: "extraction_failure", Detail: failed.Error));
    }

    private static string? ConfidenceOf(JsonElement fields)
        => fields.TryGetProperty("confidence", out var fcp) ? fcp.GetString() : null;

    private (EntityEnvelope? Envelope, ExtractionErrorEntry? Error) UnionFailure(
        FailedExtraction failed, EntityCandidate candidate, string id)
    {
        logger.LogWarning(
            "Union extraction failed for '{Name}' (page {Page}): {Error}",
            candidate.DisplayName, candidate.Page, failed.Error);
        return (null, new ExtractionErrorEntry(
            SourceEntityId: id,
            FieldPath: "(extraction)",
            MissingTargetId: string.Empty,
            ErrorKind: "extraction_failure",
            Detail: failed.Error));
    }

    // The model chose the `none` branch — it could not confidently extract an entity.
    // Record it as a re-triable extraction decline (errors.json) instead of persisting an
    // empty entity whose canonicalText would be the model's classification reasoning
    // (the reasoning-leak defect). An errorsOnly retry re-processes it.
    private static (EntityEnvelope? Envelope, ExtractionErrorEntry? Error) UnionDecline(
        DeclinedExtraction declined, string id) =>
        (null, new ExtractionErrorEntry(
            SourceEntityId: id,
            FieldPath: "(extraction)",
            MissingTargetId: string.Empty,
            ErrorKind: "extraction_declined",
            Detail: declined.Reason ?? "model declined (entityType:none)"));

    // Builds a typed entity envelope, deriving the disposition from the shared GroundingCascade
    // (Tier 0 field-text match, escalating to Tier 1/2 only when Tier 0 fails) plus name/confidence.
    // The Id keeps the keyword-primary type for stable checkpoint/resume identity (design.md §F);
    // the authoritative type is the Type field.
    private async Task<EntityEnvelope> BuildTypedEnvelope(
        string id, EntityType type, string displayName, string sourceBook, string edition,
        EntityCandidate candidate, JsonElement fields, string? confidence,
        bool matched5etools, bool isOfficial, CancellationToken ct)
    {
        // Authority label (extraction-authority-ladder T3):
        //   matched the 5etools index               -> canon
        //   official book, no match (book-admitted)  -> canon-unindexed
        //   keyless book, no match (book-admitted)   -> the refute-biased web referee decides:
        //                                               verified-thirdparty on a confirming
        //                                               authoritative hit, else homebrew. The
        //                                               referee makes no web call when its toggle
        //                                               is off (→ homebrew) and NEVER drops the
        //                                               entity — a miss is a label, not a removal.
        string authority;
        if (matched5etools)
        {
            authority = "canon";
        }
        else if (isOfficial)
        {
            authority = "canon-unindexed";
        }
        else
        {
            var verified = _referee is not null
                && await _referee.IsAuthoritativeAsync(displayName, type, ct);
            authority = verified ? "verified-thirdparty" : "homebrew";
        }

        var provisional = new EntityEnvelope(
            Id: id,
            Type: type,
            Name: displayName,
            SourceBook: sourceBook,
            Edition: edition,
            Page: candidate.Page,
            FirstAppearedIn: new FirstAppearance(sourceBook, edition, candidate.Page),
            RevisedIn: Array.Empty<Revision>(),
            SettingTags: Array.Empty<string>(),
            CanonicalText: string.Empty,
            Fields: fields,
            Authority: authority,
            NeedsReview: false,
            Disposition: EntityDisposition.Accepted);

        // judgeEnabled is hardcoded false here: normal extraction runs keep Tier 2 (the LLM judge)
        // off. With the judge disabled, GroundingCascade.GradeAsync also skips Tier 1 (the
        // embed + Qdrant round trip) whenever Tier 0 fails, since Tier 1 alone can never change a
        // judge-off verdict — so the common extraction path only pays Tier 0's cost, cheaper than
        // the pre-cascade baseline, not merely "unchanged" from it. The backlog grounding pass
        // (Task 7) re-grades existing entities with judgeEnabled: true threaded through from its
        // own run options, which is what actually exercises Tier 1/2.
        var verdict = await cascade.GradeAsync(provisional, candidate.Text, judgeEnabled: false, ct);
        var disposition = ExtractionDispositionPolicy.Derive(verdict, displayName, confidence);

        return provisional with
        {
            NeedsReview = disposition != EntityDisposition.Accepted,
            Disposition = disposition,
        };
    }

    // Title-case clean all-caps display names before they become entity names + feed the heuristic.
    private static string NormalizeDisplayName(string displayName)
        => EntityNameNormalizer.TryNormalizeHeading(displayName, out var n) ? n : displayName;
}