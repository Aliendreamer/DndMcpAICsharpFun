# Live campaign pages Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Open campaign pages show other members' saves at once, over our own SignalR hub.

**Architecture:** A save calls `ILiveAnnouncer`, which queues a small message. A background worker sends it through the hub `/hubs/live` to the campaign's group and then drops connections that lost access. One browser script per tab receives it and calls a `LiveUpdates` component on the page, which reloads that part as the page's own user.

**Tech Stack:** .NET 11, ASP.NET Core SignalR, Blazor Server, `@microsoft/signalr` 11.0.0 (vendored), EF Core on Postgres with row-level security, xunit v3, AwesomeAssertions, Testcontainers.

**Spec:** `openspec/changes/live-campaign-pages/` (`design.md`, `specs/live-campaign-updates/spec.md`)

## Global Constraints

- Messages carry ids and the kind of change only, never names, text or numbers from saved data.
- The hub offers no way to change data: its only methods are `JoinCampaign` and `LeaveCampaign`.
- Announce after the save has committed, and only when something changed. A failed announcement never fails a save.
- Reloads use the existing repositories and services with the page's own user id. No new way around row-level security.
- Text being typed and unsaved edits are never replaced by a live update.
- No migrations. No NuGet package in the app; `Microsoft.AspNetCore.SignalR.Client` (11.0.x, matching the SDK) is allowed in the test project only, versioned in `Directory.Packages.props`.
- No magic strings for kinds of change: the enum `CampaignPart` is parsed once, at the JavaScript boundary.
- Time comes from the injected `TimeProvider`. Logging uses `[LoggerMessage]`. Warnings are errors.
- `.cs` and `.razor` are read and edited through Serena only, `replace_content` in literal mode.
- The window never scrolls; new notices must fit the one-screen layout and the phone width of 390 px.

## Review Focus

- A member is removed at the moment their page joins: they must not stay in the group. (Task 1)
- A save is rolled back or refused: no message may be sent. (Tasks 2 and 3)
- Your own save echoes back while the page is still saving: no false "changed while you were editing". (Task 6)
- The server restarts with pages open: the script keeps trying, then the page catches up or Blazor reloads it. (Task 4)
- The DM has the end-of-fight review open when a message arrives: the typed HP values stay. (Task 5)

---

### Task 1: Hub, announcer and access checks

**Files:**

- Create: `Features/Live/CampaignPart.cs`, `ILiveAnnouncer.cs`, `LiveAnnouncer.cs`, `LiveHub.cs`, `LiveHubFilter.cs`, `LiveConnections.cs`, `LiveWorker.cs`, `LiveHubGuardMiddleware.cs`, `LiveServiceCollectionExtensions.cs`
- Modify: `Program.cs`, `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`, `Directory.Packages.props`, the test csproj
- Test: `DndMcpAICsharpFun.Tests/Live/LiveHubTests.cs`, `LiveHubGuardTests.cs`, `DndMcpAICsharpFun.Tests/TestDoubles/RecordingAnnouncer.cs`

**Interfaces:**

- Consumes: `CampaignAccess.ForAsync`, `DbSessionContext.RunAsUser`, `DbSessionPrincipal.From`, `UserStatusCache.IsActiveAsync`
- Produces:
  - `enum CampaignPart { Members, Settings, Party, Notes, Log, Combat, Bastions, Deleted }`
  - `interface ILiveAnnouncer { void CampaignChanged(long campaignId, CampaignPart part, long? itemId = null); void InvitesChanged(long userId); }` — never throws, never waits
  - Hub methods `Task<bool> JoinCampaign(long campaignId)` (false = refused) and `Task LeaveCampaign(long campaignId)`
  - Client messages `campaignChanged(long campaignId, string part, long? itemId)` and `invitesChanged()`
  - `services.AddLiveUpdates()`, `app.MapLiveUpdates()` (hub at `/hubs/live`)
  - Test double `RecordingAnnouncer : ILiveAnnouncer` with `List<(long CampaignId, CampaignPart Part, long? ItemId)> Campaigns` and `List<long> Invites`

- [ ] **Step 1: Write the failing hub tests** with a small test host (real hub, worker and `CampaignAccess` on the Postgres fixture, a test sign-in scheme that takes the user id from a header) and `HubConnection` clients:
  - `NotSignedIn_IsRefusedWith401`
  - `OtherOrigin_IsRefusedWith403`; `SameOrigin_And_NoOrigin_Connect`
  - `Member_JoinsAndReceivesIdsOnly` — receives `(campaignId, "Log", null)`
  - `Stranger_CannotJoinPrivateCampaign_AndReceivesNothing`; `Stranger_JoinsPublicCampaign`
  - `RemovedMember_GetsTheMembersMessage_ThenNothing` — remove the row, announce Members, announce Notes: the first arrives, the second does not
  - `CampaignMadePrivate_DropsWatchersAndKeepsMembers`
  - `RemovalDuringJoin_LeavesNoConnectionInTheGroup`
  - `InvitesChanged_ReachesOnlyThatUser_OnAllTheirConnections`
  - `DisabledUser_ConnectionIsClosedByTheSweep`
  - `Join_IsCappedPerConnection` — the 21st campaign is refused
- [ ] **Step 2: Run them and see them fail.** `dotnet test --filter-class "*LiveHub*"`
- [ ] **Step 3: Implement.** `LiveAnnouncer` writes to an unbounded `Channel`; `LiveWorker` (a `BackgroundService`) reads it in order, so no caller identity flows into it. For Members, Settings and Deleted it sends first, then checks every connection in that campaign with `RunAsUser(thatUser, thatUserIsAdmin)` and removes those where `ForAsync` is null or `CanSee` is false. Each message has its own try/catch with a log line. `LiveConnections` (singleton) keeps connection id, user id, admin flag, joined campaigns and the abort action. `JoinCampaign` registers, checks, adds to the group, checks again. The sweep runs every minute on `TimeProvider`. `LiveHubFilter` wraps each call in `RunAsUser`. `LiveHubGuardMiddleware` (only `/hubs`) answers 401 when not signed in, and 403 when an `Origin` header's host and port differ from `Request.Host`. The hub has no page rate limit.
- [ ] **Step 4: Run the tests and see them pass.** Same command, then `dotnet build` with 0 warnings.
- [ ] **Step 5: Add `POST /hubs/live/negotiate?negotiateVersion=1`** to the `.http` and the insomnia file, with a note that it needs the website's sign-in cookie.
- [ ] **Step 6: Commit** `feat(live): SignalR hub for campaign changes`

### Task 2: Campaign, member, hero, note and log saves announce

**Files:**

- Modify: `Features/Campaigns/CampaignRepository.cs`, `HeroRepository.cs`, `NoteRepository.cs`, `CampaignLogRepository.cs`, `Members/CampaignMemberService.cs`, and any other code that adds a `HeroSnapshot` or `Hero`
- Test: `DndMcpAICsharpFun.Tests/Live/CampaignAnnouncementTests.cs`

**Interfaces:**

- Consumes: `ILiveAnnouncer`, `RecordingAnnouncer`
- Produces: each constructor gains a last parameter `ILiveAnnouncer? live = null` (tests construct these by hand in many places)

What each save announces:

| Save | Message |
| --- | --- |
| `SetBooksAsync`/`TrySetBooksAsync`, `SetSettingAsync`, `SetUsesBastionsAsync`/`TrySet…`, `SetPublicAsync` | Settings |
| `DeleteAsync`, `AdminDeleteArchivedAsync` | Deleted, and `InvitesChanged` for each pending invitee (read before the delete) |
| `InviteAsync` (Invited or RoleUpdated) | Members, and `InvitesChanged` for each pending member of the campaign |
| `RespondAsync` | Members, and `InvitesChanged(userId)` |
| `LeaveAsync`, `RemoveAsync`, `ChangeRoleAsync` | Members, Party, Bastions, and `InvitesChanged(memberId)` |
| Hero create in a campaign, `MoveToCampaignAsync`, `MoveOutAsync`, `SetBuildAsync`, `SaveSnapshotAsync`, `SaveFightHpAsync`, `DeleteAsync` | Party with the hero id, for the campaign the hero is in or just left. A practice hero announces nothing |
| Note create, update, delete | Notes |
| `AddRollAsync`, `AddEncounterAsync`, `AddCombatAsync`, `RevealAsync`, log `DeleteAsync` | Log |

- [ ] **Step 1: Write the failing tests:** one per save in the table asserting the exact messages, plus for each class one refused save (wrong user or archived campaign) asserting that nothing is announced.
- [ ] **Step 2: Run and see them fail.** `dotnet test --filter-class "*CampaignAnnouncementTests"`
- [ ] **Step 3: Implement,** announcing after the commit and only on success or at least one changed row.
- [ ] **Step 4: Add a container test** `TheApp_GivesEveryWriterTheRealAnnouncer` in `DndMcpAICsharpFun.Tests/Di`: the optional parameter must not stay null in the running app.
- [ ] **Step 5: Run the tests above and the Campaign, Persistence and Di tests; see them pass.**
- [ ] **Step 6: Commit** `feat(live): campaign saves announce their change`

### Task 3: Fight, Bastion and user-administration saves announce

**Files:**

- Modify: `Features/Combat/CombatRepository.cs`, `Features/Bastions/BastionRepository.cs`, `Features/Auth/Admin/UserAdminService.cs`, `UserPurgeService.cs`
- Test: `DndMcpAICsharpFun.Tests/Live/FightAndBastionAnnouncementTests.cs`, the existing user-administration test classes

**Interfaces:**

- Consumes: `ILiveAnnouncer`, `RecordingAnnouncer`; same optional constructor parameter as Task 2

| Save | Message |
| --- | --- |
| Every write in `CombatRepository` | Combat with the combat id |
| Bastion save, link, unlink, turn, stores and gold writes, delete | Bastions with the Bastion id, when the Bastion is in a campaign |
| `SetCampaignAsync` | Bastions with the Bastion id, for the old and the new campaign |
| `UserAdminService.DeleteAsync`, `RestoreAsync` | Members for each campaign the user belongs to |
| `UserPurgeService.PurgeAsync` | Members, Party and Bastions for each campaign the user belonged to, Settings for one it archived, Deleted for one it deleted; read the campaign ids before the purge, announce after the commit |
| `CleanupArchivedCampaignsAsync` | Deleted for each deleted campaign |

- [ ] **Step 1: Write the failing tests:** one per row and one refused save per repository announcing nothing; a stale Bastion version announces nothing.
- [ ] **Step 2: Run and see them fail.**
- [ ] **Step 3: Implement.** A Bastion's campaign id is read in the same context as the save.
- [ ] **Step 4: Run the new tests and the Combat, Bastions and Admin tests; see them pass.** Extend the container test from Task 2 to these classes.
- [ ] **Step 5: Commit** `feat(live): fight, Bastion and user changes announce`

### Task 4: Browser script, page component, invites

**Files:**

- Create: `wwwroot/lib/signalr/signalr.min.js` (from `npm pack @microsoft/signalr@11.0.0`, with its licence file), `wwwroot/live.js`, `CompanionUI/Components/LiveUpdates.razor`, `CompanionUI/Live/LiveChange.cs`, `CompanionUI/Live/LiveReloadQueue.cs`, `CompanionUI/Components/InviteCount.razor`
- Modify: `CompanionUI/Components/App.razor`, the main layout, `wwwroot/app.css`, `CompanionUI/Pages/Campaigns/Campaigns.razor` and its page model
- Test: `DndMcpAICsharpFun.Tests/Live/LiveReloadQueueTests.cs`, the Campaigns page model tests

**Interfaces:**

- Consumes: the hub and messages from Task 1
- Produces:
  - `record LiveChange(CampaignPart? Part, long? ItemId)`; `Part` null means "catch up: reload everything"
  - `<LiveUpdates CampaignId="long?" OnChanged="EventCallback<LiveChange>" OnInvitesChanged="EventCallback" />`, shows nothing, leaves the group when disposed or when `CampaignId` changes
  - `LiveReloadQueue`: `Task PostAsync(LiveChange change, Func<LiveChange, Task> reload)`; one reload at a time, repeats of a waiting part are merged, a waiting catch-up replaces all waiting parts, an exception is logged and the queue goes on
  - `/campaigns?notice=closed` and `?notice=deleted`, mapped in code to "You can no longer see that campaign." and "That campaign was deleted."; any other value shows nothing

- [ ] **Step 1: Write the failing `LiveReloadQueue` tests:** `FiveMessagesDuringAReload_CauseOneMoreReload`, `DifferentParts_AreEachReloaded`, `CatchUp_ReplacesWaitingParts`, `AFailedReload_DoesNotStopTheNext`, `AfterDispose_NothingRuns`; and page model tests for the two notices and an unknown one.
- [ ] **Step 2: Run and see them fail; implement; see them pass.**
- [ ] **Step 3: Write `live.js`:** one connection per tab, started by the first registration. Registrations are counted per campaign, so the menu and a page can share it. It joins, then sends one catch-up, so a change between page load and join is not missed. After a drop or a failed start it retries for ever with pauses of 0, 2, 5, 10, then 30 seconds; after a reconnect it joins again and sends a catch-up. A refused join also sends a catch-up, so the page finds out it lost access. A page that is gone is ignored.
- [ ] **Step 4: Menu count and Campaigns page.** `InviteCount` (interactive) shows the number next to "Campaigns" from `CampaignMemberService.PendingAsync`, nothing at zero or on failure, with an accessible label "2 pending invites". The Campaigns page reloads its lists on `OnInvitesChanged` and leaves an open create form alone.
- [ ] **Step 5: Run the full suite and commit** `feat(live): pages receive campaign changes; invite count in the menu`

### Task 5: Campaign page and Game table update live

**Files:**

- Modify: `CompanionUI/Pages/Campaigns/CampaignDetail.razor`, `CampaignDetailModel.cs`, `CampaignTable.razor`, the table model, `CompanionUI/Components/CampaignLog.razor`, `InitiativeTracker.razor`
- Create: `CompanionUI/Live/LiveAccess.cs`
- Test: the page model tests, `DndMcpAICsharpFun.Tests/Live/LiveAccessTests.cs`

**Interfaces:**

- Consumes: `<LiveUpdates>`, `LiveChange`, the notices from Task 4
- Produces: `static string? LiveAccess.LeaveTarget(CampaignAccessInfo? access, LiveChange change)`: null = stay; `/campaigns?notice=deleted` for Deleted; `/campaigns?notice=closed` when access is null or `CanSee` is false

- [ ] **Step 1: Write the failing tests:** `LeaveTarget` for the four cases; a player who becomes a Viewer loses the dice tab and keeps the log; a settings change that another person made updates edition, books and the Bastions tab.
- [ ] **Step 2: Implement the campaign page.** Members, Settings, Deleted and catch-up read access again first, then leave or `Update` the model. Party, Notes and Bastions reload their own list. Open add, edit and confirm forms keep their fields. The note being edited stays open if the note still exists; if it was deleted in another tab, the form stays and saving reports it.
- [ ] **Step 3: Implement the Game table.** Log reloads the log. Combat reloads the tracker for Owner and Co-DM, but not while the tracker is busy or its end-of-fight review or a typed field is open; it reloads once that closes. Dice results, the built encounter and the typed label stay.
- [ ] **Step 4: Run the full suite and commit** `feat(live): campaign page and Game table update live`

### Task 6: Hero and Bastion pages update live

**Files:**

- Modify: `CompanionUI/Pages/Campaigns/HeroDetail.razor`, `CompanionUI/Pages/Bastions/BastionDetail.razor`, `BastionTurnsTab.razor`, `wwwroot/app.css`
- Create: `CompanionUI/Live/EditNotice.cs`, `CompanionUI/Components/EditNoticeBar.razor`
- Test: `DndMcpAICsharpFun.Tests/Live/EditNoticeTests.cs`

**Interfaces:**

- Consumes: `<LiveUpdates>`, `LiveAccess`
- Produces: `enum LiveEditAction { Ignore, Reload, Notify }` and `static LiveEditAction EditNotice.Decide(bool editing, bool saving, bool changed)`: not changed or saving → Ignore; editing → Notify; else Reload. `changed` compares the newest snapshot id (hero) or the version (Bastion) with the one the page holds

- [ ] **Step 1: Write the failing `Decide` tests** for every combination, and `OwnSaveEcho_IsIgnored`.
- [ ] **Step 2: Implement the hero page.** It reacts to Party with its own hero id, Members, Settings, Deleted, Bastions and catch-up. The notice reads "This hero changed while you were editing. Saving replaces the newer values." with "Load the new version" and "Keep editing". A hero that was deleted or moved away shows the existing not-found or leaves as in Task 5. The selected tab stays after a reload.
- [ ] **Step 3: Implement the Bastion page** the same way for Bastions with its own id, with the text "This Bastion changed while you were editing. Load the new version to save." The turns tab reloads its log and keeps orders being chosen.
- [ ] **Step 4: Run the full suite and commit** `feat(live): hero and Bastion pages update live`

### Task 7: Docs and live check (done by the controller)

- [ ] **Step 1:** CLAUDE.md and README describe the hub, the announcer rule ("a new campaign write must announce") and the single-copy limit; `pnpm lint:md` reports 0 errors.
- [ ] **Step 2:** Full suite green, 0 warnings, app rebuilt and healthy.
- [ ] **Step 3:** Live check with a DM, a player and a stranger in separate browser contexts: every scenario in the spec, also at 390 px, with a restart of the app in between. Remove the accounts and close the browsers.
