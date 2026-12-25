# <a id="DndMcpAICsharpFun_Features_Combat_Live"></a> Namespace DndMcpAICsharpFun.Features.Combat.Live

### Classes

 [AddDeathFailure](DndMcpAICsharpFun.Features.Combat.Live.AddDeathFailure.md)

The DM adds one failure to what the fight holds now.

 [AddFighter](DndMcpAICsharpFun.Features.Combat.Live.AddFighter.md)

 [AddParty](DndMcpAICsharpFun.Features.Combat.Live.AddParty.md)

Adds the campaign's heroes that are not in the fight yet (DM only). Answers `FightReply`.

 [AddSessionHeroes](DndMcpAICsharpFun.Features.Combat.Live.AddSessionHeroes.md)

These heroes came into the session: those still in it and not in the running fight join it. No page sends it,
whoever saved the change does, so it checks no caller. It never expires. Answers `FightReply`.

 [AdjustHp](DndMcpAICsharpFun.Features.Combat.Live.AdjustHp.md)

Hit (negative) or heal (positive), added to the HP the fight holds now.

 [AllowReroll](DndMcpAICsharpFun.Features.Combat.Live.AllowReroll.md)

The DM lets a player roll their latest roll again, once. Answers `RollReply`.

 [AreTablesAlive](DndMcpAICsharpFun.Features.Combat.Live.AreTablesAlive.md)

The health check's question. Answers `TablesAlive`.

 [CampaignRowsChanged](DndMcpAICsharpFun.Features.Combat.Live.CampaignRowsChanged.md)

Something outside the fight changed its rows (a hero left, the campaign went). No reply.

 [ChangeFight](DndMcpAICsharpFun.Features.Combat.Live.ChangeFight.md)

One change to the running fight. Answers `FightReply`.

 [CountDeathSave](DndMcpAICsharpFun.Features.Combat.Live.CountDeathSave.md)

Applies what the server rolled for the reserved death save: the die's face and the total with bonuses.

 [DmFight](DndMcpAICsharpFun.Features.Combat.Live.DmFight.md)

The DM's view of the running fight: fresh copies, safe for a page to hold and change. The exhaustion is the
heroes' own, by hero id, and no part of the fight.

 [EndFight](DndMcpAICsharpFun.Features.Combat.Live.EndFight.md)

Saves the fight to the tables, ends it and forgets its journal (DM only). Answers `FightEnded`.

 [EndMyTurn](DndMcpAICsharpFun.Features.Combat.Live.EndMyTurn.md)

A player passes their own fighter's turn; names the round so a late or repeated press does nothing.

 [FightActor](DndMcpAICsharpFun.Features.Combat.Live.FightActor.md)

The live copy of one running fight. A change is decided by `FightRules`, stored as one event in Akka's
journal, then applied, answered and announced, in that order; the tables follow in the background. Slow work (the
table sync, adding fighters, ending) keeps the mailbox, so nothing interleaves. Logs ids only: the state holds secrets.

 [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

Who sends a command: the signed-in user and their role in the fight's campaign (null when they have none).

 [FightChanged](DndMcpAICsharpFun.Features.Combat.Live.FightChanged.md)

What a command changed, as results and not intents: null means unchanged. A command stores at most one of these.
<code class="paramref">Set</code> holds whole fighters (replaced by id, or added); <code class="paramref">Removed</code> holds ids.

 [FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md)

A request to change the running fight. Closed: a new one does not build until `FightRules` decides it.

 [FightDeadline](DndMcpAICsharpFun.Features.Combat.Live.FightDeadline.md)

 [FightEnded](DndMcpAICsharpFun.Features.Combat.Live.FightEnded.md)

 [FightGone](DndMcpAICsharpFun.Features.Combat.Live.FightGone.md)

 [FightHeroHp](DndMcpAICsharpFun.Features.Combat.Live.FightHeroHp.md)

 [FightHeroMax](DndMcpAICsharpFun.Features.Combat.Live.FightHeroMax.md)

Asks the table actors alone, so the state's repository can use it without a cycle.

 [FightHp](DndMcpAICsharpFun.Features.Combat.Live.FightHp.md)

A hero's hit points in the running fight. <code class="paramref">MaxHalved</code>: the maximum is the one exhaustion
halved, not one the DM typed.

 [FightJournal](DndMcpAICsharpFun.Features.Combat.Live.FightJournal.md)

Where a fight's journal lives, and the removal of what Akka's own delete leaves behind: the journal keeps the last
deleted event (marked, with its payload) so sequence numbers are never reused. A fight that is over has no use for
that, and the payload holds its secrets.

 [FightJournalCleanup](DndMcpAICsharpFun.Features.Combat.Live.FightJournalCleanup.md)

Once, after the actor system is up and without holding the start: removes the journal and snapshots of fights that are
over (their row is missing or not Active), left behind when the app died before an ended fight was purged or a
campaign was deleted while no actor ran. Only <code>fight-{id}</code> ids are looked at, and a fight with an Active row is
never touched. A failure is logged and the next start tries again.

 [FightLateHeroes](DndMcpAICsharpFun.Features.Combat.Live.FightLateHeroes.md)

Asks the table actors alone, so the attendance and session repositories can use it without a cycle.

 [FightLoadFailed](DndMcpAICsharpFun.Features.Combat.Live.FightLoadFailed.md)

 [FightMetrics](DndMcpAICsharpFun.Features.Combat.Live.FightMetrics.md)

The fight system's own measurements. Tags are only the kind of message or work and how it ended: never an id, a name
or anything a fight holds.

 [FightReady](DndMcpAICsharpFun.Features.Combat.Live.FightReady.md)

 [FightRecoveryFailed](DndMcpAICsharpFun.Features.Combat.Live.FightRecoveryFailed.md)

Unreadable: the stored data cannot be deserialized, so the fight starts from its rows. Otherwise the journal stays.

 [FightReply](DndMcpAICsharpFun.Features.Combat.Live.FightReply.md)

 [FightRules](DndMcpAICsharpFun.Features.Combat.Live.FightRules.md)

The fight's rules as pure functions: `Decide` says whether a command is allowed and what it changes,
`Apply` makes the change. Same behavior as the tracker's repository writes, plus what a Player may do.

 [FightSerializer](DndMcpAICsharpFun.Features.Combat.Live.FightSerializer.md)

Writes the journal's events and snapshots as JSON. Bound only to the persisted types (`FightStarted`,
`FightChanged`, `FightState`), enums by name. The manifest carries a version; one this code
does not know throws, and the fight actor then falls back to the rows.

 [FightService](DndMcpAICsharpFun.Features.Combat.Live.FightService.md)

The only way pages reach the fight actors, so the only place that decides who may do what: every call asks
`CampaignAccess` first (no cache), and the actors trust the role this puts in the message. A user with no
access, or in an archived campaign, gets nothing and changes nothing; a role that can never make a change is refused
here, before any actor is asked. Never logs a command, a state or a view: they hold secrets.

 [FightServices](DndMcpAICsharpFun.Features.Combat.Live.FightServices.md)

What the actors need from the host. Resolved on first use, so a host that never runs a fight needs none of it.

 [FightStarted](DndMcpAICsharpFun.Features.Combat.Live.FightStarted.md)

The first event of a fight's journal: the fight as it was loaded from its rows, the base the later changes build on.

 [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

The whole running fight. The collections do not compare by content under record equality, so compare their contents.
<code class="paramref">RemovedIds</code> remembers removed fighters so a later sync or restart does not bring them back.

 [FightSystemHealthCheck](DndMcpAICsharpFun.Features.Combat.Live.FightSystemHealthCheck.md)

Asks the table actors for a sign of life. No fight is started, read or changed by it.

 [FightTimings](DndMcpAICsharpFun.Features.Combat.Live.FightTimings.md)

How long the fight actors wait; the defaults are the real values, tests shorten them.

 [FightTurn](DndMcpAICsharpFun.Features.Combat.Live.FightTurn.md)

The turn marker after a pass or a removal.

 [Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)

One participant of the running fight, as the fight holds it (the real values, before any masking for players).

 [FollowHeroMaxHp](DndMcpAICsharpFun.Features.Combat.Live.FollowHeroMaxHp.md)

A hero's hit point maximum changed outside the fight. Not a `FightCommand`: no page sends it,
whoever saved the change does. It never expires: the change is saved already. Answers `FightReply`.

 [GainTempHp](DndMcpAICsharpFun.Features.Combat.Live.GainTempHp.md)

Temporary hit points for a hero's fighter (the DM, or its player); the larger of the old and new number counts.

 [GetFight](DndMcpAICsharpFun.Features.Combat.Live.GetFight.md)

The running fight as it is now. Answers `FightReply`.

 [GetRerolls](DndMcpAICsharpFun.Features.Combat.Live.GetRerolls.md)

Which rolls have an unused allowance right now. Answers `RerollsReply`.

 [HeroMaxChange](DndMcpAICsharpFun.Features.Combat.Live.HeroMaxChange.md)

Whether exhaustion halves a hero's maximum now. No number: the fight works it out from the maximum the hero
joined with. <code class="paramref">SavedAt</code> gives the order of two steps.

 [HpAdjusted](DndMcpAICsharpFun.Features.Combat.Live.HpAdjusted.md)

The outcome of a hit or heal; `Step` is null when nothing changed.

 [HpStep](DndMcpAICsharpFun.Features.Combat.Live.HpStep.md)

What one hit or heal changed, enough to take it back: `UndoHp`.

 [JournalFailure](DndMcpAICsharpFun.Features.Combat.Live.JournalFailure.md)

Tells the two ways a fight's journal can fail to recover apart. Stored data that cannot be deserialized (an unknown
event version, a broken payload) will never read, so the fight starts again from its rows. Anything else (a dropped
connection, a timeout, an open circuit breaker) says nothing about the data: the journal stays as it is.

 [MoveFighter](DndMcpAICsharpFun.Features.Combat.Live.MoveFighter.md)

 [NextTurn](DndMcpAICsharpFun.Features.Combat.Live.NextTurn.md)

The DM passes the turn.

 [PlayerFightView](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightView.md)

 [PlayerFightViews](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightViews.md)

 [PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)

 [RemoveFighter](DndMcpAICsharpFun.Features.Combat.Live.RemoveFighter.md)

 [Reroll](DndMcpAICsharpFun.Features.Combat.Live.Reroll.md)

A player uses an allowance on their latest roll. Answers `RollReply`.

 [RerollsReply](DndMcpAICsharpFun.Features.Combat.Live.RerollsReply.md)

The entries with an unused allowance, and the entries the DM can still allow (the actor's latest player rolls).

 [RollDice](DndMcpAICsharpFun.Features.Combat.Live.RollDice.md)

One roll. The pool, the bonus and the log text were made and checked by <code>RollService</code>; the actor
rolls the faces itself. <code class="paramref">NoDice</code> is an automatic failure: nothing is rolled. A roll that is
<code class="paramref">Final</code> can never be rerolled (a death save), and a <code class="paramref">Hidden</code> one is the DMs' only.
Answers `RollReply`.

 [RollReply](DndMcpAICsharpFun.Features.Combat.Live.RollReply.md)

<code class="paramref">Result</code> is what a `RollDice` rolled.

 [RollsActor](DndMcpAICsharpFun.Features.Combat.Live.RollsActor.md)

The dice of one campaign's table: a plain child of `TableActor`. It takes one message at a time (the async
handlers hold the mailbox until they finish), so one allowance gives one reroll however the presses interleave. It
writes each roll's final result to the campaign log, then announces. The allowances and the pools to roll again live
only here: a restart, or the table's idle stop, ends them. It trusts the role in the message, which
<code>RollService</code> read just before. Never logs a face, a purpose or a name.

 [SetConcentration](DndMcpAICsharpFun.Features.Combat.Live.SetConcentration.md)

The spell the fighter concentrates on; null or blank ends it.

 [SetConditionRounds](DndMcpAICsharpFun.Features.Combat.Live.SetConditionRounds.md)

 [SetDeathSaves](DndMcpAICsharpFun.Features.Combat.Live.SetDeathSaves.md)

The DM corrects a hero's death saves; three successes are stable. A null count stays as the fight holds it.

 [SetHidden](DndMcpAICsharpFun.Features.Combat.Live.SetHidden.md)

 [SetInitiative](DndMcpAICsharpFun.Features.Combat.Live.SetInitiative.md)

 [SetMaxHp](DndMcpAICsharpFun.Features.Combat.Live.SetMaxHp.md)

 [SetPlayerName](DndMcpAICsharpFun.Features.Combat.Live.SetPlayerName.md)

 [SetShowAll](DndMcpAICsharpFun.Features.Combat.Live.SetShowAll.md)

 [StartEncounter](DndMcpAICsharpFun.Features.Combat.Live.StartEncounter.md)

Starts a fight from a campaign encounter with its monsters and the party, all of it or nothing (DM only). Answers
`FightReply`: `AlreadyRunning` (nothing is added) or `EncounterGone`.

 [StartFight](DndMcpAICsharpFun.Features.Combat.Live.StartFight.md)

Starts a fight without fighters (DM only). Answers `FightReply`; `AlreadyRunning`
when one runs. No page sends it (`StartEncounter` does that); the actor tests set up their fights with it.

 [FightActor.StopIdle](DndMcpAICsharpFun.Features.Combat.Live.FightActor.StopIdle.md)

Asks the fight to do a final sync and stop (the table is idle or retiring).

 [TableActor](DndMcpAICsharpFun.Features.Combat.Live.TableActor.md)

One campaign's table. It finds the running fight once, then tracks it through start and end. The fight actor is its
child: it is watched and made again on the next message. After `Idle` without a message it
stops the child (which syncs first) and itself. Holds no roles: callers send theirs with every message.

 [TableIdle](DndMcpAICsharpFun.Features.Combat.Live.TableIdle.md)

Sent by a table that has been idle; the parent answers `TableRetire` once it has forgotten it.

 [TableNotifier](DndMcpAICsharpFun.Features.Combat.Live.TableNotifier.md)

Sends "the rows changed" to the table actors. A campaign without a table actor is left alone.

 [TableRetire](DndMcpAICsharpFun.Features.Combat.Live.TableRetire.md)

 [TablesActor](DndMcpAICsharpFun.Features.Combat.Live.TablesActor.md)

The one door to the fights: routes each message to the table actor of its campaign, starting it when needed.

 [TablesAlive](DndMcpAICsharpFun.Features.Combat.Live.TablesAlive.md)

 [TakeDeathSave](DndMcpAICsharpFun.Features.Combat.Live.TakeDeathSave.md)

Reserves this turn's death save of a hero at 0 hit points (the DM, or its player). No dice here.

 [ToggleCondition](DndMcpAICsharpFun.Features.Combat.Live.ToggleCondition.md)

 [UndoHp](DndMcpAICsharpFun.Features.Combat.Live.UndoHp.md)

Takes a hit or heal back (DM only); refused once the fighter's HP is no longer what that step left.

### Interfaces

 [IExpiring](DndMcpAICsharpFun.Features.Combat.Live.IExpiring.md)

A message that changes something. It carries the moment its sender gives up; once that has passed, the actors drop it
before deciding or writing anything (a change reported as failed must not land later). Null never expires. Reads and
the fight's own internal messages are not expiring.

 [IFightHeroHp](DndMcpAICsharpFun.Features.Combat.Live.IFightHeroHp.md)

The hit points of a campaign's heroes in its running fight, for the pages that show a hero: the hero's own row follows
only when the fight ends.

 [IFightHeroMax](DndMcpAICsharpFun.Features.Combat.Live.IFightHeroMax.md)

Tells the running fight that a hero's exhaustion halves its hit point maximum, or no longer does.

 [IFightLateHeroes](DndMcpAICsharpFun.Features.Combat.Live.IFightLateHeroes.md)

Tells the running fight that heroes came into the session.

 [IRollMessage](DndMcpAICsharpFun.Features.Combat.Live.IRollMessage.md)

A message for the table's rolls actor. `TableActor` hands it on before any fight logic.

 [ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md)

Every message to the table actors names its campaign; `TablesActor` routes on it.

 [ITableNotifier](DndMcpAICsharpFun.Features.Combat.Live.ITableNotifier.md)

Tells the table actors that a campaign's rows changed outside the fight. Never starts an actor.

### Enums

 [FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)

 [FightWork](DndMcpAICsharpFun.Features.Combat.Live.FightWork.md)

The work of a fight that can fail behind the DM's back.

 [HealthState](DndMcpAICsharpFun.Features.Combat.Live.HealthState.md)

