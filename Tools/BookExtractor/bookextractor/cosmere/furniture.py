"""Lines that are no text of the book, each left out for a named reason."""
from __future__ import annotations

import re

from .lines import Line, PageLines
from .styles import is_artist, is_body_family, is_box_font, is_decoration

REASONS = ("foot", "page-number", "artist", "order-line", "decoration")
# the shop's line with the buyer's name and number: it must reach no output, not even in part
_ORDER = re.compile(r"order\s*#\s*\d+|\border\s+number\s*:?\s*\d+|guest customer", re.I)
_FOOT = 0.93  # share of the page's height below which only the running foot stands
_EDGE = 60.0


Type = tuple[str, float]  # a font and its size


def stamp_types(page: PageLines) -> set[Type]:
    """The type the shop's stamp is set in, never one of the book's: a name on a line of its own is known only by it."""
    types = {_type(ln) for ln in page.lines if _ORDER.search(ln.text)}
    return {t for t in types if not (is_body_family(t[0]) or is_box_font(t[0]))}


def _type(line: Line) -> Type:
    return line.spans[0].font, line.spans[0].size


def left_out(line: Line, page: PageLines, stamps: set[Type]) -> str | None:
    text = line.text.strip()
    if _ORDER.search(text) or _type(line) in stamps:
        return "order-line"
    spans = [s for s in line.spans if s.text.strip()]
    x0, y0, x1, _ = line.box
    at_edge = x0 < _EDGE or x1 > page.width - _EDGE
    credit = spans and all(map(is_artist, spans)) and (line.rotated or len(text) < 60)
    if at_edge and (credit or (line.rotated and 2 < len(text) < 60)):
        return "artist"
    if y0 >= page.height * _FOOT and not line.rotated:
        return "page-number" if text.isdigit() else "foot"
    if spans and all(map(is_decoration, spans)):
        return "decoration"
    return None
