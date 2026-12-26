"""Lines that are no text of the book, each left out for a named reason."""
from __future__ import annotations

import re
from collections import Counter

from .lines import Line, PageLines
from .styles import is_artist, is_body_family, is_box_font, is_decoration

REASONS = ("foot", "page-number", "artist", "order-line", "decoration", "description")
# the shop's line with the buyer's name and number: it must reach no output, not even in part
_ORDER = re.compile(r"order\s*#\s*(\d+)|\border\s+number\s*:?\s*(\d+)|guest customer", re.I)
_LONG_NUMBER = 6  # a shorter one in the book's own type, in the middle of a page, is prose
_CHAPTER_LINE = re.compile(r"^(chapter|appendix) \w{1,3}\b", re.I)
_FOOT = 0.93  # share of the page's height below which the running foot stands
_EDGE = 57.0  # the margin beside the body's text, where artists are named


Type = tuple[str, float]  # a font and its size


def stamp_types(page: PageLines) -> set[Type]:
    """The type the shop's stamp is set in, never one of the book's: a name on a line of its own is known only by it."""
    return {_type(ln) for ln in page.lines if _is_order(ln, page) and not _in_book_type(ln)}


def _is_order(line: Line, page: PageLines) -> bool:
    """The shop's line, with an order number of any length, unless the book itself may have printed it."""
    found = _ORDER.search(line.text)
    if not found:
        return False
    number = found[1] or found[2]
    x0, _, x1, _ = line.box
    aside = _at_foot(line, page) or x1 <= _EDGE or x0 >= page.width - _EDGE
    return number is None or len(number) >= _LONG_NUMBER or aside or not _in_book_type(line)


def _in_book_type(line: Line) -> bool:
    return is_body_family(line.spans[0].font) or is_box_font(line.spans[0].font)


def _type(line: Line) -> Type:
    return line.spans[0].font, line.spans[0].size


def _at_foot(line: Line, page: PageLines) -> bool:
    return line.box[1] >= page.height * _FOOT and not line.rotated


def _foot_words(line: Line) -> str:
    return re.sub(r"\d+", "#", " ".join(line.text.split()).lower())


def running_feet(pages: list[PageLines]) -> set[str]:
    """What stands at the foot of more than one page, its numbers aside."""
    seen = Counter(words for page in pages for words in {_foot_words(ln) for ln in page.lines if _at_foot(ln, page)})
    return {words for words, count in seen.items() if count > 1}


def left_out(line: Line, page: PageLines, stamps: set[Type], feet: set[str]) -> str | None:
    """Why a line is no text of the book. Whatever is unsure stays in the text."""
    text = line.text.strip()
    if _is_order(line, page) or _type(line) in stamps:
        return "order-line"
    spans = [s for s in line.spans if s.text.strip()]
    x0, _, x1, _ = line.box
    in_margin = x1 <= _EDGE or x0 >= page.width - _EDGE
    artists = bool(spans) and all(map(is_artist, spans))
    if len(text) < 60 and ((in_margin and (artists or (line.rotated and len(text) > 2)))
                           or (artists and _at_foot(line, page) and _foot_words(line) not in feet)):
        return "artist"
    if _at_foot(line, page):
        if text.isdigit():
            return "page-number"
        if _foot_words(line) in feet or _CHAPTER_LINE.match(text):
            return "foot"
    if spans and all(map(is_decoration, spans)):
        return "decoration"
    return None
