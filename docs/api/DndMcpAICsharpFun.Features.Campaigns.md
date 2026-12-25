# <a id="DndMcpAICsharpFun_Features_Campaigns"></a> Namespace DndMcpAICsharpFun.Features.Campaigns

### Namespaces

 [DndMcpAICsharpFun.Features.Campaigns.Access](DndMcpAICsharpFun.Features.Campaigns.Access.md)

 [DndMcpAICsharpFun.Features.Campaigns.Gifts](DndMcpAICsharpFun.Features.Campaigns.Gifts.md)

 [DndMcpAICsharpFun.Features.Campaigns.Members](DndMcpAICsharpFun.Features.Campaigns.Members.md)

 [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)

 [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)

 [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)

 [DndMcpAICsharpFun.Features.Campaigns.Writes](DndMcpAICsharpFun.Features.Campaigns.Writes.md)

### Classes

 [BuffDieLog](DndMcpAICsharpFun.Features.Campaigns.BuffDieLog.md)

One buff die of a table roll (Bless, Bane, Hex, Hunter's Mark) with its face; a reroll reads it to know the buffs.

 [CampaignLogRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignLogRepository.md)

The campaign's shared log of dice rolls and encounter resolutions, behind the access gate: every entry is inserted
as the caller, hidden entries are read only by Owner, Co-DM and admin, and reveal/delete are Owner and Co-DM only.

 [CampaignLogTexts](DndMcpAICsharpFun.Features.Campaigns.CampaignLogTexts.md)

The words of the campaign's log, shared by the log and the session journal.

 [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

Campaigns behind the access gate. Row-level security hides what the caller may not see (reads as not found) and
refuses what they may not change; every write here answers <code>false</code> for "not found or not allowed".

 [CampaignScope](DndMcpAICsharpFun.Features.Campaigns.CampaignScope.md)

The books a campaign can draw on, split by what edition means for each kind of content.

 [CampaignScopeDisplay](DndMcpAICsharpFun.Features.Campaigns.CampaignScopeDisplay.md)

Display formatting for a `CampaignScope`. It lives here, beside the resolver, because
BOTH campaign forms render the same summary — the create form and the detail page — and a copy in
each razor file would drift. Pure string formatting: the scope itself is decided by
`CampaignScopeResolver` and never re-derived here.

 [CampaignScopeResolver](DndMcpAICsharpFun.Features.Campaigns.CampaignScopeResolver.md)

The single place a campaign becomes a retrieval scope, so no consumer re-derives the rule.

<p>
The core distinction is that <b>lore is edition-portable and mechanics are not</b>. Scoping
everything by edition would cost a 2024 campaign 2,943 entities and every setting book — thirteen
of the corpus's sixteen books are supplements and settings that will never get a 2024 equivalent,
so a 2024 Eberron table would be told "not in your edition" about its own setting. The boundary is
therefore per CONTENT TYPE, not per book.
</p>
<p>
Pure function over stored campaign state: no database, no language model. The edition is a question
the campaign already answers, and must never be delegated to a model.
</p>

 [CombatCombatantLog](DndMcpAICsharpFun.Features.Campaigns.CombatCombatantLog.md)

One fighter in an ended fight's log. HP is null for a monster (players never see its numbers); old entries carry numbers.

 [CombatLogPayload](DndMcpAICsharpFun.Features.Campaigns.CombatLogPayload.md)

 [ConditionNamesConverter](DndMcpAICsharpFun.Features.Campaigns.ConditionNamesConverter.md)

Conditions in a stored payload, by name. A name the app does not know, or anything else in their place, is
left out, so that one odd entry never breaks the history.

 [EncounterLogPayload](DndMcpAICsharpFun.Features.Campaigns.EncounterLogPayload.md)

 [EncounterMonsterLog](DndMcpAICsharpFun.Features.Campaigns.EncounterMonsterLog.md)

 [HeroAuraRepository](DndMcpAICsharpFun.Features.Campaigns.HeroAuraRepository.md)

Each hero's aura state on the Game table (standing in an Aura of Protection, aura switched on). Row-level security
decides who may change which hero; a refusal reads as <code>false</code>, never as an error. A hero without a row has
`Default`.

 [HeroChangedException](DndMcpAICsharpFun.Features.Campaigns.HeroChangedException.md)

A new version made from an older one was refused: someone saved the hero in between, and storing this one
would have dropped that change. Nothing was saved.

 [HeroCopyResult](DndMcpAICsharpFun.Features.Campaigns.HeroCopyResult.md)

The new hero's id, or why there is none.

 [HeroExport](DndMcpAICsharpFun.Features.Campaigns.HeroExport.md)

 [HeroImport](DndMcpAICsharpFun.Features.Campaigns.HeroImport.md)

What a hero file held: the checked values, or the one plain message why it was refused.
`State` is null for a file without one: the hero starts with the sheet's hit points and nothing spent.

 [HeroImportResult](DndMcpAICsharpFun.Features.Campaigns.HeroImportResult.md)

 [HeroInFightException](DndMcpAICsharpFun.Features.Campaigns.HeroInFightException.md)

The hero is a fighter in a running fight, so nothing about it is changed from outside the fight. Nothing was
saved.

 [HeroJson](DndMcpAICsharpFun.Features.Campaigns.HeroJson.md)

The hero file format (<code>dnd-hero</code> version 1): writing, and reading with every check. Never logs content.

 [HeroPlaceRepository](DndMcpAICsharpFun.Features.Campaigns.HeroPlaceRepository.md)

Which hero a person plays in a campaign: bringing one, asking for a change, the DM's answer, and marking a hero dead
or alive. Database functions check the caller and make every change. A look-only session throws
<code>LookOnlyException</code>.

 [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

Heroes behind the campaign access gate; a hero the caller may not see or change reads as not found.

 [HeroRequestView](DndMcpAICsharpFun.Features.Campaigns.HeroRequestView.md)

An open request as the DMs see it.

 [HeroSpellLoadoutRepository](DndMcpAICsharpFun.Features.Campaigns.HeroSpellLoadoutRepository.md)

A hero's spell loadouts. Row-level security decides who reads (whoever can read the hero's snapshots) and who writes
(the hero's owner while the campaign is live); a refusal reads as `NotAllowed`, never as an error.

 [HeroSummary](DndMcpAICsharpFun.Features.Campaigns.HeroSummary.md)

 [HeroTransferService](DndMcpAICsharpFun.Features.Campaigns.HeroTransferService.md)

Exports a hero the caller owns to a file, and imports a file as the caller's practice hero.
Nothing in a file picks the owner, an id or a campaign. Never logs file contents or sheets.

 [HistoryCursor](DndMcpAICsharpFun.Features.Campaigns.HistoryCursor.md)

Where the next page starts: after this session date and id in the newest-first order.

 [HistoryPage](DndMcpAICsharpFun.Features.Campaigns.HistoryPage.md)

One page of history entries, newest session first; <code class="paramref">HasOlder</code> says another page follows.

 [HistoryRepository](DndMcpAICsharpFun.Features.Campaigns.HistoryRepository.md)

The campaign's history: session write-ups the Owner and Co-DMs write and everyone who can see the campaign reads.
Row-level security decides who reads and writes; a refusal returns null/false and announces nothing.

 [LoadoutResult](DndMcpAICsharpFun.Features.Campaigns.LoadoutResult.md)

The outcome of a loadout change: `Error` is null on success (`Id` is the loadout), else
the refusal message.

 [LogText](DndMcpAICsharpFun.Features.Campaigns.LogText.md)

A log entry's words: its title (the label, or a fight's name; may be empty) and what happened.

 [MyCampaign](DndMcpAICsharpFun.Features.Campaigns.MyCampaign.md)

A campaign the user belongs to, with the role they hold in it and whether everyone signed in can read it.

 [NoteRepository](DndMcpAICsharpFun.Features.Campaigns.NoteRepository.md)

Notes scoped to a campaign and private to their writer. Row-level security lets only the author, as Owner, Co-DM or
Player, read one (admins included read none) and write it while the campaign is live.

 [OwnHeroRequest](DndMcpAICsharpFun.Features.Campaigns.OwnHeroRequest.md)

The caller's own request, open or refused.

 [PublicCampaign](DndMcpAICsharpFun.Features.Campaigns.PublicCampaign.md)

A public campaign the user may watch; an archived one stays listed, marked.

 [RollLogPayload](DndMcpAICsharpFun.Features.Campaigns.RollLogPayload.md)

 [RolledDieLog](DndMcpAICsharpFun.Features.Campaigns.RolledDieLog.md)

One die of a table roll in the log; <code>Kept</code> is false for the d20 that advantage or disadvantage dropped.

 [SessionPick](DndMcpAICsharpFun.Features.Campaigns.SessionPick.md)

The session a saved text goes into (null = none), stored together with the text. Passing no pick leaves the session to
the database: the open one on adding, unchanged on editing.

 [SheetRepair](DndMcpAICsharpFun.Features.Campaigns.SheetRepair.md)

What a repaired hero went back to: the day of the older version, or null for an empty sheet.

 [SpellLoadoutView](DndMcpAICsharpFun.Features.Campaigns.SpellLoadoutView.md)

One loadout as the panel shows it.

 [UnreadableSheetException](DndMcpAICsharpFun.Features.Campaigns.UnreadableSheetException.md)

The hero's newest saved sheet can't be read, so nothing may be worked out from it or saved over it.

### Enums

 [HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)

How a change of hero or of a hero's standing ended. The database answers with these names.

 [HeroCopyRefusal](DndMcpAICsharpFun.Features.Campaigns.HeroCopyRefusal.md)

 [HeroDeleteResult](DndMcpAICsharpFun.Features.Campaigns.HeroDeleteResult.md)

A dead hero is not deleted while its campaign has a running fight, and no hero while it fights itself.

 [HeroPlace](DndMcpAICsharpFun.Features.Campaigns.HeroPlace.md)

Whether the caller may bring a hero into a campaign. The database answers with these names.

 [HistorySave](DndMcpAICsharpFun.Features.Campaigns.HistorySave.md)

How a save of an edited entry ended; <code>Refused</code> also covers an entry that is gone.

 [MoveResult](DndMcpAICsharpFun.Features.Campaigns.MoveResult.md)

 [OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)

Result of an Owner edit of edition, books or Bastions; the blocked values tell the Settings tab why.

