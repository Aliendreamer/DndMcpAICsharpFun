"""The boxes of the talent trees: the book's second print of a talent."""
from __future__ import annotations

from difflib import SequenceMatcher

from .book import Book
from .model import Check, Kind, Record, plain
from .sections import Section
from .talents import _SKILL, BOX, base_name, is_box, is_chapter, is_surge_ability

_NEAR = 0.9  # how alike two spellings of one name are
_REACH = 80  # characters after "Prerequisite:" in which a box names the skills it asks for
_ASKS = "Prerequisite:"


def claim(section: Section, book: Book) -> list[Record]:
    """Each box goes to its talent; one without a talent stays where it is."""
    for box in [b for b in book.free(section.blocks) if is_box(b)]:
        name = box["text"][BOX.match(box["text"]).end():].split("\n")[0]
        talent, spelled = _talent_of(book, box, name)
        if talent:
            book.give(talent, [box])
            _compare(talent, box, name if spelled else None)
    return []


def _talent_of(book: Book, box: dict, name: str) -> tuple[Record | None, bool]:
    """The talent a box stands for, and whether the tree spells its name otherwise."""
    talents = book.of(Kind.TALENT)
    owners = [o for o in (_tree_of(box), _column_of(book, box)) if o]
    name = base_name(name)
    named = [t for t in talents if plain(base_name(t.name)) == plain(name)]
    for owner in owners:
        here = [t for t in named if t.place and plain(t.place[0]) == owner]
        if len(here) == 1:
            return here[0], False
    if len(named) == 1:
        return named[0], False
    if not named:
        near = [t for t in talents if t.place and plain(t.place[0]) in owners
                and SequenceMatcher(None, plain(base_name(t.name)), plain(name)).ratio() >= _NEAR]
        if len(near) == 1:
            return near[0], True
    return None, False


def _tree_of(box: dict) -> str:
    """Whose tree the box is in, by the headings over it."""
    headings = box["headings"]
    if not headings:
        return ""
    return plain(headings[1] if len(headings) > 1 and is_chapter(headings[0]) else headings[0])


def _column_of(book: Book, box: dict) -> str:
    """An order's tree has a column for each surge, under the surge's name."""
    surges = {plain(t.place[-1]) for t in book.of(Kind.TALENT) if is_surge_ability(t)}
    middle = (box["box"][0] + box["box"][2]) / 2
    titles = [b for b in book.blocks
              if b["page"] == box["page"] and _first_line(b) in surges and not is_box(b)]
    if not titles:
        return ""
    return _first_line(min(titles, key=lambda b: abs((b["box"][0] + b["box"][2]) / 2 - middle)))


def _first_line(block: dict) -> str:
    """A column's title can stand in one block with the key to the symbols."""
    return plain(block["text"].split("\n")[0])


def _compare(talent: Record, box: dict, spelled: str | None) -> None:
    page = box["page"]
    if spelled:
        talent.ask(Check.SECOND_PRINT, f"the tree prints the name as {spelled}", page)
    symbol = BOX.match(box["text"])[1]
    if symbol != talent.fields.get("activation"):
        talent.ask(Check.SECOND_PRINT, f"the tree prints [{symbol}]", page)
    _, asks, rest = box["text"].partition(_ASKS)
    printed = {(m[1], int(m[2])) for m in _SKILL.finditer(rest[:_REACH] if asks else "") if m[1] != "Level"}
    wanted = {(s["skill"], s["rank"]) for s in talent.fields["prerequisites"]["skills"]}
    if printed != wanted:
        talent.ask(Check.SECOND_PRINT, f"the tree asks for {_skills(printed)}, the talent for {_skills(wanted)}", page)


def _skills(skills: set) -> str:
    return " and ".join(f"{name} {rank}+" for name, rank in sorted(skills)) or "no skill"


def check(book: Book) -> None:
    """A talent of a tree without a box, and a box without a talent."""
    talents = book.of(Kind.TALENT)
    boxed = {plain(t.place[0]) for t in talents if t.place and any(map(is_box, t.owned))}
    for talent in talents:
        if talent.place and plain(talent.place[0]) in boxed and not is_surge_ability(talent) \
                and not any(map(is_box, talent.owned)):
            talent.ask(Check.SECOND_PRINT, "no tree has a box for this talent")
    for record in book.records:
        if record.kind != Kind.TALENT:
            for box in filter(is_box, record.owned):
                name = box["text"][BOX.match(box["text"]).end():].split("\n")[0]
                record.ask(Check.SECOND_PRINT, f"a tree's box has no talent: {name}", box["page"])
