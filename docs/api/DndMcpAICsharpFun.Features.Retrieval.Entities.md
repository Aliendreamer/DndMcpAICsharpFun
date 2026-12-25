# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities"></a> Namespace DndMcpAICsharpFun.Features.Retrieval.Entities

### Namespaces

 [DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.md)

### Classes

 [ClassTables](DndMcpAICsharpFun.Features.Retrieval.Entities.ClassTables.md)

A class's level table reaches the chat with every value named. The stored text holds the printed table read
row by row ("17th +6 Brutal Critical 6 +4"), its headers lines away: the chat model mixes the columns up.

 [EntityDiagnosticResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityDiagnosticResult.md)

 [EntityFullResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityFullResult.md)

 [EntityRetrievalEndpoints](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityRetrievalEndpoints.md)

 [EntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityRetrievalService.md)

 [EntitySearchQuery](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchQuery.md)

 [EntitySearchResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchResult.md)

 [EntitySetResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult.md)

A complete filter-set result. `Total` is the TRUE match count; `Returned`
is how many rows are included (capped). When Total &gt; Returned the set is truncated — callers
must surface that (never present a capped set as complete).

 [EntitySetRow](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetRow.md)

A compact row in a filter-set result (entity-set-query): identifying + discriminating fields only,
NO canonical text or full field payload — a set answers "which ones", and the caller drills into a
specific entity via <code>get_entity</code>. The discriminators are best-effort from the entity's fields.

 [NamedEntityLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.NamedEntityLookup.md)

Finds the entities a question names: by the entity's own name ("Gloom Stalker") or by a feature inside its text
("Flurry of Blows" in the monk). Vector search misses these when the rest of the question reads like something
else; the found entities join the search's candidates. The books decide what is a name (a name, or a phrase
printed capitalised); the question and the names compare in one normal form (lower case, single spaces), so
"flurry of blows" and "Flurry of Blows" find the same. Built from the store on first use, rebuilt when stale.

 [NamedMatch](DndMcpAICsharpFun.Features.Retrieval.Entities.NamedMatch.md)

A named-entity match: the entity's rank, and the feature phrase it heads in its text (null for a name match or a
mention). <code class="paramref">Mention</code>: the entry only prints the phrase inside a run of capitalised words, neither
as its name nor as a heading ("What Quirk Does It Have?" for "what does it cost").

 [RaceAbilityParser](DndMcpAICsharpFun.Features.Retrieval.Entities.RaceAbilityParser.md)

The set of ability codes (str/dex/con/int/wis/cha) a race boosts, parsed from its raw entity
<code>Fields</code> — fixed bonuses (a numeric ability key) AND choosable bonuses (each `choose.from`
entry). Reads the raw JsonElement (the typed DeserialiseFields throws on drift); case-tolerant on
the `ability` key; ValueKind-guarded; never throws. Empty when there is no ability data.

 [RaceDamageDefenseParser](DndMcpAICsharpFun.Features.Retrieval.Entities.RaceDamageDefenseParser.md)

The set of damage-type codes a race resists / is immune to, from its raw entity <code>Fields</code> —
direct string entries AND each <code>choose.from</code> entry, under the given key (<code>resist</code> or
<code>immune</code>). Reads the raw JsonElement (the typed DeserialiseFields throws on drift); case-tolerant
on the key; ValueKind-guarded; never throws. Empty when there is no data for that key.
Sibling of RaceAbilityParser (which reads numeric ability keys; here the entries are damage-type strings).

 [SpellClassIndex](DndMcpAICsharpFun.Features.Retrieval.Entities.SpellClassIndex.md)

Deterministic spell↔class join (spell-class-join). Loads the 5etools reverse index
<code>&lt;fivetoolsDir&gt;/spells/sources.json</code> — <code>{ SOURCE: { SpellName: { class:[{name}] } } }</code> —
once, and answers whether a class can cast a spell. Names/sources are normalized
(lowercase alphanumerics) so entity names match the 5etools keys. A missing file yields an empty
index (no relationships, no throw), so <code>castableByClass</code> degrades to an empty honest set.

 [SpellSlotDice](DndMcpAICsharpFun.Features.Retrieval.Entities.SpellSlotDice.md)

A spell whose damage or healing grows by a die per slot level reaches the chat with each slot's dice worked out:
the 8B chat model reads "the damage increases by 3d6 for each slot level above 6th" over "10d6 + 40" and answers
a 7th-level Disintegrate with 9d6 more. The line is appended to the served text; the stored text is unchanged.

### Interfaces

 [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

