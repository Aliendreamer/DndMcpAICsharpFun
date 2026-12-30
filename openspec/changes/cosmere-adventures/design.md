# Design

## Approaches

**How the app knows an adventure.** (a) From the title or the text: a guess, and a wrong one tells the story. (b) A list of slugs in the
code: every new book needs a release. (c) **Chosen:** the admin says it when adding the book, as for the world. It must be answered, not
only ticked: a forgotten tick box would show the adventure to everyone.

**Where it is hidden.** (a) On the pages: a direct address or a new reader of the books would still show it. (b) Row-level security: the
entries are files and memory, not rows. (c) **Chosen:** in the services that hand out books, pages and entries. Without a known admin they
hide, so a forgotten case shows too little, never too much.

**What an adventure repeats.** Measured on the six: 21 of Stonewalkers' 34 opponents and all weapons are in the main books, with
the same values or fewer. But of 137 rules texts with a name the main books have too, almost none says the same ("Aftermath",
"Getting Started"). (a) Kind and name decide for all kinds, as for the Starter Rules: adventure text would be lost. (b) **Chosen:** kind and name
decide for every kind except `rule` and `table`.

## Decisions

- `IngestionRecord.IsAdventure` (bool, false for D&D and for the books already there). Form field `adventure`, `true` or `false`: required for
  Cosmere, refused for D&D. It can't be changed later, like the world: delete the book and add it again.
- One class says who sees an adventure: `CosmereAdventures.VisibleTo(DbSessionState?)`, true only for a signed-in admin. A look-only view is
  the viewed user and never an admin. It also holds the adventure pages of a magazine (`chasmfiend-magazine-2`, PDF pages 18 to 21).
- `ICosmereCatalog.AllAsync` gives what the current user may see; every caller that answers someone uses it without knowing the rule. Only
  the fill asks for all entries, by a second method with a name that says so.
- The search by meaning asks the vectors only for the books of the visible entries. Otherwise hidden entries would take a player's places,
  and answers would get worse without a reason anyone could see.
- The list of the Library is kept in memory for everyone, so the choice is made after the memory, never before it.
- Pictures of adventure pages are sent with `no-store`: a browser that showed them to an admin must not show them in "View as".
- The evaluation of the set "Cosmere" is started by admins only and shown to admins only, so its questions are asked as an admin.
- The main books of a world stand once, in the catalog's code: the Handbook and the World Guide of Stormlight, and of Mistborn. Step 3
  needs nothing new, and a new world is one line.
- Titles for the app, which make the file names: "Stonewalkers", "Bridge Nine", "The First Step", "The First Step Solo",
  "Speak the Words", "Stormlight Scenarios".
- An admin's saved conversations may hold what an adventure says. They are the admin's own and stay.
