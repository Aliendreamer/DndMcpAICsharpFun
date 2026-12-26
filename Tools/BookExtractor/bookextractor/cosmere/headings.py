"""Titles: split letters put together, and the headings that stand over a block."""
from __future__ import annotations

import re

from .lines import Line, Span, union
from .styles import HEADING_LEVELS, is_letter_of_a_title, is_title_sized

_CHAPTER_NUMBER = re.compile(r"^(chapter|appendix) \w{1,3}$", re.I)


def _follows(previous: Line, line: Line) -> bool:
    a, b = previous.spans[0], line.spans[0]
    if a.font != b.font or a.size != b.size:
        return False
    dx = (line.box[0] + line.box[2] - previous.box[0] - previous.box[2]) / 2
    dy = (line.box[1] + line.box[3] - previous.box[1] - previous.box[3]) / 2
    return dx * dx + dy * dy <= (1.8 * a.size) ** 2


def join_letters(lines: list[Line]) -> list[tuple[Line, list[Line]]]:
    """Decorated titles come as one or two letters a line. Returns each line with the lines it is made of."""
    out: list[tuple[Line, list[Line]]] = []
    chain: list[Line] = []

    def close() -> None:
        curved = any(one.rotated for one in chain)
        if len(chain) < 3 or not (curved or is_title_sized(chain[0].spans[0])):
            out.extend((one, [one]) for one in chain)
        else:
            first = chain[0].spans[0]
            parts = [s for one in chain for s in one.spans]
            span = Span("".join(s.text.strip() for s in parts), first.font, first.size, first.color,
                        tuple(one.box[0] for one in chain for s in one.spans for _ in s.text.strip()))
            out.append((Line(union(one.box for one in chain), (span,)), list(chain)))
        chain.clear()

    for line in lines:
        letter = all(is_letter_of_a_title(s) for s in line.spans) and len(line.text.strip()) <= 2
        if chain and not (letter and _follows(chain[-1], line)):
            close()
        if letter:
            chain.append(line)
        else:
            out.append((line, [line]))
    close()
    return out


def is_chapter_number(text: str) -> bool:
    return bool(_CHAPTER_NUMBER.match(text))


class Headings:
    """The headings in force, from the chapter down; it goes on from page to page."""

    def __init__(self) -> None:
        self._stack: list[tuple[int, str]] = []
        self._number = ""

    def add(self, style: str, text: str) -> list[str]:
        """Take a title in and give the headings it stands under, itself included."""
        if _CHAPTER_NUMBER.match(text):
            self._number = text
            return [*self.current(), text]
        level = HEADING_LEVELS[style]
        if level == 1 and self._number:
            text = f"{self._number}: {text}"
        self._number = ""
        self._stack = [(lv, t) for lv, t in self._stack if lv < level] + [(level, text)]
        return self.current()

    def current(self) -> list[str]:
        return [text for _, text in self._stack]
