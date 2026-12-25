# <a id="DndMcpAICsharpFun_Domain"></a> Namespace DndMcpAICsharpFun.Domain

### Namespaces

 [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)

### Classes

 [AbilityScores](DndMcpAICsharpFun.Domain.AbilityScores.md)

 [Alignments](DndMcpAICsharpFun.Domain.Alignments.md)

The nine character alignments (PHB 2014 ch. 4 / PHB 2024 ch. 2); a hero picks one when it is created.

 [BasicPick](DndMcpAICsharpFun.Domain.BasicPick.md)

A basic facility at its current `Space`; `BuiltAs` is the space it was first built at
(null = never enlarged), so the price is the add cost plus the enlarge steps.

 [Bastion](DndMcpAICsharpFun.Domain.Bastion.md)

A 2024 DMG Bastion: its own record owned by a user (like heroes), optionally tied to one campaign.
Facilities and Stores persist as JSON columns; linked heroes live in `BastionHero` rows.

 [BastionChange](DndMcpAICsharpFun.Domain.BastionChange.md)

One saved change of the plan, shown on the History tab.

 [BastionHero](DndMcpAICsharpFun.Domain.BastionHero.md)

Link between a Bastion and a contributing hero.

 [BastionLayout](DndMcpAICsharpFun.Domain.BastionLayout.md)

 [BastionTurn](DndMcpAICsharpFun.Domain.BastionTurn.md)

 [BastionTurnRecord](DndMcpAICsharpFun.Domain.BastionTurnRecord.md)

What happened on one turn. Members added after the first version are optional in saved JSON.

 [Bm25BookStat](DndMcpAICsharpFun.Domain.Bm25BookStat.md)

One row per ingested book (keyed by FileHash): the book's contribution to the global stats,
so re-ingest/delete can subtract it exactly. TermDfJson = { term: dfInThisBook }.

 [Bm25CorpusStat](DndMcpAICsharpFun.Domain.Bm25CorpusStat.md)

Global corpus totals (single row, Id = 1). avgDocLen = TotalTokenLength / max(DocumentCount,1).

 [Bm25TermStat](DndMcpAICsharpFun.Domain.Bm25TermStat.md)

Global per-term document frequency across the whole dnd_blocks corpus.

 [BookReadingPosition](DndMcpAICsharpFun.Domain.BookReadingPosition.md)

The PDF page a user last read in a book. One row per user and book.

 [BookTitle](DndMcpAICsharpFun.Domain.BookTitle.md)

Title case the way the books print names: "Cloak of Protection", "Protection from Evil and Good".

 [Campaign](DndMcpAICsharpFun.Domain.Campaign.md)

A table's campaign. Two properties govern retrieval scope and are deliberately SEPARATE concerns:
`Edition` is the RULES CANON (which grappling rule?), while `AllowedBookKeys`
is AVAILABILITY (is Ravnica in play?). Collapsing them breaks the common case — a 2024 table playing
in a 2014-era setting needs a 2024 edition and 2014-canon books at once, and thirteen of the sixteen
books in the corpus will never get a 2024 equivalent.

 [CampaignHistoryEntry](DndMcpAICsharpFun.Domain.CampaignHistoryEntry.md)

A dated entry in a campaign's history: written by the Owner or a Co-DM, read by everyone who can see the campaign.

 [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)

 [CampaignMap](DndMcpAICsharpFun.Domain.CampaignMap.md)

A library map linked to a campaign: the Owner and Co-DMs see every link, everyone else only those shown to players.

 [CampaignMember](DndMcpAICsharpFun.Domain.CampaignMember.md)

A user's membership of a campaign. The campaign creator holds the single Owner row.

 [CampaignSession](DndMcpAICsharpFun.Domain.CampaignSession.md)

One evening of play in a campaign. Open while `EndedAt` is null; a campaign has at most one open session.
Its number is not stored: it is its place in the order of the start times.

 [CampaignSessionEncounter](DndMcpAICsharpFun.Domain.CampaignSessionEncounter.md)

An encounter of the campaign's list used in a session; it can come back in several. Seen by the Owner and Co-DMs only.

 [CampaignSessionHero](DndMcpAICsharpFun.Domain.CampaignSessionHero.md)

A hero chosen for a session. It is in the session while its owner is `Joined`.

 [CampaignSessionPlayer](DndMcpAICsharpFun.Domain.CampaignSessionPlayer.md)

Who plays in a session. Read by the campaign's members and admins; written by database functions only.

 [CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)

 [CharacterFeature](DndMcpAICsharpFun.Domain.CharacterFeature.md)

 [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

 [ChatNotes](DndMcpAICsharpFun.Domain.ChatNotes.md)

Rolling summary notes of a chat conversation; one row per (user, campaign, hero) scope.

 [ChatTurn](DndMcpAICsharpFun.Domain.ChatTurn.md)

 [ChoiceSetRow](DndMcpAICsharpFun.Domain.ChoiceSetRow.md)

A "choose one from a list" set (e.g. tool proficiency options, background feature choices).
OptionsJson holds the option strings as a JSON array.

 [ChunkMetadata](DndMcpAICsharpFun.Domain.ChunkMetadata.md)

 [ClassLevel](DndMcpAICsharpFun.Domain.ClassLevel.md)

 [Coins](DndMcpAICsharpFun.Domain.Coins.md)

A hero's money: how many pieces of each kind, each from 0 to `Max`.

 [DerivedValues](DndMcpAICsharpFun.Domain.DerivedValues.md)

What the level-up engine itself wrote the last time it rebuilt the sheet: ability totals, maximum hit
points and the lists it owns (feature names only). A player's hand edit is whatever the saved sheet has that this
does not, or lacks that this has. Absent on older saves, which are then assumed to hold no hand edits.

 [EquipmentLine](DndMcpAICsharpFun.Domain.EquipmentLine.md)

One line of a hero's equipment: what it is, how many, whether the hero carries it, and the weight in pounds
typed for it (null = none typed).

 [EquipmentLines](DndMcpAICsharpFun.Domain.EquipmentLines.md)

 [EquipmentLinesConverter](DndMcpAICsharpFun.Domain.EquipmentLinesConverter.md)

Reads equipment saved as plain names (equal names become one line) or as lines, and writes a line that says no
more than its name as that name. A broken value inside a line is mended or the line dropped, never thrown on: a sheet
that throws is unreadable.

 [EventResult](DndMcpAICsharpFun.Domain.EventResult.md)

The Bastion event rolled on a Maintain turn.

 [FeatureSpent](DndMcpAICsharpFun.Domain.FeatureSpent.md)

What is used of one counter of the books. `WaitRests` long rests or a wait in days
(`WaitDays`) keep it empty after a special use.

 [FeatureUseRow](DndMcpAICsharpFun.Domain.FeatureUseRow.md)

One entry of a book's <code>featureUses</code>. UseJson holds the resolved use; the other columns name whose it is.
Book data like `StructuredTable`: no row-level security.

 [FocusTicks](DndMcpAICsharpFun.Domain.FocusTicks.md)

 [HandEditedLists](DndMcpAICsharpFun.Domain.HandEditedLists.md)

What a player added to or removed from the lists the level-up engine rebuilds (features, proficiencies,
languages, spells) by hand on the Sheet tab. The replay applies it after rebuilding, so nothing typed is lost.

 [Hero](DndMcpAICsharpFun.Domain.Hero.md)

 [HeroAuraState](DndMcpAICsharpFun.Domain.HeroAuraState.md)

A hero's aura state on the Game table: standing in a paladin's Aura of Protection, and (for a paladin) the aura
switched on. A hero without a row has the defaults (not in an aura, aura on).

 [HeroOrigin](DndMcpAICsharpFun.Domain.HeroOrigin.md)

 [HeroRequest](DndMcpAICsharpFun.Domain.HeroRequest.md)

A person asks the DM to play another hero; at most one per person and campaign.

 [HeroSnapshot](DndMcpAICsharpFun.Domain.HeroSnapshot.md)

 [HeroSnapshotMeta](DndMcpAICsharpFun.Domain.HeroSnapshotMeta.md)

 [HeroSpellLoadout](DndMcpAICsharpFun.Domain.HeroSpellLoadout.md)

A named set of a hero's spells (a prepared list). At most one loadout per hero is active; switching never
creates a hero snapshot.

 [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

What a hero has used up, kept apart from the versions of its sheet: the sheet says how much there is, this says how
much is used. One row per hero.

 [HeroWithCampaign](DndMcpAICsharpFun.Domain.HeroWithCampaign.md)

 [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

 [ItemWeightRow](DndMcpAICsharpFun.Domain.ItemWeightRow.md)

The weight of one item name of one book: the only source of weights at run time. <code>Pounds</code> null: the book has
the item and nobody knows its weight. Book data like `StructuredTable`: no row-level security.

 [LevelStep](DndMcpAICsharpFun.Domain.LevelStep.md)

One level taken. Choice keys: subclass, asi, fightingStyle, expertise, invocations, metamagic,
maneuvers, skills, cantrips, spells, swapOut, swapIn, epicBoon.

 [LibraryMap](DndMcpAICsharpFun.Domain.LibraryMap.md)

A map in a user's own library (table <code>Maps</code>). Its owner reads and changes it; others read it only through a
campaign that shows it to them.

 [MagicItemGuideRow](DndMcpAICsharpFun.Domain.MagicItemGuideRow.md)

How many magic items a book suggests for a hero of these levels. No row-level security, like the packages.

 [McpApiKey](DndMcpAICsharpFun.Domain.McpApiKey.md)

A personal, revocable MCP API key that identifies a user to the /mcp server. Only the SHA-256 hash is stored.

 [Note](DndMcpAICsharpFun.Domain.Note.md)

 [OpenShortRest](DndMcpAICsharpFun.Domain.OpenShortRest.md)

A short rest that is not finished yet, with what was rolled so far.

 [OrderResult](DndMcpAICsharpFun.Domain.OrderResult.md)

One order taken on a turn. `ReadyDay` is the day the work finishes.

 [OwnCounter](DndMcpAICsharpFun.Domain.OwnCounter.md)

A counter the player added, with its own rule of what each rest gives back.

 [PendingWork](DndMcpAICsharpFun.Domain.PendingWork.md)

Work in progress at a facility: the item lands in Stores on the turn whose day reaches `ReadyDay`.

 [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

A curated, community-popular character build (multiclass recipe) with a level-by-level progression.

 [ProgressionStep](DndMcpAICsharpFun.Domain.ProgressionStep.md)

One row of a build's progression: at character <code class="paramref">Level</code> take <code class="paramref">Class</code> level <code class="paramref">ClassLevel</code>.

 [RolledHitDie](DndMcpAICsharpFun.Domain.RolledHitDie.md)

One Hit Die rolled in a short rest: its size, the face, and the hit points that really came of it.

 [SeededBuildSlug](DndMcpAICsharpFun.Domain.SeededBuildSlug.md)

A starting-list build short name the seeder has handled, so an admin's delete or rename sticks.

 [SpecialPick](DndMcpAICsharpFun.Domain.SpecialPick.md)

A special facility picked by a contributor (`HeroId` null in fun mode).

 [StartingEquipmentRow](DndMcpAICsharpFun.Domain.StartingEquipmentRow.md)

What a class or background of a book gives a new hero. Book data like `StructuredTable`: no
row-level security.

 [StoreItem](DndMcpAICsharpFun.Domain.StoreItem.md)

 [StructuredTable](DndMcpAICsharpFun.Domain.StructuredTable.md)

A named table extracted from a D&amp;D source book (e.g. "Dragonborn Draconic Ancestry").
ColumnsJson holds the column header array as a JSON string.

 [StructuredTableRow](DndMcpAICsharpFun.Domain.StructuredTableRow.md)

One row in a `StructuredTable`. RowIndex is 0-based.
CellsJson holds the cell values as a JSON array of strings.

 [TocSectionEntry](DndMcpAICsharpFun.Domain.TocSectionEntry.md)

 [TreasureTableDbRow](DndMcpAICsharpFun.Domain.TreasureTableDbRow.md)

One treasure table of a book. No row-level security, like the packages.

 [User](DndMcpAICsharpFun.Domain.User.md)

A local user row. Identity lives in Keycloak: `KeycloakSubject` (the token <code>sub</code>) is the
match key; `Username` is only a display name and is deliberately not unique against other
accounts' names. The <code>eval</code> user has no subject.

 [ViewAsSession](DndMcpAICsharpFun.Domain.ViewAsSession.md)

One look-only view of the app as another user: who looked (`AdminUserId`), whom (`TargetUserId`),
when, and how it ended. An open row (no `EndedAt`) past the time limit counts as ended by the time limit.
The viewed user reads only their latest date through SQL functions, never this row.

 [WornArmor](DndMcpAICsharpFun.Domain.WornArmor.md)

### Enums

 [AttendanceState](DndMcpAICsharpFun.Domain.AttendanceState.md)

A person's answer for one session. No row means "not answered yet".

 [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

A per-book administration action (Admin ▸ Books). Stored as a string on the book row.

 [BookType](DndMcpAICsharpFun.Domain.BookType.md)

 [CampaignLogKind](DndMcpAICsharpFun.Domain.CampaignLogKind.md)

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

 [Coin](DndMcpAICsharpFun.Domain.Coin.md)

 [ContentCategory](DndMcpAICsharpFun.Domain.ContentCategory.md)

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

 [HeroRequestState](DndMcpAICsharpFun.Domain.HeroRequestState.md)

 [HeroStanding](DndMcpAICsharpFun.Domain.HeroStanding.md)

What a hero is in its campaign; a practice hero is always active. The database stores the name.

 [IngestionStatus](DndMcpAICsharpFun.Domain.IngestionStatus.md)

 [LinkResult](DndMcpAICsharpFun.Domain.LinkResult.md)

 [MapSource](DndMcpAICsharpFun.Domain.MapSource.md)

 [MembershipStatus](DndMcpAICsharpFun.Domain.MembershipStatus.md)

 [UserStatus](DndMcpAICsharpFun.Domain.UserStatus.md)

Lifecycle of a local account: Disabled blocks sign-in reversibly; Deleted is a soft delete awaiting purge.

 [ViewEndReason](DndMcpAICsharpFun.Domain.ViewEndReason.md)

Why a view-as-user ended. Stored as text.

