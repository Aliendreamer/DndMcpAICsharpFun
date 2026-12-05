# C# 15 candidates (union types and closed hierarchies)

Recon for meai-adoption D4. Read-only scan of `Domain/`, `Features/`, `Infrastructure/`, `Extensions/`
(not tests, not `Tools/`). Conversions are NOT done; the owner approves the list first (task 1.3).

## What shipped in .NET 11 GA (verified with SDK 11.0.100 and a scratch project)

Both features compile with `net11.0` and the default language version; no `LangVersion=preview` needed.

- **Union declaration**: `public union Result(Ok, Err);` The case types are listed in the parentheses and can be
  any types (records, classes, structs). Nullable case types and `null` handling follow the usual rules
  (`Result? n = null` works). Implicit conversion from each case type to the union exists, so
  `Result r = new Ok("x");` compiles.
- **Union exhaustiveness**: `r switch { Ok o => ..., Err e => ... }` is checked. Dropping an arm gives
  warning CS8509 ("pattern 'Err' is not covered"), which this repo turns into an error
  (`TreatWarningsAsErrors`). So a `_ => throw` arm is no longer needed.
- **Union members**: `r.Value` returns the boxed case object (`object?`); the union cannot have instance fields
  (ERR_InstanceFieldInUnion). Unions can be partial.
- **Closed hierarchy**: `public closed record Shape;` plus `record Circle(...) : Shape;`. A closed type is
  implicitly abstract (writing `abstract` too is error CS9384). Switch over the base type is exhaustive over the
  derived types, same CS8509 warning. The derived types must live in the same assembly as the base
  (ERR_ClosedBaseTypeBaseFromOtherAssembly). This repo is one assembly, so that is fine.
- **System.Text.Json, union**: serializing a union writes the underlying case value only, so
  `Serialize(r)` for `Ok("x")` is `{"V":"x"}`, identical to serializing the case record directly. Deserializing
  fails with `JsonException` ("ambiguous for union type ... specify a custom type classifier") when more than one
  case can take the JSON value type. A custom classifier or converter is needed to read a union.
- **System.Text.Json, closed record**: with no attributes, `Serialize<Shape>(new Circle(1))` writes `{}` (the
  declared-type behaviour, same as an ordinary abstract base). Plain `[JsonPolymorphic]` / `[JsonDerivedType]`
  on the closed base works as before: `{"kind":"circle","R":1}` and round-trips. Closed gives no automatic
  discriminator.

Net effect: unions and closed types give compile-time exhaustiveness. They do not give free JSON polymorphism, so
anything that is read back from JSON stays on the existing attributes or a hand-written classifier.

## Scan result

The codebase is already disciplined here, so there are few real candidates. Findings of each kind:

- Abstract record/class families: 3 total. `BookRegistrationResult` (closed-set, hand-rolled), `PostSwapException`
  (exception family, not a union), `FivetoolsMapperBase` (open extension point, not a closed set).
- `_ => throw` / `default: throw`: only 3 sites. 2 in `CraftingMath` over an enum, 1 in `IngestionQueueWorker`
  over an enum. Enum switches are NOT covered by this feature (enums are not unions); see "leave".
- `JsonPolymorphic` / `JsonDerivedType`: none in the scanned folders.
- Methods returning `object`: one, `EditionPinnedTools.InvokeCoreAsync`, an MEAI framework override
  (`ValueTask<object?>`); signature is dictated by the base class.
- Result-or-error shapes: 4 real ones (below).
- String-typed discriminators: 1 real one (`SlotSource.Kind`); the others are data (`Type` in spell fields etc.,
  which mirror 5etools JSON and must stay strings).

## Candidates

### 1. `UnionExtraction` (enum Outcome + 4 nullable fields) -> union of 3 records

- Location: `Features/Ingestion/EntityExtraction/UnionExtraction.cs:24` (type), consumer switch
  `Features/Ingestion/EntityExtraction/EntityExtractionRunner.cs:96`, producer
  `Features/Ingestion/EntityExtraction/CandidateExtractor.cs:86,112,119,143`.
- Current shape: one record `UnionExtraction(UnionOutcome Outcome, EntityType Type, JsonElement Fields,
  string? DeclineReason, string? Confidence, string? ErrorMessage)` with three factory methods. `Typed` leaves
  `DeclineReason`/`ErrorMessage` null, `Decline` and `Failure` leave `Type`/`Fields` as `default`. The consumer
  does `switch (result.Outcome)` with `Failed`, `Declined`, and a `default:` that silently means "Typed".
- Proposed shape: `record Typed(EntityType Type, JsonElement Fields, string? Confidence)`,
  `record Declined(string? Reason)`, `record Failed(string? Error)` and
  `public union UnionExtraction(Typed, Declined, Failed);` (or a closed record base with three nested sealed
  records; the repo already uses the nested-sealed-record style, so closed is the lower-churn choice).
- Benefit: the three states stop sharing one bag of fields. Reading `Fields` on a declined result (which is
  `default(JsonElement)` and throws on access) becomes impossible. The consumer's `default:` that silently treats
  any new enum member as "Typed" turns into a compile-checked exhaustive switch.
- Risk: low. Single producer (`ExtractUnionAsync`), single consumer (`EntityExtractionRunner`), plus unit tests
  that construct it (tests will need touching). No behaviour change.
- JSON: not serialized (in-process only). No JSON concern.
- Verdict: convert.

### 2. `BookRegistrationResult` (hand-rolled closed hierarchy) -> `closed record`

- Location: `Features/Admin/BookRegistrationService.cs:12`; producer 29-121; consumer switch
  `Features/Admin/BooksAdminEndpoints.cs:516-519`.
- Current shape: `abstract record BookRegistrationResult` with a private constructor and three nested sealed
  records (`Success`, `BadRequest`, `Unprocessable`). The private ctor is the closed-set trick.
- Proposed shape: `public closed record BookRegistrationResult;` with the same nested records deriving from it
  (nested derived types in the same assembly are allowed). Drop the private ctor.
- Benefit: the endpoint switch at `BooksAdminEndpoints.cs:514-521` currently needs a
  `_ => Results.Problem("Unknown registration error.", 500)` fallback because the compiler cannot know the set is
  closed (a private constructor is invisible to exhaustiveness). With `closed`, that dead arm goes away, and adding
  a fourth case becomes a compile error at the endpoint instead of a runtime 500.
- Risk: very low. Mechanical; same member names, same pattern matching.
- JSON: the result itself is never serialized; the endpoint maps each case to `Results.*`. Nothing to preserve.
- Verdict: convert (smallest, safest, a good first proof of the feature).

### 3. `McpEditionRules.ResolveAsync` `(DndVersion? Edition, string? Error)` tuple

- Location: `Features/Mcp/McpEditionRules.cs:62`; caller `Features/Mcp/McpCallerTools.cs:119`. Related:
  `McpEditionRules.TryParse(..., out edition, out error)` at line 35.
- Current shape: a tuple with three real states: edition resolved, error, or (null, null) meaning "no edition,
  not required". The tuple type allows the impossible (edition, error) pair, and the (null, null) case is
  meaningful but implicit.
- Proposed shape: `union EditionResolution(Edition, NoEdition, EditionError)` with `record Edition(DndVersion V)`,
  `record NoEdition`, `record EditionError(string Message)`; or a smaller two-way change to
  `DndVersion` + `string?` kept and only document it.
- Benefit: the three outcomes are named and the caller must handle all three; the impossible pair disappears.
- Risk: medium-low. One caller to update; the tool-error text must stay identical. The value is modest because
  there is one call site and it works.
- JSON: not serialized. The error string goes into the MCP tool-error text, which stays unchanged.
- Verdict: maybe.

### 4. `CandidateExtractor.ExtractFieldsAsync` `(JsonElement? Fields, string? ErrorMessage)` tuple

- Location: `Features/Ingestion/EntityExtraction/CandidateExtractor.cs:28`; caller
  `Features/Ingestion/EntityExtraction/EntityExtractionRunner.cs:77`.
- Current shape: nullable value plus nullable error; caller destructures `(forcedFields, forcedError)` and
  checks which is null.
- Proposed shape: `union FieldsExtraction(Extracted, ExtractionFailed)`, two small records.
- Benefit: removes the "both null / both set" ambiguity. Combines naturally with candidate 1 (same file, same
  runner), so doing 1 and 4 together gives one consistent vocabulary for extraction outcomes.
- Risk: low; one producer, one consumer.
- JSON: not serialized.
- Verdict: maybe (do together with candidate 1 or not at all).

### 5. `ExtractionResponse` (`bool Success` + nullable `ToolInput`/`StopReason`/`ErrorMessage`/`RawJson`)

- Location: `Features/Ingestion/EntityExtraction/ExtractionResponse.cs:5`; built in
  `OllamaEntityExtractionClient.cs:59-112` (6 construction sites); consumed in `CandidateExtractor`.
- Current shape: one record with a success flag and fields that are only valid on one side. Token counts and
  raw JSON are meaningful on both sides, which makes a clean split awkward.
- Proposed shape: `union ExtractionResponse(ExtractionSuccess, ExtractionFailure)` with shared token counts
  duplicated or carried in a small base record.
- Benefit: `ToolInput!` null-checks go away. But `CandidateExtractor` already guards with
  `response.Success && response.ToolInput is not null`, so the practical gain is small, and the six construction
  sites would all change.
- Risk: medium (most call sites of the group; test doubles of `IEntityExtractionLlmClient` construct it).
- JSON: not serialized as such (the raw JSON is a separate string field).
- Verdict: leave unless candidates 1 and 4 land and the owner wants the whole extraction path consistent.

### 6. `MulticlassSpellcasting.SlotSource(string Kind, int Level)` string discriminator

- Location: `Features/Resolution/MulticlassSpellcasting.cs:96` (producer lines 103-116); consumer
  `Features/Resolution/MulticlassSlotTableSeeder.cs:145` (`src.Kind switch { "half" => ..., "third" => ...,
  "multiclass" => ..., _ => null }`).
- Current shape: a string `Kind` of `none | half | third | multiclass`, switched on with a `_ => null` fallback
  that quietly swallows typos.
- Proposed shape: this is a plain enum (or a closed record family with `Level` on three of four cases), NOT a
  union candidate in the strict sense: the cases have the same payload. A `SlotSourceKind` enum would give most
  of the safety; a closed hierarchy only helps if `none` should carry no `Level`.
- Benefit: removes the stringly-typed switch and the silent `_ => null`. This is a plain refactor that does not
  need C# 15.
- Risk: low. `SlotSource` is also read in `CharacterResolutionService.cs:271`; if it is ever put into a resolved
  fact that is serialized for chat/MCP, the string must be preserved (check before converting).
- JSON: possibly reaches tool output through `ResolvedFact`; not verified here. If it does, keep the
  wire strings (`"half"` etc.) via a `[JsonStringEnumMemberName]` or keep the string.
- Verdict: maybe (an enum, not a C# 15 feature; worth doing only for hygiene).

### 7. `TypeResolution` (struct with `DeterministicOutcome` enum + optional fields)

- Location: `Features/Ingestion/EntityExtraction/DeterministicTypeResolver.cs:9`. Outcomes: `Drop`, `ForceType`,
  `Defer`, `Decline`.
- Current shape: readonly record struct with `ForcedType`, `CanonicalName`, `DeclineReason`, `Matched5Etools`,
  each valid for only some outcomes; static factories enforce the invariants.
- Proposed shape: `union TypeResolution(Drop, Defer, ForceType, Decline)`, two payload-less cases.
- Benefit: payload fields become unreachable on cases that do not carry them. The factories already enforce
  this, so the compiler would prove little new.
- Risk: medium. It is a hot, corpus-validated path (see the extraction-honesty memory) and a struct used by
  value; changing it to reference-type cases changes allocation and every `resolution.Outcome ==` comparison.
- JSON: not serialized.
- Verdict: leave.

### 8. Enum switches with `_ => throw` / `default: throw`

- Locations: `Features/Crafting/CraftingMath.cs:45` and `:82` (`Rarity` enum), and
  `Features/Ingestion/IngestionQueueWorker.cs:53` (`IngestionWorkType` enum).
- Current shape: enum switch with a throwing fallback arm.
- C# 15 shape: none. These are enums. Unions and closed types do not apply to enums, and the compiler already
  warns on a missing enum arm only if the `_` arm is removed (but then an unnamed/out-of-range value throws
  `SwitchExpressionException` anyway). The throwing arm is a deliberate guard against out-of-range enum values.
- Risk/benefit: no gain from C# 15. Leave as is.
- Verdict: leave.

### 9. Nothing else worth converting

- `PostSwapException` (`Features/Ingestion/Programmatic/ProgrammaticExtractionRunner.cs:23`) is an exception family
  caught by base type (`ProgrammaticExtractionQueue.cs:47`); exceptions cannot be union cases usefully. Leave.
- `ExtractorJobStatus.Status` (string, `BookExtractorClient.cs:9`) mirrors the Python extractor's HTTP JSON. It is
  deserialized from an external service, so it must stay a string. Leave.
- Spell/vehicle/disease `Type`/`Kind` strings (`Domain/Entities/Fields/*`) are the 5etools-shaped canonical
  JSON. Byte-identical shape is required and they carry data, not behaviour. Leave.
- `DeleteBookResult`, `CampaignLogKind`, `CritiqueKind`, `OpenChoiceKind` are payload-free enums that work well as
  enums. Leave.
- `EditionPinnedTools.InvokeCoreAsync` returning `ValueTask<object?>` is an MEAI base-class override. Leave.
- `RetrievalResult`, `EntitySearchResult`, `EntitySetResult` and similar are data carriers, not alternatives.

## Ranked recommendation

| Rank | Candidate | Call | Why |
| --- | --- | --- | --- |
| 1 | `UnionExtraction` (1) | convert | Real bug-class removed (reading `Fields` on a decline), silent `default:` becomes checked, one producer and one consumer, not serialized |
| 2 | `BookRegistrationResult` (2) | convert | Mechanical, near-zero risk, makes the endpoint switch checked; best first proof of closed types |
| 3 | `ExtractFieldsAsync` tuple (4) | maybe | Do only together with 1 so the extraction path has one outcome vocabulary |
| 4 | `McpEditionRules.ResolveAsync` tuple (3) | maybe | Names a three-state result; one caller, small gain |
| 5 | `SlotSource.Kind` (6) | maybe | An enum would do; not a C# 15 feature; verify JSON exposure first |
| 6 | `ExtractionResponse` (5) | leave | Six construction sites, existing guard already covers it |
| 7 | `TypeResolution` (7) | leave | Hot corpus-validated struct, factories already enforce the invariants |
| 8 | Enum `_ => throw` sites (8) | leave | Not applicable to enums |

Honest summary: there are two clear conversions (1 and 2), three optional ones, and nothing that is serialized
and needs a byte-identical JSON guarantee. None of the top candidates touch canonical book files, MCP/HTTP
payloads or DB JSON columns, so the JSON-shape risk in D4 does not arise for them. The gain is exhaustiveness and
removal of impossible states, not a large simplification; this is a good place to stop rather than hunt for more.

## Structured output

Recon of every LLM call site (`IChatClient.GetResponseAsync` / `GetStreamingResponseAsync`; no direct OllamaSharp
`Chat`/`Generate` calls exist outside the MEAI pipeline) across `Features/`, `Infrastructure/`, `Extensions/` and
`Tools/ModelEval`. Five call sites exist; none is a convert candidate.

| Call (file:line) | Type | Parsed today by | On bad output today | Verdict |
| --- | --- | --- | --- | --- |
| `Features/Ingestion/EntityExtraction/OllamaEntityExtractionClient.cs:51` | `JsonElement` (schema built per request from `req.ToolInputSchema`) | `JsonDocument.Parse(rawText)`, then `JsonRecoverer.TryRecover` for truncated JSON | empty text -> `ExtractionResponse(Success:false, "Empty response from Ollama")`; non-JSON and unrecoverable -> `Success:false`, `"Response was not valid JSON: ..."` with raw text kept; timeout and other exceptions have their own failure results | leave (runtime schema) |
| `Features/Ingestion/EntityExtraction/QwenGroundingJudge.cs:50` | `bool?` | no JSON: `StartsWith("yes"/"no")` on free text | unparsable reply -> warning + `null` (Uncertain); exception -> warning + `null` | leave: one-word text verdict, not JSON into a fixed type; a schema would change the prompt and the `/no_think` behaviour for no gain |
| `Features/Chat/ConversationNotesWriter.cs:53` | `string` | none (`response.Text.Trim()`) | n/a | leave: free text (conversation notes) |
| `Features/Chat/DndChatService.cs:344` | chat answer plus tool calls | none (read as messages) | n/a | leave: free text and tool calls |
| `Tools/ModelEval/ScenarioRunner.cs:31` | tool-call scoring | none (reads `FunctionCallContent`/`FunctionResultContent`) | n/a | leave: reads function calls, no JSON answer |

Other `Deserialize`/`JsonDocument.Parse` sites in `Tools/ModelEval` read files on disk (cases, reports), not model output.

Honest summary: there is no LLM call that hand-parses a JSON answer into a fixed C# type. The only JSON-answer call
(`OllamaEntityExtractionClient`) builds its schema at runtime and already sets `ChatResponseFormat.ForJsonSchema`, so
`GetResponseAsync<T>` does not apply. Task 4.2 has nothing to convert.
