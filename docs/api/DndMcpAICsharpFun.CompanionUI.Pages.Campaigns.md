# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns"></a> Namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns

### Classes

 [HistoryTab.AddForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HistoryTab.AddForm.md)

What the add form holds. The page keeps it, so the typed text is still there after a tab switch.

 [BastionPageRules](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.BastionPageRules.md)

Who may act on a Bastion, from the Bastion's owner and the campaign it sits in (null: a practice Bastion). Mirrors the permission matrix.

 [CampaignDetail](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignDetail.md)

 [CampaignDetailModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignDetailModel.md)

The decisions of the campaign page (tabs per role, which write controls show, archived and public lines, note
visibility, members, leave), kept out of the markup so they can be unit-tested.

 [CampaignDetailSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignDetailSource.md)

 [CampaignMapsModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignMapsModel.md)

The decisions and words of a campaign's Maps tab, kept out of the markup.

 [CampaignTable](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignTable.md)

 [CampaignTableModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignTableModel.md)

Which panels of the game table a role gets: Owner and Co-DM everything, a Player the dice and the log, a Viewer the log (R12).

 [Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.Campaigns.md)

 [CampaignsPageModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignsPageModel.md)

The decisions of the Campaigns page (tabs, invite cards, role chips, paging), kept out of the markup so they can be unit-tested.

 [CampaignsPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignsPageSource.md)

 [EditorCopy](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.EditorCopy.md)

Everything made ready before the editor opens, so a copy that is no longer wanted changes nothing.

 [GiftRead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.GiftRead.md)

What the "Give magic item" form reads: the edition's magic items and the books' guide for the hero's level.

 [HeroPageStep.GoTo](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.GoTo.md)

 [HeroCopyForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroCopyForm.md)

"Copy to campaign" on the page of an own hero: which campaign, which saved version and what name. Made anew each time
it is opened.

 [HeroDetail](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroDetail.md)

 [HeroEditor](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroEditor.md)

The copy of the sheet being edited, the lists the editor offers and the save prompt. `HeroPageModel` says
when it opens, saves and closes.

 [HeroGiftForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroGiftForm.md)

The "Give magic item" form: the list narrowed by name and rarity, and the item picked.

 [HeroMovePicker](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroMovePicker.md)

The move-in list on a practice hero's page: the user's own campaigns of the hero's edition where they may bring a hero.

 [HeroNotices](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNotices.md)

The one-line notices a page can be sent with a query flag, so a redirect can still say what happened.

 [HeroNowModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md)

A hero's current state: read, one step at a time, and its counters. The hero page and the Game table share it. What
is typed lives here, so a live reload, which replaces `Now`, leaves it alone. Its methods run only from
component callbacks: the database user exists only there.

 [HeroNowSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowSource.md)

 [HeroPageModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageModel.md)

The hero shown, what is shown beside it and what the reader may do with it. Its methods run only from component
callbacks: the database user exists only there.

 [HeroPageRules](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageRules.md)

What the hero page shows. Delete, move and build link/unlink have owner-only server paths, so only the hero's
owner sees them; a Co-DM editing the Owner's hero keeps edit and level-up only.

 [HeroPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageSource.md)

 [HeroPageStep](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.md)

Where the hero page goes after one of the model's methods; the model itself never navigates.

 [HeroRead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroRead.md)

Everything the hero page shows about a hero. <code class="paramref">Access</code> and <code class="paramref">CampaignName</code> are null for a
practice hero, and for a campaign hero whose campaign the reader can't open.

 [HeroTargets](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroTargets.md)

The campaigns a hero may be moved or copied into. One without a free place for a hero is listed with the reason; one
where the user can't bring a hero at all is left out.

 [HistoryTab](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HistoryTab.md)

 [SessionsTab.Kept](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.SessionsTab.Kept.md)

What survives a switch to another tab: the add form and the open journal.

 [MapDrawModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.MapDrawModel.md)

The map library's drawing: the prompt's fields, the picture that is not kept yet and the words around them. Used only
on the renderer's thread.

 [MapsTab](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.MapsTab.md)

 [NoteListState](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.NoteListState.md)

The notes the campaign page shows: what was read, plus the note being edited when it is no longer there (deleted in
another tab). When the edit stops, a note that was only kept for the edit leaves the list.

 [OwnCounterForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.OwnCounterForm.md)

The own counter form as typed. By default a long rest gives all back and a short rest nothing.

 [HeroPageStep.OwnPage](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.OwnPage.md)

This address without ?edit, or the practice page once the hero has left its campaign; replaces.

 [PartyTabModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.PartyTabModel.md)

The Party tab: whether the reader may add or change their hero, their own request, the requests a DM answers, and the
picker. It lives as long as the campaign page, so a live reload or a look at another tab loses nothing. Its methods
run only from component callbacks: the database user exists only there.

 [SessionsTab](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.SessionsTab.md)

 [SimulateModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.SimulateModel.md)

The choices of the hero page's Simulate tab and the line about the picked roll. It is one hero's: another hero gets
another model. Nothing is saved; <code class="paramref">preview</code> asks what a roll would be without rolling it.

 [HeroPageStep.Stay](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.Stay.md)

 [TableHeroModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.TableHeroModel.md)

The hero on the Game table's "Hero" tab: whom the reader may pick (their own, or every hero for who runs the
campaign), the one picked, and its state.

### Interfaces

 [ICampaignDetailSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ICampaignDetailSource.md)

What the campaign page, the hero move-in list and the Party tab read and change; the real one wraps the repositories and the member service.

 [ICampaignsPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ICampaignsPageSource.md)

What the Campaigns page reads and answers; the real one wraps the repository and the member service.

 [IHeroNowSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroNowSource.md)

A hero's current state, read and changed; what the hero page and the Game table share.

 [IHeroPagePanels](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroPagePanels.md)

What the model asks of the two panels that keep their own state: the level-up wizard and the spell loadouts.

 [IHeroPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroPageSource.md)

What the hero page reads; the real one wraps the repositories and services.

### Enums

 [BackChoice](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.BackChoice.md)

 [MapDrawState](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.MapDrawState.md)

 [ReviewOutcome](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ReviewOutcome.md)

