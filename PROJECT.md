# What you can do with the app

This page is for people who play Dungeons & Dragons. It says what the app does, task by task.
The **Help** page inside the app says which buttons to press.

## Contents

- [Signing in](#signing-in)
- [Chat, search and library](#chat-search-and-library)
- [Campaigns and roles](#campaigns-and-roles)
- [Sessions, history and notes](#sessions-history-and-notes)
- [Heroes](#heroes)
- [What the app works out for you](#what-the-app-works-out-for-you)
- [Items and coins](#items-and-coins)
- [Encounters and rewards](#encounters-and-rewards)
- [The Game table](#the-game-table)
- [Maps](#maps)
- [Bastions](#bastions)
- [Live pages, phones and keyboards](#live-pages-phones-and-keyboards)
- [Other AI programs](#other-ai-programs)
- [Admins](#admins)
- [Limits](#limits)

## Signing in

Press **Create account** on the sign-in page and confirm your email. Admins can also create accounts.

## Chat, search and library

- **Chat** answers questions about rules, spells, monsters, lore and your hero. Press a source under an answer to
  read the book page.
- It can also build and rate encounters, plan a level-up, review or suggest a build, make a non-player character or
  a group of them, prepare a session, and help with crafting and downtime.
- Tick **Search web** if the web may be searched too. Nothing from those web pages is stored.
- **Clear** deletes the conversation.
- **Library** lets you read the registered books, with contents, search and page arrows.
- **Builds** lists well-known character builds. **News** shows D&D news from around the web.

Answers can be wrong. Check the book page.

## Campaigns and roles

A campaign has a name, an edition (2014 or 2024), a setting if you like, and its source books.

![Party tab with three hero cards showing class, hit points, armour class and a Poisoned condition](UI/02-campaign-party.png)

| Role | What it can do |
| --- | --- |
| Owner (the creator, usually the DM) | Everything, including members and settings |
| Co-DM | Helps run the game: sessions, history, fights, encounters, maps and heroes |
| Player | Brings their own heroes and Bastions, rolls dice, writes private notes |
| Viewer | Reads only |

- The Owner invites a person by their exact email (20 tries an hour). The person accepts or declines.
- A campaign can be **public**. Every signed-in user can then read its party, history and the maps shown to
  players. Notes, the member list and players' usernames stay hidden.
- Members can leave. The Owner can change roles and remove people. Heroes and Bastions go back to their owners.
- If an owner's account is removed for good, a campaign with other members is frozen. An admin can delete it after
  a year.

## Sessions, history and notes

A **session** is one game night. While it is open, history entries, notes, rolls, fights and encounters are filed
in it, so you can read the night back in order. Each person sees only what they may see anyway.

- The Owner and Co-DMs start and end sessions, and can add a past one.
- A session where nothing happened for 12 hours counts as forgotten and takes nothing more.
- Players press **Join** with their hero, or **Not today**. Only the heroes who joined go into a new fight and are
  ticked for a party rest.
- **History** is the story so far. The Owner and Co-DMs write it; everyone who can open the campaign reads it.
- **Notes** are private. Only you see yours. An admin who views your account can see them too.

### A session from its story

The Owner and Co-DMs can paste a session that is already written down, with **+ From a story**. A line that starts
with a tag begins a block:

```text
#session 2026-12-20 The mill at night
#with Mira, Thorn
#history The old mill
The party found the miller tied up.
#note The miller lied
He has the cellar key.
#roll Mira Perception 17
```

A preview shows what will be made, and what is unclear, before anything is saved. Then all of it is saved, or
nothing. `#history` is read by everyone who can open the campaign, `#note` only by whoever pasted it.

![Preview of a tagged story where each line is marked Ready or Asks and a misspelled hero name is refused](UI/04-session-from-a-story.png)

The same text can say what the heroes got and spent, one thing per line:

| Line | What it does |
| --- | --- |
| `#hp Mira -7`, `#hp Mira +5`, `#hp Mira 12` | loses 7, regains 5, has 12 now |
| `#spent Mira slot 1 x2`, `#spent Mira pact x1`, `#spent Mira hit die d8 x2` | spell slots, Pact Magic slots and Hit Dice |
| `#use Mira Rage x2` | uses of a feature or of your own counter |
| `#xp each 300`, `#xp shared 1200`, `#xp Mira 300` | experience for each, divided, or for one hero |
| `#treasure Mira: 50 gp, Potion of Healing x2, Cursed Ring (secret)` | coins and items for one hero |
| `#treasure party: 120 gp, Rope x2` | coins and items for the party stash |

The preview shows each change with the value before and after, and a tick to leave it out.

A fight goes into the text with its rounds:

```text
#fight Goblins at the mill
#fighters Mira, Thorn, Goblin x2, Assassin (hidden)
#round 1
Mira hits Goblin 1 for 7, Goblin 2 hits Thorn for 5
#round 2
Goblin 1 down
The others flee through the window.
#end The miller is free
```

`A hits B for N`, `A heals B N`, `A misses B` and `B down` are understood. Other words are kept as text. Players
never read what names a hidden fighter or holds a number.

**Find the tags** asks the chat model to put tags into a plain text. Your words stay as you wrote them. What it can
not sort, and what it takes for a secret, becomes a private note. It can miss a secret, so check the result before
you save. A story of today goes into today's open session; any other makes its own.

## Heroes

- **Create a hero** with name, class, species, background and ability scores. A hero without a campaign is a
  practice hero and can be moved into one of the same edition later.
- **Starting equipment**: take the class and background packages, or start with gold and buy. You can also decide
  later. The best armour the hero is trained with is put on.
- **One active hero** per person in each campaign, the DM included. To play another one, press **Change hero**;
  the Owner or a Co-DM may have to allow it.
- **Death**: the Owner and Co-DMs can mark a hero dead or alive. A hero who ends a fight at 0 hit points dies,
  unless it is stable. A dead hero's sheet stays readable.
- **Level up**: the app asks each level for exactly the choices the books give it. It rolls the hit die once per
  level, or you take the fixed number.
- **Level up from the chat**: talk the picks over, then press **Back to level-up with these picks**. Only picks
  your chat names are filled in, and nothing is saved before **Take these levels**.
- **Follow a build**: pick a build and the level-up pre-fills its choices. The hero page shows whether you are
  still on it.
- **Versions**: every save of the sheet is kept. **Copy to campaign** makes a fresh copy of your hero elsewhere.
  **Export JSON** and **Import JSON** save a hero to a file and read it back. **Review this build** asks for advice.
- **Correct hero**: between sessions the Owner and Co-DMs can fix another player's sheet. The change is written to
  the campaign's history and nobody can delete that entry.

![New hero form for an elf wizard with the level 1 skills, cantrips and spells to pick](UI/14-new-hero.png)

## What the app works out for you

The **Now** box on a hero page, and the **Hero** tab of the Game table, hold what your hero has used up.

- Armour class, speed and initiative. A number you type by hand is kept as a difference.
- Weight carried and the limit. Over it, the speed drops; nothing is refused. In a 2014 campaign the Owner can
  switch on the Encumbrance variant.
- Conditions, set by the Owner and Co-DMs. The app applies advantage, disadvantage, failed saves and speed.
  What depends on distance or sight is shown as a reminder.
- Exhaustion, by 2014 or 2024 rules.
- **Short and long rests**, with a list of what comes back before you confirm. The DM can rest the whole party.
- Uses of limited features such as Rage or Second Wind, plus your own counters.
- Charges of magic items. A long rest gives back what the book says.
- **Simulate** tries rolls with made-up conditions. Nothing is saved.

![Cleric's page with uses left of each feature and charges left on a wand](UI/09-hero-resources.png)

When the app cannot work out a number, it says so. It does not guess.

## Items and coins

- **Give magic item**: the Owner and Co-DMs add an item to a hero, with the books' numbers per level as a guide.
- **Secret items**: an item can be marked for the DM and that hero only. Other players see no hint of it, though
  a number it changes, such as armour class, still shows. **Reveal** opens it up.
- **Give to…**: players give items or coins from their active hero to another. The other player is not asked.
  Worn or attuned items must be taken off first.
- **Party stash**: coins and items that belong to nobody yet. The DMs put things in and hand them out.

## Encounters and rewards

In the **Encounter builder** you set the party's levels and add monsters, or press **Fill for me**. The app rates
the difficulty. **Suggest** asks for changes and **Simulate one fight** gives a rough idea of how it may go.

![Encounter builder showing monsters, a Moderate rating, a rough fight estimate and a gold reward](UI/07-encounter-builder.png)

- Save an encounter to your own list, then copy it into a campaign. Players never see that list.
- **Roll a reward** from the treasure tables of the edition. You can change it.
- After the fight, **Give to party** hands the reward out once: coins per hero and a hero for each item.

## The Game table

The Game table is the shared screen for a session: the fight, the map, dice, your hero and the log.

![DM's Game table in round 2 with hit points, a hidden spy and a hero at 0 hit points about to make a death save](UI/15-game-table-dm.png)

- The DM starts a fight from a prepared encounter. It moves through turns, with hits, heals, temporary hit points,
  conditions and **Undo** for the last hit or heal.
- Players see heroes' hit points and only **Unhurt**, **Hurt**, **Bloodied** or **Down** for monsters. The DM can
  hide fighters, rename them, or show players everything.
- A player sets initiative, hits or heals their own hero, and ends their turn.
- While a hero is in a fight, nothing about it can be changed from outside the fight, not even by the DM.
- At 0 hit points a hero makes **death saves**. The server rolls and counts them.
- **Rounds** keeps what happened. After the fight, players can read it without monster numbers or hidden fighters.
- **Dice**: everyone watches the same dice land. The server rolls, adds your bonus and logs the result. The DM can
  allow one reroll.
- A paladin's aura and the Dueling fighting style can be switched on so that rolls include them.

![Player's Game table without the hidden spy, monsters shown only as Hurt or Unhurt](UI/16-game-table-player.png)

## Maps

- **Maps** is your own library. Upload PNG, JPEG or WebP pictures up to 10 MB, at most 200 maps. Nobody else sees
  your library.
- A campaign links maps from it (at most 100). A new one is hidden until **Visible** is ticked. **On table** shows
  one map to everyone at the Game table.
- You can have a map drawn from a description, if the image server is running. Keep it or try again. Drawn maps are
  good for atmosphere; for exact rooms and distances, upload a map.

## Bastions

A Bastion is a hero's home base (2024 rules). Pick its facilities, link heroes, use it in a campaign and take its
turns there.

![Bastion with one linked hero, two special facilities and two basic facilities](UI/21-bastion.png)

## Live pages, phones and keyboards

- Open pages follow what other people save, without a reload. If someone changes something you are editing, your
  text stays and the page asks what to do.
- A dot shows who has the campaign open.
- Every page also works on a phone.
- With a keyboard you can skip the links and close small windows with Escape. The pages are checked automatically
  against WCAG rules.

![Hero page on a phone with hit points, spell slots, Hit Dice and coins](UI/22-phone-hero.png)

## Other AI programs

A program that speaks MCP can use the app as you. Make a key on **MCP access**. It is shown once, and anyone who
has it can act as you. Revoke it when you no longer need it. The tools look up the books and do what the chat can:
encounters, level-ups, builds, characters, crafting, downtime and session preparation.

## Admins

- **Users**: create, disable, delete and restore accounts, and give the admin role. A deleted account can be
  restored for 6 months.
- **View as**: see the app as a user, look only, for at most 30 minutes. The user is told.
- **Books** and **Review**: add books and check what was read from them.
- **Maintenance**: one-off upkeep.
- **Eval**: test the quality of the chat's answers and keep the history.
- **Trace links**: open a chat answer or an eval result in Langfuse and see which tools the chat used, what it found
  and how long it took.

## Limits

- The app runs as **one copy only**. Running fights and live updates live in its memory.
- A small local chat model can be wrong. Level-up picks taken from a chat are checked against the books, but the
  chat's own text is not.
- **Find the tags** can miss a secret.
- Drawing a map uses the same graphics card as the chat, so chat answers wait until the map is done.
- A fight keeps up to 500 lines of rounds. Only the first 20 copies of a charged item are counted.
- A permission to reroll is lost if the app restarts or the table is idle for 30 minutes.
