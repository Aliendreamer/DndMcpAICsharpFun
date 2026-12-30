"""A chapter's summary page: its title, the coloured labels in its sentences, its boxes to tick and its charts are put
into words before the page is read like any other."""
from __future__ import annotations

import re
from dataclasses import dataclass

from .headings import is_chapter_number
from .lines import Box, Line, PageLines, Span, centre_in, union
from .styles import is_bold, is_box_font, is_chart_way, is_inline_label, is_progress_label
from .symbols import WORDS, word_of
from .words import clean

_COUNTED = ("successes", "failures", "focus")
_TITLES = ("endeavor progress", "event progress", "current distance")
_TICK = 5  # drawing items of a box to tick
_GAP = 45.0  # a label's sign stands between the words and the label
_NEAR = 110.0  # how far from its boxes the words that give their numbers stand
_NUMBERS = re.compile(r"(-|\d+(?: or \d+)?)\s*/\s*(-|\d+)")
_SCALE = re.compile(r"\d(?:[\s\d]*\d)?")
_SLOTS = re.compile(r"\bslot is filled\.$")
_TILES = 3  # fewer filled boxes with words are no chart
_SIGNS = tuple(f"[{word}]" for word in WORDS)


@dataclass
class Prepared:
    title: str
    lines: list[Line]
    groups: list[list[Line]]  # words that stand together, apart from the running text
    left_out: int


def prepare(page: PageLines, lines: list[Line]) -> Prepared:
    number = min((ln for ln in lines if is_chapter_number(clean(ln.text))), key=lambda ln: ln.box[1])
    title = min((ln for ln in lines if ln.box[1] > number.box[1] and ln.box[0] < number.box[2]
                 and number.box[0] < ln.box[2]), key=lambda ln: ln.box[1])
    rest = [ln for ln in lines if ln not in (number, title)]
    rest, groups = _chart(page, rest)
    rest, counts = _progress(page, rest)
    left_out = len(lines) - 2 - len(rest) - sum(map(len, groups))
    return Prepared(f"{clean(number.text)}: {clean(title.text)}", _labels(_scales(rest), page.width / 2),
                    [*groups, *([ln] for ln in counts)], left_out)


def _chart(page: PageLines, lines: list[Line]) -> tuple[list[Line], list[list[Line]]]:
    """The words of each box of a chart, whose first line stands in its middle. The words on the ways between the
    boxes say nothing without the ways and are left out."""
    groups: list[list[Line]] = []
    taken: list[Box] = []
    for shape in page.shapes:
        x0, y0, x1, y1 = shape.box
        if not (shape.filled and shape.parts == 1 and 40 < x1 - x0 < 270 and 15 < y1 - y0 < 60) or shape.box in taken:
            continue
        inside = sorted((ln for ln in lines if centre_in(ln.box, shape.box)), key=lambda ln: (ln.box[1], ln.box[0]))
        if inside and abs(inside[0].box[0] + inside[0].box[2] - x0 - x1) <= 8:
            taken.append(shape.box)
            groups.append(inside)
    if len(groups) < _TILES:
        return lines, []
    held = [ln for group in groups for ln in group]
    # an arrow's head, at a box's edge or between two, is no action's sign
    groups = [_named([Line(ln.box, tuple(s for s in ln.spans if s.xs[0] >= box[0])) for ln in group])
              for box, group in zip(taken, groups)]
    chart = union(taken)
    return [ln for ln in lines if ln not in held and not is_chart_way(ln)
            and not (clean(ln.text) in _SIGNS and centre_in(ln.box, chart))], groups


def _named(box: list[Line]) -> list[Line]:
    """A box's name in bold ends with a colon where words follow that are not its name."""
    box = [ln for ln in box if ln.text.strip()]
    if len(box) < 2 or not _bold(box[0]) or all(map(_bold, box)):
        return box
    last = box[0].spans[-1]
    name = Span(last.text.rstrip() + ":", last.font, last.size, last.color, (*last.xs[:len(last.text.rstrip())], last.xs[-1]))
    return [Line(box[0].box, (*box[0].spans[:-1], name)), *box[1:]]


def _bold(line: Line) -> bool:
    return all(is_bold(s) for s in line.spans if s.text.strip())


def _progress(page: PageLines, lines: list[Line]) -> tuple[list[Line], list[Line]]:
    """The lines without those of the boxes to tick, and a line for each number that the words don't give."""
    boxed = [ln for ln in lines if is_progress_label(ln) and clean(ln.text).casefold() in (*_TITLES, *_COUNTED)]
    heads = [ln for ln in boxed if clean(ln.text).casefold() in _TITLES]
    labels = [ln for ln in boxed if ln not in heads]
    beside = [ln for ln in lines if ln not in boxed and any(_is_of_boxes(ln, head) for head in heads)]
    rest = [ln for ln in lines if ln not in boxed and ln not in beside]
    said: list[Line] = []
    for head in heads:
        own = [ln for ln in labels if 0 < ln.box[1] - head.box[1] < 45 and abs(ln.box[0] - head.box[0]) < 45]
        labels = [ln for ln in labels if ln not in own]
        said += _counts(page, rest, head, own, [ln for ln in beside if _is_of_boxes(ln, head)])
    for focus in labels:
        said += _counts(page, rest, focus, [focus], [])
    for line in rest:  # an event's slots are signs in a frame, under what they do
        x0, _, x1, y1 = line.box
        slots = {round(s.box[0]) for s in page.shapes if s.filled and word_of(s) and 14 < s.box[2] - s.box[0] < 24
                 and x0 - 60 < s.box[0] < x1 + 60 and y1 - 2 < s.box[1] < y1 + 40} if _SLOTS.search(clean(line.text)) else ()
        if slots:
            said.append(_line_at(line.box, f"Event progress: {len(slots)}"))
    return rest, said


def _is_of_boxes(line: Line, head: Line) -> bool:
    """A sign, brackets or a scale right under the title of boxes to tick."""
    text = clean(line.text)
    return 0 < line.box[1] - head.box[1] < 45 and line.box[0] < head.box[2] + 30 and head.box[0] - 30 < line.box[0] \
        and (text in _SIGNS or not re.sub(r"[()\s\d]", "", text))


def _counts(page: PageLines, lines: list[Line], head: Line, labels: list[Line], beside: list[Line]) -> list[Line]:
    title = clean(head.text).casefold()
    brackets = [(s.xs[s.text.index("(")], s.xs[s.text.rindex(")")]) for s in
                (Span("".join(s.text for s in ln.spans), "", 0, 0, tuple(x for s in ln.spans for x in s.xs))
                 for ln in beside) if "(" in s.text and ")" in s.text]
    counts, extra = {}, {}
    for label in labels or [head]:
        marks = _marks(page, label, labels) if labels else _marks_under(page, head)
        more = [x for x in marks if any(a - 2 < x < b for a, b in brackets)] if label is (labels or [head])[0] else []
        name = clean(label.text).casefold()
        counts[name], extra[name] = len(marks) - len(more), len(more)
    middle = page.width / 2
    near = [ln.text for ln in lines
            if abs(ln.box[1] - head.box[1]) < _NEAR and (ln.box[0] < middle) == (head.box[0] < middle)]
    if not any(extra.values()) and any(_gives(text, counts) for text in near):
        return []
    numbers = [str(count) + (f" (and {extra[name]} in brackets)" if extra[name] else "")
               for name, count in counts.items()]
    if not labels:
        return [_line_at(head.box, f"{title.capitalize()}: {numbers[0]}")]
    start = "" if title == "focus" else f"{title.capitalize()}: "
    return [_line_at(head.box, start + ", ".join(f"{name} {count}" for name, count in zip(counts, numbers)))]


def _marks(page: PageLines, label: Line, labels: list[Line]) -> list[float]:
    """Where the boxes to tick right of a label start, in its row and in those under it down to the next label's."""
    x0, top, _, bottom = label.box
    end = min((ln.box[1] for ln in labels if ln.box[1] > top + 5), default=bottom + 12)
    return _ticks(page, (x0, top - 3, x0 + 130, end - 1))


def _marks_under(page: PageLines, head: Line) -> list[float]:
    x0, _, x1, bottom = head.box
    return _ticks(page, (x0 - 25, bottom, x1 + 25, bottom + 18))


def _ticks(page: PageLines, area: Box) -> list[float]:
    places: list[tuple[float, float]] = []
    for shape in page.shapes:
        x0, y0, x1, y1 = shape.box
        middle = (y0 + y1) / 2
        if shape.parts == _TICK and 4 < x1 - x0 < 9 and 4 < y1 - y0 < 10 and centre_in(shape.box, area) \
                and not any(abs(x0 - x) < 4 and abs(middle - y) < 4 for x, y in places):
            places.append((x0, middle))
    return [x for x, _ in places]


def _line_at(box: Box, text: str) -> Line:
    return Line(box, (Span(text, "LaskiSans-Regular", 9.5, 0, (box[0],) * len(text)),))


def _gives(text: str, counts: dict[str, int]) -> bool:
    if len(counts) == 1 and not counts.keys() & {"successes", "failures"}:
        count = next(iter(counts.values()))  # "F:4", "(Negative: 8)", "Escape: 6"
        return re.search(rf": ?{count}\)", text) is not None
    wanted = [counts.get(name) for name in ("successes", "failures")]
    return any(all((said == "-") if count is None else str(count) in said.split(" or ")
                   for said, count in zip(found.groups(), wanted)) for found in _NUMBERS.finditer(text))


def _scales(lines: list[Line]) -> list[Line]:
    """The numbers of a scale stand apart on one row, with what its ends mean beside them: that is one line."""
    out = list(lines)
    for line in lines:
        if line not in out or not _SCALE.fullmatch(clean(line.text)):
            continue
        row = sorted((ln for ln in out if abs(ln.box[1] - line.box[1]) <= 4
                      and (_SCALE.fullmatch(clean(ln.text)) or len(ln.text.strip()) < 20)), key=lambda ln: ln.box[0])
        if sum(bool(_SCALE.fullmatch(clean(ln.text))) for ln in row) < 4 \
                or any(b.box[0] - a.box[2] > _GAP for a, b in zip(row, row[1:])):
            continue
        text = " ".join(clean(ln.text) for ln in row)
        out[out.index(row[0])] = _line_at(union(ln.box for ln in row), text)
        out = [ln for ln in out if ln not in row[1:]]
    return out


def _labels(lines: list[Line], middle: float) -> list[Line]:
    """Each label in square brackets and in the type of its sentence. One that is a line of its own goes on with the
    words before it on its row of the column, or opens those after it."""
    out = [ln for ln in lines if not _opens_with_label(ln)]
    lone = sorted((ln for ln in lines if _opens_with_label(ln)), key=lambda ln: ln.box[0])

    def on_row(line: Line) -> list[Line]:
        height = (line.box[1] + line.box[3]) / 2
        return [ln for ln in out if abs((ln.box[1] + ln.box[3]) / 2 - height) <= 5
                and (ln.box[0] < middle) == (line.box[0] < middle)]

    for line in lone:
        before = [ln for ln in on_row(line) if -2 <= line.box[0] - ln.box[2] <= _GAP]
        after = [ln for ln in on_row(line) if -2 <= ln.box[0] - line.box[2] <= _GAP]
        if before:
            words = max(before, key=lambda ln: ln.box[2])
            out[out.index(words)] = _joined(words, line, words)
        elif after:
            words = min(after, key=lambda ln: ln.box[0])
            out[out.index(words)] = _joined(line, words, words)
        else:
            out.append(line)
    return [_bracketed(ln, out) for ln in out]


def _joined(first: Line, second: Line, words: Line) -> Line:
    space = Span(" ", words.spans[0].font, words.spans[0].size, 0, (first.box[2],))
    return Line((first.box[0], words.box[1], second.box[2], words.box[3]), (*first.spans, space, *second.spans))


def _opens_with_label(line: Line) -> bool:
    return is_inline_label(next(s for s in line.spans if s.text.strip()))


def _bracketed(line: Line, lines: list[Line]) -> Line:
    if not any(is_inline_label(s) for s in line.spans if s.text.strip()):
        return line
    plain = [s for s in line.spans if len(s.text.strip()) > 1 and not is_inline_label(s)]
    if not plain:  # alone on its row: the type of the words nearest over or under it
        others = [ln for ln in lines if ln is not line and ln.box[0] < line.box[2] and line.box[0] < ln.box[2]
                  and not any(is_inline_label(s) for s in ln.spans)]
        nearest = min(others, key=lambda ln: abs(ln.box[1] - line.box[1]), default=None)
        plain = [s for s in nearest.spans if s.text.strip()] if nearest else []
    kind = next((s for s in plain if not is_box_font(s.font)), plain[0] if plain else line.spans[0])
    spans = []
    for span in line.spans:
        if span.text.strip() and is_inline_label(span):
            said = clean(span.text)
            end = "" if said[-1].isalnum() else said[-1]
            text = f" [{said.rstrip('. ').title()}]{end} "
            span = Span(text, kind.font.replace("Bold", "Regular"), kind.size, 0, (span.xs[0],) * len(text))
        spans.append(span)
    return Line(line.box, tuple(spans))
