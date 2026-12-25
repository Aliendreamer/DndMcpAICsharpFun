# <a id="DndMcpAICsharpFun_Features_Lore"></a> Namespace DndMcpAICsharpFun.Features.Lore

### Classes

 [CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)

 [SettingCatalog](DndMcpAICsharpFun.Features.Lore.SettingCatalog.md)

Maps a named campaign setting to the set of source books its lore lives in, always unioned with
the core rulebooks (generic rules apply in every world). The VALUES are stable `dnd_blocks.source_key`
payloads (see <code>BookCatalog</code>), not display names — a mismatch silently scopes to nothing. A
null/blank/unknown setting resolves to the EMPTY set, meaning "no source-book restriction" (unscoped,
today's behavior). In-code registry (like FivetoolsSourceRegistry); grows as setting books are ingested.

 [SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)

 [SettingLoreService](DndMcpAICsharpFun.Features.Lore.SettingLoreService.md)

Answers a lore question for a campaign the caller has a playing role in, scoped to that campaign's setting
source books. Access is enforced here (SEC-08, mirrors EncounterDesignService): a campaign that
is not available to the caller throws and never reaches retrieval. Returns cited passages for the chat persona
to synthesize from — it does NOT itself call an LLM.

