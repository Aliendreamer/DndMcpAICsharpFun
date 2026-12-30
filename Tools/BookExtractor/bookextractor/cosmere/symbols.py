"""The only place that names a shape: action and plot die symbols, as characters and as drawings."""
from __future__ import annotations

from .lines import Line, Shape, Span, centre_in, union
from .styles import is_decoration, is_symbol_font

UNKNOWN = "[?]"
# drawn: (number of drawing items, width / height)
SHAPES = (
    (3, 0.8, "1 action"), (7, 1.4, "2 actions"), (11, 2.0, "3 actions"), (6, 0.8, "free action"),
    (14, 1.3, "reaction"), (10, 1.0, "special"), (22, 2.2, "always active"),
    (30, 1.0, "opportunity"), (36, 1.2, "complication"),
)
# characters of the symbol font
CHARS = {
    "▶": "1 action", "1": "1 action", "2": "2 actions", "3": "3 actions", "▷": "free action", "0": "free action",
    "↻": "reaction", "r": "reaction", "R": "reaction", "★": "special", "*": "special",
    "∞": "always active", "8": "always active", "O": "opportunity", "o": "opportunity", "C": "complication",
    "c": "complication",
}
SPACERS = " \t\x07\u2002\xa0"
WORDS = tuple(dict.fromkeys(word for _, _, word in SHAPES))

_NEAR = 16.0  # a symbol this close to a line's text belongs to the line
_CELL = 45.0  # farther, but on a text's baseline: a cell of its own, as in a legend
_TOUCH = 5.0  # an unknown drawing counts only right beside text
_PICTURE = 60.0  # a touching drawing larger than this is a background, not another piece
_RING = (40.0, 100.0)  # the least and the most an emblem's ring measures, both ways
_ROW = 450.0  # in a table's own cell, a symbol may stand this far from the text of its row


def word_of(shape: Shape) -> str | None:
    x0, y0, x1, y1 = shape.box
    if y1 <= y0:
        return None
    ratio = (x1 - x0) / (y1 - y0)
    return next((word for parts, wide, word in SHAPES if parts == shape.parts and abs(wide - ratio) <= 0.2), None)


def _symbol_sized(shape: Shape) -> bool:
    width, height = shape.box[2] - shape.box[0], shape.box[3] - shape.box[1]
    return shape.filled and 3 < width < 20 and 3 < height < 12 and len(shape.rects) < shape.parts


def _is_bullet(shape: Shape) -> bool:
    return shape.box[2] - shape.box[0] < 6 and shape.box[3] - shape.box[1] < 6


def _is_part_of_a_drawing(shape: Shape, shapes: list[Shape]) -> bool:
    """A symbol is one drawing alone: one that another small drawing touches, or that stands inside an emblem's
    ring, is a piece of a sign or an emblem."""
    x0, y0, x1, y1 = shape.box
    if any(o.filled and len(o.rects) < o.parts > 1 and o.box[0] <= x0 and o.box[1] <= y0 and x1 <= o.box[2]
           and y1 <= o.box[3] and all(_RING[0] <= o.box[i + 2] - o.box[i] <= _RING[1] for i in (0, 1)) for o in shapes):
        return True
    return any(o.filled and o.box != shape.box and len(o.rects) < o.parts
               and o.box[2] - o.box[0] < _PICTURE and o.box[3] - o.box[1] < _PICTURE
               and o.box[0] < x1 + 1 and o.box[2] > x0 - 1 and o.box[1] < y1 + 1 and o.box[3] > y0 - 1
               for o in shapes)


def from_characters(line: Line) -> tuple[Line, int]:
    """The line with the symbol font's characters turned into words, and how many it did not know."""
    unknown = 0
    spans = []
    for span in line.spans:
        if not is_symbol_font(span.font) or is_decoration(span):
            spans.append(span)
            continue
        parts, xs = [], []
        for char, x in zip(span.text, span.xs):
            if char in SPACERS:
                piece = " "
            elif char in CHARS:
                piece = f"[{CHARS[char]}] "
            else:
                piece, unknown = UNKNOWN + " ", unknown + 1
            parts.append(piece)
            xs.extend([x] * len(piece))
        spans.append(Span("".join(parts), span.font, span.size, span.color, tuple(xs)))
    return Line(line.box, tuple(spans), line.rotated), unknown


def place_drawings(lines: list[Line], shapes: list[Shape]) -> tuple[list[Line], list[Shape]]:
    """Put each drawn symbol into its line. Returns the lines and the drawings nobody knows."""
    lines = list(lines)
    unknown: list[Shape] = []
    seen: set[tuple] = set()
    cells = [r for s in shapes if s.filled for r in s.rects if r[2] - r[0] >= 15 and 8 <= r[3] - r[1] <= 80]
    for shape in sorted(shapes, key=lambda s: (s.box[1], s.box[0])):
        key = tuple(round(v) for v in shape.box)
        if key in seen or not _symbol_sized(shape) or shape.backwards or _is_part_of_a_drawing(shape, shapes):
            continue
        word = word_of(shape)
        if word is None and (_is_bullet(shape) or not shape.dark):
            continue
        middle = (shape.box[1] + shape.box[3]) / 2
        in_cell = any(centre_in(shape.box, r) for r in cells)
        best, distance = None, _ROW if in_cell and word else _CELL
        for index, line in enumerate(lines):
            x0, y0, x1, y1 = line.box
            if line.rotated or not y0 - 1 <= middle <= y1 + 1:
                continue
            gap = max(x0 - shape.box[2], shape.box[0] - x1, 0)
            if gap < distance:
                best, distance = index, gap
        if best is None or (word is None and distance > _TOUCH):
            continue
        if distance > _NEAR and not in_cell and lines[best].box[0] < shape.box[2]:
            continue  # a symbol in a cell of its own stands before its text, as in a legend
        seen.add(key)
        if word is None:
            unknown.append(shape)
        text = UNKNOWN if word is None else f"[{word}]"
        if distance <= _NEAR:
            lines[best] = _insert(lines[best], text, shape)
        else:
            line = lines[best]
            span = Span(text, "symbol", line.spans[0].size, 0, (shape.box[0],) * len(text))
            lines.append(Line((shape.box[0], line.box[1], shape.box[2], line.box[3]), (span,)))
    return lines, unknown


def _insert(line: Line, text: str, shape: Shape) -> Line:
    centre = (shape.box[0] + shape.box[2]) / 2
    before: list[Span] = []
    after: list[Span] = []
    for span in line.spans:
        cut = next((i for i, x in enumerate(span.xs) if x >= centre), len(span.text))
        if cut and not after:
            before.append(Span(span.text[:cut], span.font, span.size, span.color, span.xs[:cut]))
        else:
            cut = 0
        if cut < len(span.text):
            after.append(Span(span.text[cut:], span.font, span.size, span.color, span.xs[cut:]))
    previous = before[-1].text[-1:] if before else ""
    following = after[0].text[:1] if after else ""
    padded = (" " if previous and previous not in SPACERS + "(" else "") + text
    padded += " " if following and following not in SPACERS + ").,;:" else ""
    symbol = Span(padded, "symbol", line.spans[0].size, 0, (shape.box[0],) * len(padded))
    box = union([line.box, (shape.box[0], line.box[1], shape.box[2], line.box[3])])
    return Line(box, (*before, symbol, *after), line.rotated)
