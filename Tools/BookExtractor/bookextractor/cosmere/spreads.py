"""What is printed over two facing pages: a title cut by the edge between them, and a chart's banners and tiles."""
from __future__ import annotations

from dataclasses import dataclass, field, replace

from .lines import Line, PageLines, Span, centre_in
from .styles import is_symbol_font, line_style
from .words import Vocabulary

_SMALL, _LARGE = (40, 25), (170, 130)  # the least and the most a tile measures
_NEAR = 20  # how far past its tiles a banner's middle may stand
_TILES = 2  # fewer make no chart


@dataclass
class Tile:
    name: str
    title: str  # the slanted line under the name, where the chart has one
    marks: list[str]  # lone letters of the symbol's type beside the name
    text: str
    lines: list[Line]


@dataclass
class Spread:
    """What one page holds of a title or a chart over two pages."""
    title: str = ""  # on the left page, the chart's title
    title_line: Line | None = None
    chart: bool = False
    banners: list[Line] = field(default_factory=list)  # the titles of the chart's groups
    tiles: list[Tile] = field(default_factory=list)
    across: tuple[float, float] = (0, 0)  # from the chart's left side to its right, on this page
    logos: list[Line] = field(default_factory=list)  # titles at a page's foot: a name of the book, no heading


def find(kept: list[tuple[PageLines, list[Line]]], words: Vocabulary) -> dict[int, Spread]:
    """By page number. The lines it takes are taken out of the pages' lines."""
    made: dict[int, Spread] = {}
    for (left, mine), (right, others) in zip(kept, kept[1:]):
        if right.number != left.number + 1:
            continue
        # the halves at the foot first: the chart found by its title would take them one by one
        for first, second in sorted(_cut_titles(left, mine, right, others), key=lambda pair: -pair[0].box[1]):
            joined = _joined(first, second)
            top = first.box[1] < left.height / 2
            here = made.setdefault(left.number, Spread())
            mine.remove(first)
            others.remove(second)
            if not top:
                here.logos.append(joined)
                continue
            pages = [(left, mine, here), (right, others, made.setdefault(right.number, Spread()))]
            tiles = [_tiles(page, lines, words) for page, lines, _ in pages]
            if sum(map(len, tiles)) < _TILES:
                mine.append(joined)  # a title over running text is a heading like any other
                continue
            here.title, here.title_line = joined.text.strip(), joined
            for (page, lines, spread), found in zip(pages, tiles):
                spread.chart, spread.tiles = True, found
                _take(lines, [ln for tile in found for ln in tile.lines])
                spread.across = _across(found)
                spread.banners = _banners(lines, spread.across)
                _take(lines, spread.banners)
                below = [ln for ln in lines if ln.box[1] > page.height / 2 and line_style(ln) == "chapter"]
                spread.logos += below
                _take(lines, below)
    return made


def _take(lines: list[Line], taken: list[Line]) -> None:
    lines[:] = [ln for ln in lines if ln not in taken]


def _cut_titles(left: PageLines, mine: list[Line], right: PageLines, others: list[Line]):
    """Halves of one title: the same type at the same height, one running off each side of the fold."""
    for first in [ln for ln in mine if ln.box[2] > left.width and line_style(ln) == "chapter"]:
        for second in others:
            a, b = first.spans[0], second.spans[0]
            if second.box[0] < 0 and a.font == b.font and a.size == b.size and abs(first.box[1] - second.box[1]) <= 3:
                yield first, second
                break


def _joined(first: Line, second: Line) -> Line:
    """The letter on the fold is printed on both pages and said once."""
    start, rest = first.text.rstrip(), second.text.lstrip()
    if rest[:1] == start[-1:]:
        rest = rest[1:]
    head = first.spans[0]
    text = start + rest
    return replace(first, spans=(Span(text, head.font, head.size, head.color, (first.box[0],) * len(text)),))


def _tiles(page: PageLines, lines: list[Line], words: Vocabulary) -> list[Tile]:
    """Small filled areas, each holding one name, perhaps a slanted line, and sentences."""
    made: list[Tile] = []
    taken: list[Line] = []
    boxes = sorted({s.box for s in page.shapes if s.filled
                    and _SMALL[0] <= s.box[2] - s.box[0] <= _LARGE[0]
                    and _SMALL[1] <= s.box[3] - s.box[1] <= _LARGE[1]}, key=lambda b: (b[1], b[0]))
    for box in boxes:
        inside = sorted((ln for ln in lines if ln not in taken and centre_in(ln.box, box)),
                        key=lambda ln: (ln.box[1], ln.box[0]))
        marks = [ln for ln in inside if len(ln.text.strip()) <= 1 or all(is_symbol_font(s.font) for s in ln.spans)]
        said = [ln for ln in inside if ln not in marks]
        if not said or line_style(said[0]) != "minor-title" or any(line_style(ln) != "sidebar" for ln in said[1:]):
            continue
        name, body = said[0].text.strip(), said[1:]
        slanted = 0
        while slanted < len(body) and all("Italic" in s.font for s in body[slanted].spans if s.text.strip()):
            slanted += 1
        title = words.join([ln.text for ln in body[:slanted]])
        sentences = words.join([ln.text for ln in body[slanted:]])
        if not sentences.endswith("."):
            continue
        letters = [ln.text.strip() for ln in marks]
        text = "\n".join(t for t in (name, *letters, title, sentences) if t)
        made.append(Tile(name, title, letters, text, inside))
        taken += inside
    return made


def _across(tiles: list[Tile]) -> tuple[float, float]:
    if not tiles:
        return 0, 0
    return (min(ln.box[0] for t in tiles for ln in t.lines) - _NEAR,
            max(ln.box[2] for t in tiles for ln in t.lines) + _NEAR)


def _banners(lines: list[Line], across: tuple[float, float]) -> list[Line]:
    """Group titles stand among the tiles; a heading of the text beside a chart does not."""
    return [ln for ln in lines
            if line_style(ln) == "entry-title" and across[0] <= (ln.box[0] + ln.box[2]) / 2 <= across[1]]
