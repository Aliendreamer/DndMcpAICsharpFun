"""A page as the PDF has it: lines of spans with fonts and places, and its drawings."""
from __future__ import annotations

import unicodedata
from bisect import bisect_left, bisect_right
from collections import Counter
from dataclasses import dataclass, field

import pymupdf

from .words import LIGATURES

Box = tuple[float, float, float, float]
Point = tuple[float, float]
_SIGN = 5  # times the size of the words beside it
_DPI = 144  # of the drawing on which hidden words are looked for


@dataclass(frozen=True)
class Span:
    text: str
    font: str
    size: float
    color: int
    xs: tuple[float, ...]  # left edge of each character, to place symbols and to split cells


@dataclass(frozen=True)
class Line:
    box: Box
    spans: tuple[Span, ...]
    rotated: bool = False

    @property
    def text(self) -> str:
        return "".join(s.text for s in self.spans)


@dataclass(frozen=True)
class Shape:
    box: Box
    filled: bool
    parts: int  # number of drawing items
    rects: tuple[Box, ...]  # the items that are rectangles
    dark: bool
    backwards: bool = False  # a triangle that points left, as the head of a diagram's line does
    see_through: bool = False  # filled, but what lies under it shows


@dataclass
class PageLines:
    number: int  # PDF page, from 1
    width: float
    height: float
    lines: list[Line]
    shapes: list[Shape]
    described: int = 0  # picture descriptions taken out of the lines
    pictures: bool = False
    hidden: int = 0  # words under something drawn over them
    images: list[Box] = field(default_factory=list)  # where its pictures stand
    leaders: list[tuple[Point, Point]] = field(default_factory=list)  # the two ends of each line from a picture


def union(boxes) -> Box:
    boxes = list(boxes)
    return (min(b[0] for b in boxes), min(b[1] for b in boxes), max(b[2] for b in boxes), max(b[3] for b in boxes))


def centre_in(inner: Box, outer: Box) -> bool:
    x, y = (inner[0] + inner[2]) / 2, (inner[1] + inner[3]) / 2
    return outer[0] <= x <= outer[2] and outer[1] <= y <= outer[3]


def read_page(page: pymupdf.Page, digests: dict[int, bytes] | None = None) -> PageLines:
    """`digests` keeps what is worked out of the document's pictures from one page to the next."""
    area = page.rect
    lines, described = _printed(page)
    lines, hidden = _uncovered(lines, _covered(page, digests))
    images = [tuple(image["bbox"]) for image in page.get_image_info()]
    return PageLines(page.number + 1, area.width, area.height, lines, _shapes(page), described,
                     bool(images), hidden, images, _leaders(page))


def _leaders(page: pymupdf.Page) -> list[tuple[Point, Point]]:
    """A line that leads from a picture to its words is drawn twice on one path, wide in white and thin in black,
    so that it shows on any ground. Nothing else is drawn so."""
    drawn: dict[tuple, set] = {}
    for path in page.get_cdrawings():
        items, color = path["items"], path.get("color")
        if path.get("fill") is None and color and len(items) <= 3 and all(item[0] == "l" for item in items):
            ends = tuple((round(x, 1), round(y, 1)) for x, y in (items[0][1], items[-1][2]))
            drawn.setdefault(ends, set()).add(tuple(round(value) for value in color))
    return [ends for ends, colors in drawn.items() if {(0, 0, 0), (1, 1, 1)} <= colors]


def _uncovered(lines: list[Line], covered: list[tuple[Box, int]]) -> tuple[list[Line], int]:
    """The lines without the spans that are wholly hidden, and how many spans those were."""
    if not covered:
        return lines, 0
    kept, hidden = [], 0
    for line in lines:
        middle = (line.box[1] + line.box[3]) / 2
        spans = tuple(s for s in line.spans
                      if not any(color == s.color and box[0] - 1 <= (s.xs[0] + s.xs[-1]) / 2 <= box[2] + 1
                                 and box[1] <= middle <= box[3] for box, color in covered))
        hidden += len(line.spans) - len(spans)
        if "".join(s.text for s in spans).strip():
            kept.append(line if len(spans) == len(line.spans) else Line(line.box, spans, line.rotated))
    return kept, hidden


def _covered(page: pymupdf.Page, digests: dict[int, bytes] | None = None) -> list[tuple[Box, int]]:
    """The places and colours of words that do not show: something opaque is drawn over the whole of them later, and
    nothing of their colour is left there on the rendered page."""
    log = page.get_bboxlog()
    fills = [(at, kind, pymupdf.Rect(box)) for at, (kind, box, *_) in enumerate(log)
             if kind in ("fill-path", "fill-image")]
    under = []
    for trace in page.get_texttrace():
        box = pymupdf.Rect(trace["bbox"])
        over = [f for f in fills if f[0] > trace["seqno"] and f[2].contains(box)]
        if over and not box.is_empty and "".join(chr(c[0]) for c in trace["chars"]).strip():
            under.append((box, trace["color"], over))
    if not under:
        return []
    # a box's outline is a few straight lines; what has many parts is a drawing, which may have holes
    solid = {d["seqno"] for d in page.get_drawings() if d.get("fill") is not None and d.get("fill_opacity") == 1
             and (len(d["items"]) <= 8 or all(item[0] in ("re", "qu") for item in d["items"]))}
    placed, masks, found = None, {}, {} if digests is None else digests

    def opaque(at: int, kind: str, place: pymupdf.Rect, box: pymupdf.Rect) -> bool:
        nonlocal placed
        if kind == "fill-path":
            return at in solid
        placed = _placed_images(page, found) if placed is None else placed
        return any(_opaque_at(page.parent, image, masks, box) for image in placed
                   if image["xref"] and max(abs(a - b) for a, b in zip(image["bbox"], place)) < 1)

    covered, drawn = [], None
    for box, color, over in under:
        rgb = [round(v * 255) for v in (color if len(color) == 3 else (color[0],) * 3)]
        if not any(opaque(*f, box) for f in over):
            continue
        drawn = drawn or page.get_pixmap(dpi=_DPI)  # one drawing for all the page's places
        if not _shows(drawn, box, rgb):
            covered.append((tuple(box), rgb[0] << 16 | rgb[1] << 8 | rgb[2]))
    return covered


def _placed_images(page: pymupdf.Page, digests: dict[int, bytes]) -> list[dict]:
    """What `get_image_info(xrefs=True)` gives, but each picture of the document is digested once, not once a page."""
    placed = page.get_image_info(hashes=True)
    by_digest = {}
    for xref, *_ in page.get_images():
        if xref not in digests:
            digests[xref] = pymupdf.Pixmap(page.parent, xref).digest
        by_digest[digests[xref]] = xref
    return [{**image, "xref": by_digest.get(image["digest"], 0)} for image in placed]


def _opaque_at(document: pymupdf.Document, image: dict, masks: dict, box: pymupdf.Rect) -> bool:
    """Whether the picture lets nothing through where the box is, by the mask it is drawn with."""
    if not image["has-mask"]:
        return True
    xref = image["xref"]
    if xref not in masks:
        mask = document.extract_image(xref)["smask"]
        masks[xref] = pymupdf.Pixmap(document, mask) if mask else None
    mask = masks[xref]
    if mask is None:
        return False
    a, b, c, d, e, f = ~pymupdf.Matrix(image["transform"])
    width, height = mask.width, mask.height
    for i in range(11):
        for j in range(1, 4):
            x, y = box.x0 + box.width * i / 10, box.y0 + box.height * j / 4
            across, down = x * a + y * c + e, x * b + y * d + f
            if not (0 <= across <= 1 and 0 <= down <= 1):
                return False
            if mask.pixel(min(int(across * width), width - 1), min(int(down * height), height - 1))[0] < 250:
                return False
    return True


def _shows(drawn: pymupdf.Pixmap, box: pymupdf.Rect, rgb: list[int]) -> bool:
    """Whether something of this colour is left in the box on the drawn page."""
    area = (box * pymupdf.Matrix(_DPI / 72, _DPI / 72)).irect & drawn.irect
    return not area.is_empty and any(sum(abs(pixel[i] - rgb[i]) for i in range(3)) < 60
                                     for pixel in drawn.color_count(colors=True, clip=area))


def _printed(page: pymupdf.Page) -> tuple[list[Line], int]:
    """The page's lines, and how many picture descriptions were left out. A PDF may set a passage's "actual text" in
    place of its glyphs: that marks soft hyphens rightly, so it is read; but it also describes pictures in text nobody
    printed. Where it looks like that by its size, the printed glyphs are read instead, whatever their size. Words
    that merely differ from what is printed there are left out: the print under them is a picture's own labels."""
    lines = _extract(page, 0)
    if not lines:
        return lines, 0
    printed = _extract(page, pymupdf.TEXT_IGNORE_ACTUALTEXT)
    glyphs = sorted((((ln.box[1] + ln.box[3]) / 2, x, char) for ln in printed for s in ln.spans
                     for x, char in zip(s.xs, s.text)), key=lambda glyph: glyph[0])
    described = [ln for ln in lines if _is_description(ln) or _says_other(ln, glyphs)]
    if not described:
        return lines, 0
    kept = [ln for ln in lines if ln not in described]
    oversize = [ln for ln in described if _is_description(ln)]
    under = [ln for ln in printed if any(centre_in(ln.box, one.box) for one in oversize)
             and not any(centre_in(ln.box, other.box) for other in kept)]
    shown = {ln.text for ln in under}
    return kept + under, sum(ln.text not in shown for ln in described)


def _letters(text: str) -> str:
    plain = unicodedata.normalize("NFKD", text.casefold())
    return "".join(c for c in plain if c.isalnum())


def _says_other(line: Line, glyphs: list[tuple[float, float, str]]) -> bool:
    """The line's letters are not those printed where it stands: it is the PDF's description of what is there.
    The glyphs are in order of their height on the page."""
    x0, y0, x1, y1 = line.box
    said = Counter(_letters(line.text))
    level = glyphs[bisect_left(glyphs, y0, key=lambda g: g[0]):bisect_right(glyphs, y1, key=lambda g: g[0])]
    there = Counter(_letters("".join(char for _, x, char in level if x0 - 1 <= x <= x1)))
    return sum((said - there).values()) > sum(said.values()) * 0.2


def _is_description(line: Line) -> bool:
    """Characters that could not be printed where they claim to be."""
    size = max(s.size for s in line.spans)
    count = len(line.text)
    extent = max(line.box[2] - line.box[0], line.box[3] - line.box[1])  # slanted text runs downwards
    return size > 60 or (count >= 20 and extent / count < size * 0.15)


def _extract(page: pymupdf.Page, more: int) -> list[Line]:
    area = tuple(page.rect)
    flags = pymupdf.TEXTFLAGS_RAWDICT & ~pymupdf.TEXT_PRESERVE_IMAGES | more
    lines = []
    for block in page.get_text("rawdict", flags=flags)["blocks"]:
        for raw in block.get("lines", []):
            parts, box = _without_signs(raw)
            spans = tuple(
                Span("".join(c["c"] for c in chars), s["font"], round(s["size"], 1), s["color"],
                     tuple(c["bbox"][0] for c in chars))
                for s in parts if (chars := _without_false_spaces(s["chars"])))
            if "".join(s.text for s in spans).strip() and centre_in(box, area):
                lines.append(Line(box, spans, rotated=raw["dir"][0] < 0.99))
    return lines


def _without_signs(raw: dict) -> tuple[list[dict], Box]:
    """A line's spans and box without a single sign set many times larger than its words: a picture beside them,
    which would make the line as tall as itself."""
    said = [("".join(c["c"] for c in s["chars"]).strip(), s) for s in raw["spans"]]
    size = max((s["size"] for text, s in said if len(text) > 1), default=0)
    if not size or not any(len(text) == 1 and s["size"] >= size * _SIGN for text, s in said):
        return raw["spans"], tuple(raw["bbox"])
    kept = [s for text, s in said if s["size"] < size * _SIGN]
    return kept, union(s["bbox"] for s in kept)


def _without_false_spaces(chars: list[dict]) -> list[dict]:
    """A ligature, whole or read apart ("fi"), may bring a space that begins inside its own glyph, and a letter may be
    drawn over the space before it: no word ends there."""
    return [c for i, c in enumerate(chars) if not (c["c"] == " " and i and (
        _width(c) > 1 and i + 1 < len(chars) and chars[i + 1]["c"].isalpha() and chars[i - 1]["c"].isalpha()
        and abs(chars[i + 1]["bbox"][0] - c["bbox"][0]) < 0.1
        or chars[i - 1]["c"] in LIGATURES and c["bbox"][0] < chars[i - 1]["bbox"][2] - 0.5
        or i >= 2 and _width(chars[i - 1]) < 0.1 and c["bbox"][0] < chars[i - 1]["bbox"][0] - 0.5))]


def _width(char: dict) -> float:
    return char["bbox"][2] - char["bbox"][0]


def _shapes(page: pymupdf.Page) -> list[Shape]:
    area = tuple(page.rect)
    shapes = []
    for drawing in page.get_cdrawings():
        box = tuple(drawing["rect"])
        if not centre_in(box, area):
            continue
        fill = drawing.get("fill")
        rects = tuple(tuple(item[1]) for item in drawing["items"]
                      if item[0] == "re" and item[1][0] >= area[0] - 2 and item[1][2] <= area[2] + 2)
        shapes.append(Shape(box, fill is not None, len(drawing["items"]), rects,
                            dark=fill is not None and sum(fill) / len(fill) < 0.85,
                            backwards=_points_left(drawing["items"]),
                            see_through=fill is not None and (drawing.get("fill_opacity") or 1) < 1))
    return shapes


def _points_left(items: list) -> bool:
    """Three straight sides with one corner at the left and two at the right."""
    if len(items) != 3 or any(item[0] != "l" for item in items):
        return False
    xs = [point[0] for item in items for point in item[1:]]
    return sum(x - min(xs) < 0.5 for x in xs) < sum(max(xs) - x < 0.5 for x in xs)
