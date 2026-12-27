"""The glossary's terms, each checked against the pages it names."""
from __future__ import annotations

import re
from collections import Counter
from enum import StrEnum

from .book import Book
from .model import Check, Dropped, Kind, Record, is_title, plain, slug, words
from .sections import Section


class Heading(StrEnum):
    GLOSSARY = "glossary"  # in the chapter's name
    APPENDIX = "appendix"  # how the chapter of a world guide's index starts
    INDEX = "index"


# a term may hold a symbol in brackets, and one is a number
_TERM = r"(?:natural 20 and natural 1|[^:.\d(\[]{1,60}(?:\[[^\]]*\] *)?(?:\([^)]*\))?[^:.\d]{0,20}):"
# where one entry ends and the next begins, when two stand in one block
_NEXT = re.compile(rf"\x00\s*|(?<=\d)(?<!\[\d)\s+(?={_TERM} )")  # not the number in "[1 action]"
_SEE_END = re.compile(rf"(\bSee [^.:]+\.)\s+(?={_TERM} )")
_NUMBER = r"\d{1,4}(?:[–-]\d{1,4})?"  # a page or a range; a longer number is a misreading
_PAGES = re.compile(rf"(?:^|\s)({_NUMBER}(?:, *{_NUMBER})*)$")
_NO_PAGE = re.compile(r"\d{5,}\S*$")
_BARE_SEE = re.compile(r"(.+?) (See [^.:]+\.)$")  # an index's entry that only points elsewhere, without a colon
_SEE = re.compile(r"\bSee(?: also)? ([^.]+)\.?$")
_DONE = re.compile(r"[\d.]$")
_ENTRY = re.compile(rf"[^(:\d][^:]*: +{_NUMBER}(?:, *{_NUMBER})*[.,]?")  # an index's line that is one whole entry
_INDENT = (7, 25)  # how far right of an entry an index's line under it stands
_SMALL = ("a", "an", "of", "the", "and", "or", "with", "as", "to", "out")


def term(section: Section, book: Book) -> list[Record]:
    chapter = section.path[0].casefold()
    # an appendix's index stands under its letters; what opens the index is no entry
    index = chapter.startswith(Heading.APPENDIX) and Heading.INDEX in chapter
    if index and len(section.path) < 2 or not index and Heading.GLOSSARY not in chapter:
        return []
    made: list[Record] = []
    taken: set[str] = set()  # two entries in one block: the first owns it
    above: tuple[str, dict] | None = None  # an index's last entry that is not indented
    letters = [b for b in book.within(section) if is_title(b)] if index else []
    for text, blocks in _entries([b for b in book.within(section) if not is_title(b)]):
        head, colon, rest = text.partition(": ")
        if not colon and index and (bare := _BARE_SEE.match(text)):
            head, colon, rest = bare[1], ":", bare[2]
        if not colon:
            continue
        note = re.search(r"\(([^()]*(?:\([^)]*\))?[^()]*)\)\s*$", head)
        name = re.sub(r"\s*\[[^\]]*\]", "", head[:note.start()] if note else head).strip()
        fields: dict = {}
        if note:
            fields["note"] = note[1]
        rest = _take_pages(rest, fields, index)
        see = _SEE.search(rest)
        if see:
            fields["see"] = see[1]
            rest = rest[:see.start()].strip()
            if index and "pages" not in fields:  # the pages stand before what it points to
                rest = _take_pages(rest, fields, index)
        owned = [b for b in blocks if b["id"] not in taken]
        taken.update(b["id"] for b in owned)
        place = []
        if index:
            if above and _indented(blocks[0], above[1]):
                place = [section.path[0], _over(above[0], name)]
            else:
                above, place = (name, blocks[0]), [section.path[0]]
        made.append(Record(Kind.TERM, name, place, owned, shown=[b for b in blocks if b not in owned],
                           fields=fields, text=rest))
        for symbol in re.findall(r"\[[^\]]*\]", head):
            made[-1].drop(Dropped.ACTION_SYMBOL, symbol)
        if see:
            made[-1].drop(Dropped.PRINTED_LABEL, see[0].removesuffix(".").removesuffix(see[1]))
        if _NO_PAGE.search(rest):
            made[-1].ask(Check.GLOSSARY, "the term's page number can't be read")
    shared = Counter(slug(r.name) for r in made)
    for record in made:  # one word for a weapon's trait and an armour's: the note tells them apart
        if shared[slug(record.name)] > 1 and "note" in record.fields:
            record.place = [*record.place, record.fields["note"]]
    if letters and made:  # the first entry holds the letter's title, which is no record
        made[0].owned += letters
        for block in letters:
            made[0].drop(Dropped.INDEX_LETTER, block["text"])
    return made


def _take_pages(rest: str, fields: dict, index: bool) -> str:
    """The pages an entry ends with go into its fields. An index may close them with a mark; a glossary's sentence
    that ends in a number names no page."""
    said = rest.rstrip(".,") if index and not _SEE.search(rest) else rest  # "See Era 1." names no page
    pages = _PAGES.search(said)
    if not pages:
        return rest
    fields["pages"] = [p.strip() for p in pages[1].split(",")]
    return said[:pages.start()].strip()


def _indented(block: dict, above: dict) -> bool:
    return block["page"] == above["page"] and _INDENT[0] < block["box"][0] - above["box"][0] < _INDENT[1]


def _over(above: str, name: str) -> str:
    """What an indented line stands under. Where it ends as the entry above does, that entry is a title with its first
    such line run into it, so as many words are taken off its end."""
    head, own = above.split(), name.split()
    return " ".join(head[:-len(own)]) if len(head) > len(own) and head[-1] == own[-1] else above


def _entries(blocks: list[dict]) -> list[tuple[str, list[dict]]]:
    """The text of each entry and the blocks it stands in: an entry may run on, and a block may hold two."""
    joined: list[tuple[str, list[dict]]] = []
    for block in blocks:
        text = " ".join(words(block).split())
        over = joined and ":" in joined[-1][0] and (
            _DONE.search(joined[-1][0]) or joined[-1][0].endswith(",") and _ENTRY.fullmatch(text))
        if joined and not over:
            joined[-1] = (f"{joined[-1][0]} {text}", [*joined[-1][1], block])
        else:
            joined.append((text, [block]))
    return [(part.strip(), found) for text, found in joined
            for part in _NEXT.split(_SEE_END.sub("\\1\x00", text)) if part and part.strip()]


def check(book: Book) -> None:
    """A term that names pages stands on one of them."""
    offset = book.reading["pageOffset"]
    if offset is None:
        return
    length = book.reading["report"]["pages"]
    pages: dict[int, str] = {}
    for block in book.reading["blocks"]:
        pages[block["page"]] = f"{pages.get(block['page'], '')} {plain(words(block))}"
    for record in book.of(Kind.TERM):
        printed = record.fields.get("pages")
        if not printed:
            continue
        spanned = []
        for entry in printed:
            first, *last = (int(n) for n in re.findall(r"\d+", entry))
            low, high = first + offset, (last[0] if last else first) + offset
            if not 1 <= low <= high <= length:
                record.ask(Check.GLOSSARY, f"the pages {entry} are not pages of the book")
                break
            # by the pages there are, so a misread range costs no more than the book's length
            spanned += [p for p in pages if low <= p <= high]
        else:
            if _stands(record.name, " ".join(pages[p] for p in spanned)):
                continue
            record.ask(Check.GLOSSARY, f"the term is on none of its pages ({', '.join(printed)})")


def _stands(name: str, said: str) -> bool:
    """Every word of a term, plural or singular: an index writes "talent, key" for "key talents"."""
    return all(any(form in said for form in _forms(word))
               for word in re.findall(r"[\w-]+", plain(name)) if word not in _SMALL)


def _forms(word: str) -> set[str]:
    made = {word, word.removesuffix("s")}
    if word.endswith("y"):
        made.add(word[:-1] + "ie")
    if word.endswith("ing") and len(word) > 5:  # "crafting items" on a page about crafted ones
        made.add(word[:-3])
    return made
