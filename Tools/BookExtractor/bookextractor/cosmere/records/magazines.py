"""Of a magazine only the game pages give records: which they are is decided here, not guessed from a page."""
from __future__ import annotations

# by slug, as the pages print their numbers
GAME_PAGES: dict[str, tuple[range, ...]] = {
    "chasmfiend-magazine-1": (range(19, 20), range(28, 30)),
    "chasmfiend-magazine-2": (range(14, 16),),
}


def outside(block: dict, reading: dict) -> bool:
    """Whether a block of a magazine stands on a page that is no game page. Other books have no such list."""
    pages = GAME_PAGES.get(reading["book"])
    if pages is None:
        return False
    printed = block["page"] - (reading["pageOffset"] or 0)
    return not any(printed in part for part in pages)
