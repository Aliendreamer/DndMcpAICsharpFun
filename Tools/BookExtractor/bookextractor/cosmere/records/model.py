"""Records, their kinds, checks and questions, and the printed words the rules know."""
from __future__ import annotations

import re
from dataclasses import dataclass, field
from enum import StrEnum


class Kind(StrEnum):
    TALENT = "talent"
    PATH = "path"
    SPECIALTY = "specialty"
    ORDER = "order"
    SURGE = "surge"
    ANCESTRY = "ancestry"
    SINGER_FORM = "singer-form"
    CULTURE = "culture"
    ATTRIBUTE = "attribute"
    SKILL = "skill"
    EXPERTISE = "expertise"
    LEVEL_TABLE = "level-table"
    WEAPON = "weapon"
    ARMOR = "armor"
    EQUIPMENT = "equipment"
    VEHICLE = "vehicle"
    LODGING = "lodging"
    FABRIAL = "fabrial"
    TRAIT = "trait"
    STARTING_KIT = "starting-kit"
    REWARD = "reward"
    STAT_BLOCK = "stat-block"
    HERO = "hero"
    SUMMARY = "summary"
    CONDITION = "condition"
    ACTION = "action"
    DAMAGE_TYPE = "damage-type"
    INJURY = "injury"
    TERM = "term"
    CHART_ENTRY = "chart-entry"
    TABLE = "table"
    RULE = "rule"


class Check(StrEnum):
    SECOND_PRINT = "second-print"
    NAME = "name"
    GLOSSARY = "glossary"
    STAT_BLOCK = "stat-block"
    COMPLETE = "complete"


class LeftOut(StrEnum):
    CONTENTS = "contents"
    CREDITS = "credits"
    ADVERTISING = "advertising"
    CHARACTER_SHEET = "character-sheet"
    LEGEND = "legend"  # the key to the action symbols under a tree
    LABEL = "label"  # a word of a diagram or a column's title, beside the words of a record
    CHART = "chart"  # a page of names and drawings, without a sentence
    ARTICLE = "article"  # a magazine's page that is no game page


class Chapter(StrEnum):
    """Headings of a chapter, in lower case, that say what a part of the book is."""
    CONTENTS = "contents"
    TABLE_OF_CONTENTS = "table of contents"
    ACKNOWLEDGMENTS = "acknowledgments"
    CREDITS = "credits"  # a part of the printed contents
    CHARACTER_SHEET = "character sheet"
    SURGES = "surges"
    CHAPTER = "chapter "  # what a numbered chapter's heading starts with


class Label(StrEnum):
    PREREQUISITE = "Prerequisite:"
    ACTIVATION = "Activation:"


class Dropped(StrEnum):
    """Why words of a record's block stand nowhere in the record; any other such block is unclaimed."""
    PRINTED_LABEL = "printed label"  # says what the value after it is, as the field's name does
    PARSED_PREREQUISITE = "prerequisite read into fields"
    NUMBER_IN_FIELD = "sentence read into a number"
    TABLE_HEADER = "header of a stat block's table"
    ROW_NAME = "row's name opening its description"
    ACTION_SYMBOL = "action symbol beside a glossary term"
    CHART_SYMBOL = "lone letter of the symbol's type in a chart's tile"
    CHART_BANNER = "title of a chart or of a part of it without tiles"
    INDEX_LETTER = "letter over a part of an index"
    PRINTED_AGAIN = "value a sheet's other page prints too"


ASIDES = ("caption", "quote")  # styles of what stands beside a record
END_MARKS = (".", ":", "!", "?", "”", ")", "]", "…")  # what ends a line that is no label
ATTRIBUTES = ("Strength", "Speed", "Intellect", "Willpower", "Awareness", "Presence")
SYMBOL = r"\[(1 action|2 actions|3 actions|free action|reaction|special|always active)\]"
UNREADABLE = "[?]"
EMPTY_CELL = "—"


@dataclass
class Question:
    check: Check
    page: int
    detail: str


@dataclass
class Record:
    kind: Kind
    name: str
    place: list[str]
    owned: list[dict]  # the blocks that belong to this record and to no other
    shown: list[dict] = field(default_factory=list)  # blocks of others it also stands on, such as a shared table
    fields: dict = field(default_factory=dict)
    text: str = ""
    questions: list[Question] = field(default_factory=list)
    id: str = ""
    page: int = 0
    starred: bool = False  # its row's name carries a footnote's star
    dropped: list[tuple[Dropped, str]] = field(default_factory=list)  # words a rule leaves out; not written

    def drop(self, why: Dropped, said: str) -> None:
        self.dropped.append((why, said))

    def __post_init__(self) -> None:
        first = (self.owned or self.shown)[0]
        self.page = self.page or first["page"]

    def ask(self, check: Check, detail: str, page: int | None = None) -> None:
        self.questions.append(Question(check, page or self.page, detail))


def plain(text: str) -> str:
    """A name as it is compared: no case, apostrophes, footnote stars or doubled spaces."""
    return " ".join(re.sub(r"[’'*]", "", text).split()).casefold()


def unstarred(value: str) -> str:
    """A printed value without the footnote's star after it; a star alone is the value."""
    return value.rstrip("* ") or value


ERA_MARK = re.compile(r"E ?RA ([12])", re.I)  # the Mistborn books' badge, as the pages give its words
_MARKED = re.compile(r"^(.*?[^\s])((?:\s+E ?RA [12])+)$", re.I)
_OF_AN_ERA = ("of", "in", "during", "for", "or", "and", "to")  # before "Era 1" these make it part of the words


def unmarked(text: str) -> tuple[str, int | None]:
    """A name or a cell without the era marks after it, and the era when there is one mark; an entry marked with
    both is of no one era. Words about an era keep it."""
    found = _MARKED.match(text)
    if not found or ERA_MARK.search(found[1]) or found[1].split()[-1].casefold() in _OF_AN_ERA:
        return text, None
    eras = ERA_MARK.findall(found[2])
    return found[1], int(eras[0]) if len(eras) == 1 else None


def slug(text: str) -> str:
    return re.sub(r"[^a-z0-9]+", "-", re.sub(r"[’']", "", text.lower())).strip("-")


def camel(label: str) -> str:
    """A printed column or label as the name of a field."""
    first, *rest = re.findall(r"[a-z0-9]+", label.lower()) or [""]
    return first + "".join(word.capitalize() for word in rest)


def is_title(block: dict) -> bool:
    return block["style"] in ("chapter", "section", "subsection", "title", "entry-title", "minor-title")


def words(block: dict) -> str:
    """A block as a record's text holds it: a table with its title and rows."""
    table = block.get("table")
    return "\n".join(t for t in (table["title"], block["text"]) if t) if table else block["text"]


def text_of(blocks: list[dict], name: str = "") -> str:
    """The blocks' words, without the title that is the record's own name."""
    return "\n".join(words(b) for b in blocks if not (is_title(b) and plain(b["text"]) == plain(name)))
