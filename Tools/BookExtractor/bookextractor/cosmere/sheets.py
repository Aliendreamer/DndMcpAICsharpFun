"""A character sheet that is filled in: each value is read from the box of its printed label."""
from __future__ import annotations

import re
from dataclasses import dataclass, field

from .lines import Box, Line, PageLines, Shape, centre_in, union
from .paragraphs import run_in
from .styles import is_bold, is_sheet_label, is_sheet_name
from .words import Vocabulary, clean

GROUPS = ("physical", "cognitive", "spiritual")
SKILLS = "skills"
PORTRAIT = "portrait"  # the hero's name under the picture
_NAME, _DEFENSE = "character name", "defense"
_UNDER = {_NAME, "level", "paths", "ancestry", "strength", "speed", "intellect", "willpower", "awareness", "presence",
          _DEFENSE, "health", "focus", "investiture", "current", "lifting capacity", "movement", "recovery die",
          "senses range"}
_OVER = {"deflect"}
_BESIDE = {"marks"}
_ENTRIES = {"weapons", "talents", "talents, continued"}  # a name in bold, and what it does under it
_ITEMS = {"armor & equipment"}
_GOALS = "goals"
_TOPICS = "expertises"
_BOXED = {*_ENTRIES, *_ITEMS, _GOALS, _TOPICS, "conditions & injuries", "purpose", "obstacle", "backstory",
          "connections", "additional notes"}
_BARE = {*GROUPS, "maximum", "player name"}  # they stand over another label, or over a line for the player's pen
_ADVICE = re.compile(r"running .+")
_EMPTY_FORM = "[character]"  # a label of the form before a name was put in
_SKILL = re.compile(r"(\S.*?) \((\w{3})\)")
_BLANK = re.compile(r"[_ ]+(?:\([_ ]+\))?")  # a line to write on
_FAR = 30.0  # the most between the top of a label and that of its value
_WIDE = 250.0  # a box this wide has two columns
_NOTE = 25.0  # words set in this far are no part of the entry over them
_BULLET = "◆• "
_NOTE_OPENS = re.compile(r"\*?Note:")
_ACTIVATION = "Activation: "


@dataclass
class Part:
    """What stands under one label. `said` holds paragraphs, rows of skills, or entries with a name."""
    label: str
    box: Box
    said: list = field(default_factory=list)

    @property
    def text(self) -> str:
        return "\n".join([self.label, *(_plain(one) for one in self.said)])


def _plain(said) -> str:
    if isinstance(said, dict):
        return "\n".join((_ACTIVATION if key == "activation" else "") + value for key, value in said.items())
    return " ".join(str(value) for value in said[:3]) if isinstance(said, list) else said


def _label(line: Line) -> str:
    text = clean(line.text).casefold()
    known = text in _UNDER | _OVER | _BESIDE | _BOXED | _BARE or _ADVICE.fullmatch(text)
    return text if known and is_sheet_label(line) else ""


def is_filled(lines: list[Line]) -> bool:
    """A sheet's labels, and a name in the box for it."""
    labels = {_label(ln) for ln in lines}
    return {_NAME, "level", "paths", "ancestry"} <= labels \
        and any(_label(ln) == _NAME and _under(ln, lines) for ln in lines)


def read(page: PageLines, lines: list[Line], words: Vocabulary) -> tuple[list[Part], list[Line]]:
    """The sheet's parts, and the lines that are only its form."""
    labels = [(name, ln) for ln in lines if (name := _label(ln))]
    form = [ln for name, ln in labels if name in _BARE or _EMPTY_FORM in name]
    form += [ln for ln in lines if _BLANK.fullmatch(clean(ln.text))]
    labels = [(name, ln) for name, ln in labels if ln not in form]
    free = [ln for ln in lines if ln not in form and ln not in [one for _, one in labels]]
    parts: list[Part] = []

    def add(name: str, label: Line | None, used: list[Line], said: list) -> None:
        parts.append(Part(name, union(ln.box for ln in ([label] if label else []) + used), said))
        for ln in used:
            free.remove(ln)

    for name, label in labels:
        if name in _BOXED or _ADVICE.fullmatch(name):
            continue
        value = _over(label, free) if name in _OVER else _beside(label, free) if name in _BESIDE else _under(label, free)
        group = f"{_group(label, lines)} {name}" if name == _DEFENSE else name
        add(group, label, value, [words.join([ln.text for ln in value])] if value else [])
    rows, used = _skills(page, lines, free)
    if rows:
        add(SKILLS, None, used, rows)
    boxed = [(name, ln) for name, ln in labels if name in _BOXED or _ADVICE.fullmatch(name)]
    for name, label in boxed:
        frame = _frame(page, label)
        under = [ln.box[1] for _, ln in boxed if ln is not label and centre_in(ln.box, frame) and ln.box[1] > label.box[1]]
        inside = [ln for ln in free if centre_in(ln.box, frame) and label.box[1] < ln.box[1] < min(under, default=frame[3])]
        ordered = _in_columns(inside, frame)
        if name in _ENTRIES:
            said = _entries(ordered, words)
        elif name in _ITEMS:
            said = _items(ordered, words)
        elif name == _TOPICS:
            said = _topics(ordered, words)
        elif name == _GOALS:
            said = [_goal(page, ln) for ln in ordered]
        else:
            said = _paragraphs(ordered, words)
        add(name, label, inside, said)
    owner = next(part.said[0] for part in parts if part.label == _NAME and part.said)
    for line in [ln for ln in free if is_sheet_name(ln) and clean(ln.text).casefold().startswith(owner.casefold())]:
        add(PORTRAIT, None, [line], [clean(line.text)])
    return parts, form


def _overlaps(one: Line, other: Line) -> bool:
    return one.box[0] < other.box[2] and other.box[0] < one.box[2]


def _by_place(lines: list[Line]) -> list[Line]:
    return sorted(lines, key=lambda ln: (round(ln.box[1]), ln.box[0]))


def _under(label: Line, lines: list[Line]) -> list[Line]:
    return _by_place([ln for ln in lines if not _label(ln) and _overlaps(ln, label)
                      and 5 < ln.box[1] - label.box[1] <= _FAR])


def _over(label: Line, lines: list[Line]) -> list[Line]:
    return [ln for ln in lines if _overlaps(ln, label) and 5 < label.box[1] - ln.box[1] <= _FAR]


def _same_row(line: Line, box: Box) -> bool:
    return abs((line.box[1] + line.box[3]) - (box[1] + box[3])) <= 12


def _beside(label: Line, lines: list[Line]) -> list[Line]:
    return [ln for ln in lines if _same_row(ln, label.box) and 0 <= ln.box[0] - label.box[2] <= _FAR]


def _group(label: Line, lines: list[Line]) -> str:
    """Whose defense it is: the label right over it."""
    return next((clean(ln.text).casefold() for ln in lines if clean(ln.text).casefold() in GROUPS
                 and _overlaps(ln, label) and 0 < label.box[1] - ln.box[1] <= _FAR), "")


def _circles(page: PageLines, line: Line, width: float) -> tuple[int, int]:
    """How many circles of a row are filled, and how many there are. One may be drawn twice, whole and as a ring."""
    row = [s for s in page.shapes if s.parts == 4 and _is_circle(s) and _same_row(line, s.box)
           and line.box[0] < s.box[0] < line.box[0] + width]
    places: list[float] = []
    for shape in sorted(row, key=lambda s: s.box[0]):
        if not places or shape.box[0] - places[-1] > 4:
            places.append(shape.box[0])
    full = [x for x in places if any(s.filled and s.dark and abs(s.box[0] - x) <= 4 for s in row)]
    return len(full), len(places)


def _is_circle(shape: Shape) -> bool:
    across, down = shape.box[2] - shape.box[0], shape.box[3] - shape.box[1]
    return 4 <= across <= 8 and abs(across - down) < 1


def _skills(page: PageLines, lines: list[Line], free: list[Line]) -> tuple[list[list], list[Line]]:
    """A name with its attribute, its modifier in the box before it and the filled circles after it. The form's
    empty lines may have a name and an attribute written on them."""
    rows, used = [], []
    named = [(ln, found[1], found[2], [ln]) for ln in free if (found := _SKILL.fullmatch(clean(ln.text)))]
    for blank in [ln for ln in lines if "(" in ln.text and _BLANK.fullmatch(clean(ln.text))]:
        on = _by_place([ln for ln in free if _same_row(ln, blank.box)
                        and blank.box[0] - 3 <= ln.box[0] and ln.box[2] <= blank.box[2] + 3])
        if len(on) == 2:
            first, second = sorted(on, key=lambda ln: ln.box[0])
            named.append((blank, clean(first.text), clean(second.text), on))
    for line, name, attribute, own in sorted(named, key=lambda row: (row[0].box[0], row[0].box[1])):
        modifier = [ln for ln in free if clean(ln.text).isdigit() and _same_row(ln, line.box)
                    and 0 <= line.box[0] - ln.box[2] <= _FAR]
        if len(modifier) == 1:
            rows.append([name, attribute, int(clean(modifier[0].text)), _circles(page, line, 170)[0]])
            used += [*own, *modifier]
    return rows, used


def _frame(page: PageLines, label: Line) -> Box:
    """The smallest box around a label that has room for words."""
    around = [s.box for s in page.shapes if centre_in(label.box, s.box)
              and s.box[2] - s.box[0] >= 80 and s.box[3] - s.box[1] >= 40]
    return min(around, key=lambda b: (b[2] - b[0]) * (b[3] - b[1]), default=label.box)


def _in_columns(lines: list[Line], frame: Box) -> list[Line]:
    middle = (frame[0] + frame[2]) / 2
    ordered = _by_place(lines)
    if frame[2] - frame[0] < _WIDE:
        return ordered
    return [ln for ln in ordered if ln.box[0] < middle - 5] + [ln for ln in ordered if ln.box[0] >= middle - 5]


def _is_italic(line: Line) -> bool:
    return all("Italic" in s.font for s in line.spans if s.text.strip())


def _gap(line: Line, previous: Line) -> bool:
    return line.box[1] - previous.box[3] > max(s.size for s in line.spans) * 0.3


def _paragraphs(lines: list[Line], words: Vocabulary) -> list[str]:
    """A gap, a bullet, a name in bold before a colon, a first line set in or, in a list, a line that starts farther
    left opens the next one."""
    made: list[list[Line]] = []
    listed = False
    for line in lines:
        last = made[-1][-1] if made else None
        bullet = clean(line.text)[0] in _BULLET
        left = listed and last is not None and line.box[0] < last.box[0] - 3 and last is not made[-1][0]
        set_in = not listed and last is not None and line.box[0] > last.box[0] + 5 and clean(last.text)[-1] in ".!?”"
        if last is None or bullet or left or set_in or run_in(line).endswith(":") or _gap(line, last):
            made.append([])
            listed = bullet or left
        made[-1].append(line)
    return [words.join([ln.text for ln in one]) for one in made]


def _topics(lines: list[Line], words: Vocabulary) -> list[dict]:
    """What a hero knows: names in bold up to a colon, which may run over the line, and the words after it."""
    made: list[list[Line]] = []
    for line in lines:
        bold = is_bold(next(s for s in line.spans if s.text.strip()))
        if not made or bold and not is_sheet_name(made[-1][-1]):
            made.append([])
        made[-1].append(line)
    topics = []
    for said in (words.join([ln.text for ln in one]) for one in made):
        name, colon, text = said.partition(": ")
        topics.append({"name": name, "text": text} if colon else {"text": said})
    return topics


def _entries(lines: list[Line], words: Vocabulary) -> list[dict]:
    """Each name in bold, how it is activated, and its words. What is set in far, or apart and in italics, is a note
    beside the entries."""
    entries: list[dict] = []
    said: list[Line] = []
    previous = None

    def close() -> None:
        if said:
            if not entries:
                entries.append({})
            edge = min(ln.box[0] for ln in said)
            at = next((i for i, ln in enumerate(said) if ln.box[0] - edge > _NOTE
                       and all(other.box[0] - edge > _NOTE / 2 for other in said[i:])
                       or i and _gap(ln, said[i - 1]) and all(map(_is_italic, said[i:]))), len(said))
            entries[-1]["text"] = "\n".join(_paragraphs(said[:at], words))
            if at < len(said):
                entries.append({"text": words.join([ln.text for ln in said[at:]])})
            said.clear()

    for line in lines:
        text = clean(line.text)
        if is_sheet_name(line):
            close()
            if previous is not None and is_sheet_name(previous) and entries:
                entries[-1]["name"] = words.join([entries[-1]["name"], text])
            else:
                entries.append({"name": text})
        elif entries and (found := re.fullmatch(_ACTIVATION + r"((?:\[[^\]]+\] ?)+)", text)):
            entries[-1]["activation"] = found[1]
        else:
            said.append(line)
        previous = line
    close()
    return entries


def _items(lines: list[Line], words: Vocabulary) -> list[str]:
    """One thing a line. A line goes on when it is set in, a bracket is open or it starts small; a note goes on to
    the next gap."""
    items: list[list[Line]] = []
    for line in lines:
        text = clean(line.text)
        goes_on = False
        if items and text[0] not in _BULLET:
            whole = clean(" ".join(ln.text for ln in items[-1]))
            goes_on = whole.count("(") > whole.count(")") or not _gap(line, items[-1][-1]) and (
                line.box[0] > items[-1][0].box[0] + 5 or text[0].islower() or bool(_NOTE_OPENS.match(whole)))
        if not goes_on:
            items.append([])
        items[-1].append(line)
    return [words.join([ln.text for ln in item]).lstrip(_BULLET) for item in items]


def _goal(page: PageLines, line: Line) -> str:
    full, all_ = _circles(page, line, 200)
    return f"{clean(line.text)} ({full} of {all_})"
