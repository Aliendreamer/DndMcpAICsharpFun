"""Tables as rows of cells, from the places of rectangles and words, with or without a frame."""
from __future__ import annotations

from dataclasses import dataclass

from .lines import Box, Line, Shape, centre_in, union
from .styles import is_bold, is_box_font, is_map_name, is_symbol_font, is_table_title, line_style
from .words import Vocabulary

_CELL_GAP = 1.2  # characters farther apart than this many sizes are in two cells
_COLUMN_GAP = 8.0
_ALIGN = 5.0


@dataclass
class Table:
    box: Box
    lines: list[Line]  # every line it is made of, its title included
    title: str
    rows: list[list[str]]
    certain: bool = True


def _segments(line: Line, walls: tuple[float, ...] = ()) -> list[tuple[float, float, str]]:
    """A line cut where the printed gap is wider than a space, or a space stands across a cell's frame:
    (left, right, text)."""
    chars = [(x, c, s.size) for s in line.spans for x, c in zip(s.xs, s.text)]
    out: list[list] = []
    last, spaced = None, False
    for x, char, size in chars:
        if char.isspace():
            spaced = True
            if out:
                out[-1][2] += " "
            continue
        parted = spaced and any(last is not None and last < wall <= x + 1 for wall in walls)
        spaced = False
        if last is None or parted or x - last > size * _CELL_GAP:
            out.append([x, x + size * 0.5, ""])
        out[-1][2] += char
        out[-1][1] = x + size * 0.5
        last = x
    if out:
        out[-1][1] = line.box[2]
    return [(a, b, t.strip()) for a, b, t in out]


def _neighbours(a: Box, b: Box) -> bool:
    """Two cells of one grid: they meet along a side, without lying on each other, and share an edge across it.
    Boxes of a diagram that a drawn arrow or shadow joins are not."""
    for along, across in ((0, 1), (1, 0)):
        overlap = min(a[along + 2], b[along + 2]) - max(a[along], b[along])
        gap = max(a[across], b[across]) - min(a[across + 2], b[across + 2])
        if (-1.5 <= gap <= 1.5 and overlap > -1.5
                and (abs(a[along] - b[along]) <= 1.5 or abs(a[along + 2] - b[along + 2]) <= 1.5)):
            return True
    return False


def _cells(shapes: list[Shape]) -> list[Box]:
    """Rectangles that can be cells. A tall one is a cell only beside another of the same height, as in a long row."""
    rects = {r for s in shapes if s.filled for r in s.rects if r[2] - r[0] >= 15 and 8 <= r[3] - r[1] <= 200}
    return [r for r in rects if r[3] - r[1] <= 80
            or any(o != r and abs(o[1] - r[1]) <= 1.5 and abs(o[3] - r[3]) <= 1.5 and _neighbours(r, o)
                   for o in rects)]


def _clusters(rects: list[Box]) -> list[list[Box]]:
    groups: list[tuple[Box, list[Box]]] = []
    for rect in sorted(rects, key=lambda r: (r[1], r[0])):
        near, rest = [], []
        for box, members in groups:
            touching = any(_neighbours(rect, m) for m in members)
            (near if touching else rest).append((box, members))
        members = [rect] + [m for _, ms in near for m in ms]
        groups = rest + [(union(members), members)]
    return [members for _, members in groups]


def _distinct(values) -> list[float]:
    out: list[float] = []
    for value in sorted(values):
        if not out or value - out[-1] > 4:
            out.append(value)
    return out


def _fill_merged(rows: list[list[list[str]]], shapes: list[Shape], box: Box, tops: list[float],
                 lefts: list[float], inside: list[Line]) -> None:
    """A frame that spans several rows holds one value, which is each of those rows'. Only a frame says so: an empty
    cell is filled from nothing above it."""
    rects = {r for s in shapes if s.filled for r in s.rects if centre_in(r, box) and r[2] - r[0] >= 15}
    done = set()  # one cell may be drawn twice, filled and outlined
    for rect in sorted(rects):
        covered = [i for i, top in enumerate(tops) if rect[1] - 2 <= top < rect[3] - 6]
        column = next((c for c, left in enumerate(lefts) if abs(left - rect[0]) <= 3), None)
        if len(covered) < 2 or column is None or rect[2] > (lefts[column + 1] if column + 1 < len(lefts) else box[2]) + 5 \
                or (column, covered[0]) in done:
            continue
        # not the header's cells; nor a level table's tier, which its record asks about and an approval holds
        if covered[0] == 0 or rows[0][column] == ["Tier"]:
            continue
        # not a column's background, which has cells of its own on it and words apart from each other
        if any(o != rect and o[3] - o[1] >= 8 and abs(o[0] - rect[0]) <= 3 and rect[1] - 2 <= o[1]
               and o[3] <= rect[3] + 2 for o in rects):
            continue
        said = sorted((ln for ln in inside if centre_in(ln.box, rect)), key=lambda ln: ln.box[1])
        if not said or any(b.box[1] - a.box[3] > (a.box[3] - a.box[1]) * 0.5 for a, b in zip(said, said[1:])):
            continue
        done.add((column, covered[0]))
        value = [text for line in said for _, _, text in _segments(line)]  # once, however many rows it straddles
        for i in covered:
            rows[i][column] = value


def framed(lines: list[Line], shapes: list[Shape], words: Vocabulary) -> list[Table]:
    tables = []
    for group in _clusters(_cells(shapes)):
        box = union(group)
        inside = [ln for ln in lines if not ln.rotated and centre_in(ln.box, box)]
        tops = _distinct(r[1] for r in group)
        lefts = _distinct(r[0] for r in group)
        if len(tops) < 2 or (len(lefts) < 2 and len(tops) < 3) or len(inside) < 2:
            continue
        if not all(is_box_font(s.font) or s.font == "symbol" or is_symbol_font(s.font)  # a cell may be one symbol
                   or s.color == 0xFFFFFF and is_bold(s)  # or the white words of a badge
                   for ln in inside for s in ln.spans[:1]):
            continue
        if len(lefts) < 2:  # stripes across the whole table: the words give the columns
            starts = [a for ln in inside for a, _, _ in _segments(ln)]
            lefts = [v for v in _distinct(starts) if sum(abs(s - v) <= _ALIGN for s in starts) >= 2] or [box[0]]
        rows = []
        for i, top in enumerate(tops):
            bottom = tops[i + 1] if i + 1 < len(tops) else box[3] + 1
            cells: list[list[str]] = [[] for _ in lefts]
            for line in sorted(inside, key=lambda ln: (ln.box[1], ln.box[0])):
                middle = (line.box[1] + line.box[3]) / 2
                if not top - 1 <= middle < bottom:
                    continue
                walls = tuple(r[0] for r in group if r[1] <= middle < r[3])  # where this row's cells begin
                for left, _, text in _segments(line, walls):
                    column = max((c for c, x in enumerate(lefts) if x <= left + 3), default=0)
                    cells[column].append(text)
            rows.append(cells)
        _fill_merged(rows, shapes, box, tops, lefts, inside)
        rows = [[words.join(c) for c in cells] for cells in rows if any(cells)]
        while rows and len(rows[0]) > 1 and not any(row[-1] for row in rows):  # the frame's edge, no column
            rows = [row[:-1] for row in rows]
        titles = [ln for ln in lines if ln not in inside and is_table_title(ln) and not is_map_name(ln)
                  and -2 <= box[1] - ln.box[3] <= 22
                  and box[0] - 8 <= ln.box[0] < box[2]]
        if _lettering(rows):
            continue
        lone = sum(sum(bool(c) for c in row) < 2 for row in rows)
        certain = len(lefts) >= 2 and len(rows) >= 2 and lone <= len(rows) * 0.4
        title = words.join([t.text for t in titles])
        # a list under its own title, in stripes of one width, is a table of one column
        striped = all(abs(r[0] - box[0]) <= 1.5 and abs(r[2] - box[2]) <= 1.5 for r in group)
        certain = certain or bool(title) and striped and len(lefts) == 1 and len(rows) >= 3
        tables.append(Table(union([box, *(t.box for t in titles)]), inside + titles, title, rows, certain))
    return tables


def _aligned(segment, column) -> bool:
    return any(abs(a - b) <= _ALIGN for a, b in ((segment[0], column[0]), (segment[1], column[1]),
                                                 (segment[0] + segment[1], column[0] + column[1])))


def _lettering(rows: list[list[str]]) -> bool:
    """One letter to a cell: what is written into a picture, not a table."""
    return all(len(cell) <= 1 for row in rows for cell in row)


def _first_line(above: tuple[list[Line], list], row: list[Line], segments: list) -> bool:
    """The upper line of some of a bold header's cells: fewer than the line below, each over one of its cells."""
    lines, upper = above
    return (len(upper) < len(segments) and row[0].box[1] - max(ln.box[3] for ln in lines) < 2
            and all(is_bold(s) for ln in (*lines, *row) for s in ln.spans if s.text.strip())
            and all(any(_aligned(a, b) for b in segments) for a in upper))


def frameless(lines: list[Line], words: Vocabulary) -> list[Table]:
    """Rows of two or more cells under each other, in the sidebar family only."""
    cells = [ln for ln in lines if not ln.rotated and ln.spans and line_style(ln) != "caption"  # under pictures
             and all(is_box_font(s.font) or s.font == "symbol" for s in ln.spans if s.text.strip())]
    rows: list[list[Line]] = []
    for line in sorted(cells, key=lambda ln: (ln.box[1], ln.box[0])):
        if rows and abs(rows[-1][0].box[1] - line.box[1]) < 3:
            rows[-1].append(line)
        else:
            rows.append([line])
    split = [(row, sorted(s for ln in row for s in _segments(ln))) for row in rows]
    tables: list[Table] = []
    run: list[tuple[list[Line], list]] = []
    columns: list = []
    above: list[tuple[list[Line], list]] = []  # the first line of the header of the run, if it has two

    def close() -> None:
        if sum(len(segments) >= 2 for _, segments in run) >= 2:
            members = [ln for row, _ in (*above, *run) for ln in row]
            box = union(ln.box for ln in members)
            text_rows: list[list[list[str]]] = []
            for _, segments in run:
                row = [[] for _ in columns]
                for segment in segments:
                    column = next((c for c, col in enumerate(columns) if _aligned(segment, col)), None)
                    if column is None:
                        column = max((c for c, col in enumerate(columns) if col[0] <= segment[0] + _ALIGN), default=0)
                    row[column].append(segment[2])
                if len(segments) == 1 and text_rows and not row[0]:  # a cell that goes on to the next line
                    for c, more in enumerate(row):
                        text_rows[-1][c].extend(more)
                else:
                    text_rows.append(row)
            titles = [ln for ln in lines if ln not in members and is_table_title(ln)
                      and -2 <= box[1] - ln.box[3] <= 14 and box[0] - 8 <= ln.box[0] < box[2]]
            for _, segments in above:
                for segment in segments:
                    column = next(c for c, col in enumerate(columns) if _aligned(segment, col))
                    text_rows[0][column].insert(0, segment[2])
            made = [[words.join(c) for c in row] for row in text_rows]
            if not _lettering(made) and {row[0] for row in made} != {"•"}:  # a list's points are no column
                tables.append(Table(union([box, *(t.box for t in titles)]), members + titles,
                                    words.join([t.text for t in titles]), made))
        run.clear()
        above.clear()

    for row, segments in split:
        wide = len(segments) >= 2 and all(b[0] - a[1] >= _COLUMN_GAP for a, b in zip(segments, segments[1:]))
        if run:
            last = run[-1][0][0].box
            near = row[0].box[1] - last[3] < (last[3] - last[1]) * 1.2
            fits = all(any(_aligned(s, c) for c in columns) for s in segments)
            goes_on = len(segments) == 1 and row[0].box[1] - last[3] < 2 and any(_aligned(segments[0], c)
                                                                               for c in columns[1:])
            if near and ((wide and fits) or goes_on):
                run.append((row, segments))
                continue
            if wide and len(run) == 1 and not above and _first_line(run[0], row, segments):
                above.append(run.pop())
                columns = list(segments)
                run.append((row, segments))
                continue
            close()
        if wide:
            columns = list(segments)
            run.append((row, segments))
    close()
    return tables
