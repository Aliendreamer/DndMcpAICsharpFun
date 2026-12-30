"""What a run did and what a person should look at. No detail quotes the book."""
from __future__ import annotations

import re
from collections import Counter

from .furniture import REASONS
from .symbols import WORDS

_PLAIN = re.compile(r"[^0-9a-z]+")
_SYMBOL_WORDS = re.compile("|".join(re.escape(f"[{word}]") for word in WORDS))


def look(page: int, reason: str, detail: str) -> dict:
    return {"page": page, "reason": reason, "detail": detail}


def at(box) -> str:
    return f"at {box[0]:.0f},{box[1]:.0f}"


def _letters(text: str) -> Counter:
    return Counter(c for c in text if c.isalnum())


def check_complete(page: int, printed: list[str], reported: list[str], blocks: list[dict]) -> list[dict]:
    """Every letter of the page's printed lines stands in one of its blocks, or in a line already reported.
    The detail is a count, never the text."""
    placed = " ".join(b["text"] + " " + (b["table"]["title"] if "table" in b else "") for b in blocks)
    accounted = _SYMBOL_WORDS.sub("", placed) + "".join(reported)
    missing = sum((_letters(_SYMBOL_WORDS.sub("", "".join(printed))) - _letters(accounted)).values())
    return [look(page, "unplaced-line", f"{missing} letters are in no block")] if missing else []


def check_textless(art: list[int], blocks: list[dict]) -> list[dict]:
    """A page that is only art is normal, so pictures without text are one entry for the whole book."""
    looks = []
    if art:
        looks.append(look(art[0], "no-text", f"{len(art)} pages have pictures and no text, the first is this one"))
    if not blocks:
        looks.append(look(1, "no-text", "no text was read from the book"))
    return looks


def place_contents(toc, blocks: list[dict]) -> tuple[list, set[int]]:
    """A line that leads back to the cover is led to the one page that has its title over an article.
    Returns the lines, and the numbers of those no page is known for."""
    placed, lost, further = [], set(), False
    for number, (level, title, page) in enumerate(toc, 1):
        if page == 1 and further:
            wanted = _PLAIN.sub("", title.lower())
            pages = {b["page"] for b in blocks
                     if b["style"] in ("chapter", "section") and _PLAIN.sub("", b["text"].lower()) == wanted}
            if len(pages) == 1:
                page = pages.pop()
            else:
                lost.add(number)
        further = further or page > 1
        placed.append((level, title, page))
    return placed, lost


def check_contents(toc, blocks: list[dict], lost: set[int] = frozenset()) -> list[dict]:
    """Each line of the table of contents stands on the page it names, or on the next one."""
    if not toc:
        return [look(1, "contents-line", "no table of contents")]
    printed: dict[int, str] = {}
    for block in blocks:
        text = block["text"] + (block["table"]["title"] if "table" in block else "")
        printed[block["page"]] = printed.get(block["page"], "") + _PLAIN.sub("", text.lower())
    looks = []
    for number, (_, title, page) in enumerate(toc, 1):
        wanted = _PLAIN.sub("", title.lower())
        if number in lost:
            looks.append(look(page, "contents-line", f"contents line {number} leads to the cover"))
        elif wanted and page >= 1 and wanted not in printed.get(page, "") + printed.get(page + 1, ""):
            looks.append(look(page, "contents-line", f"contents line {number} not found"))
    return looks


def build(pages: int, blocks: list[dict], left_out: Counter, looks: list[dict], contents: int) -> dict:
    text = "\n".join(b["text"] for b in blocks)
    symbols = {word: text.count(f"[{word}]") for word in WORDS}
    return {
        "pages": pages,
        "blocks": len(blocks),
        "contentsLines": contents,
        "tables": sum(b["kind"] == "table" for b in blocks),
        "symbols": {word: n for word, n in symbols.items() if n},
        # a book without maps, or without a summary's boxes to tick and charts, says nothing of them
        "leftOut": {reason: left_out[reason] for reason in REASONS
                    if reason not in ("map", "drawing") or left_out[reason]},
        "looks": sorted(looks, key=lambda x: (x["page"], x["reason"], x["detail"])),
        "needsLook": bool(looks),
    }
