"""Reading order of a page's running text: full-width parts, then the left column, then the right."""
from __future__ import annotations

from .lines import Line, Span

_OVER = 12.0  # a line reaching this far beyond the middle on both sides spans the page


def in_order(lines: list[Line], left: float, right: float) -> list[tuple[Line, tuple[int, int]]]:
    """Each line with its column, as (band, side)."""
    middle = (left + right) / 2
    full = sorted((ln for ln in lines if ln.box[0] < middle - _OVER and ln.box[2] > middle + _OVER),
                  key=lambda ln: ln.box[1])
    rest = [ln for ln in lines if ln not in full]
    out: list[tuple[Line, tuple[int, int]]] = []
    band = 0

    def columns(part: list[Line]) -> None:
        for side in (0, 1):
            here = [ln for ln in part if ((ln.box[0] + ln.box[2]) / 2 >= middle) == side]
            out.extend((ln, (band, side)) for ln in sorted(here, key=lambda ln: (round(ln.box[1] / 3), ln.box[0])))

    for line in full:
        above = [ln for ln in rest if ln.box[1] < line.box[1]]
        if above:
            columns(above)
            rest = [ln for ln in rest if ln not in above]
            band += 1
        out.append((line, (band, 2)))
    if full:
        band += 1
    columns(rest)
    return out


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
