"""Talents: an entry with an activation line."""
from __future__ import annotations

import re

from .book import Book
from .model import ASIDES, SYMBOL, UNREADABLE, Chapter, Check, Dropped, Kind, Label, Record, plain, text_of
from .sections import Section

BOX = re.compile(rf"^{SYMBOL}\s+")
_KEY = re.compile(r"\s*\([^)]*\bKey\)$", re.I)
_SKILL = re.compile(r"([A-Z][a-z]+(?: [A-Z][a-z]+)?) (\d+)\+")
_EITHER = re.compile(rf"{_SKILL.pattern}(?:\s+or\s+{_SKILL.pattern})+")  # one requirement with several ways
_ODD_RANK = re.compile(r"[A-Z][a-z]+(?: [A-Z][a-z]+)? \+\d+")  # a rank printed the wrong way round
_PLAIN = ("you ", "your ")  # a requirement in plain words names no talent of its own
_UNSIGNED = "Prerequisite:"  # what the second line of a box without a symbol opens with
_NONE = ("", "none", "—", "-")
_LEVEL = "Level"  # "Level 4+" is no skill
_SPEAK = "Speak "


def is_chapter(heading: str) -> bool:
    """A numbered chapter, or the part of the surges: no path's, order's or ancestry's own name."""
    return heading.casefold().startswith(Chapter.CHAPTER) or plain(heading) == Chapter.SURGES


def base_name(name: str) -> str:
    """A talent's name without "(… Key)", as prerequisites and trees print it."""
    return _KEY.sub("", name)


def is_surge_ability(record: Record) -> bool:
    return bool(record.place) and plain(record.name) == f"{plain(record.place[-1])} surge"


def parse_prerequisites(text: str) -> tuple[dict, str | None]:
    """The fields of a prerequisite line, and the parts of it that could not be read."""
    made: dict = {"skills": [], "talents": [], "other": []}
    unread = []
    for part in (p.strip() for p in text.strip().rstrip(".").split(";")):
        for piece in _pieces(part):
            skill = _SKILL.fullmatch(piece)
            if skill and skill[1] != _LEVEL:
                made["skills"].append(_rank(skill))
            elif _EITHER.fullmatch(piece):
                made["skills"].append({"anyOf": [_rank(one) for one in _SKILL.finditer(piece)]})
            elif piece.casefold().startswith(_PLAIN):
                made["other"].append(piece)
            elif re.search(r"\btalents?$", piece):
                made["talents"].append(_choices(piece))
            elif piece.casefold() not in _NONE:
                made["other"].append(piece)
                if re.search(r"\btalent\b", piece) or _ODD_RANK.fullmatch(piece) \
                        or (_SKILL.search(piece) and not piece.startswith(_LEVEL)):
                    unread.append(piece)
    return made, "; ".join(unread) or None


def _pieces(part: str) -> list[str]:
    """The requirements of a part between semicolons."""
    pieces = [p.strip() for p in part.split(",")]
    if all(_SKILL.fullmatch(p) or _EITHER.fullmatch(p) or p.startswith((_LEVEL, _SPEAK)) for p in pieces):
        return pieces
    ranks = []  # a comma also parts a skill from what follows it
    while len(pieces) > 1 and _SKILL.fullmatch(pieces[0]):
        ranks.append(pieces.pop(0))
    return ranks + [", ".join(pieces)]  # the other commas are inside one requirement


def _rank(skill: re.Match) -> dict:
    return {"skill": skill[1], "rank": int(skill[2])}


def _choices(piece: str) -> list[str]:
    names = re.split(r",\s*(?:or\s+)?|\s+or\s+", piece)
    cleaned = (re.sub(r"(\s+key)?(\s+talents?)?$", "", re.sub(r"^(either\s+)?(the\s+)?", "", n.strip())) for n in names)
    return [n for n in cleaned if n]


def _place(path: tuple[str, ...]) -> list[str]:
    """Whose talent it is: the path, order, surge or ancestry, and the specialty where there is one."""
    if len(path) < 2:
        return []
    owner, group = path[0], path[-2]
    chapter = is_chapter(owner)
    if plain(owner) == Chapter.SURGES and len(path) > 2:
        return [path[1].removesuffix(" Talents")]  # a tree's title can stand between the surge and its talents
    if group.endswith(" forms"):
        return [group.removesuffix(" forms")]
    if group.endswith(" Specialty"):
        return [owner, group.removesuffix(" Specialty")]
    if group.endswith((" Key Talent", " Bond Talents")):
        return [owner]
    if group.endswith(" Talents"):
        made = group.removesuffix(" Talents")
        return [made] if chapter or made == owner else [owner, made]
    return [group] if chapter else [owner]


def claim(section: Section, book: Book) -> list[Record]:
    blocks = [b for b in book.free(section.blocks) if not is_box(b)]
    activations = [b for b in blocks if b["kind"] == "text" and b["text"].startswith(Label.ACTIVATION)]
    if not activations:
        return []
    prerequisite = next((b for b in blocks if b["text"].startswith(Label.PREREQUISITE)), None)
    flavour = [b for b in blocks if b["style"] == "flavour"]
    printed = prerequisite["text"].removeprefix(Label.PREREQUISITE) if prerequisite else ""
    prerequisites, unread = parse_prerequisites(printed)
    said = activations[0]["text"].removeprefix(Label.ACTIVATION).strip()
    symbol = BOX.match(said)  # the first sentences can stand on the activation's own line
    activation = symbol[1] if symbol else said.strip("[]")
    place = _place(section.path)
    body = [b for b in blocks if b not in flavour and b is not prerequisite and b not in activations
            and b["style"] not in ASIDES]
    text = "\n".join(t for t in (said[symbol.end():] if symbol else "", text_of(body, section.name)) if t)
    record = Record(Kind.TALENT, section.name, place, blocks, text=text, fields={
        "tree": place[-1] if place else "", "activation": activation,
        "keyTalent": "yes" if _KEY.search(section.name) else "no",
        "flavour": "\n".join(b["text"] for b in flavour), "prerequisites": prerequisites})
    record.drop(Dropped.PRINTED_LABEL, Label.ACTIVATION)
    if prerequisite:
        record.drop(Dropped.PARSED_PREREQUISITE, prerequisite["text"])
    if unread:
        record.ask(Check.COMPLETE, f"the prerequisite is not understood: {unread}")
    if len(activations) > 1:
        record.ask(Check.COMPLETE, "the entry has more than one activation line")
    if not activation or UNREADABLE in activation:
        record.fields.pop("activation")
        record.ask(Check.COMPLETE, "the activation can't be read")
    if not record.text:
        record.ask(Check.COMPLETE, "the talent has no rules text")
    return [record]


def is_box(block: dict) -> bool:
    """A talent's box in a tree: it opens with the symbol of its activation, or its name stands over what it asks."""
    if block["kind"] != "sidebar":
        return False
    under = block["text"].split("\n")[1:3]
    if under and re.fullmatch(SYMBOL, under[0]):
        under = under[1:]  # the symbol on a line of its own, under the name
    if under and BOX.match(under[0]):
        return False  # a list of actions, as in a flowchart
    return bool(BOX.match(block["text"])) or bool(under) and under[0].startswith(_UNSIGNED)


def box_name(box: dict) -> str:
    symbol = BOX.match(box["text"])
    return box["text"][symbol.end() if symbol else 0:].split("\n")[0]


def box_symbol(box: dict) -> str | None:
    """The activation the box prints; some print none."""
    second = box["text"].split("\n")[1:2]
    found = BOX.match(box["text"]) or second and re.fullmatch(SYMBOL, second[0])
    return found[1] if found else None


def check_names(book: Book) -> None:
    """Every talent that another one asks for has a record."""
    talents = book.of(Kind.TALENT)
    known = {plain(base_name(t.name)) for t in talents}
    names = {plain(base_name(t.name)) for t in talents}
    for talent in talents:
        asked = talent.fields["prerequisites"]
        for other in [o for o in asked["other"] if plain(o) in names]:  # a talent printed without the word
            asked["other"].remove(other)
            asked["talents"].append([other])
        for name in (n for choice in talent.fields["prerequisites"]["talents"] for n in choice):
            if plain(name) not in known:
                talent.ask(Check.NAME, f"no record of the talent {name}")
