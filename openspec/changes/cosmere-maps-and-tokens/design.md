# Design

## Approaches

**How the maps get in.** (a) A tool that writes them straight into the store and the database: no clicking, but it goes past the checks of the
page and is used once. (b) Uploading 45 files one by one: no code, a lot of clicking. (c) **Chosen:** the Maps page takes several files at once.
It is a small change, and useful for every user.

**The big maps.** (a) Raise the app's limits: one map has 251 megapixels, which takes about a gigabyte of memory to open. (b) **Chosen:** make
them smaller once, before the upload. Three were tried: 54 to 319 MB became 2 to 5 MB, and the longest side still has 5,800 to 6,900 pixels.

**Stonewalkers.** Its maps file is cut into pages for printing. (a) Put the pages together again: they overlap, so each map is handwork.
(b) **Chosen:** take the maps from the adventure book, where each is one picture. The names of the places are written over the picture there and
are not part of it, so players can see these maps. They are smaller (800 to 1,900 pixels wide).

**Tokens.** (a) Leave them out. (b) **Chosen:** the files as they are in the Library, as the handouts are. (c) Tokens on the map: a feature
of its own.

## Decisions

- Of a map with and without squares, the one **with squares**: the app draws none itself.
- The ready maps are WebP files in `CosmereRpg/ready-maps/`, at most 38 megapixels and 10 MB, named "adventure, chapter, place", so that the
  list on the Maps page can be read.
- Uploading: up to 50 files at a time, one after the other, so only one picture is in memory. With one file the name can be typed as today;
  with several, each is named after its file and the name box says so. A refused file doesn't stop the others: at the end the page says how many are
  in the library, and names each refused one with the reason. A full library stops the rest. File names are never logged.
- Seven Library files. For admins only: the maps and tokens of Bridge Nine, of Stonewalkers and of Mistborn Legacy, the art of Mistborn Legacy,
  the token sheets of Stormlight Scenarios and of Speak the Words. For everyone: the token sheet of Advanced Adversaries. Of a file that is
  there twice, the copy without an order number on its pages.
