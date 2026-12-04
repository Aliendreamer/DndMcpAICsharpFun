"""The 2024 PHB's Rules Glossary (appendix C): its entries are rules and conditions, not lore.

The glossary is printed under a title-size "RULES GLOSSARY" (two title lines on its first page), not under a
"Chapter N:" or "Appendix C:" title, so the rules reader never sees a rules chapter there and the section reader reads
every entry as Lore, with a junk category taken from the heading before it ("Exhaustion [condition]. Enemy lore.").
The span is found by the printed title, never by page number: from the page that carries it up to the next page with a
title-size "Index" or "Appendix". Inside it a Lore entry becomes a Condition when its heading carries the printed
"[Condition]" tag, else a Rule; the glossary's front matter ("Glossary Conventions", "Rules Definitions") stays Lore. The name stays as printed (with its tag), so the id keeps its slug and only the type
part changes."""
from __future__ import annotations

import dataclasses
import re
import statistics

from .entity_types import EntityType
from .model import Page
from .parsers import Parsed

TITLE = 1.8  # a title line is set at least this many median line heights tall
_GLOSSARY = re.compile(r"rules\s*glossary", re.I)
_END = re.compile(r"\b(?:index|appendix)\b", re.I)
_TAG = re.compile(r"\[\s*condition\s*\]\s*$", re.I)
# the glossary's front matter, printed before its entries: how to read it, and the one-line lead-in to the entries
# ("Here are definitions of various rules.", which the app declines as lead-in lore). Neither is a rule.
_FRONT = re.compile(r"^(?:glossary\s+conventions|rules\s+definitions)$", re.I)


def _titles(page: Page) -> str:
    if not page.lines:
        return ""
    med = statistics.median(l.height for l in page.lines)
    return " ".join(l.text.strip() for l in page.lines if l.height >= TITLE * med)


def glossary_pages(pages: dict[int, Page]) -> set[int]:
    """The page numbers of the Rules Glossary, from its title page up to the next index or appendix title."""
    out: set[int] = set()
    inside = False
    for n in sorted(pages):
        titles = _titles(pages[n])
        if not inside and _GLOSSARY.search(titles):
            inside = True
        elif inside and _END.search(titles):
            break
        if inside:
            out.add(n)
    return out


def retype_glossary(parsed: list[Parsed], pages: dict[int, Page]) -> list[Parsed]:
    """Each Lore entry that starts in the Rules Glossary as a Rule, or a Condition when tagged "[Condition]"."""
    span = glossary_pages(pages)
    if not span:
        return parsed
    out = []
    for p in parsed:
        if p.type == EntityType.LORE and p.lines and p.lines[0].page in span and not _FRONT.match(p.name.strip()):
            t = EntityType.CONDITION if _TAG.search(p.name) else EntityType.RULE
            p = dataclasses.replace(p, type=t, fields={"entries": p.fields.get("entries", [])}, category_raw="")
        out.append(p)
    return out
