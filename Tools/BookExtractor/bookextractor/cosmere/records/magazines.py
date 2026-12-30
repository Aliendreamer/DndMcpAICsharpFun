"""Of a magazine, and of a few small books, only the game pages give records: which they are is decided here, not
guessed from a page."""
from __future__ import annotations

# by slug, as the pages print their numbers
GAME_PAGES: dict[str, tuple[range, ...]] = {
    "chasmfiend-magazine-1": (range(19, 20), range(28, 30)),
    # its second part is an adventure: the app shows those pages to admins only (CosmereAdventures)
    "chasmfiend-magazine-2": (range(14, 16), range(18, 22)),
    # two adventures whose cover, credits or back cover would give records: the first has no contents to tell them by
    "speak-the-words": (range(3, 16),),
    "stormlight-scenarios": (range(1, 27),),
    "gm-rules-overview": (range(1, 4),),
}
# files that print their adventure's opponents, handouts and maps again, and only these pages, by their place in the
# file, are new: one summary of a chapter each
SUMMARY_PAGES: dict[str, tuple[int, ...]] = {
    "mistborn-legacy-gm-tools": (3, 12, 27, 39, 48, 57, 69, 83, 94),
    "stonewalkers-gm-tools": (2, 7, 13, 21, 27, 31, 37),
}


def outside(block: dict, reading: dict) -> bool:
    """Whether a block of a listed book stands on a page that is no game page. Other books have no such list."""
    if reading["book"] in SUMMARY_PAGES:
        return True  # its summaries are taken before
    pages = GAME_PAGES.get(reading["book"])
    if pages is None:
        return False
    printed = block["page"] - (reading["pageOffset"] or 0)
    return not any(printed in part for part in pages)
