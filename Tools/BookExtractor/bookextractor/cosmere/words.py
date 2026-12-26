"""Text of lines: spaces cleaned, words split at a line's end joined."""
from __future__ import annotations

import re
from collections import Counter

_SPACE = re.compile(r"[\s\x00-\x1f\u2002\u202f]+")
_INSIDE = re.compile(r"(?<=\() +(?=\[)|(?<=\]) +(?=[).,;:])")  # spacing left around a symbol
_WORD = re.compile(r"[^\W\d_]+(?:[-’'][^\W\d_]+)*")
_END = re.compile(r"([^\W\d_]+(?:-[^\W\d_]+)*)-$")


def clean(text: str) -> str:
    """A soft hyphen counts only at a line's end."""
    text = _SPACE.sub(" ", text).strip()
    if text.endswith("\xad"):
        text = text[:-1] + "-"
    return _INSIDE.sub("", text.replace("\xad", ""))


class Vocabulary:
    """The book's own spellings, which decide whether a hyphen at a line's end is part of the word."""

    def __init__(self, texts) -> None:
        self.words: Counter[str] = Counter()
        for text in texts:
            text = clean(text)
            if text.endswith("-"):
                text = text.rsplit(" ", 1)[0]  # the half word says nothing
            self.words.update(w.lower() for w in _WORD.findall(text))

    def join(self, lines: list[str]) -> str:
        out = ""
        for text in map(clean, lines):
            if not text:
                continue
            if not out:
                out = text
            elif _END.search(out):
                head = _END.search(out)[1].lower()
                tail = _WORD.match(text)
                if not tail or not text[0].islower():
                    out += text
                    continue
                whole, hyphenated = head + tail[0].lower(), f"{head}-{tail[0].lower()}"
                out = (out if self.words[hyphenated] > self.words[whole] else out[:-1]) + text
            elif out.endswith(("—", "/")):
                out += text
            else:
                out += " " + text
        return out
