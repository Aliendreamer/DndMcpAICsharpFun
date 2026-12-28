"""Titles: split letters put together, and the headings that stand over a block."""
from __future__ import annotations

import re

from .lines import Line, Span, union
from .styles import HEADING_LEVELS, is_letter_of_a_title, is_title_sized

_CHAPTER_NUMBER = re.compile(r"^(chapter|appendix|part) \w{1,3}$", re.I)
_LABEL = re.compile(r"^([^:]+): ")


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
        self._resume: list[tuple[int, str]] = []  # what a chapter's diagram page interrupted
        self._before: list[tuple[int, str]] = []  # what was in force before the diagram pages just passed
        self._diagram = False

    def new_page(self, diagram: bool = False, goes_on: bool = False) -> None:
        """`diagram`: the page has no running text, only its titles and boxes.
        `goes_on`: it starts with running text, before any title of its own."""
        if self._resume:
            self._stack, self._resume = self._resume, []
        elif goes_on and self._before:
            self._stack = self._before  # a diagram's own titles end nothing
        if not diagram:
            self._before = []
        elif not self._before:
            self._before = list(self._stack)
        self._diagram = diagram

    def add(self, style: str, text: str) -> list[str]:
        """Take a title in and give the headings it stands under, itself included."""
        if _CHAPTER_NUMBER.match(text):
            # the number opens its chapter; the title that follows completes it
            text = text[0].upper() + text[1:]  # set in capitals, whatever letters the book typed
            self._number = text
            self._stack, self._resume, self._before = [(1, text)], [], []
            return self.current()
        level = HEADING_LEVELS[style]
        if level == 1:
            if self._number:
                text = f"{self._number}: {text}"
            elif self._diagram and self._repeats(text):
                # the chapter's title again, over a diagram: what was in force goes on after that page
                self._resume = self._resume or self._stack
                self._stack = self._stack[:1]
                return self.current()
            else:
                self._resume, self._before = [], []  # another chapter
        self._number = ""
        level = self._beside(level, text)
        self._stack = [(lv, t) for lv, t in self._stack if lv < level] + [(level, text)]
        return self.current()

    def _beside(self, level: int, text: str) -> int:
        """A heading under a chapter that opens with the same word and colon as one in force stands beside it,
        though it is set smaller to fit its line."""
        label = level > 1 and _LABEL.match(text)
        if not label:
            return level
        return next((lv for lv, t in self._stack if 1 < lv < level and t.startswith(label[0])), level)

    def _repeats(self, text: str) -> bool:
        if not self._stack or self._stack[0][0] != 1:
            return False
        title = self._stack[0][1].casefold()
        return title == text.casefold() or title.endswith(f": {text.casefold()}")

    def handout(self) -> list[str]:
        """The title just taken in is a handout's, and no diagram's: what was in force before it is over."""
        self._resume, self._before = [], []
        return self.current()

    def end_handout(self) -> None:
        """Only the chapter goes on."""
        self._stack, self._resume, self._before = self._stack[:1], [], []

    def current(self) -> list[str]:
        return [text for _, text in self._stack]
