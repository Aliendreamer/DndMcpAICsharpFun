"""Shared section reader: the book's printed heading tree, for the world-type parsers (gods, rules, planes,
factions, locations, lore).

`read_sections(body, ctx)` returns one `Section` per printed heading, in reading order. A section is its heading
line and every text line under it up to its end, its sub-sections included.

- **Text.** Art credits and sidebars are out (`character_body`), as are running heads and feet, page numbers, art
  text and captions (`text_lines`). A chapter title is kept whatever its size.
- **Chapter titles** ("Chapter 2: Guilds of Ravnica", "Appendix A: Conditions", in any OCR casing, or a "CHAPTER 1"
  line over its title) are set at least 1.4 times the median line height (`chapter_titles`). They are no section
  of their own: each is the outermost parent of the sections under it, and every section ends at the next one.
- **Headings** are short title-case or all-caps lines set larger or wider than body text, after a finished
  sentence, a map's caption or set apart, over prose (or over a smaller heading that is over prose). A heading
  wrapped onto a second line ("Cantrips for Sorcerers," / "Warlocks, and Wizards"; "NATioNS OF" / "K HORVAIRE") is
  read as one. An ordinal is a numeral, its OCR letter-digits undone ("Beyond lst Level" -> "Beyond 1st Level").
- **Levels** are told apart per chapter, relative to each other and never by an absolute size, as
  `trap._section_end` does. A heading's size is its height times its average character width (OCR casing noise
  moves the one and the other in opposite directions). A heading's sub-headings are set clearly smaller than it
  (`_SUB_STEP`); with sub-headings, it stops at the first later heading nearer its own size than its widest
  sub-heading's so far (only headings clearly smaller than its own count as sub-headings there), without, at the
  next heading. Its level is one more than the number of headings enclosing it.
- **Ends.** A section ends at the next heading of equal or greater level (`end_reason` "heading") or at a chapter
  title ("chapter"). It is not `complete` when it runs to the end of the text read ("end of text"), when the
  heading it stops at is barely larger than its widest sub-heading or barely over the midpoint it had to reach (and
  clearly smaller than its own heading), so that the stop may be one more sub-heading ("close: ...", naming the
  sizes), or when it holds a heading that nearly
  ended it: not clearly smaller than its own, or barely under that midpoint ("holds ...", ruling W24: a sibling it
  ran on into).
- **Chapter gaps.** Printed chapter numbers run 1, 2, 3 (appendices A, B, C); a jump means a chapter title the OCR
  did not read, somewhere between the two titles read. Every section between them is not `complete` ("chapter gap:
  Chapter 5 title not found (...)") and its outermost parent is "Chapter ? (title not found)", never the chapter
  before the lost title. A tall "CHAPTER" with no number read (MTF chapter 6) is still a chapter title.
- **Stripped text.** `Section.stripped` holds the printed lines inside the section's span that are not its text
  (sidebars, running heads and feet, page numbers, captions, art text), so a check can see what was taken out.
- **The structural net** (`foreign_lines`, ruling W25): the lines of an entity's text the reader would classify as
  a title, a caption or display text that do not name the entity, for the God, Rule and world parsers'
  `text-complete` checks.

Read by the God, Rule and world parsers (Phase 2c).
"""
from __future__ import annotations

import re
import statistics
from dataclasses import dataclass, field

from ..model import Line
from . import ParseContext
from .charcommon import (_LARGE, DICE_HEADER, SENTENCE_END, caps_heading, char_width, character_body, heading_like,
                         median_height, name_case, set_apart, text_lines, title_case, vertical)

# "Chapter 2: Guilds of Ravnica", "CHAPTER 1:", "CHAPTER1", "APPENDIX A: CONDITIONS" (never "chapter 3." in a
# sentence: the word is capitalised and a bare number is not followed by a full stop or bracket)
_CHAPTER = re.compile(r"^(?P<word>C(?i:hapt[a-z]{2,3})|A(?i:ppendi[a-z]{1,2}))\s*"
                      r"(?P<n>[0-9lIi|O]{1,2}|[A-H])(?![A-Za-z])\s*(?P<p>[:;.)]?)\s*(?P<rest>.*)$")
_BARE_CHAPTER = re.compile(r"^C(?i:hapt[a-z]{2,3})$")  # "CHAPTER" whose number the OCR lost (MTF chapter 6)
_CHAPTER_HEIGHT = 1.4  # a chapter title is set at least this many median line heights tall
_OCR_DIGITS = str.maketrans({"l": "1", "I": "1", "i": "1", "|": "1", "O": "0"})
_MAP_CAPTION = re.compile(r"(?i)^map\s*\d+(?:\.\d+)?\s*:")  # "MAP 3.4: DEMENTLIEU", "MAP3.4: DEMeNTLiEU"
_ABILITY_ROW = re.compile(r"(?i)^str\s+dex\s+con\b")  # a stat block's ability header, not a heading
_ORDINAL = re.compile(r"(?<![A-Za-z])[0-9lIi|O]{1,2}(?:st|nd|rd|th)(?![A-Za-z])")  # "1st", the OCR's "lst", "20th"
_HEAD_SIZE = 1.25  # a heading's size (height x character width) is at least this many times body text's
_SUB_STEP = 0.12  # a sub-heading is set at least this much (relative) smaller than its section's heading
_OPEN_END = {"of", "the", "and", "a", "an", "to", "in", "on", "for", "with", "at", "by", "&"}
_OPEN_DROP = 0.35  # an unfinished heading line's second line may be set this much (relative) smaller or larger
_DISPLAY = 3.0  # a heading set this many times body text's size is a display title (a domain's, a chapter part's)
_DISPLAY_LINES = 4  # ... whose prose may start this many lines below it, after a block of short lines
_CLOSE = 0.06  # a stopping heading within this (relative) of the widest sub-heading leaves the end in doubt
_WORD = re.compile(r"[A-Za-z][A-Za-z'’-]*")  # a word of a heading or a name
_LETTERS3 = re.compile(r"[A-Za-z]{3}")  # a line of words, not OCR debris: three letters in a row
_FIRST_DIGIT = re.compile(r"^\S+\d")  # a first word holding a digit is a table's row, no heading
_CHAPTER_NUMBER = re.compile(r"^(Chapter|Appendix) ([^:\s]+)")  # a chapter title as read: its word, then its number
_CHAPTER_WORD = "Chapter"
_APPENDIX_WORD = "Appendix"
_FOOT_MARK = "|"  # a running foot ("CHAPTER 7 | TREASURE") holds it: no chapter title
_CHAPTER_STOPS = (".", ")")  # a bare chapter number closed by one is a sentence's ("chapter 3.")
_CHAPTER_REACH = 2  # a chapter's title lines sit within this many line heights below its "CHAPTER" line
_CHAPTER_SIZE_TOL = 0.1  # ... a wrapped title line is set within this share of the first one's height
_CHAPTER_GROW = 0.6  # ... and starts within this many of its heights below the lines already taken
_HEADLINE_ENDS = ("?", "!")  # a display line closing in one is a newspaper headline, no heading
_HEADING_WORDS = 8  # a heading holds this many words at most
_HEADING_ENDS = (".", ",", ";", ":", "-")  # a heading does not end in one
_JOIN_DROP = 0.12  # a heading's wrapped second line is set within this share of the first one's height
_JOIN_PITCH = 1.8  # ... starts less than this many line heights below it
_JOIN_INDENT = 2  # ... and is indented by no more than this many line heights
_TRAILING_COMMA = re.compile(r"\s*,$")  # a heading's trailing comma, dropped from its title
_TABLE_LOOKBACK = 8  # a line is under a table's rows when, of this many lines above it, ...
_TABLE_ROWS = 2  # ... this many are numbered rows
_HEADER_WORDS = 3  # a table's column header holds this many words at most
_BODY_SIZE = 0.4  # body text's size when the book has no line long enough to measure it by
_PROSE_LONG = 30  # a line of this many characters is long enough to be prose
_END_HEADING = "heading"  # the reasons a section ends
_END_CHAPTER = "chapter"
_END_TEXT = "end of text"
_END_CLOSE = "close"  # ... in doubt: the stopping heading is barely larger than its widest sub-heading
_END_HOLDS = "holds"  # ... in doubt: the section holds a heading not clearly smaller than its own
_END_GAP = "chapter gap"  # ... in doubt: a chapter title the OCR lost lies in the group
_ART_GAP = 3  # an art caption follows a gap of this many line heights ...
_ART_SHORT = 45  # ... and is shorter than this many characters
_RESCUE_ABOVE = -0.3  # a run's lower-case continuation sits within these many line heights below it (and above) ...
_RESCUE_BELOW = 1.2
_RESCUE_INDENT = 0.3  # ... and no more than this many line heights in from the run's left edge
_DROP_CAP_ENDS = (".", "!", "?", "\"", "”")  # a run closing in one has finished its sentence
_COLUMN_EDGE = 0.5  # a table's cells sit at a column title's left edge within this many line heights ...
_COLUMN_REACH = 4  # ... and within this many line heights below it
_COLUMN_CELLS = 2  # ... at least this many lines
_QUOTE_MIN_LINES = 4  # a text of fewer lines than its heading and this many holds no pull-quote
_QUOTE_LOWER = re.compile(r"[a-z]{2}")  # a quote's line holds lower-case letters
_DIGIT = re.compile(r"\d")
_ALPHA = re.compile(r"[A-Za-z]")
_TITLE_ENDS = (".", ";")  # a title does not end in one
_FOOTNOTE_MARK = "*"  # a footnote's marker ("Death, Grave,* Knowledge")
_LEADIN_STOP = ". "  # a full stop inside a line: a bold lead-in's, no title
_ACRONYM_CELL = re.compile(r"[A-Z]{2}")  # a table's abbreviation cell of two capitals ("LN", "CE")
_STRAY_WORDS = {"or", "as", "is", "it", "no"}  # ... unless it is one of these words in capitals
_TITLE_JOINERS = ("her", "his", "its", "their", "or")  # lower-case words a title may hold besides the small ones
_TITLE_WORD_MIN = 3  # a title holds a word of this many letters at least
_NAME_MIN = 3  # a name of more than this many letters names a line holding it
_NAME_WORD_MIN = 3  # a name's words of this many letters or more name the entity
_RULE_LABEL = re.compile(r"(?i)\b(?:rules?|variants?)\s*:")  # a rule's label inside a name: the Rule parser's
_PERIOD_IN_WORD = re.compile(r"[A-Za-z]\.[a-z]")  # a period inside a word: art text, no heading
_ALPHA3 = re.compile(r"[a-z]{3,}")  # a lower-case word of three letters or more
_ALPHA4 = re.compile(r"[a-z]{4,}")
_ALPHA5 = re.compile(r"[A-Za-z]{5,}")
_NON_LETTER = re.compile(r"[^A-Za-z]")
_SQUASH = re.compile(r"[^a-z0-9]")
_NON_LOWER = re.compile(r"[^a-z]")
_UNFINISHED_END = re.compile(r"[.!?:;)\]\"'”’]$")  # a sentence closes with one
_FRAGMENT_END = re.compile(r"[.!?:;,]$")  # a title fragment does not end in one
_WRAP_HEIGHT = 0.85  # a line under a heading is a wrapped heading line when set this tall relative to it
_WRAP_WORDS = 3  # ... of this many words at most
_LABEL_WORDS = 3  # an all-capitals label over a table holds this many words at most ...
_CAPS_LABEL_LETTERS = 6  # ... and this many letters at least
_QUALIFIED_WORDS = 8  # a heading like the entity's own name with another qualifier holds this many words at most
_CLAIMED_MIN = 4  # a claimed name of this many characters at least can be a lead-in of another entity
_LEADINS_MIN = 2  # a text holding this many other entities' lead-ins is another section's
_TAIL_MIN_BODY = 2  # a text ends on a heading-like line only with this many body lines
_HEADERISH_CAPS = 2  # a heading-like line holds this many capitalised words at least ...
_HEADERISH_WORDS = 10  # ... and this many words at most
_HEADERISH_PUNCT = re.compile(r"[\d,.;:!?]")  # ... none of these characters
_JOINER_MAX = 3  # ... and every word that is not capitalised is a joiner of this many letters at most
_ROW_NUMBER = re.compile(r"(?<![A-Za-z])[+-]?\d+")  # a number in a table's row
_ROW_NUMBERS = 2  # a line holding this many numbers is a table's row
_CASE_JUMP = re.compile(r"[a-z][A-Z]")  # a lower-case letter before a capital: OCR mixed case
_CAPITAL = re.compile(r"[A-Z]")
_SMALL_CAPS_JUMPS = 2  # a line in small caps (OCR mixed case) holds this many case jumps at least
_TRAILING_CAPS = 6  # ... or, in capitals, this many capitals (a trailing heading)
_INTERIOR_CAPS = 5  # ... or this many (an interior heading)
_TRAILING_MIN_BODY = 3  # a text holds a trailing heading only with this many body lines
_INTERIOR_MIN_BODY = 4  # ... an interior heading only with this many
_INTERIOR_TALL = 1.15  # an interior heading is set this many times the text's median line height
_INTERIOR_WORDS = 6  # ... and holds this many words at most
_NET_MIN_BODY = 2  # a text of fewer body lines holds no foreign line
_NET_TITLE_MIN = 3  # display text holds this many characters at least
_NET_BEFORE = 4  # a title is the entity's own when its text names it within this many lines before


@dataclass
class Section:
    title: str
    level: int
    parents: list[str]  # the printed enclosing headings, outermost first (the chapter title first, when any)
    lines: list[Line]  # the heading line(s), then the text up to the section's end, sub-sections included
    page: int
    complete: bool
    end_reason: str
    size: float = field(default=0.0, repr=False)  # height x character width over the body's, for diagnostics
    # the printed lines inside the section's span that are not its text: sidebars, running heads and feet, page
    # numbers, captions, art text (art credits are not kept); a check can see what the stripping took out
    stripped: list[Line] = field(default_factory=list, repr=False)
    head_lines: int = 1  # how many leading lines of `lines` are the heading (a wrapped heading takes two)
    table_run: bool = False  # the heading is a table's title in a run of sibling tables, not a caption over one


def chapter_titles(B: list[Line]) -> list[tuple[list[int], str]]:
    """(the indices of its lines, its printed title) of each chapter title in the lines B, in reading order.

    The title is one line ("Chapter 2: Guilds of Ravnica", set at least 1.4 median line heights tall, or the
    OCR's "CHaPter 4: Personality And Background"), or a "CHAPTER 1" line, of any size, with the title set that
    tall in the lines just under it ("CHARACTER" / "CREATION"; ERLW's reading order puts part of it first). A
    running foot ("CHAPTER 7 | TREASURE", "APPENDIX A: MISCELLANEOUS CREATURES" at the page foot) is set small."""
    med = median_height(B)
    tall = _CHAPTER_HEIGHT * med
    out: list[tuple[list[int], str]] = []
    on_page: dict[int, list[int]] = {}
    for i, l in enumerate(B):
        on_page.setdefault(l.page, []).append(i)
    for i, l in enumerate(B):
        t = l.text.strip()
        m = _CHAPTER.match(t)
        bare = not m and bool(_BARE_CHAPTER.match(t))
        if not (m or bare) or _FOOT_MARK in t or vertical(l.box):
            continue
        if bare:
            rest, word, n, punct = "", _CHAPTER_WORD, "?", ""
        else:
            rest, punct = m.group("rest"), m.group("p")
            word = _CHAPTER_WORD if m.group("word")[0] == "C" else _APPENDIX_WORD
            n = m.group("n")
            n = n if word == _APPENDIX_WORD and n.isalpha() and n.isupper() and n != "I" else n.translate(_OCR_DIGITS)
        if rest:
            if l.height < tall or not (title_case(rest) or caps_heading(rest) or rest.isupper()):
                continue
            out.append(([i], f"{word} {n}: {name_case(rest)}"))
            continue
        if punct in _CHAPTER_STOPS:
            continue
        # the title in the tall lines printed with it: just below it, or beside it and read first (ERLW), wrapped
        # onto lines of its own size ("NATioNS OF" / "K HORVAIRE"), never the first heading under it
        page = [k for k in on_page[l.page] if k != i and B[k].height >= tall and not vertical(B[k].box)
                and _LETTERS3.search(B[k].text)]
        near = [k for k in page if l.box[1] - l.height <= B[k].box[1] <= l.box[3] + _CHAPTER_REACH * l.height]
        if near:
            h0 = max(B[k].height for k in near)
            grow = True
            while grow:
                bottom = max(B[k].box[3] for k in near)
                more = [k for k in page if k not in near and abs(B[k].height - h0) <= _CHAPTER_SIZE_TOL * h0
                        and B[k].box[1] >= min(B[j].box[1] for j in near)
                        and B[k].box[1] <= bottom + _CHAPTER_GROW * h0]
                near += more
                grow = bool(more)
        if not near and l.height < tall or bare and (not near or l.height < tall):
            continue
        words = " ".join(B[k].text.strip() for k in sorted(near, key=lambda k: (round(B[k].box[1] / l.height),
                                                                                 B[k].box[0])))
        out.append(([i] + near, f"{word} {n}: {name_case(words)}" if words else f"{word} {n}"))
    return out


def display_lines(B: list[Line], title_of: dict) -> list[Line]:
    """The lines set taller than body text's art-text cut (`charcommon._LARGE` times the median line height) that
    read as a section heading the reader never reads: heading words, no part of a chapter title, no headline's
    question or exclamation mark, straight over prose on their page set clearly smaller (ERLW "RACES", p18, 2.2x
    the median, over "Humanoids of all kinds ..."). The text stripper drops them as art text; the world rules doubt
    the top sections after one that are set clearly smaller than it (Task 7 round 1). Reading them as headings was
    measured and rejected: ERLW's newspaper headlines ("UNDER SIEGE", "VAMPIRE KING") read the same way."""
    med = median_height(B)
    out: list[Line] = []
    for i, l in enumerate(B):
        t = l.text.strip()
        # a drop cap ("A", set 6x) is no heading: a word of three letters at least
        if l.height <= _LARGE * med or id(l) in title_of or vertical(l.box) or not _heading_text(t) \
                or t.endswith(_HEADLINE_ENDS) or not _LETTERS3.search(t):
            continue
        nxt = B[i + 1] if i + 1 < len(B) else None
        if nxt is not None and nxt.page == l.page and id(nxt) not in title_of and prose(nxt.text) \
                and nxt.height < l.height / _HEAD_SIZE:
            out.append(l)
    return out


def _size(l: Line, med: float) -> float:
    return l.height / med * char_width(l, med)


def _heading_text(t: str, question: bool = False) -> bool:
    """A printed heading's words: short, capitalised, title-case or all caps; digits only after the first word
    ("Rank 1: Official"), never a table row ("3 Crime"). An ordinal ("Beyond 1st Level", the OCR's "Beyond lst
    Level") is a numeral, not a lower-case word."""
    t = t.strip()
    if not (0 < len(t.split()) <= _HEADING_WORDS and t[:1].isalpha() and t[:1].isupper()) or _ABILITY_ROW.match(t):
        return False
    if t.endswith(_HEADING_ENDS) or _FIRST_DIGIT.match(t):
        return False
    # a question heading ("How Do I Fit In?") only straight under a table's rows: elsewhere a "?" ends a sentence or a
    # sidebar's own title that belongs inside the text
    words = _ORDINAL.sub("", t)
    if question:
        words = words.removesuffix("?")
    return bool(words.split()) and (title_case(words) or caps_heading(words))


def _fix_ordinals(t: str) -> str:
    """An ordinal's OCR letter-digits undone ("Beyond lst Level" -> "Beyond 1st Level"), as a chapter number's."""
    return _ORDINAL.sub(lambda m: m.group(0)[:-2].translate(_OCR_DIGITS) + m.group(0)[-2:], t)


def prose(t: str) -> bool:
    """Prose, not a heading or a table row: three lower-case words at least."""
    return sum(w[:1].islower() for w in t.split()) >= 3


def _joined(L: list[Line], i: int) -> int:
    """How many lines the heading at L[i] takes: 2 when it wraps ("Cantrips for Sorcerers," / "Warlocks, and
    Wizards"; "The Lady of" / "Pain"), else 1."""
    if i + 1 >= len(L):
        return 1
    a, b = L[i], L[i + 1]
    # a first line ending in a function word or a comma is unfinished: its second line may be set smaller ("The
    # Raven Queen and" / "THE SHADAR-KAI", "Church of the" / "SILVER FLAME")
    open_end = a.text.rstrip().endswith(",") or a.text.split()[-1].lower() in _OPEN_END
    if b.page != a.page or abs(b.height - a.height) > (_OPEN_DROP if open_end else _JOIN_DROP) * a.height \
            or not 0 < b.box[1] - a.box[1] < _JOIN_PITCH * a.height:
        return 1
    if abs(b.box[0] - a.box[0]) > _JOIN_INDENT * a.height:
        return 1
    tb = b.text.strip()
    if open_end:
        return 2 if tb[:1].isupper() and not prose(tb) else 1
    return 1


_NUMBERED_ROW = re.compile(r"^\d{1,3}(?:\s*[-–]\s*\d{1,3})?\s+\S")


def _under_table(L: list[Line], i: int) -> bool:
    """The line at L[i] sits straight under a table's numbered rows (two of the eight lines above), so it is no row."""
    return sum(bool(_NUMBERED_ROW.match(l.text.strip())) for l in L[max(0, i - _TABLE_LOOKBACK):i]) >= _TABLE_ROWS


def table_header(L: list[Line], k: int) -> str:
    """The column header of the table L[k] opens, its die left out and squashed ("OOLP Encounter" -> "encounter"); ""
    when L[k] opens none: a header row led by a die, or, the die's own header lost to the OCR, a short column header
    ("Desired Offering") straight over the first numbered row."""
    t = L[k].text.strip()
    if DICE_HEADER.match(t):
        return squash_text(DICE_HEADER.sub("", t))
    if 0 < len(t.split()) <= _HEADER_WORDS and not prose(t) and not _table_row(t) and k + 1 < len(L) \
            and _NUMBERED_ROW.match(L[k + 1].text.strip()):
        return squash_text(t)
    return ""


_SIBLINGS = 3  # a run of this many headings over tables with one column header is a run of sibling tables


def _sibling_tables(L: list[Line], heads: list[tuple[int, int]],
                    pending: set[int]) -> tuple[list[tuple[int, int]], set[int]]:
    """A table's title is a heading of its own only among sibling tables: `_SIBLINGS` headings in a row (no other
    heading between) over tables with the same column header ("Encounter" under each of XGE's encounter tables; TCE's
    "Desired Offering"). A table inside a section's prose ("Grinner Ideals" in a background's text) is that
    section's: its title is dropped from the headings. Returns the headings kept and the first lines of those in a
    run."""
    keys = [table_header(L, i + n) if i + n < len(L) else "" for i, n in heads]
    kept: list[tuple[int, int]] = []
    runs: set[int] = set()
    k = 0
    while k < len(heads):
        end = k + 1
        while keys[k] and end < len(heads) and keys[end] == keys[k]:
            end += 1
        if end - k >= _SIBLINGS:
            runs.update(i for i, _ in heads[k:end])
            kept.extend(heads[k:end])
        else:
            kept.extend(h for h in heads[k:end] if h[0] not in pending)
        k = end
    return kept, runs


def _continuations(L: list[Line], heads: list[tuple[int, int]], pending: set[int]) -> list[tuple[int, int]]:
    """The headings without a table's repeated header: a die-led header line read as a heading (its page's top, or a
    table whose title the OCR lost) that repeats the column header of the nearest header before it, with no real
    heading between, continues that table (TCE "OOLP Effect" over the Haunted Effects rows on the next page). Its
    lines stay in the section the table is in, so no row is lost."""
    header_at = [i for i, l in enumerate(L) if DICE_HEADER.match(l.text.strip()) and table_header(L, i)]
    real = sorted(i for i, _ in heads if i not in pending)
    out: list[tuple[int, int]] = []
    for i, n in heads:
        before = [j for j in header_at if j < i]
        if i in header_at and before and table_header(L, before[-1]) == table_header(L, i) \
                and not any(before[-1] < r < i for r in real):
            continue
        out.append((i, n))
    return out


def _head_at(L: list[Line], i: int, med: float, body_size: float, titles: dict, tables: bool = True) -> int:
    """How many lines the heading starting at L[i] takes; 0 when L[i] opens no heading."""
    a = L[i]
    if vertical(a.box):
        return 0
    n = _joined(L, i)
    text = " ".join(L[k].text.strip() for k in range(i, i + n))
    text = _TRAILING_COMMA.sub("", text)
    if not _heading_text(text, _under_table(L, i)) or _size(a, med) < _HEAD_SIZE * body_size:
        return 0
    # a table's title straight over its header: a candidate section of its own, kept only in a run of sibling tables
    # (`_SIBLINGS`: XGE "Coastal Encounters (Levels 5-10)" / "OOLP Encounter"; TCE "BEASTS" / "Desired Offering")
    if tables and i + n < len(L) and L[i + n].page == a.page and table_header(L, i + n):
        return n
    # after a finished sentence, a space, a chapter title, or a map's caption (the caption closes the map; the
    # region heading under it is set apart from the map, not from the text: EGW "MAP 3.6: GREYING WILDLANDS" /
    # "GREYING WILDLANDS")
    if i > 0 and not (L[i - 1].text.rstrip().endswith(SENTENCE_END) or set_apart(L[i - 1], a)
                      or id(L[i - 1]) in titles or _MAP_CAPTION.match(L[i - 1].text.strip())):
        return 0
    k = i + n
    if k >= len(L):
        return 0
    # a map's label over its caption ("DEMENTLIEU" / "MAP 3.4: DEMENTLIEU"): art text, no heading
    if _MAP_CAPTION.match(L[k].text.strip()):
        return 0
    # a table's header or caption read as a heading sits straight over its rows (DMG "Stronghold Cost Time" over
    # "Abbey 50,000 gp 400 days"): no heading (Task 7 round 2)
    if _table_row(L[k].text) and (k + 1 >= len(L) or _table_row(L[k + 1].text) or not prose(L[k + 1].text)):
        return 0
    # prose under it (an epigraph may open with a line in caps: "OfficeR LaVinia stood Before tHe ENorMous")
    if prose(L[k].text) or k + 1 < len(L) and prose(L[k + 1].text) and not _heading_text(L[k].text):
        return n
    # straight over a smaller heading that is over prose ("Azorius Senate" / "Inside the Senate" / ...)
    nb = _joined(L, k)
    tb = _TRAILING_COMMA.sub("", " ".join(L[j].text.strip() for j in range(k, k + nb)))
    if _heading_text(tb) and _size(L[k], med) < _size(a, med) and k + nb < len(L) and prose(L[k + nb].text):
        return n
    # a display title over a block of short lines set far smaller (by `_DISPLAY`), then prose (VRGR "FALKOVNIA" / "Domain
    # Besieged by the Dead" / "Darklord: Vladeska Drakov" / "Genre: Disaster horror" / "Hallmarks: ...")
    if _size(a, med) >= _DISPLAY * body_size:
        block = L[k:k + _DISPLAY_LINES]
        at = next((j for j, l in enumerate(block) if prose(l.text)), None)
        run = [a] + block[:at + 1] if at is not None else []
        # the block is set straight under the title, line after line (a map's label sits over scattered labels)
        if run and all(l.page == a.page and _size(l, med) < _size(a, med) / _DISPLAY for l in run[1:]) and all(
                0 <= y.box[1] - x.box[3] < a.height and not _MAP_CAPTION.match(y.text.strip())
                for x, y in zip(run, run[1:])):
            return n
    return 0


def _ends(sizes: list[float]) -> list[tuple[int | None, float | None, int | None]]:
    """For each of a chapter's headings, (the heading it stops at, or None to run to the chapter's end; the size of
    its widest sub-heading, or None without one; the first heading it holds that nearly ended it, or None).

    As `trap._section_end`: a heading's sub-headings are set clearly smaller than it (by `_SUB_STEP` at least).
    With sub-headings, it stops at the first later heading nearer its own size than the widest sub-heading before
    it; without, at the next heading.

    The widest sub-heading grows only with headings set clearly smaller than the section's own (by `_SUB_STEP`): a
    swallowed sibling must not raise the midpoint and let the next sibling in too (ruling W24). A heading the
    section holds that is not clearly smaller than its own, or that comes within `_CLOSE` under the midpoint it had
    to reach, nearly ended the section: the first such is returned, and the section's end is in doubt (DMG "Healing"
    at 0.97 over sub-headings at 0.61 holds "Rest Variants" at 0.79, the midpoint)."""
    out: list[tuple[int | None, float | None, int | None]] = []
    for k, s in enumerate(sizes):
        if k + 1 == len(sizes):
            out.append((None, None, None))
            continue
        first = sizes[k + 1]
        if (s - first) / s < _SUB_STEP:
            out.append((k + 1, None, None))
            continue
        # the stop is the first later heading nearer its own size than the widest sub-heading so far (a region's
        # first sub-heading may be a small one: EGW "Menagerie Coast" over "Barren Shores", then the larger
        # city headings "Brokenbank" and "Darktow")
        stop, widest, near = None, first, None
        for j in range(k + 1, len(sizes)):
            mid = (s + widest) / 2
            if sizes[j] >= mid:
                stop = j
                break
            if near is None and (sizes[j] >= (1 - _CLOSE) * mid or sizes[j] > (1 - _SUB_STEP) * s):
                near = j
            if sizes[j] <= (1 - _SUB_STEP) * s:  # only a clear sub-heading widens the midpoint (ruling W24)
                widest = max(widest, sizes[j])
        out.append((stop, widest, near))
    return out


def read_sections(body: list[Line], ctx: ParseContext) -> list[Section]:
    if "sections" in ctx.cache:
        return ctx.cache["sections"]
    B = character_body(body, ctx)
    out: list[Section] = []
    if B:
        out = _read(B, ctx)
    ctx.cache["sections"] = out
    return out


def _read(B: list[Line], ctx: ParseContext) -> list[Section]:
    titles = chapter_titles(B)
    title_of = {id(B[k]): t for ks, t in titles for k in ks}
    L = text_lines(B, ctx, keep=lambda l, m: id(l) in title_of)
    if not L:
        return []
    med = median_height(L)
    # body text's size: the median size of the lines long enough to be prose
    sized = sorted(_size(l, med) for l in L if len(l.text) >= _PROSE_LONG and prose(l.text))
    body_size = sized[len(sized) // 2] if sized else _BODY_SIZE
    # a chapter starts at the first of its title's lines; its title lines are no heading
    starts: dict[str, int] = {}
    for i, l in enumerate(L):
        if id(l) in title_of:
            starts.setdefault(title_of[id(l)] + f"@{l.page}", i)
    chapters = sorted(starts.values())
    chapter_name = {i: k.rsplit("@", 1)[0] for k, i in starts.items()}
    heads: list[tuple[int, int]] = []  # (first line, line count)
    pending: set[int] = set()  # the heads read only as a table's title
    i = 0
    while i < len(L):
        if id(L[i]) in title_of:
            i += 1
            continue
        n = _head_at(L, i, med, body_size, title_of, tables=False)
        via = 0 if n else _head_at(L, i, med, body_size, title_of)
        if via:
            pending.add(i)
            n = via
        if n:
            heads.append((i, n))
            i += n
        else:
            i += 1
    heads = _continuations(L, heads, pending)
    heads, runs = _sibling_tables(L, heads, pending)
    full: list[Line] = ctx.cache["character_lines"]
    at = {id(l): k for k, l in enumerate(full)}
    kept = {id(l) for l in L}
    gaps = _chapter_gaps([chapter_name[c] for c in chapters])
    out: list[Section] = []
    bounds = [0] + chapters + [len(L)]
    for g, (c0, c1) in enumerate(zip(bounds, bounds[1:])):
        chapter = chapter_name.get(c0) if c0 in chapters else None
        # g - 1: the chapter this group opens with (-1: the text before the first chapter title)
        gap = gaps.get(g - 1)
        if gap:
            chapter = UNKNOWN_CHAPTER
        hs = [(i, n) for i, n in heads if c0 <= i < c1]
        if not hs:
            continue
        sizes = [_size(L[i], med) for i, _ in hs]
        # the titles of sibling tables are set alike: OCR size noise must not nest one under another
        tables = [k for k, (i, _) in enumerate(hs) if i in runs]
        if len(tables) > 1:
            common = statistics.median(sizes[k] for k in tables)
            for k in tables:
                sizes[k] = common
        ends = _ends(sizes)
        titles_here = [name_case(_fix_ordinals(_TRAILING_COMMA.sub("", " ".join(L[j].text.strip()
                                                                                for j in range(i, i + n)))))
                       for i, n in hs]
        open_: list[int] = []  # the enclosing headings (indices into hs), outermost first
        for k, (i, n) in enumerate(hs):
            open_ = [o for o in open_ if ends[o][0] is None or ends[o][0] > k]
            stop, widest, near = ends[k]
            if stop is not None:
                end, reason, complete = hs[stop][0], _END_HEADING, True
                so = sizes[stop]
                mid = (sizes[k] + widest) / 2 if widest is not None else None
                # a stopping heading barely larger than the widest sub-heading, or barely over the midpoint it had
                # to reach while set clearly smaller than the section's own heading, may be one more sub-heading (one
                # set like the section's own heading, within `_SUB_STEP`, is a sibling: SCAG's gods)
                if widest is not None and (so - widest) / so < _CLOSE:
                    complete, reason = False, (f"{_END_CLOSE}: stops at {L[end].text.strip()!r} (size {so:.2f}), "
                                               f"barely larger than its widest sub-heading ({widest:.2f}); its own "
                                               f"heading is {sizes[k]:.2f}")
                elif mid is not None and so < (1 + _CLOSE) * mid and so < (1 - _SUB_STEP) * sizes[k]:
                    complete, reason = False, (f"{_END_CLOSE}: stops at {L[end].text.strip()!r} (size {so:.2f}), "
                                               f"barely over the midpoint ({mid:.2f}) between its own heading "
                                               f"({sizes[k]:.2f}) and its widest sub-heading ({widest:.2f})")
            elif c1 < len(L):
                end, reason, complete = c1, _END_CHAPTER, True
            else:
                end, reason, complete = len(L), _END_TEXT, False
            if near is not None:
                # a heading it holds that nearly ended it: not clearly smaller than its own heading, or barely under
                # the midpoint it had to reach (ruling W24: DMG "Healing" holding "Rest Variants")
                j, nl = near, L[hs[near][0]]
                complete, reason = False, (f"{_END_HOLDS} {nl.text.strip()!r} (p{nl.page}, size {sizes[j]:.2f}), not "
                                           f"clearly a sub-heading of its own ({sizes[k]:.2f}) over its widest "
                                           f"sub-heading ({widest:.2f}): a sibling it ran on into? ({reason})")
            if gap:  # a chapter title the OCR lost lies somewhere in this group: no end in it is sure
                complete, reason = False, f"{_END_GAP}: {gap} title not found ({reason})"
            parents = ([chapter] if chapter else []) + [titles_here[o] for o in open_]
            span = full[at[id(L[i])]:at[id(L[end])] if end < len(L) else len(full)]
            out.append(Section(title=titles_here[k], level=len(open_) + 1, parents=parents, lines=L[i:end],
                               page=L[i].page, complete=complete, end_reason=reason, size=sizes[k],
                               stripped=[l for l in span if id(l) not in kept], head_lines=n, table_run=i in runs))
            open_.append(k)
    return out


UNKNOWN_CHAPTER = "Chapter ? (title not found)"


def _number(title: str) -> tuple[str, int | None]:
    """("Chapter" or "Appendix", its number: an appendix letter counts A = 1; None when unprinted or unread)."""
    m = _CHAPTER_NUMBER.match(title)
    if not m:
        return "", None
    n = m.group(2)
    if n.isdigit():
        return m.group(1), int(n)
    if len(n) == 1 and n.isalpha() and n.isupper():
        return m.group(1), ord(n) - ord("A") + 1
    return m.group(1), None


def _chapter_gaps(names: list[str]) -> dict[int, str]:
    """For each chapter group that a lost chapter title may lie in (index into `names`; -1 for the text before the
    first title), the lost title's label ("Chapter 5"). Printed numbers run 1, 2, 3 within chapters and within
    appendices; a jump (4 -> 6, or a first chapter numbered 2) means a title the OCR did not read, somewhere between
    the two titles read. An unnumbered "CHAPTER" counts as the next number."""
    out: dict[int, str] = {}
    last: dict[str, tuple[int, int]] = {}  # word -> (index, number) of the last title of that word
    for k, name in enumerate(names):
        word, n = _number(name)
        if not word:
            continue
        prev = last.get(word)
        expected = prev[1] + 1 if prev else 1
        n = expected if n is None else n
        if n > expected:
            label = f"{word} {expected}" if word == _CHAPTER_WORD else f"{word} {chr(ord('A') + expected - 1)}"
            for g in range(prev[0] if prev else -1, k):
                out[g] = label
        last[word] = (k, n)
    return out


# helpers shared by the world-type parsers (rules, world sections)
_STEP = re.compile(r"^\d{1,2}\.\s*")  # a numbered step heading: "4. Describe Your Character"
_ART_INSET = 2.0  # an art caption is set in from its column's text edge by this many line heights


def line_key(l: Line) -> tuple:
    """Printed-line identity, as `assemble._line_keys`."""
    return l.page, tuple(round(x, 1) for x in l.box)


def heading_words(t: str) -> bool:
    """Short title-case or caps words, a numbered step's included ("4. Describe Your Character"), in any OCR casing
    ("SkIll VarIants", "TRAINING")."""
    t = _STEP.sub("", t.strip())
    return heading_like(t) and (title_case(t) or caps_heading(t))


def page_column(l: Line, ctx: ParseContext) -> int:
    pg = ctx.pages.get(l.page)
    return int((l.box[0] + l.box[2]) / 2 > (pg.width / 2 if pg else 800))


def _column_head(own: list[Line], l: Line) -> bool:
    """A table's column title (XGE p148 "CLERIC SPELLS" over a list of spells): no prose, with at least two lines of
    cells straight under it at its left edge. A picture's words have no such column beneath them."""
    if prose(l.text):
        return False
    below = [x for x in own if x is not l and x.page == l.page
             and abs(x.box[0] - l.box[0]) <= _COLUMN_EDGE * l.height
             and 0 <= x.box[1] - l.box[3] <= _COLUMN_REACH * l.height]
    return len(below) >= _COLUMN_CELLS and not any(prose(x.text) for x in below)


def drop_art(own: list[Line], ctx: ParseContext, rescue: bool = True) -> list[Line]:
    """Without the art text printed in the column (a handwritten note, a picture's words: XGE "when minions come
    back from"): short lines set well in from the column's text edge, after a wide gap or another such line."""
    edges: dict[tuple[int, int], float] = {}
    for l in own:
        if len(l.text) >= _PROSE_LONG and prose(l.text):
            k = (l.page, page_column(l, ctx))
            edges[k] = min(edges.get(k, l.box[0]), l.box[0])
    flagged: list[bool] = []
    art = False
    for i, l in enumerate(own):
        edge = edges.get((l.page, page_column(l, ctx)))
        prev = own[i - 1] if i else None
        gap = prev is not None and prev.page == l.page and l.box[1] - prev.box[1] >= _ART_GAP * l.height
        inset = edge is not None and l.box[0] - edge > _ART_INSET * l.height and len(l.text.strip()) < _ART_SHORT
        art = i > 0 and inset and (gap or art) and not _column_head(own, l)
        flagged.append(art)
    # a run set in from the edge that stops mid-sentence, with the text carrying on in lower case directly beneath it at
    # the margin, is a paragraph's drop-cap opening or a wrapped rule, not art: it stays in the text
    i = 0
    while rescue and i < len(own):
        if not flagged[i]:
            i += 1
            continue
        j = i
        while j + 1 < len(own) and flagged[j + 1]:
            j += 1
        nxt = own[j + 1] if j + 1 < len(own) else None
        if nxt is not None and nxt.page == own[j].page and nxt.text.strip()[:1].islower() \
                and not own[j].text.rstrip().endswith(_DROP_CAP_ENDS) \
                and any(prose(x.text) for x in own[i:j + 1]) \
                and _RESCUE_ABOVE * nxt.height <= nxt.box[1] - own[j].box[3] <= _RESCUE_BELOW * nxt.height \
                and nxt.box[0] <= own[j].box[0] + _RESCUE_INDENT * nxt.height:
            for k in range(i, j + 1):
                flagged[k] = False
        i = j + 1
    return drop_pull_quotes([l for l, f in zip(own, flagged) if not f], rescue=rescue)


_QUOTE_TALL = 1.45  # a margin pull-quote's lines are set this many times the text's median line height
_QUOTE_JOIN = 1.3  # ... and the lines around it, set this tall, are its other lines
_QUOTE_WORDS = 3
_QUOTE_PITCH = 0.7  # a quote's line pitch is at least this share of its line height (an overlapping box is body text)
_QUOTE_CLEAR = 1.6  # ... unless it is set this many times the text's height: a clear quote, overlapping or not


def drop_pull_quotes(own: list[Line], heads: int = 1, rescue: bool = True) -> list[Line]:
    """Without the margin pull-quotes and handwritten notes printed over the column (MTF's Mordenkainen notes, XGE
    "Mangling a lot of minions"): a block of lines set `_QUOTE_TALL` times the text's median line height or more,
    of `_QUOTE_WORDS` words or more, that is no heading (words in lower case: a heading is title case or capitals),
    with the neighbouring lines set `_QUOTE_JOIN` times as tall. A text's own heading lines are never one. The
    block is spliced into the middle of the entity's sentences otherwise (task 8)."""
    if len(own) < heads + _QUOTE_MIN_LINES:
        return own
    med = statistics.median(l.height for l in own)
    if not med:
        return own

    def tall(l: Line, k: float) -> bool:
        return l.height >= k * med and not heading_words(l.text)

    seeds = {i for i in range(heads, len(own)) if tall(own[i], _QUOTE_TALL) and len(own[i].text.split()) >= _QUOTE_WORDS
             and _QUOTE_LOWER.search(own[i].text)}
    if not seeds:
        return own
    drop = set(seeds)
    for i in sorted(seeds):
        for step in (-1, 1):
            j = i + step
            while heads <= j < len(own) and tall(own[j], _QUOTE_JOIN) and own[j].page == own[i].page \
                    and not _table_row(own[j].text):
                drop.add(j)
                j += step
    # a lone tall line is a drop cap or a display word, not a quote: a quote is a block of two lines or more
    blocks = [i for i in drop if i - 1 in drop or i + 1 in drop]
    # a barely-tall block whose OCR boxes are also taller than their line pitch is scaled body text (bgg p76, p14,
    # p172), no quote; a note is either clearly taller or keeps its pitch
    groups: list[list[int]] = []
    for i in sorted(blocks):
        if groups and i == groups[-1][-1] + 1:
            groups[-1].append(i)
        else:
            groups.append([i])
    def body_like(g: list[int]) -> bool:
        h = statistics.median(own[j].height for j in g)
        pitch = statistics.median(own[g[k + 1]].box[1] - own[g[k]].box[1] for k in range(len(g) - 1))
        return h < _QUOTE_CLEAR * med and pitch < _QUOTE_PITCH * h

    blocks = [i for g in groups if not (rescue and body_like(g)) for i in g]
    keep_drop = set(blocks)
    return [l for i, l in enumerate(own) if i not in keep_drop]


def drop_dangling(own: list[Line], raw: list[Line], heads: int, starts: set[int]) -> list[Line]:
    """Without a table caption whose rows are not the rule's ("ChelDar's Plans" straight over the "Downtime
    Activities" heading; "BUilding A STrongholD" at an activity's end): heading words the reader did not read as a
    heading, that end the rule's text, are followed by a line that is not the next printed one, or are followed by
    a heading."""
    nxt = {id(a): b for a, b in zip(raw, raw[1:])}
    out: list[Line] = []
    for i, l in enumerate(own):
        if i >= heads and id(l) not in starts and heading_words(l.text) and not prose(l.text) and \
                (i + 1 == len(own) or nxt.get(id(l)) is not own[i + 1] or id(own[i + 1]) in starts):
            continue
        out.append(l)
    return out


# ---------- the structural net (ruling W25) ----------
# An entity's text must hold no line the reader would classify as a heading, a sidebar or box title, a caption or
# display text, unless that line names the entity. `foreign_lines` names every such line, so the entity's
# `text-complete` check can fail on it: an unbounded sidebar spliced into a god's prose (SCAG Jergal's "The Legend
# of Knucklebones, Skull Bowling, And the Empty Throne"), an art caption read across a page break ("SYmBol OF HOAR"
# inside "the hand of Hoar ... is given credit"), a display caption (EGW "HER COURT CHART THE DESTINY OF A
# CONTINENT."), or a heading of any size the section reader did not read.
_NET_WORDS = 12  # a title or caption holds this many words at most
_NET_DISPLAY = 1.4  # a line this many times the text's median line height is display text, not body text
_NET_CAPS = 3  # a line of this many words in capitals and none in lower case is a caption or a display line
_LABELLED = re.compile(r"(?i)^(?:variants?|optional\s*rules?)\s*:\s*")  # a rule's printed label before its name


def _title_like(t: str) -> bool:
    """Title words, commas allowed ("The Legend of Tyche and Her Twin Daughters", "SYmBol OF HOAR"): short,
    opening with a capital, no closing full stop or semicolon, no colon (a labelled field), every word capitalised
    but the small ones, fewer than three words in lower case (prose)."""
    t = _LABELLED.sub("", t.strip())  # "Variant: Encumbrance", "Optional Rule: Mad Winds": the name after the label
    words = _WORD.findall(t)
    # a colon labels a field ("Skill Proficiencies: Insight, Intimidation"), a digit is a table's ("Huge -5"), a
    # full stop inside is a bold lead-in's ("Conflict Shapes the World's History. Powerful"): never a title here
    if not words or len(t.split()) > _NET_WORDS or not t[:1].isupper() or t.endswith(_TITLE_ENDS) or ":" in t \
            or _DIGIT.search(t) or _LEADIN_STOP in t:
        return False
    # a table's row: an abbreviation cell of two capitals ("Mechanus, the Clockwork Nirvana of LN", "Kiaransalee CE
    # Necromancy"), or a footnote marker ("Death, Grave,* Knowledge")
    if _FOOTNOTE_MARK in t or any(_ACRONYM_CELL.fullmatch(w) and w.lower() not in _OPEN_END | _STRAY_WORDS
                                  for w in words):
        return False
    if prose(t) or not any(len(w) >= _TITLE_WORD_MIN for w in words):
        return False
    return all(w[:1].isupper() or w.lower() in _OPEN_END or w.lower() in _TITLE_JOINERS for w in words)


# name words that name nothing by themselves: a heading holding one is not the entity's for that
_GENERIC = {"spell", "spells", "item", "items", "magic", "magical", "ability", "abilities", "rule", "rules",
            "variant", "option", "optional", "table", "tables", "action", "actions", "other", "new", "using",
            "creating", "running", "playing", "character", "characters", "adventure", "adventures", "the"}


def _names(t: str, names: set[str]) -> bool:
    """The line names the entity: the whole name is in it (squashed), or one of the name's own words is a whole
    word of it; a generic word ("Magic Item Price" holds "Item", "Magic") names nothing by itself."""
    s = squash_text(t)
    words = {squash_text(w) for w in _WORD.findall(t)}
    return any(len(n) > _NAME_MIN and n in s and " " in n for n in names) or bool(words & (names - _GENERIC))


_ACRONYMS = {"dm": "DM", "dms": "DMs", "npc": "NPC", "npcs": "NPCs", "pc": "PC", "pcs": "PCs", "xp": "XP", "dc": "DC",
             "dcs": "DCs"}
_LONG_NAME = 9  # a heading of this many words is a sentence read as a heading


_TRAILING_TALL = 1.1  # a heading-like line this many times the entity's median line height is set as a heading


def trailing_heading(lines: list[Line], heads: int) -> str:
    """A heading and a table at the end of the entity's text: walking back from the end over lines that are no
    prose, a heading-like line set taller than the entity's body text (GGR Flame-kin ends on "BOROS CREATURES" and its
    table, which are the next section's), else ''. Task 7 round 4."""
    body = lines[heads:]
    if len(body) < _TRAILING_MIN_BODY:
        return ""
    tall = _TRAILING_TALL * statistics.median(l.height for l in lines)
    for k in range(len(body) - 1, 0, -1):
        l = body[k]
        if prose(l.text):
            return ""
        t = l.text.strip()
        # set as a heading: taller than the body text, or in small caps (OCR mixed case, "BoRoS CreATuREs", or all
        # capitals), which a table's header row is not
        small_caps = len(_CASE_JUMP.findall(t)) >= _SMALL_CAPS_JUMPS \
            or (t.isupper() and len(_CAPITAL.findall(t)) >= _TRAILING_CAPS)
        if (l.height >= tall or small_caps) and heading_words(l.text) and not _table_row(l.text) \
                and body[k - 1].text.rstrip().endswith(SENTENCE_END):
            return (f"the text ends with the heading-like line {l.text.strip()!r} (p{l.page}) and the lines under it, "
                    "no prose: they may be the next section's")
    return ""


# the recurring labels of an adventure's or an activity's own parts (EGW "STORY OVERVIEW" in each adventure, XGE
# "COMPLICATIONS" in each downtime activity): parts of the entity, never another section's heading
_OWN_PART_LABELS = {"storyoverview", "complications", "adventuresummary", "setupandstartingpoints"}


def interior_heading(lines: list[Line], heads: int) -> str:
    """A heading inside the entity's text that the section reader did not read: a heading-like line over prose, after
    a finished sentence, set taller than the body text or in small caps (a sibling's heading, a sub-heading, a page's
    running head: XGE "Describing a Complex Trap" holds "RUNNING A COMPLEX TRAP"), else ''. Task 7 round 4."""
    body = lines[heads:]
    if len(body) < _INTERIOR_MIN_BODY:
        return ""
    med = statistics.median(l.height for l in lines)
    for k in range(1, len(body) - 1):
        t = body[k].text.strip()
        small_caps = len(_CASE_JUMP.findall(t)) >= _SMALL_CAPS_JUMPS \
            or (t.isupper() and len(_CAPITAL.findall(t)) >= _INTERIOR_CAPS)
        if (small_caps or body[k].height >= _INTERIOR_TALL * med) and len(t.split()) <= _INTERIOR_WORDS \
                and heading_words(t) and _NON_LOWER.sub("", t.lower()) not in _OWN_PART_LABELS \
                and body[k - 1].text.rstrip().endswith(SENTENCE_END) and prose(body[k + 1].text):
            return f"the text holds the heading-like line {t!r} (p{body[k].page}) over prose: another section's heading?"
    return ""


def fix_acronyms(name: str) -> str:
    """A section's name with the table-top acronyms the title-casing lowered put back ("The Dm Adjudicates the
    Rules" -> "The DM Adjudicates the Rules", "Customizing Npcs" -> "Customizing NPCs")."""
    return re.sub(r"[A-Za-z]+", lambda m: _ACRONYMS.get(m.group(0).lower(), m.group(0))
                  if m.group(0) == m.group(0).capitalize() else m.group(0), name)


_RANGE_ROW = re.compile(r"^\d{1,3}\s*[-–]\s*\d{1,3}\s+\S")  # "73-78 One character ...": a table's row
_LEADIN = re.compile(r"^([A-Z][A-Za-z'’ -]{3,40})\.\s")  # a bold lead-in: "Golgari Swarm. An elf lich ..."


def _headerish(t: str) -> bool:
    """Two words or more, every one capitalised, in capitals or a short lower-case joiner ("TINY SmaLl or Medium
    LARGE"), no digit and no closing punctuation: a heading or a table's column header, no prose."""
    t = t.strip()
    words = _WORD.findall(t)
    return (sum(w[:1].isupper() for w in words) >= _HEADERISH_CAPS and len(t.split()) <= _HEADERISH_WORDS
            and not _HEADERISH_PUNCT.search(t) and not prose(t)
            and all(w[:1].isupper() or len(w) <= _JOINER_MAX for w in words))


def swallowed_heading(name: str, lines: list[Line], heads: int, claimed: frozenset | set = frozenset()) -> str:
    """Why the text holds or ends on something that is another heading's (task 8; '' when it does not):

    - it ends on a label ("OPTIONAL RULE:", a line closing in a colon): the text was cut before what the label names;
    - it ends on a heading-like line of two words or more with no sentence end, no prose and no number: the next
      section's heading, or a table's caption and column header with no rows ("Creature Size on Squares and Hexes
      / TINY SmaLl or Medium LARGE");
    - it opens in the middle of a table (its first line under the heading is a numbered range row: "73-78 One
      character ..."): the heading is a column header read as a section;
    - it holds an all-capitals label of one word to three (FIREARMS), set apart as a heading over a table, not
      naming the entity;
    - it holds a heading like its own name with another qualifier ("Grassland Encounters (Levels 6-10)" inside
      "Grassland Encounters (Levels 1-5)": the other tables' titles);
    - it holds the bold lead-ins of two other entities (`claimed`: names the earlier types printed) or more, the
      blurbs of another section (GGR "Random Guilds" holding "Golgari Swarm. ...")."""
    body = lines[heads:]
    if not body:
        return ""
    last = body[-1].text.strip()
    if last.endswith(":"):
        return f"the text ends on a label ({last[-40:]!r}, p{body[-1].page}): the text it introduces is missing"
    if len(body) >= _TAIL_MIN_BODY and _headerish(last) and not last.endswith(SENTENCE_END) and not _table_row(last):
        return (f"the text ends on the heading-like line {last!r} (p{body[-1].page}), no prose and no row: the next "
                "section's heading or a table's caption and header with no rows")
    if _RANGE_ROW.match(body[0].text.strip()):
        return (f"the text opens in the middle of a table ({body[0].text.strip()[:30]!r}, p{body[0].page}): the "
                f"heading {name!r} is a table's column header read as a section")
    names = name_words(name)
    own_sq = squash_text(name)
    own_alpha = frozenset(_ALPHA4.findall(name.lower()))
    stem = lambda w: w[:-1] if w.endswith("s") else w  # noqa: E731  ("NPC FEATURES" in "Creating NPCs")
    own_stems = {stem(w) for w in _ALPHA3.findall(name.lower())}
    for k, l in enumerate(body[:-1], 1):
        t = l.text.strip()
        letters = _NON_LETTER.sub("", t)
        label = {stem(w) for w in _ALPHA3.findall(t.lower())}
        if 1 <= len(t.split()) <= _LABEL_WORDS and t.isupper() and len(letters) >= _CAPS_LABEL_LETTERS \
                and not _DIGIT.search(t) and not _names(t, names) and not prose(t) and not label & own_stems \
                and squash_text(t) not in _OWN_PART_LABELS:
            return f"the text holds the capitals label {t!r} (p{l.page}) over a table: another section's heading"
        # the same words with another qualifier (a digit, a range): the title of a table of the same series
        if own_alpha and not prose(t) and len(t.split()) <= _QUALIFIED_WORDS and squash_text(t) != own_sq \
                and t[:1].isupper() and frozenset(_ALPHA4.findall(t.lower())) == own_alpha and _DIGIT.search(t):
            return f"the text holds a heading like its own name, {t!r} (p{l.page}): another entry's"
    if claimed:
        sq_claimed = {squash_text(c) for c in claimed if len(c) >= _CLAIMED_MIN} - {own_sq}
        led = {m.group(1) for l in body
               if (m := _LEADIN.match(l.text.strip())) and squash_text(m.group(1)) in sq_claimed}
        if len(led) >= _LEADINS_MIN:
            return f"the text holds the lead-ins of other entities ({', '.join(sorted(led)[:3])}): another section's"
    return ""


def odd_opening(name: str, lines: list[Line], heads: int, claimed: frozenset | set = frozenset()) -> str:
    """Why the entity's opening cannot be vouched for ('' when it can), for the entries that printed sub-headings
    make (Task 7 round 4): its first body line begins in lower case (the tail of a paragraph printed before the
    heading, so the heading is a label over a float or a column break, ERLW "The Hilt" over Wards of Sharn's
    sentence), or its name is no printed heading (a period inside a word, an unclosed bracket, a sentence's length:
    TCE art text "TIDAL WAVE BAT.FUR", SCC "If the Charisma (Deception) and Dexterity (Sleight")."""
    if _PERIOD_IN_WORD.search(name) or name.count("(") != name.count(")") or len(name.split()) >= _LONG_NAME:
        return f"the name {name!r} is no printed heading: a period inside a word, an unclosed bracket or a sentence"
    if _RULE_LABEL.search(name):
        return (f"the name {name!r} holds a rule's label: a labelled heading is the Rule parser's, and the OCR lost "
                "part of this one")

    depth = 0
    for ch in " ".join(l.text for l in lines[heads:]):
        depth = depth + 1 if ch == "(" else max(0, depth - 1) if ch == ")" else depth
    if depth:
        return (f"the text of {name!r} ends inside a bracket it opened: a sentence of it is cut (lines of a stat "
                "block or a float printed in the middle of it)")
    tail = trailing_heading(lines, heads) or interior_heading(lines, heads)
    if tail:
        return tail
    last = lines[-1] if len(lines) > heads else None
    # (a table's row, with a number in it, or a footnote ("*Might involve a rival") has no full stop)
    if last is not None and prose(last.text) and not _UNFINISHED_END.search(last.text.rstrip()) \
            and not _DIGIT.search(last.text) and not last.text.lstrip().startswith(_FOOTNOTE_MARK):
        return (f"the text ends in a sentence that is not finished ({last.text.strip()[-40:]!r}, p{last.page}): "
                "the rest of it is printed elsewhere")
    words = [w.lower() for w in _ALPHA5.findall(name)]
    if len(words) != len(set(words)):
        return f"the name {name!r} repeats a word: two column headings of a table read as one heading"
    body_at = next((k for k in range(heads, len(lines)) if lines[k].text.strip()), None)
    body = lines[body_at] if body_at is not None else None
    if body is not None and table_header(lines, body_at):
        body = None  # a table's column header (a die, "Desired Offering") is the table's own, not a wrapped heading
    # the line under the heading is a short title-like fragment set like the heading: the heading wraps onto it
    # ("Moving Around Other" / "CREATURES"; "Weak Monsters And High-Level" / "CHARACTERS")
    if body is not None and 0 < len(body.text.split()) <= _WRAP_WORDS and not _FRAGMENT_END.search(body.text.strip()) \
            and body.text.strip()[:1].isupper() and lines[0].height and body.height >= _WRAP_HEIGHT * lines[0].height \
            and body.page == lines[0].page \
            and _SQUASH.sub("", body.text.lower()) not in _SQUASH.sub("", name.lower()):
        return (f"the line under {name!r} (p{body.page}), {body.text.strip()!r}, is set like the heading: the heading "
                "may wrap onto it")
    if body is not None and body.text.strip()[:1].islower():
        return (f"the text under {name!r} (p{body.page}) opens in lower case ({body.text.strip()[:40]!r}): the tail of "
                "a sentence printed before the heading")
    return swallowed_heading(name, lines, heads, claimed)


def squash_text(t: str) -> str:
    return _SQUASH.sub("", t.lower())


def name_words(name: str) -> set[str]:
    """The words a line must hold to name the entity: its name's words of three letters or more, squashed, and the
    whole name ("Avandra, the Change Bringer" -> avandra, change, bringer, ...)."""
    words = {squash_text(w) for w in _WORD.findall(name) if len(w) >= _NAME_WORD_MIN}
    words -= {squash_text(w) for w in _OPEN_END} | {"the"}
    whole = re.sub(r"\s+", " ", re.sub(r"[^A-Za-z0-9 ]", "", name).lower()).strip()
    return words | ({whole} if " " in whole else set()) - {""}


_ROW_LINE = re.compile(r"^(?:\d|d\d)")  # a table row opens with its number, range or die ("1-5 Character ...")


def _table_row(t: str) -> bool:
    """A table's row or header: opens with a number or a die, or holds two numbers or more ("Dungeon 20 sq./min.
    30 sq./min.")."""
    t = t.strip()
    return bool(_ROW_LINE.match(t)) or len(_ROW_NUMBER.findall(t)) >= _ROW_NUMBERS


def _body_prose(t: str) -> bool:
    return prose(t) and not _table_row(t)


def foreign_lines(own: list[Line], heads: int, names: set[str], starts: set[int] = frozenset()) -> list[str]:
    """Every line of the entity's text (`own`, after its `heads` heading lines) that the reader would classify as
    something other than the entity's body text and that does not name the entity (`names`, from `name_words`):

    - a title: a title-like line set apart from the text flow (at a page or column top, under a space, or after a
      finished sentence), over prose (one more title line may wrap under it), that the section reader did not read
      as a heading (`starts`: those are the caller's to judge) and that does not name the entity: a sidebar or
      box title the stripper could not bound, a caption, a heading set at body size;
    - a float naming the entity: a title-like line set apart by its place alone (a page or column top, a space:
      never merely after a sentence end) that interrupts an unfinished sentence (the line before is prose with no
      sentence end) over prose: a caption read into the text ("SYmBol OF HOAR" between "the hand of Hoar" and "is
      given credit"); a wrapped line of a sentence in the flow ("... in the" / "Azorius Senate") is none;
    - a caption: a line of `_NET_CAPS` words or more in capitals and none in lower case, not a table's header
      (digits), not naming the entity;
    - display text: a line that is no prose, set `_NET_DISPLAY` times the text's median line height or taller,
      not naming the entity (OCR height noise on a prose line is none).

    A title-like line straight under the heading is the entity's subtitle (a deity's epithets: "The Final Scribe,
    the Pitiless One"), never foreign; nor is the entity's own table or list: a title the text names just before it
    ("roll on the Carousing table" / "CAROUSING"), a header over rows (digits), a list after a colon, or the wrapped
    second line of a heading the reader read. Each reason names the line and its page."""
    body = own[heads:]
    if len(body) < _NET_MIN_BODY:
        return []
    med = median_height(body)
    out: list[str] = []
    for k in range(heads, len(own)):
        l, t = own[k], own[k].text.strip()
        prev = own[k - 1] if k else None
        nxt = own[k + 1] if k + 1 < len(own) else None
        what = f"{t[:80]!r} (p{l.page})"
        named = _names(t, names)
        if id(l) in starts or k == heads and _title_like(t):
            continue  # a subtitle straight under the heading is the entity's own (a deity's epithets)
        if l.height >= _NET_DISPLAY * med and not named and len(t) >= _NET_TITLE_MIN and not prose(t):
            # a display-sized title over prose is a heading set large that the reader did not read
            over = nxt is not None and _title_like(t) and _body_prose(nxt.text)
            out.append(f"{what} is set {l.height / med:.1f}x the text's line height: "
                       + ("a title over prose the reader did not read as a heading" if over else "display text or a caption"))
            continue
        words = t.split()
        if (len(words) >= _NET_CAPS and not named and not _DIGIT.search(t)
                and all(w.isupper() for w in words if _ALPHA.search(w))
                and sum(bool(_ALPHA.search(w)) for w in words) >= _NET_CAPS):
            out.append(f"{what} is set in capitals: a caption or display text")
            continue
        if prev is None or nxt is None or not _title_like(t):
            continue
        # the entity's own table or list: a title the text names just before it ("roll on the Carousing table" /
        # "CAROUSING"), a header over rows, a list after a colon, or the wrapped second line of a heading the
        # reader read ("Moving Around Other" / "CREATURES")
        before = squash_text(" ".join(x.text for x in own[max(heads, k - _NET_BEFORE):k]))
        if squash_text(t) in before or _table_row(nxt.text) or prev.text.rstrip().endswith(":") \
                or id(prev) in starts:
            continue
        over = _body_prose(nxt.text) or (_title_like(nxt.text) and k + 2 < len(own)
                                         and _body_prose(own[k + 2].text) and not _table_row(nxt.text))
        if not over:
            continue
        placed = prev.page != l.page or prev.box[1] > l.box[1] or set_apart(prev, l)
        unfinished = prose(prev.text) and not prev.text.rstrip().endswith(SENTENCE_END)
        if named:
            if placed and unfinished:
                out.append(f"{what} interrupts an unfinished sentence, set apart from it: a caption read into the "
                           "text")
        elif placed or not unfinished:
            out.append(f"{what} is a title over prose the reader did not read as a heading: a sidebar or box "
                       "title, a caption or a heading set at body size, not naming the entity"
                       + (" (it interrupts an unfinished sentence)" if unfinished else ""))
    return out
