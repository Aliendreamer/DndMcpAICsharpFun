# Design

## Decisions

**D1. One page, `/help`,** for every signed-in user, with a list of its parts at the top and a link to each part
(`/help#story`). Plain static text in one Razor file per part, so a change to a feature can change its help in the same
commit. No search, no pictures: they go out of date.

**D2. By task and by role.** First steps; campaigns and inviting people; heroes and levelling up; the hero page during play;
sessions and who is there; a session from a story (all tags, with an example to copy); the Game table, fights and dice; rests;
encounters, rewards and the party stash; giving things and secret items; maps; Bastions; the chat, the library and builds; MCP
keys. A part says who may do it (Owner, Co-DM, player, viewer). The admin part shows only for admins.

**D3. Only what is true.** Every sentence is checked against the page it speaks of, with the words of its buttons.

**D4. The version** is `Version` in `Directory.Build.props`, `0.9.0` for now, because 1.0.0 comes after the roadmap. The image
is built with the commit (`GIT_REV` build argument), shown as "Version 0.9.0 · 5a22633c"; without it only the number.
One line at the end of every page and of the phone's menu; it must not take the place of a scrolling list.

## Risks

- Help that is wrong is worse than none. CLAUDE.md gets the rule that a change to a feature changes its help.
