"""Text of lines: spaces cleaned, words split at a line's end joined."""
from __future__ import annotations

import re
from collections import Counter

LIGATURES = {"ﬀ": "ff", "ﬁ": "fi", "ﬂ": "fl", "ﬃ": "ffi", "ﬄ": "ffl"}  # one character for two or three letters
_APART = str.maketrans(LIGATURES)
_SPACE = re.compile(r"[\s\x00-\x1f\u2002\u202f]+")
_INSIDE = re.compile(r"(?<=\() +(?=\[)|(?<=\]) +(?=[).,;:])")  # spacing left around a symbol
_WORD = re.compile(r"[^\W\d_]+(?:[-’'][^\W\d_]+)*")
_END = re.compile(r"([^\W\d_]+(?:-[^\W\d_]+)*)-$")
_MEASURE = re.compile(r"\d-(?:foot|feet|mile)-$")
_WORD_OF_ITS_OWN = 4  # letters
_PREFIXES = {"over", "under", "counter"}  # written onto their word, though they are words too
_CUT = re.compile(r"[^\W\d_]+- +[^\W\d_]*")  # both halves of a word cut inside one text


def clean(text: str) -> str:
    """A soft hyphen counts only at a line's end."""
    text = _SPACE.sub(" ", text.translate(_APART)).strip()
    if text.endswith("\xad"):
        text = text[:-1] + "-"
    return _INSIDE.sub("", text.replace("\xad", ""))


class Vocabulary:
    """The book's own spellings, which decide whether a hyphen at a line's end is part of the word."""

    def __init__(self, texts) -> None:
        self.words: Counter[str] = Counter()
        half = False
        for text in texts:
            text = _CUT.sub(" ", clean(text))  # a box keeps its printed lines, cut words and all
            if half:  # the rest of a word cut at the line before says as little as its start
                text = text.partition(" ")[2]
            half = text.endswith("-")
            if half:
                text = text.rsplit(" ", 1)[0]  # the half word says nothing
            self.words.update(w.lower() for w in _WORD.findall(text))

    def _keeps_hyphen(self, head: str, tail: str, whole: str, hyphenated: str) -> bool:
        if self.words[hyphenated] or self.words[whole]:
            return self.words[hyphenated] > self.words[whole]
        if head == "self":
            return not tail.startswith(("less", "ish"))
        # printed only here: two long words of the book make a compound, anything else is a word cut in two
        return head not in _PREFIXES and all(len(part) >= _WORD_OF_ITS_OWN and self.words[part] for part in (head, tail))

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
                measured = _MEASURE.search(out) and not self.words[whole]  # "a 5-foot-" and "square"
                keeps = measured or self._keeps_hyphen(head, tail[0].lower(), whole, hyphenated)
                out = (out if keeps else out[:-1]) + text
            elif out.endswith(("—", "/")):
                out += text
            else:
                out += " " + text
        return out
