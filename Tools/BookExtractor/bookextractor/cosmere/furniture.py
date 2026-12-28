"""Lines that are no text of the book, each left out for a named reason."""
from __future__ import annotations

import re
from collections import Counter

from .lines import Line, PageLines, centre_in
from .styles import (HEADING_LEVELS, is_artist, is_body_family, is_box_font, is_decoration, is_map_label, is_map_name,
                     is_map_scale, is_map_word, is_place_code, is_scale_word, is_sign_word, line_style)

REASONS = ("foot", "page-number", "artist", "order-line", "decoration", "description", "hidden", "map", "drawing")
# the shop's line with the buyer's name and number: it must reach no output, not even in part
_ORDER = re.compile(r"order\s*#\s*(\d+)|\border\s+number\s*:?\s*(\d+)|guest customer", re.I)
_LONG_NUMBER = 6  # a shorter one in the book's own type, in the middle of a page, is prose
_CHAPTER_LINE = re.compile(r"^(chapter|appendix|part) \w{1,3}\b", re.I)
_FOOT = 0.93  # share of the page's height below which the running foot stands
_EDGE = 57.0  # the margin beside the body's text, where artists are named
_BESIDE = 30.0  # the most space between a page's number and its foot's words
_SIGNS = 8  # places named on a picture before it is a map
_SIGN_WIDE, _SIGN_HIGH = 180.0, 45.0  # the most a sign on a map measures


Type = tuple[str, float]  # a font and its size


def stamp_types(page: PageLines) -> set[Type]:
    """The type the shop's stamp is set in, never one of the book's: a name on a line of its own is known only by it."""
    types = {_type(ln) for ln in page.lines if _is_order(ln, page)}
    return {t for t in types if not _is_book_font(t[0])}


def _is_order(line: Line, page: PageLines) -> bool:
    """The shop's line, with an order number of any length, unless the book itself may have printed it."""
    numbers = [found[1] or found[2] for found in _ORDER.finditer(line.text)]
    if not numbers:
        return False
    x0, _, x1, _ = line.box
    aside = _at_foot(line, page) or x1 <= _EDGE or x0 >= page.width - _EDGE
    prose = not aside and all(_is_book_font(s.font) for s in line.spans if s.text.strip())
    return any(number is None or len(number) >= _LONG_NUMBER or not prose for number in numbers)


def _is_book_font(font: str) -> bool:
    return is_body_family(font) or is_box_font(font)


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


def foot_types(pages: list[PageLines], feet: set[str]) -> set[Type]:
    """The type the running feet are set in."""
    return {_type(ln) for page in pages for ln in page.lines
            if _at_foot(ln, page) and _foot_words(ln) in feet and not ln.text.strip().isdigit()}


def _beside_number(line: Line, page: PageLines) -> bool:
    return any(other.text.strip().isdigit() and _at_foot(other, page)
               and other.box[1] < line.box[3] and line.box[1] < other.box[3]
               and max(line.box[0] - other.box[2], other.box[0] - line.box[2]) < _BESIDE
               for other in page.lines)


def _map_scales(page: PageLines) -> list[Line]:
    """A scale stands in a small label of its own, drawn and also pictured, on a picture that is a part of the page
    and not its ground. A caption's box is only drawn."""
    def area(box) -> float:
        return (box[2] - box[0]) * (box[3] - box[1]) / (page.width * page.height)

    pictures = [image for image in page.images if 0.1 < area(image) < 0.9]
    def labels(boxes) -> list:
        return [box for box in boxes if box[2] - box[0] <= 120 and box[3] - box[1] <= 50
                and any(centre_in(box, picture) for picture in pictures)]

    drawn, pictured = labels(s.box for s in page.shapes if s.filled), labels(page.images)
    return [ln for ln in page.lines
            if all(is_scale_word(s) for s in ln.spans if s.text.strip())
            and all(any(centre_in(ln.box, box) for box in kind) for kind in (drawn, pictured))]


def _is_label(line: Line, page: PageLines) -> bool:
    """A map's label, and not a short line of a caption: no longer line of its type stands right over or under it."""
    return is_map_label(line) and not any(
        _type(other) == _type(line) and not is_map_label(other) and other.box[0] < line.box[2]
        and line.box[0] < other.box[2] and max(line.box[1] - other.box[3], other.box[1] - line.box[3]) < 4
        for other in page.lines)


def _with_next_lines(names: list[Line], page: PageLines) -> list[Line]:
    """A map's name may run on over the next line, in the same type."""
    found = list(names)
    for name in found:  # grows while it is read
        found += [ln for ln in page.lines if ln not in found and _type(ln) == _type(name)
                  and -4 < ln.box[1] - name.box[3] < 2 and ln.box[0] < name.box[2] and name.box[0] < ln.box[2]]
    return found


def _signed_map(page: PageLines) -> list[Line]:
    """The words of a picture, a part of the page, on which many places are named in small drawn signs."""
    signs = [s.box for s in page.shapes if s.filled and len(s.rects) < s.parts
             and s.box[2] - s.box[0] <= _SIGN_WIDE and s.box[3] - s.box[1] <= _SIGN_HIGH]
    for picture in page.images:
        if picture[2] - picture[0] > page.width and picture[3] - picture[1] > page.height:
            continue  # the page's ground
        words = [ln for ln in page.lines if centre_in(ln.box, picture)
                 and all(is_sign_word(s) for s in ln.spans if s.text.strip())]
        if len({sign for sign in signs for ln in words if centre_in(ln.box, sign)}) >= _SIGNS:
            return words
    return []


def map_words(page: PageLines) -> list[Line]:
    """What a map prints: its scale, and on a page that names a map also the name, where that is set as a heading
    and not as a caption, and the white words that stand on the picture and on no ground of their own."""
    named = [ln for ln in page.lines if is_map_name(ln)]
    scales = _map_scales(page)
    signed = _signed_map(page)
    bold_scales = [ln for ln in page.lines if is_map_scale(ln) and any(centre_in(ln.box, i) for i in page.images)]
    if not named and not bold_scales:
        return scales + [ln for ln in signed if ln not in scales]
    names = _with_next_lines([ln for ln in named if line_style(ln) in HEADING_LEVELS], page)
    scales = scales + signed + bold_scales
    ground = [s.box for s in page.shapes if s.filled and not s.see_through
              and s.box[2] <= page.width + 2  # a picture's frame drawn off the page is no ground
              and (s.box[2] - s.box[0]) * (s.box[3] - s.box[1]) < page.width * page.height * 0.3]
    return [ln for ln in page.lines
            if ln in scales or ln in names
            or (is_place_code(ln) or all(is_map_word(s) for s in ln.spans if s.text.strip()) or _is_label(ln, page))
            and any(centre_in(ln.box, image) for image in page.images)
            and not any(centre_in(ln.box, box) for box in ground)]


def left_out(line: Line, page: PageLines, stamps: set[Type], feet: set[str], types: set[Type]) -> str | None:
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
        # a foot that only one page has is known by its type and the page's number beside it
        if _foot_words(line) in feet or _CHAPTER_LINE.match(text) or _type(line) in types and _beside_number(line, page):
            return "foot"
    if spans and all(map(is_decoration, spans)):
        return "decoration"
    return None
