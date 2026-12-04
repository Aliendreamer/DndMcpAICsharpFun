"""The 2024 PHB's Rules Glossary (appendix C): its entries are rules and conditions, not lore.

The glossary is printed under a title-size "RULES GLOSSARY" (two title lines on its first page), not under a
"Chapter N:" or "Appendix C:" title, so the rules reader never sees a rules chapter there and the section reader reads
every entry as Lore, with a junk category taken from the heading before it ("Exhaustion [condition]. Enemy lore.").
The span is found by the printed title, never by page number: from the page that carries it up to the next page with a
title-size "Index" or "Appendix". Inside it a Lore entry becomes a Condition when its heading carries the printed
"[Condition]" tag, else a Rule; the glossary's front matter ("Glossary Conventions", "Rules Definitions") stays Lore.
The name stays as printed (with its tag), so the id keeps its slug and only the type part changes.

The 2024 PHB's chapter titles are printed alone and title-size ("PLAYING THE" / "GAME", "EQuipmenT", "SPELLS"), not
as "Chapter N: Title", so the rules reader reads none of its chapters as rules. A chapter runs from the page printing
its title to the next page printing any of the book's chapter titles (`_CHAPTERS`; a table title set as large, "Martial
Melee Weapons", is none). In "Playing the Game" (dice, D20 tests, actions, exploration, travel, combat) and "Spells"
(casting time, components, slots; up to its "Spell Descriptions") the Lore entries become Rules; in "Equipment" a priced entry ("Caltrops (1 GP)") is
an Item, as the 2014 PHB's gear is, and the rest (properties, masteries, armor training, attunement, crafting) Rules."""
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
# the 2024 PHB's chapter and appendix titles, in letters only
_CHAPTERS = ("playingthegame", "creatingacharacter", "characterclasses", "characterorigins", "feats", "equipment",
             "spells", "themultiverse", "creaturestatblocks", "rulesglossary")
_ITEM_CHAPTERS = ("equipment",)
# a priced gear entry: "Caltrops (1 GP)", "Net (I Gp)" (the scan reads 1 as I), "Holy Symbol (Varies)"
_PRICED = re.compile(r"\((?:[\dIl,]+\s*(?:cp|sp|gp|ep|pp)|varies)\)\s*$", re.I)
# "Some entries have a tag in brackets after the entry's name, as in 'Attack [Action].'" (the glossary's conventions):
# a line that is a name and one of the five printed tags opens an entry, even where the section reader did not read it
# as a heading ("Invisible [Condition]" at the top of a column ran on into "Initiative")
_TAGGED_HEADING = re.compile(r"^(?P<name>[A-Za-z][A-Za-z' -]{0,40}?)\s*\[\s*(?P<tag>action|area of effect|attitude|condition|hazard)"
                             r"\s*\]$", re.I)
# the glossary's front matter, printed before its entries: how to read it, and the one-line lead-in to the entries
# ("Here are definitions of various rules.", which the app declines as lead-in lore). Neither is a rule.
_FRONT = re.compile(r"^(?:glossary\s+conventions|rules\s+definitions)$", re.I)


def _title_lines(page: Page) -> list[str]:
    if not page.lines:
        return []
    med = statistics.median(l.height for l in page.lines)
    return [l.text.strip() for l in page.lines if l.height >= TITLE * med]


def _titles(page: Page) -> str:
    return " ".join(_title_lines(page))


def _letters(text: str) -> str:
    return re.sub(r"[^a-z]", "", text.lower())


def chapter_pages(pages: dict[int, Page], chapter: str) -> set[int]:
    """The page numbers of the chapter titled `chapter` (letters only), from its title page up to the next page
    printing any chapter title."""
    out: set[int] = set()
    inside = False
    for n in sorted(pages):
        titles = _letters(_titles(pages[n]))
        if not inside and chapter in titles:
            inside = True
        elif inside and any(c in titles for c in _CHAPTERS):
            break
        if inside:
            out.add(n)
    return out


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


def _split_tagged(p: Parsed) -> list[Parsed]:
    """The entry, cut before each later line that is a tagged entry heading; each cut is an entry of its own."""
    cuts = [k for k, l in enumerate(p.lines) if k > 0 and _TAGGED_HEADING.match(l.text.strip())]
    if not cuts:
        return [p]
    out: list[Parsed] = []
    entries = list(p.fields.get("entries", []))
    text = p.text
    for k in reversed(cuts):
        head = p.lines[k].text.strip()
        at = text.rfind(head)
        if at <= 0 or not text[at - 1].isspace():
            continue  # the heading is not in the text as a line of its own: leave the entry whole
        m = _TAGGED_HEADING.match(head)
        name = f"{m.group('name').strip().title()} [{m.group('tag').lower()}]"
        body, text = text[at + len(head):].strip(), text[:at].rstrip()  # (lines are joined by a space or a break)
        mine, rest = _split_entries(entries, head)
        entries = rest
        out.insert(0, dataclasses.replace(p, name=name, text=f"{name}\n{body}", lines=p.lines[k:],
                                          fields={"entries": mine or ([body] if body else [])}, checks=[]))
        p = dataclasses.replace(p, lines=p.lines[:k])
    return [dataclasses.replace(p, text=text, fields={**p.fields, "entries": entries}), *out]


def _split_entries(entries: list, head: str) -> tuple[list, list]:
    """The entries from the one holding the heading on (heading taken out), and those before it."""
    for i in range(len(entries) - 1, -1, -1):
        e = entries[i]
        if isinstance(e, str) and head in e:
            before, after = e.split(head, 1)
            mine = [x for x in [after.strip()] if x] + entries[i + 1:]
            rest = entries[:i] + [x for x in [before.strip()] if x]
            return mine, rest
    return [], entries


def retype_glossary(parsed: list[Parsed], pages: dict[int, Page]) -> list[Parsed]:
    """Each Lore entry that starts in the Rules Glossary as a Rule, or a Condition when tagged "[Condition]"; an
    entry that ran on past a tagged entry heading is cut there first."""
    span = glossary_pages(pages)
    rules = chapter_pages(pages, "playingthegame")
    spells = chapter_pages(pages, "spells")
    # the Spells chapter's rules end where its spell descriptions begin (the "Spell Descriptions" heading): the Lore
    # after it is spell and stat-block fragments ("Aberrant Spirit"), not rules
    descriptions = min((q.lines[0].page for q in parsed if q.lines and q.lines[0].page in spells
                        and _letters(q.name) == "spelldescriptions"), default=None)
    rules |= {n for n in spells if descriptions is None or n < descriptions}
    gear = set().union(*(chapter_pages(pages, c) for c in _ITEM_CHAPTERS))
    if not span and not rules and not gear:
        return parsed
    out = []
    for q in parsed:
        if q.type == EntityType.LORE and q.lines and q.lines[0].page in rules | gear:
            t = EntityType.ITEM if q.lines[0].page in gear and _PRICED.search(q.name) else EntityType.RULE
            out.append(dataclasses.replace(q, type=t, fields={"entries": q.fields.get("entries", [])}, category_raw=""))
            continue
        inside = q.type == EntityType.LORE and q.lines and q.lines[0].page in span
        for p in (_split_tagged(q) if inside else [q]):
            if p.type == EntityType.LORE and p.lines and p.lines[0].page in span and not _FRONT.match(p.name.strip()):
                t = EntityType.CONDITION if _TAG.search(p.name) else EntityType.RULE
                p = dataclasses.replace(p, type=t, fields={"entries": p.fields.get("entries", [])}, category_raw="")
            out.append(p)
    return out
