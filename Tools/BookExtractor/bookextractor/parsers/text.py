"""Text helpers shared by the parsers and the layouts."""
from __future__ import annotations


def join_text(texts: list[str]) -> str:
    s = ""
    for t in texts:
        if s.endswith("-") and t[:1].islower():
            s = s[:-1] + t
        else:
            s = f"{s} {t}" if s else t
    return s
