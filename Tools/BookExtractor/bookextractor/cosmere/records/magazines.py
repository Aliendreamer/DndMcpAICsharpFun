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
}


def outside(block: dict, reading: dict) -> bool:
    """Whether a block of a listed book stands on a page that is no game page. Other books have no such list."""
    pages = GAME_PAGES.get(reading["book"])
    if pages is None:
        return False
    printed = block["page"] - (reading["pageOffset"] or 0)
    return not any(printed in part for part in pages)
