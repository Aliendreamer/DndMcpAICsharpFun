"""Reading order of a page's running text: full-width parts divide the page, each part is read column by column."""
from __future__ import annotations

from statistics import median

from .lines import Box, Line, Span

_OVER = 12.0  # a box reaching this far beyond a gutter on both sides spans it
_PITCH = 130.0  # the least distance between the left edges of two of three columns
_ENOUGH = 8  # lines that start at a column's edge


def gutters(lines: list[Line], left: float, right: float) -> list[float]:
    """Where the columns part: the middle, unless the lines' left edges show three or more columns of equal width."""
    edges: list[list[float]] = []
    for x in sorted(ln.box[0] for ln in lines if not ln.rotated):
        if edges and x - edges[-1][-1] <= 1.5:
            edges[-1].append(x)
        else:
            edges.append([x])
    starts: list[float] = []
    for edge in edges:
        if len(edge) >= _ENOUGH and (not starts or edge[0] - starts[-1] >= _PITCH):
            starts.append(edge[0])
    if len(starts) >= 3:
        pitches = [b - a for a, b in zip(starts, starts[1:])]
        if all(abs(p - median(pitches)) <= 20 for p in pitches):
            return [start - 6 for start in starts[1:]]
    return [(left + right) / 2]


def spans_a_gutter(box: Box, marks: list[float]) -> bool:
    return any(box[0] < mark - _OVER and box[2] > mark + _OVER for mark in marks)


def column(box: Box, marks: list[float]) -> int:
    return sum((box[0] + box[2]) / 2 >= mark for mark in marks)


def place(box: Box, marks: list[float], dividers: list[float]) -> tuple[int, int, float]:
    """Where a box stands in reading order: (part of the page, column, height). `dividers` are the tops of the
    full-width lines and boxes; one of them comes after the columns above it."""
    side = len(marks) + 1 if spans_a_gutter(box, marks) else column(box, marks)
    return sum(top < box[1] - 1 for top in dividers), side, box[1]


def in_order(lines: list[Line], left: float, right: float) -> list[tuple[Line, tuple[int, int]]]:
    """Each line with its column, as (band, side)."""
    marks = gutters(lines, left, right)
    dividers = [ln.box[1] for ln in lines if spans_a_gutter(ln.box, marks)]
    placed = [(ln, place(ln.box, marks, dividers)) for ln in lines]
    placed.sort(key=lambda one: (one[1][0], one[1][1], round(one[0].box[1] / 3), one[0].box[0]))
    return [(ln, (band, side)) for ln, (band, side, _) in placed]


def same_row(lines: list[Line]) -> list[Line]:
    """Pieces of one printed line that the PDF keeps apart, as around a symbol."""
    out: list[Line] = []
    for line in sorted(lines, key=lambda ln: (round((ln.box[1] + ln.box[3]) / 6), ln.box[0])):
        previous = out[-1] if out else None
        if previous and not line.rotated and not previous.rotated and _touches(previous, line):
            gap = "" if previous.text.endswith(" ") or line.text.startswith(" ") else " "
            first, *others = line.spans
            joined = Span(gap + first.text, first.font, first.size, first.color, first.xs[:len(gap)] + first.xs)
            spans = (*previous.spans, joined, *others)
            box = (previous.box[0], min(previous.box[1], line.box[1]), line.box[2], max(previous.box[3], line.box[3]))
            out[-1] = Line(box, spans)
        else:
            out.append(line)
    return out


def _touches(left: Line, right: Line) -> bool:
    level = abs((left.box[1] + left.box[3]) - (right.box[1] + right.box[3])) < 5
    symbol = left.spans[-1].font == "symbol" or right.spans[0].font == "symbol"
    return level and (-18 if symbol else -2) <= right.box[0] - left.box[2] < (14 if symbol else 3)
