# <a id="DndMcpAICsharpFun_Features_Bastions"></a> Namespace DndMcpAICsharpFun.Features.Bastions

### Classes

 [AttachableBastion](DndMcpAICsharpFun.Features.Bastions.AttachableBastion.md)

A Bastion that could be attached to a campaign; `Reason` says why it cannot (null = it can).

 [BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

A loaded Bastion with its working copy: pages edit `Draft` through `BastionService`
and the plan follows; `Saved` is what the database holds.

 [BastionDataSource](DndMcpAICsharpFun.Features.Bastions.BastionDataSource.md)

Reads the Bastion facilities (<code>BastionFacility</code> entities of the 2024 edition) and the book's Bastion tables
(structured tables of the 2024 DMG, <code>dmg24.table.*</code>). Cached six hours (keys <code>bastion:facilities:2024:v3</code> and
<code>bastion:rules:2024</code>); an empty answer is kept thirty seconds. A missing table gives empty rules, not an error.

 [BastionDataWarmup](DndMcpAICsharpFun.Features.Bastions.BastionDataWarmup.md)

Pre-loads the Bastion facilities and tables after the host is up, so the first Bastions page is not built from a cold
cache. Never blocks startup, logs a failure as a warning, stops at once when the host stops, and never throws.

 [BastionEngine](DndMcpAICsharpFun.Features.Bastions.BastionEngine.md)

Pure planning for a Bastion: slots, qualification and build prices, all from the book data passed in.

 [BastionEvent](DndMcpAICsharpFun.Features.Bastions.BastionEvent.md)

One row of the Bastion Events table: rolls <code>From</code> to <code>To</code> (d100).

 [BastionKindText](DndMcpAICsharpFun.Features.Bastions.BastionKindText.md)

The one place that words the Bastion kinds for the pages and messages.

 [BastionLink](DndMcpAICsharpFun.Features.Bastions.BastionLink.md)

A Bastion as a link on a campaign or hero page.

 [BastionPlan](DndMcpAICsharpFun.Features.Bastions.BastionPlan.md)

The engine's answer for a layout: slots, options, pick flags, build totals and how they add up.

 [BastionRepository](DndMcpAICsharpFun.Features.Bastions.BastionRepository.md)

Persists Bastions, their hero links and turn log behind the campaign access gate. A Bastion's plan, links,
Stores and campaign change only by its owner; turns by the owner or the campaign's Owner and Co-DM (R5). Campaign members
read each other's Bastions; anything else behaves as not found.

 [BastionRules](DndMcpAICsharpFun.Features.Bastions.BastionRules.md)

The Bastion tables of the book. Empty (`IsEmpty`) when the tables are not in the store.

 [BastionService](DndMcpAICsharpFun.Features.Bastions.BastionService.md)

The one thing the Bastion pages call: loads a Bastion with its linked heroes and the book data, edits a
working copy with the engine's rules checked first (an error string comes back when refused), and saves.

 [BastionSummary](DndMcpAICsharpFun.Features.Bastions.BastionSummary.md)

One row of the Bastions list.

 [BastionTurnRequest](DndMcpAICsharpFun.Features.Bastions.BastionTurnRequest.md)

A turn the user asks for: orders, or Maintain (which ignores the orders and rolls a Bastion event;
<code>EventRoll</code> null = roll for me).

 [BastionTurns](DndMcpAICsharpFun.Features.Bastions.BastionTurns.md)

Pure turn resolution: validates the orders, prices them from the book data, releases finished work and
advances the day. No database, no clock; the roll is injected.

 [CampaignChoice](DndMcpAICsharpFun.Features.Bastions.CampaignChoice.md)

A 2024 campaign a Bastion can be tied to.

 [ContributorFacts](DndMcpAICsharpFun.Features.Bastions.ContributorFacts.md)

What one contributor (a linked hero, or the fun-mode ticks) brings to a Bastion. <code>AnyFocus</code> is the fun-mode
"any focus" tick: it satisfies every focus prerequisite. <code>NotContributing</code> carries the reason a contributor gives
no slots (for example a 2014 hero).

 [ContributorSlots](DndMcpAICsharpFun.Features.Bastions.ContributorSlots.md)

Special facility slots of one contributor.

 [EnlargeRow](DndMcpAICsharpFun.Features.Bastions.EnlargeRow.md)

Enlarging a basic facility from one space to the next.

 [FacilityData](DndMcpAICsharpFun.Features.Bastions.FacilityData.md)

A Bastion facility from the book (the 2024 DMG), read from its entity.

 [FacilityOption](DndMcpAICsharpFun.Features.Bastions.FacilityOption.md)

Whether one contributor may take one special facility, and why not.

 [FacilityOrder](DndMcpAICsharpFun.Features.Bastions.FacilityOrder.md)

One order given to a special facility on a turn. <code>Option</code> names the option of the book's order;
<code>TypedGp</code> is the price the user types when the book gives none; <code>Rarity</code> is needed for options priced from
the Magic Item Crafting table; <code>ProduceName</code>/<code>ProduceQuantity</code> name what reaches the Stores when the work
is done; <code>GoldIn</code> is typed income of an order that earns money; <code>HeroId</code> tells apart facilities of the same
name picked by different contributors.

 [GoldSpend](DndMcpAICsharpFun.Features.Bastions.GoldSpend.md)

The Stores' gold, the History and the version after a spend, or an error.

 [GpDays](DndMcpAICsharpFun.Features.Bastions.GpDays.md)

Gold and days of one build.

 [LinkableHero](DndMcpAICsharpFun.Features.Bastions.LinkableHero.md)

A hero that can still be linked (2024, level 5 or more, in the Bastion's campaign when it has one).

 [LinkedHero](DndMcpAICsharpFun.Features.Bastions.LinkedHero.md)

A hero linked to a Bastion, as the pages show it.

 [OrderOption](DndMcpAICsharpFun.Features.Bastions.OrderOption.md)

One option of an order a facility takes. <code>CostFrom</code> names the table the price comes from
("Magic Item Crafting"), else null. <code>Rarities</code> lists the rarities the option may craft (null = any row of the table).

 [PickStatus](DndMcpAICsharpFun.Features.Bastions.PickStatus.md)

State of one pick in the layout; an unqualified pick is kept and flagged.

 [Prerequisite](DndMcpAICsharpFun.Features.Bastions.Prerequisite.md)

A prerequisite of a facility. For a focus prerequisite <code>Foci</code> are the accepted foci and <code>AnyFocus</code>
accepts any focus; <code>Label</code> is the book's wording (may be empty).

 [Rarity](DndMcpAICsharpFun.Features.Bastions.Rarity.md)

Rarity names are data (they come from the Magic Item Crafting table); this is the one place they are compared.

 [SlotRow](DndMcpAICsharpFun.Features.Bastions.SlotRow.md)

Special facility slots a contributor of at least <code>Level</code> gives (the last row at or below the level wins).

 [StoreTake](DndMcpAICsharpFun.Features.Bastions.StoreTake.md)

The Stores after one unit was taken (or an error: not found, stale, or the item is gone) and the row's new version.

 [TurnResult](DndMcpAICsharpFun.Features.Bastions.TurnResult.md)

The outcome of `Resolve`: the turn record and the Bastion's new state, or an error
(then nothing changed).

### Interfaces

 [IBastionDataSource](DndMcpAICsharpFun.Features.Bastions.IBastionDataSource.md)

Cached Bastion facility and rules data for the engine.

### Enums

 [BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)

The kind of order a special facility takes. Saved as its name in a turn's record.

 [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

The size of a facility. Saved as its name ("Cramped"), so older rows load unchanged.

 [FacilityType](DndMcpAICsharpFun.Features.Bastions.FacilityType.md)

 [FocusKind](DndMcpAICsharpFun.Features.Bastions.FocusKind.md)

The spellcasting focus a class gives (a prerequisite may also accept any focus).

 [PrerequisiteKind](DndMcpAICsharpFun.Features.Bastions.PrerequisiteKind.md)

What a facility prerequisite asks for. Anything the data names that is not one of these is `Other`.

