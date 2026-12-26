"""A page as the PDF has it: lines of spans with fonts and places, and its drawings."""
from __future__ import annotations

from dataclasses import dataclass

import pymupdf

Box = tuple[float, float, float, float]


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


@dataclass
class PageLines:
    number: int  # PDF page, from 1
    width: float
    height: float
    lines: list[Line]
    shapes: list[Shape]
    described: int = 0  # picture descriptions taken out of the lines
    pictures: bool = False


def union(boxes) -> Box:
    boxes = list(boxes)
    return (min(b[0] for b in boxes), min(b[1] for b in boxes), max(b[2] for b in boxes), max(b[3] for b in boxes))


def centre_in(inner: Box, outer: Box) -> bool:
    x, y = (inner[0] + inner[2]) / 2, (inner[1] + inner[3]) / 2
    return outer[0] <= x <= outer[2] and outer[1] <= y <= outer[3]


def read_page(page: pymupdf.Page) -> PageLines:
    area = page.rect
    lines, described = _printed(page)
    return PageLines(page.number + 1, area.width, area.height, lines, _shapes(page), described,
                     bool(page.get_image_info()))


def _printed(page: pymupdf.Page) -> tuple[list[Line], int]:
    """The page's lines, and how many picture descriptions were left out. A PDF may set a passage's "actual text" in
    place of its glyphs: that marks soft hyphens rightly, so it is read; but it also describes pictures in text nobody
    printed. Where it looks like that, the printed glyphs are read instead, whatever their size."""
    lines = _extract(page, 0)
    described = [ln for ln in lines if _is_description(ln)]
    if not described:
        return lines, 0
    kept = [ln for ln in lines if not _is_description(ln)]
    under = [ln for ln in _extract(page, pymupdf.TEXT_IGNORE_ACTUALTEXT)
             if any(centre_in(ln.box, one.box) for one in described)
             and not any(centre_in(ln.box, other.box) for other in kept)]
    printed = {ln.text for ln in under}
    return kept + under, sum(ln.text not in printed for ln in described)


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
            spans = tuple(
                Span("".join(c["c"] for c in s["chars"]), s["font"], round(s["size"], 1), s["color"],
                     tuple(c["bbox"][0] for c in s["chars"]))
                for s in raw["spans"] if s["chars"])
            box = tuple(raw["bbox"])
            if "".join(s.text for s in spans).strip() and centre_in(box, area):
                lines.append(Line(box, spans, rotated=raw["dir"][0] < 0.99))
    return lines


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
                            dark=fill is not None and sum(fill) / len(fill) < 0.85))
    return shapes
