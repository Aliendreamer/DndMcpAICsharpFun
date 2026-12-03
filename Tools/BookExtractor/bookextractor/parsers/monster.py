"""Monster stat-block parser (Monster Manual layout) and its verification checks."""
from __future__ import annotations

import re
import statistics
from copy import deepcopy
from dataclasses import dataclass, replace

from rapidfuzz import fuzz, process

from ..entity_types import EntityType
from ..checks import XP_BY_CR, Check, hp_con_check, hp_dice_check
from ..layout import fix_digits
from ..model import Line
from . import Parsed
from .text import join_text

SIZES = ["Tiny", "Small", "Medium", "Large", "Huge", "Gargantuan"]
SIZE_CODE = {"Tiny": "T", "Small": "S", "Medium": "M", "Large": "L", "Huge": "H", "Gargantuan": "G"}
AC_LABEL = "Armor Class"
HP_LABEL = "Hit Points"
SPEED_LABEL = "Speed"
SAVES_LABEL = "Saving Throws"
SKILLS_LABEL = "Skills"
VULNERABLE_LABEL = "Damage Vulnerabilities"
RESIST_LABEL = "Damage Resistances"
IMMUNE_LABEL = "Damage Immunities"
CONDITION_IMMUNE_LABEL = "Condition Immunities"
SENSES_LABEL = "Senses"
LANGUAGES_LABEL = "Languages"
CHALLENGE_LABEL = "Challenge"
FIELDS = [AC_LABEL, HP_LABEL, SPEED_LABEL, SAVES_LABEL, SKILLS_LABEL, VULNERABLE_LABEL, RESIST_LABEL, IMMUNE_LABEL,
          CONDITION_IMMUNE_LABEL, SENSES_LABEL, LANGUAGES_LABEL, CHALLENGE_LABEL]
SECTIONS = {"actions": "action", "reactions": "reaction", "legendary actions": "legendary",
            "lair actions": "lair", "bonus actions": "bonus"}
TRAIT_SECTION = "trait"  # the block's text before any section heading
LEGENDARY_SECTION = "legendary"
LAIR_SECTION = "lair"
TRAITS_HEAD = "traits"  # the 2024 stat block's heading over its traits (the 2014 block has none)
SECTIONS_2024 = {TRAITS_HEAD: TRAIT_SECTION,
                 **{head: key for head, key in SECTIONS.items() if key != LAIR_SECTION}}  # the 2024 block's section heads
BODY_SECTIONS = (TRAIT_SECTION, "action", "bonus", "reaction", LEGENDARY_SECTION, LAIR_SECTION)  # field order
# "alignment" covers a borrowed one ("Large construct, as the eidolon's alignment")
ALIGN = re.compile(r"\b(lawful|chaotic|neutral|unaligned|any|good|evil|alignment)\b", re.I)
ABILITIES = ["str", "dex", "con", "int", "wis", "cha"]
_HEADER = "STR DEX CON INT WIS CHA"
_PAIR = re.compile(r"(\d{1,3})[\s.,;:]*\(\s*([+-]{0,2})\s*(\d{1,2})\s*[)}\]]")
# a score whose leading digit(s) OCR'd as junk ("$7+3)", ".4:(-3)"): junk, ones digit, optional "(", signed modifier
_GARBLED = re.compile(r"(?<![\w(])[^\w\s(]{1,2}(\d)[^\w\s+\-]{0,2}\(?\s*([+-])(\d{1,2})\s*[)}\]]")
_ABILITY_TOKEN = re.compile(_PAIR.pattern + "|" + _GARBLED.pattern)
_SMALL = r"(?:of|the|and|to|with|a|an|in|on|or|for|from|by|at)"
_ENTRY = re.compile(r"(?:(?<=^)|(?<=[.)] ))([A-Z][A-Za-z'\-]*(?: (?:[A-Z0-9][A-Za-z'\-/]*|" + _SMALL
                    + r")){0,5}(?: \([^)]{1,40}\))?)\. ")
_LEGAL_CR = set(XP_BY_CR)
_LEAD_IN = re.compile(r"^[A-Z][^.]{0,50}\. ")  # "Curse ofthe Husk. A humanoid ..." (OCR-glued words too)
_ATTACK = re.compile(r"\b(?:Melee|Ranged)(?: or Ranged)? (?:Weapon|Spell) Attack\b", re.I)
# a running foot naming a chapter or appendix in capitals, OCR noise around it ("328 APPENDIX'A: MISOELLANEOUS
# CREATURES", "K CHAPTER 6 |BESTIARY 211", "218 CHAPTER 6 I FRIENDS AND FOES")
_CHAPTER_FOOT = re.compile(
    r"(?:[A-Z] )?(?:\d{1,3} )?(?:CHAPTER|APPENDIX)\W{0,2}\w{1,2}\W{1,3}[A-Z][A-Z' |]+(?: \d{1,3}\W?)?")
# the same head or foot with its bar lost to the OCR ("170 CHAPTER 6 BESTIARY")
_CHAPTER_HEAD = re.compile(r"(?:\d{1,3} )?CHAPTER \d{1,2}[ :]+[A-Z][A-Z ]+(?: \d{1,3})?")
# "CHAPTER 2 | BESTIARY 255"
_BAR_HEAD = re.compile(r"[A-Z0-9 ]*[A-Z][A-Z0-9 ]*\|[A-Z0-9 ]+|[A-Z0-9 ]+\|[A-Z0-9 ]*[A-Z][A-Z0-9 ]*")
_LABEL_MATCH = 85  # fuzz ratio of a line's start to a printed field label
_SIZE_MATCH = 50  # fuzz score of a line's first word to a size word
_BARE_TYPE_MATCH = 85  # fuzz ratio of a bare size line's type word to a creature type
_HEADER_STRIP = " .,:;|_-"  # OCR noise around the STR..CHA header
_HEADER_MATCH = 80  # fuzz ratio of the header line to STR DEX CON INT WIS CHA
_CAPS_RUN = re.compile(r"[A-Z]{3}")  # a capitals heading holds a run of this many capitals
_CAPS_MIN_LEN = 2  # and is longer than this
_DIGIT = re.compile(r"\d")
_START_GAP = 3  # an Armor Class line this many lines or fewer after a block's start is the same block
_SIZE_LINE_BEFORE = (1, 2)  # the size line is this many lines above the Armor Class line
_TOUCH_GAP_MIN = -0.3  # a line may overlap the one below by this many line heights and still touch it (a heading
# touching the size line, a name's continuation touching the name)
_TOUCH_GAP_MAX = 0.6  # a heading touches the size line within this many line heights
_TOUCH_TALLER = 1.1  # a touching heading is this much taller than the size line
_NAME_REL = 1.2  # a name is this much taller than the page's median line (a name's continuation line and the
# end of a block's text are held to it too)
_NAME_SCAN = 400  # lines around the size line searched for the name
_NAME_GAP_MAX = 6  # the name is within this many size-line heights above the size line
_NAME_FALLBACK = 3  # the fallback name is one of this many lines directly above the size line
_HEADING_MAX_WORDS = 6  # a heading line has at most this many words
_CONT_LINES = 2  # lines above the name that may continue its heading
_CONT_HEIGHT = 0.2  # a continuing heading line's height is within this share of the name's
_CONT_GAP_MAX = 0.5  # and it is within this many line heights above
_HEADING_NO_END = (".", ":", ",")  # a heading line does not end in one of these
_SECTION_PAREN = re.compile(r"\s*\([^)]*\)?$")  # "Actions (Requires Your Bonus Action)"
_SECTION_MAX_WORDS = 3
_SECTION_MATCH = 85  # fuzz ratio of a heading to a printed section name
_PARA_GAP = 1.0  # a paragraph gap is this many median line heights
_SENTENCE_FINISH = re.compile(r"[.!?)\-–—]\s*$")  # a finished sentence
_PARA_CONT_MIN = -0.3  # a paragraph's second line sits this far (line heights) below its first, at least
_PARA_CONT_MAX = 0.5  # and at most
_LEAD_INDENT = 0.5  # a lead-in indented less than this many line heights from the line above is the block's own
_NEXT_PAGE = 1  # an attack or Actions heading this many pages ahead still belongs to the block
_FOOT_MAX_WORDS = 3  # a running foot is this short
_FINISHED = re.compile(r"[.!?)]\s*$")
_THUMB_TAB = re.compile(r"[A-Z]")  # a thumb-tab letter
_FOOT_ROWS = 1.2  # a running foot sits within this many line heights of the page's lowest row
_FOOT_REL_MAX = 1.0  # and is set no taller than the median line
_PAGE_NUMBER = re.compile(r"\d{1,3}(?:\W?\d)?\W?")
_FOOT_NUMBER = re.compile(r" ?\d+\W?$")
_TAB_GAP = 1.0  # a thumb tab merged into a row's end sits this many line heights from the fragment before
_EPIGRAPH_QUOTES = "\"“"
_MARGIN_GLYPH = re.compile(r"\s+[A-Z]$")  # a stray margin glyph fused to a line's end
_NEXT_HEADING_MIN_WORDS = 2
_HEADING_END_PUNCT = ".,;:!?)"
_NEXT_SIZE_LINES = 3  # a size line within this many lines below makes a heading the next block's name
_BODY_HEADING_MAX_WORDS = 8  # a capitals heading ends the block's text within this many words
_HEADING_REL = 1.0  # a heading is taller than the median line
_AC_LINE = re.compile(r"\D{0,15}\d")  # "Armor Class 12", not a wrapped lore phrase
_NAME_SCRAP_LINES = 2  # lines above a second header that are its garbled name and size lines
_NAME_REPEAT_MATCH = 85  # fuzz ratio of a repeated name
_CR_CONT = re.compile(r"[\d/]+\s*\(")  # a Challenge continuation line: "1/2 (100 XP)"
_CHALLENGE_LINES = 3  # lines a Challenge entry spans
_CR_XP = re.compile(r"([\d/]+)\s*\(\s*([\d,]+)\s*XP\)", re.I)
_CR_VALUE = re.compile(r"\s*([\d/]+)")
_VARIANT_SEGS = re.compile(r"([\d/]+)\s*\(\s*[\d,]+\s*XP\)\s*for an?\s+([^;]+?)(?=\s*;|\s+[\d/]+\s*\(|$)", re.I)
_VARIANT_SPLIT = re.compile(r",\s*(?:or\s+)?|\s+or\s+")
_PASSIVE = re.compile(r"passive Perception (\d+)", re.I)
_SPEED_PART = re.compile(r"(?:(walk|burrow|climb|fly|swim)\s+)?(\d+)\s*ft\.?(.*)", re.I)
_HOVER = "hover"
_CONDITIONAL_DAMAGE = re.compile(r"nonmagical|from ", re.I)
_UNALIGNED = "unaligned"
_ANY_ALIGNMENT = "any alignment"
_ALIGN_CODES = {"lawful": "L", "neutral": "N", "chaotic": "C", "good": "G", "evil": "E"}
_AC_WITH = re.compile(r"\bwith\b")
_DEFAULT_SPEED = "walk"  # a speed with no mode word
_DAMAGE_NOTE = re.compile(r"(.*?)\s+(from .*)$", re.I)  # "bludgeoning from nonmagical attacks"
_SWARM = re.compile(r"swarm of (\w+) (\w+)(?: \(.*\))?$", re.I)


# ---------- small helpers ----------
def has_label(t: str, f: str) -> bool:
    """Fuzzy 'line starts with label f' (OCR noise like 'Annor Class', 'Hit Poi nts')."""
    k = re.sub(r"[^a-z]", "", t.lower())
    fk = f.replace(" ", "").lower()
    return k.startswith(fk) or fuzz.ratio(k[: len(fk)], fk) >= _LABEL_MATCH


def _after_label(t: str, f: str) -> str:
    """Drop the label by letter count, so a split label ('Hit Poi nts') is still removed whole."""
    need = len(f.replace(" ", ""))
    seen = 0
    for i, ch in enumerate(t):
        if ch.isalpha():
            seen += 1
            if seen == need:
                return t[i + 1:].strip()
    return ""


def _size_of(t: str) -> str | None:
    w = t.split()[0] if t.split() else ""
    hit = process.extractOne(w, SIZES, score_cutoff=_SIZE_MATCH)
    return hit[0] if hit else None


CREATURE_TYPES = ["aberration", "beast", "celestial", "construct", "dragon", "elemental", "fey", "fiend",
                  "giant", "humanoid", "monstrosity", "ooze", "plant", "undead"]
# VRGR/TCE print no alignment: "Medium Monstrosity (Shapechanger)", "Large or Huge Undead"
_SIZE_WORD = r"(?:tiny|small|medium|large|huge|gargantuan)"
_OR_SIZE = re.compile(rf"^or (?:{_SIZE_WORD}|smaller)\s+", re.I)
_BARE_SIZE_LINE = re.compile(
    rf"^{_SIZE_WORD}(?: or (?:{_SIZE_WORD}|smaller))? (?:swarm of {_SIZE_WORD} )?([a-z]+)(?: \([^)]*\))?\.?$", re.I)
_GLUED_SIZE = re.compile(r"^(Tiny|Small|Medium|Large|Huge|Gargantuan)(?=[A-Z])")
_GLUED_TYPE = re.compile(rf"^({_SIZE_WORD})(?=(?:{'|'.join(CREATURE_TYPES)})\b)", re.I)
_ALIGN_WORDS = ("lawful", "neutral", "chaotic", "good", "evil")
_ALIGN_SEP = re.compile(r"(?<=[A-Za-z)])\s*[.;]\s*(?=(?:typically|lawful|chaotic|neutral|unaligned|any alignment)\b)",
                        re.I)


def _spaced(t: str) -> str:
    """Restore the space OCR lost after the size word ('TinyMonstrosity', 'Tinyconstruct')."""
    return _GLUED_TYPE.sub(r"\1 ", _GLUED_SIZE.sub(r"\1 ", t.strip()))


def _split_alignment_word(w: str) -> str:
    """'neutralevil' -> 'neutral evil'; 'lawfulevi' -> 'lawful evil' (a last word clipped to three letters or more
    that starts exactly one alignment word). Any other token is returned unchanged."""
    low = w.lower()
    if low in _ALIGN_WORDS:
        return w
    for a in _ALIGN_WORDS:
        rest = low[len(a):]
        if low.startswith(a) and rest:
            full = [x for x in _ALIGN_WORDS if x.startswith(rest)]
            if rest in _ALIGN_WORDS or (len(rest) >= 3 and len(full) == 1):
                return f"{w[:len(a)]} {rest if rest in _ALIGN_WORDS else full[0]}"
    return w


def _norm_size_line(t: str) -> str:
    """The size/type/alignment line with OCR slips undone: a lost space after the size word or inside the
    alignment, a ';' or '.' where the comma belongs ('Small plant; unaligned')."""
    t = _spaced(t)
    if len(_split_top(t)) == 1:
        t = _ALIGN_SEP.sub(", ", t, count=1)
    parts = _split_top(t)
    if len(parts) > 1:
        tail = ", ".join(" ".join(_split_alignment_word(w) for w in p.split()) for p in parts[1:])
        t = f"{parts[0]}, {tail}"
    return t


def _singular(w: str) -> str:
    """'Monstrosities' -> 'monstrosity', 'Beasts' -> 'beast'; 'undead' stays."""
    w = w.lower()
    if w.endswith("ies"):
        return w[:-3] + "y"
    return w[:-1] if w.endswith("s") and w[:-1] in CREATURE_TYPES else w


def _is_size_line(t: str) -> bool:
    """"<Size> <type>, <alignment>" — not merely any line with "evil" in it ("Fire Giant of Evil Fire") —
    or the whole line "<Size> <creature type> (tags)" with no alignment at all."""
    t = _norm_size_line(t)
    if "," in t and ALIGN.search(t) and _size_of(t):
        return True
    m = _BARE_SIZE_LINE.match(_spaced(t))
    return bool(m) and bool(process.extractOne(_singular(m.group(1)), CREATURE_TYPES, scorer=fuzz.ratio,
                                               score_cutoff=_BARE_TYPE_MATCH))


def _is_ability_header(t: str) -> bool:
    """The STR DEX CON INT WIS CHA header, tolerating OCR noise ('INI', '1NT')."""
    t = t.strip(_HEADER_STRIP)
    return len(t.split()) == len(ABILITIES) and fuzz.ratio(t.upper(), _HEADER) >= _HEADER_MATCH


def _is_heading_caps(t: str) -> bool:
    return len(t) > _CAPS_MIN_LEN and t.upper() == t and bool(_CAPS_RUN.search(t)) and not _DIGIT.search(t)


_SMALL_WORDS = {"of", "the", "and", "to", "with", "a", "an", "in", "on", "or", "for", "from", "by", "at"}


def _title(s: str) -> str:
    """Title-case an OCR'd printed name ('GOBLIn BOss' -> 'Goblin Boss') without 'Giant'S' artefacts."""
    def word(w: str, first: bool) -> str:
        if not first and w.lower() in _SMALL_WORDS:
            return w.lower()
        return w[:1].upper() + w[1:].lower()

    out, first = [], True
    for tok in re.split(r"(\s+)", s.strip()):
        if tok.isspace() or not tok:
            out.append(tok)
            continue
        parts = re.split(r"([/\-(])", tok)
        for p in parts:
            out.append(p if p in "/-(" and p else word(p, first and p != ""))
            if p and p not in "/-(":
                first = False
    return "".join(out)


# ---------- locating stat blocks ----------
def _monster_starts(L: list[Line]) -> list[int]:
    """Index of the size/type/alignment line for each stat block (anchored on the Armor Class line)."""
    st: list[int] = []
    for i, l in enumerate(L):
        if has_label(l.text, AC_LABEL) and (not st or i - st[-1] > _START_GAP):
            for j in (i - before for before in _SIZE_LINE_BEFORE):
                if j >= 0 and _is_size_line(L[j].text):
                    st.append(j)
                    break
    return st


def _rel_heights(L: list[Line]) -> list[float]:
    by_page: dict[int, list[float]] = {}
    for l in L:
        by_page.setdefault(l.page, []).append(l.height)
    med = {p: statistics.median(h) or 1.0 for p, h in by_page.items()}
    return [l.height / med[l.page] for l in L]


def _pick_name(L: list[Line], rel: list[float], i: int) -> int | None:
    """Name = nearest large line above the size line on the same page and column (by position).

    The only fallback is a short capitalised line directly above; never a previous page.
    """
    z = L[i]
    # a heading touching the size line and taller than it is the name, whatever the page median
    # (BGG's big decorative quotes push a real heading under 1.2x the median)
    if i > 0:
        l = L[i - 1]
        gap = z.box[1] - l.box[3]
        overlap = min(l.box[2], z.box[2]) - max(l.box[0], z.box[0])
        if l.page == z.page and _TOUCH_GAP_MIN * z.height <= gap < _TOUCH_GAP_MAX * z.height and overlap > 0 \
                and l.height >= _TOUCH_TALLER * z.height and _heading_like(l.text):
            return i - 1
    best: tuple[float, int] | None = None
    for j in range(max(0, i - _NAME_SCAN), min(len(L), i + _NAME_SCAN)):
        l = L[j]
        if l.page != z.page or j == i or rel[j] < _NAME_REL or not _heading_like(l.text):
            continue
        gap = z.box[1] - l.box[3]
        overlap = min(l.box[2], z.box[2]) - max(l.box[0], z.box[0])
        if _TOUCH_GAP_MIN * z.height <= gap < _NAME_GAP_MAX * z.height and overlap > 0 \
                and (best is None or gap < best[0]):
            best = (gap, j)
    if best:
        return best[1]
    for j in range(i - 1, max(i - 1 - _NAME_FALLBACK, -1), -1):
        l = L[j]
        t = l.text
        if l.page == z.page and _heading_like(t) and not t.endswith(".") and not t[:1].islower():
            return j
    return None


def _heading_like(t: str) -> bool:
    """Short, starts with a letter (never a "—Bigby" quote attribution), not the alignment line."""
    t = t.strip()
    return bool(t) and t[0].isalpha() and len(t.split()) <= _HEADING_MAX_WORDS and not _is_size_line(t)


def _heading_lines(L: list[Line], rel: list[float], nj: int) -> list[int]:
    """The name line plus up to two lines directly above it that continue the same heading
    ("GITHYANKI SUPREME" over "COMMANDER"): same page and column, heading-sized, height within 20%,
    touching (no paragraph gap), short and not a sentence."""
    top = nj
    for _ in range(_CONT_LINES):
        k = top - 1
        if k < 0:
            break
        a, b = L[k], L[top]
        t = a.text.strip()
        if a.page != b.page or rel[k] < _NAME_REL or abs(a.height - b.height) > _CONT_HEIGHT * b.height:
            break
        if _is_size_line(t) or len(t.split()) > _HEADING_MAX_WORDS or t.endswith(_HEADING_NO_END) \
                or t[:1].islower():
            break
        gap = b.box[1] - a.box[3]
        overlap = min(a.box[2], b.box[2]) - max(a.box[0], b.box[0])
        if not (_TOUCH_GAP_MIN * b.height <= gap < _CONT_GAP_MAX * b.height and overlap > 0):
            break
        top = k
    return list(range(top, nj + 1))


# ---------- field conversion ----------
def _int(s: str | None) -> int | None:
    m = re.match(r"\s*(\d+)", fix_digits(s or ""))
    return int(m.group(1)) if m else None


def _split_top(s: str, sep: str = ",") -> list[str]:
    out, depth, cur = [], 0, ""
    for ch in s:
        depth += (ch == "(") - (ch == ")")
        if ch == sep and depth <= 0:
            out.append(cur.strip())
            cur = ""
        else:
            cur += ch
    if cur.strip():
        out.append(cur.strip())
    return out


def _alignment(s: str) -> list[str]:
    low = s.lower().strip().rstrip(".")
    if low == _UNALIGNED:
        return ["U"]
    if low == _ANY_ALIGNMENT:
        return ["A"]
    words = re.findall(r"[a-z]+", low)
    if words and all(w in _ALIGN_CODES for w in words) and len(words) <= 2:
        return [_ALIGN_CODES[w] for w in words]
    return [s.strip()] if s.strip() else []


def _type_field(head: str) -> str | dict:
    h = " ".join(head.split()[1:])
    h = _OR_SIZE.sub("", h)  # "Large or smaller construct"
    sw = _SWARM.match(h)
    if sw:
        return _singular(sw.group(2))  # schema allows no swarm-size key; the swarm wording stays in Parsed.text
    m = re.match(r"([A-Za-z\-]+)(?:\s*\((.*)\))?$", h)
    if not m:
        return h
    tags = [t.strip() for t in m.group(2).split(",")] if m.group(2) else []
    return {"type": m.group(1).lower(), "tags": tags} if tags else m.group(1).lower()


def _ac_field(raw: str) -> list:
    raw = fix_digits(raw)
    n = _int(raw)
    if n is None:
        return []
    m = re.match(r"\s*\d+\s*\((.*)\)", raw)
    if not m:
        return [n]
    inner = m.group(1).strip()
    if _AC_WITH.search(inner):
        return [{"ac": n, "condition": inner}]
    return [{"ac": n, "from": [p.strip() for p in inner.split(",") if p.strip()]}]


def _speed_field(raw: str) -> dict:
    out: dict = {}
    raw = fix_digits(raw)
    for part in _split_top(raw):
        m = _SPEED_PART.match(part)
        if not m:
            continue
        mode = (m.group(1) or _DEFAULT_SPEED).lower()
        out[mode] = int(m.group(2))
        if _HOVER in m.group(3).lower():
            out["canHover"] = True
    return out


def _bonus_map(raw: str, saves: bool) -> dict:
    out: dict = {}
    for part in _split_top(raw):
        m = re.match(r"([A-Za-z ]+?)\s*([+-]\s*\d+)$", fix_digits(part))
        if m:
            k = m.group(1).strip().lower()
            out[k[:3] if saves else k] = m.group(2).replace(" ", "")
    return out


def _damage_list(raw: str) -> list:
    res: list = []
    for grp in [g.strip() for g in raw.split(";") if g.strip()]:
        if _CONDITIONAL_DAMAGE.search(grp):
            m = _DAMAGE_NOTE.match(grp)
            kinds = m.group(1) if m else grp
            note = m.group(2) if m else ""
            res.append({"immune": [k.strip() for k in re.split(r",\s*(?:and\s+)?|\s+and\s+", kinds) if k.strip()],
                        "note": note, "cond": True})
        else:
            res.extend(k.strip() for k in grp.split(",") if k.strip())
    return res


def _simple_list(raw: str) -> list[str]:
    return [p.strip() for p in re.split(r",|;", raw) if p.strip()]


def _senses(raw: str) -> tuple[list[str], int | None]:
    raw = fix_digits(raw)
    passive = None
    out: list[str] = []
    for p in _simple_list(raw):
        m = _PASSIVE.match(p)
        if m:
            passive = int(m.group(1))
        else:
            out.append(p)
    return out, passive


def _split_entries(text: str) -> list[tuple[str | None, str]]:
    ms = list(_ENTRY.finditer(text))
    if not ms:
        return [(None, text)] if text else []
    res: list[tuple[str | None, str]] = []
    if ms[0].start() > 0:
        res.append((None, text[: ms[0].start()].strip()))
    for a, b in zip(ms, ms[1:] + [None]):
        res.append((a.group(1), text[a.end(): b.start() if b else len(text)].strip()))
    return res


# ---------- ability rows ----------
def _garbled_score(ones: str, sign: str, mod: str) -> tuple[int, int] | None:
    """The one score 1..30 ending in `ones` whose modifier is the printed one (None if not unique)."""
    m = int(f"{sign}{mod}")
    hits = [v for v in range(1, 31) if v % 10 == int(ones) and (v - 10) // 2 == m]
    return (hits[0], m) if len(hits) == 1 else None


def _ability_tokens(text: str) -> list[tuple[int, int, bool, str | None]]:
    out: list[tuple[int, int, bool, str | None]] = []
    for m in _ABILITY_TOKEN.finditer(text):
        if m.group(1) is not None:
            a, s, md = m.group(1), m.group(2), m.group(3)
            out.append((int(a), int(f"{s[-1:]}{md}"), bool(s), None))
        else:
            g = _garbled_score(m.group(4), m.group(5), m.group(6))
            if g:
                out.append((g[0], g[1], True,
                            f"score read {m.group(0)!r}, repaired to {g[0]} ({g[1]:+d}) from its printed modifier"))
    return out


def ability_pairs(lines: list[Line]) -> list[tuple[int, int, bool, str | None]]:
    """Six (score, modifier, signed, repair note) tuples read from the one or two lines after the STR..CHA header.

    A row may be split across two lines, so both lines are joined before matching.
    """
    for i, l in enumerate(lines):
        if _is_ability_header(l.text):
            joined = fix_digits(" ".join(x.text for x in lines[i + 1: i + 3]))
            pairs = _ability_tokens(joined)
            if len(pairs) >= 6:
                return pairs[:6]
            one = fix_digits(lines[i + 1].text) if i + 1 < len(lines) else ""
            return _ability_tokens(one)
    return []


def repair_abilities(pairs: list[tuple[int, int, bool, str | None]]) -> list[tuple[int, int, bool, str | None]]:
    """Fix the corroborated OCR misread: a leading 1 read as 7 (73 (+1) -> 13).

    Only when the score disagrees with its printed, signed modifier and swapping the leading 7 for 1
    gives a score whose modifier matches. When the modifier's own 1 was read as 7 too (73 (+7)), the pair
    is repaired only if swapping 7 -> 1 in both makes them agree. Anything else is left for the
    ability-modifiers check.
    """
    out: list[tuple[int, int, bool, str | None]] = []
    for k, (a, m, signed, note) in zip(ABILITIES, pairs):
        if signed and (a - 10) // 2 != m and len(str(a)) >= 2 and str(a).startswith("7"):
            r = int("1" + str(a)[1:])
            m2 = int(f"{'-' if m < 0 else '+'}{str(abs(m)).replace('7', '1')}")
            if 1 <= r <= 30 and (r - 10) // 2 == m:
                note = f"{k.upper()} read {a} ({m:+d}), repaired to {r}"
                a = r
            elif 1 <= r <= 30 and m2 != m and (r - 10) // 2 == m2:
                note = f"{k.upper()} read {a} ({m:+d}), repaired to {r} ({m2:+d})"
                a, m = r, m2
        elif signed and (a - 10) // 2 != m and "7" in str(abs(m)):
            # the modifier's 1 read as 7 (12 (+7), 9 (-7)): repaired only when the swap makes the score fit
            m2 = int(f"{'-' if m < 0 else '+'}{str(abs(m)).replace('7', '1')}")
            if (a - 10) // 2 == m2:
                note = f"{k.upper()} modifier read {a} ({m:+d}), repaired to {m2:+d}"
                m = m2
            elif note:
                note = f"{k.upper()} {note}"
        elif note:
            note = f"{k.upper()} {note}"
        out.append((a, m, signed, note))
    return out


def _challenge_pairs(lines: list[Line]) -> list[tuple[str, int]]:
    """Every '<cr> (<xp> XP)' printed in the Challenge line and its continuation line(s)."""
    out: list[tuple[str, int]] = []
    for i, l in enumerate(lines):
        if has_label(l.text, CHALLENGE_LABEL):
            j = i
            while j < len(lines) and j < i + _CHALLENGE_LINES:
                t = fix_digits(lines[j].text)
                if j > i and not _CR_CONT.match(t):
                    break
                out += [(c, int(x.replace(",", ""))) for c, x in _CR_XP.findall(t)]
                j += 1
            if out:
                return out
    return out


# ---------- the parser ----------
def section_key(t: str, sections: dict[str, str] = SECTIONS) -> str | None:
    """'Actions', 'Legendary Actions', ... (fuzzy: OCR damage tolerated) -> the body section key. `sections` is the
    printed vocabulary: SECTIONS for the 2014 block, SECTIONS_2024 for the 2024 one."""
    t = _SECTION_PAREN.sub("", t)
    if len(t.split()) <= _SECTION_MAX_WORDS and not t.endswith("."):
        hit = process.extractOne(t.lower(), list(sections), scorer=fuzz.ratio, score_cutoff=_SECTION_MATCH)
        return sections[hit[0]] if hit else None
    return None


def _leaves_block(L: list[Line], rel: list[float], j: int, end: int) -> bool:
    """After a paragraph-sized gap in the same column, a paragraph that cannot continue the stat block ends it.

    Every stat-block paragraph after the fields opens with a "Name." lead-in set flush with the block. A new
    sentence after a finished one, going on for two or more stacked lines, without one (EGW's adventure text
    below Yinra Emberwind) or with one indented like a host's paragraph (DMG "Golden Lions (Rare)." below the
    giant fly) belongs to the page, unless an attack or an Actions-style heading still follows on this page or
    the next (MM sets lore between a block's two columns).
    """
    if j == 0:
        return False
    a, b = L[j - 1], L[j]
    t = b.text.strip()
    med = b.height / rel[j] if rel[j] else b.height
    gap = b.box[1] - a.box[3]
    overlap = min(a.box[2], b.box[2]) - max(a.box[0], b.box[0])
    if a.page != b.page or overlap <= 0 or gap < _PARA_GAP * med:
        return False
    if section_key(a.text) or section_key(t) or _is_ability_header(t) or _PAIR.search(fix_digits(t)):
        return False
    # a sentence cut short by an OCR-dropped line or by art goes on: only a new sentence after a finished one
    if not t[:1].isupper() or not _SENTENCE_FINISH.search(a.text.strip()):
        return False
    # a paragraph goes on below its first line; a lone line (a running foot "166 GOBLINS") is page furniture
    c = L[j + 1] if j + 1 < len(L) else None
    if c is None or c.page != b.page or not _PARA_CONT_MIN * med <= c.box[1] - b.box[3] < _PARA_CONT_MAX * med \
            or min(b.box[2], c.box[2]) - max(b.box[0], c.box[0]) <= 0:
        return False
    if _LEAD_IN.match(t) and b.box[0] - a.box[0] < _LEAD_INDENT * b.height:
        return False
    # the block may go on in the next column after the page's text (MM: lore set between a block's halves)
    return not any(L[k].page <= b.page + _NEXT_PAGE and (_ATTACK.search(L[k].text) or section_key(L[k].text))
                   for k in range(j + 1, min(end, len(L))))


def _title_cased(t: str) -> bool:
    words = t.split()
    return bool(words) and all(w[:1].isupper() or w.lower() in _SMALL_WORDS for w in words) and words[0][:1].isupper()


def _running_foot(text: str) -> bool:
    """A page's running foot: a short line with no sentence end (a book title, a page number)."""
    t = text.strip()
    return len(t.split()) <= _FOOT_MAX_WORDS and not _FINISHED.search(t)


def _page_furniture(text: str) -> bool:
    """A page's running head or foot set in several words around a bar ("CHAPTER 2 | BESTIARY 255")."""
    t = text.strip()
    return bool(_CHAPTER_HEAD.fullmatch(t) or _BAR_HEAD.fullmatch(t))


def _without_page_furniture(L: list[Line], rel: list[float]) -> list[Line]:
    """The lines without the furniture a stat block that fills its column would swallow as its last words: a chapter
    foot, a thumb-tab letter ("S") of its own or merged into a row's end, and a running foot or page number on the
    page's lowest rows ("DEVILS", "14.7"). A line set large enough to end a block stays, so no block runs on."""
    bottom: dict[int, float] = {}
    for l in L:
        bottom[l.page] = max(bottom.get(l.page, 0.0), l.box[1])
    out = []
    for l, r in zip(L, rel):
        t = l.text.strip()
        if _page_furniture(t) or _CHAPTER_FOOT.fullmatch(t):
            continue
        if _THUMB_TAB.fullmatch(t):
            continue
        if l.box[1] >= bottom[l.page] - _FOOT_ROWS * l.height and r <= _FOOT_REL_MAX and not section_key(t) and (
                _PAGE_NUMBER.fullmatch(t)
                or (_running_foot(t) and _is_heading_caps(_FOOT_NUMBER.sub("", t)))):
            continue
        if len(l.frags) > 1:
            a, b = l.frags[-2], l.frags[-1]
            if _THUMB_TAB.fullmatch(b.text.strip()) and b.box[0] - a.box[2] >= _TAB_GAP * l.height:
                l = replace(l, text=" ".join(f.text for f in l.frags[:-1]), frags=l.frags[:-1])
        out.append(l)
    return out


def _starts_next_entity(L: list[Line], rel: list[float], j: int, has_entries: bool, end: int) -> bool:
    """At the top of the next page, text that cannot belong to the finished block ends it.

    Three shapes: an epigraph quote; a title-cased heading right after a finished sentence (within a page the
    same shape is a block's own sub-heading, "Regional Effects" or "Mythic Actions", so only a page break counts);
    and a new paragraph with no "Name." lead-in, no attack or Actions heading following before the next block
    (lore set between a block's two halves is followed by one; lore that precedes the next block is not).

    The detached text goes to the section reader (ERLW: "Replicate Magic Item" follows the Homunculus Servant's
    last reaction in the next column).
    """
    t = L[j].text.strip()
    if not has_entries or j == 0 or L[j - 1].page == L[j].page:
        return False
    k = j - 1
    while k > 0 and L[k - 1].page == L[k].page and (_running_foot(L[k].text) or _page_furniture(L[k].text)):
        k -= 1  # a running foot ("LYCANTHROPES", "210:") sits between the block's last line and the next page
    # a stray margin glyph fused to the last line ("... with her. H") must not make a finished sentence look unfinished
    finished = bool(_FINISHED.search(_MARGIN_GLYPH.sub("", L[k].text.strip())))
    if finished and t[:1] in _EPIGRAPH_QUOTES:
        return True  # an epigraph quote opens what follows; it is no part of the finished block
    if finished and t[:1].islower() and L[k].page != L[j].page:
        return True  # a finished sentence, then a line in lower case at the top of the next page: the tail of other text
        # (lore set in the other column, its words carried over the page), not the block's own
    if finished and t[:1].isupper() and not _LEAD_IN.match(t) and j + 1 < len(L) and L[j + 1].page == L[j].page \
            and not any(_ATTACK.search(L[k].text) or section_key(L[k].text) not in (None, LAIR_SECTION)
                         for k in range(j + 1, min(end, len(L)))):
        return True
    if not _heading_like(t) or t[-1] in _HEADING_END_PUNCT or not _title_cased(t) \
            or len(t.split()) < _NEXT_HEADING_MIN_WORDS:
        return False
    if any(_is_size_line(L[k].text) for k in range(j + 1, min(j + 1 + _NEXT_SIZE_LINES, len(L)))):
        return False  # the next stat block's own name: its start already bounds this block
    # (a spell list ends without a full stop: a heading set large still ends the block, ftd Crystal Dragon Wyrmling)
    return finished or rel[j] >= _NAME_REL


def _squash(t: str) -> str:
    return re.sub(r"[^a-z0-9]+", "", t.lower())


def hp_field(raw: str) -> dict | None:
    """{"average", "formula"} of a Hit Points value ("110 (13d8 + 52)"), None when no average is readable."""
    hpm = re.match(r"\s*(\d+)[:;.,]?(?:\s*\(([^)]*)\))?", fix_digits(raw))
    if not hpm:
        return None
    hp: dict = {"average": int(hpm.group(1))}
    if hpm.group(2):
        formula = re.sub(r"(?<![0-9A-Za-z])T(?=d\d)", "1", re.sub(r"\s+", "", hpm.group(2))).replace("~", "-")
        hp["formula"] = re.sub(r"\s*([+-])\s*", r" \1 ", formula)
    return hp


def body_fields(body: dict[str, list[str]]) -> dict:
    """The entry lists (trait, action, bonus, reaction, legendary, lair) of the text lines gathered per section."""
    fields: dict = {}
    for sec_name, texts in body.items():
        if not texts:
            continue
        entries = _split_entries(join_text(texts))
        if sec_name == LAIR_SECTION:
            fields["lair"] = [t for _, t in entries]
            continue
        out: list[dict] = []
        header: list[str] = []
        for nm, tx in entries:
            if nm is None:
                if out:
                    out[-1]["entries"][0] = f'{out[-1]["entries"][0]} {tx}'.strip()
                elif sec_name == LEGENDARY_SECTION:
                    header.append(tx)
                else:
                    out.append({"name": "", "entries": [tx]})
            else:
                out.append({"name": nm, "entries": [tx]})
        if sec_name == LEGENDARY_SECTION and header:
            fields["legendaryHeader"] = header
        if out:
            fields[sec_name] = out
    return fields


# public names of the field readers the 2024 layout shares
size_of = _size_of
is_size_line = _is_size_line
norm_size_line = _norm_size_line
title_case = _title
split_top = _split_top
alignment_field = _alignment
type_field = _type_field
ac_field = _ac_field
speed_field = _speed_field
bonus_map = _bonus_map
damage_list = _damage_list
simple_list = _simple_list
senses_field = _senses
after_label = _after_label


def _parse_block(L: list[Line], rel: list[float], i: int, nj: int | None, end: int) -> Parsed:
    st_line = _norm_size_line(L[i].text)
    # first comma outside parentheses separates "size type (tags)" from alignment
    parts = _split_top(st_line)
    head = parts[0] if parts else st_line
    align = ", ".join(parts[1:]) if len(parts) > 1 else ""
    size = _size_of(st_line)
    name = _title(" ".join(L[k].text for k in _heading_lines(L, rel, nj))) if nj is not None else ""
    nj = _heading_lines(L, rel, nj)[0] if nj is not None else None

    j = i + 1
    cur: str | None = None
    vals: dict[str, str] = {}
    abil_done = 0
    ended = False
    while j < end:
        t = L[j].text
        f = next((f for f in FIELDS if has_label(t, f)), None)
        if not f and _leaves_block(L, rel, j, end):
            ended = True
            break
        if not f and cur and cur != CHALLENGE_LABEL and _ENTRY.match(t):
            break  # header fields stop at the first entry lead-in: a trait never lands in "Languages"
        if f and not (f == SPEED_LABEL and SPEED_LABEL in vals) and f not in vals:
            cur = f
            vals[f] = _after_label(t, f)
            if f == CHALLENGE_LABEL:
                j += 1
                while j < end and _CR_CONT.match(fix_digits(L[j].text)):
                    vals[f] += " " + L[j].text
                    j += 1
                break
        elif _is_ability_header(t):
            cur = None
            abil_done = 1
        elif abil_done == 1 and _PAIR.search(fix_digits(t)):
            cur = None
            if len(_PAIR.findall(fix_digits(t))) >= 6:
                abil_done = 2
        elif cur and cur != CHALLENGE_LABEL:
            vals[cur] += " " + t
        j += 1
    stat_end = j

    body: dict[str, list[str]] = {key: [] for key in BODY_SECTIONS}
    sec = TRAIT_SECTION
    while j < end and not ended:
        t = L[j].text
        key = section_key(t)
        if key:
            sec = key
        elif _is_heading_caps(t) and rel[j] > _HEADING_REL and len(t.split()) <= _BODY_HEADING_MAX_WORDS:
            break
        elif name and any(body.values()) and rel[j] > _HEADING_REL and _squash(t) == _squash(name):
            break  # the creature's own name again, set as a heading: the lore under it (bgg Runic Colossus) is no block text
        elif _leaves_block(L, rel, j, end) or _starts_next_entity(L, rel, j, any(body.values()), end):
            break
        elif any(body.values()) and has_label(t, AC_LABEL) and _AC_LINE.match(t):
            # (a wrapped lore phrase "Armor Class, hit points" is no header)
            # a second header inside the body is the next block's: its garbled name and size lines stay out too
            for _ in range(_NAME_SCRAP_LINES):
                if body[sec] and j - 1 > stat_end and len(L[j - 1].text.split()) <= _HEADING_MAX_WORDS \
                        and not L[j - 1].text.rstrip().endswith("."):
                    body[sec].pop()
                    j -= 1
            break
        else:
            body[sec].append(t)
        j += 1
    # the next block's name is often set twice (over the art and over the stat block); the first copy is not ours
    if j == end < len(L) and body[sec] and j - 1 > stat_end and L[j - 1].text == body[sec][-1] \
            and len(L[j - 1].text.split()) <= _HEADING_MAX_WORDS and not L[j - 1].text.rstrip().endswith(".") \
            and fuzz.ratio(_squash(L[j - 1].text), _squash(L[end].text)) >= _NAME_REPEAT_MATCH:
        body[sec].pop()
        j -= 1
    last = j

    fields: dict = {"size": [SIZE_CODE[size]] if size else [], "type": _type_field(head)}
    if align:
        fields["alignment"] = _alignment(align)
    ac = _ac_field(vals.get(AC_LABEL, ""))
    if ac:
        fields["ac"] = ac
    hp = hp_field(vals.get(HP_LABEL, ""))
    if hp:
        fields["hp"] = hp
    sp = _speed_field(vals.get(SPEED_LABEL, ""))
    if sp:
        fields["speed"] = sp
    pairs = repair_abilities(ability_pairs(L[i:stat_end]))
    if len(pairs) == 6:
        for k, (score, _mod, _signed, _note) in zip(ABILITIES, pairs):
            fields[k] = score
    if SAVES_LABEL in vals:
        fields["save"] = _bonus_map(vals[SAVES_LABEL], True)
    if SKILLS_LABEL in vals:
        fields["skill"] = _bonus_map(vals[SKILLS_LABEL], False)
    for key, label in (("vulnerable", VULNERABLE_LABEL), ("resist", RESIST_LABEL), ("immune", IMMUNE_LABEL)):
        if label in vals:
            fields[key] = _damage_list(vals[label])
    if CONDITION_IMMUNE_LABEL in vals:
        fields["conditionImmune"] = _simple_list(vals[CONDITION_IMMUNE_LABEL])
    if SENSES_LABEL in vals:
        sn, passive = _senses(vals[SENSES_LABEL])
        if sn:
            fields["senses"] = sn
        if passive is not None:
            fields["passive"] = passive
    if LANGUAGES_LABEL in vals:
        langs = _simple_list(vals[LANGUAGES_LABEL])
        if langs and langs != ["-"]:
            fields["languages"] = langs
    crm = _CR_VALUE.match(fix_digits(vals.get(CHALLENGE_LABEL, "")))
    if crm:
        fields["cr"] = crm.group(1)
    else:
        fields["cr"] = ""

    fields.update(body_fields(body))

    block = L[(nj if nj is not None else i): last]
    return Parsed(type=EntityType.MONSTER, name=name, fields=fields,
                  text="\n".join(l.text for l in block), lines=block)


def _expand_variants(p: Parsed) -> list[Parsed]:
    """A stat block whose Challenge line lists several CRs ('1 (200 XP) for a red, orange, or yellow
    faerie dragon; 2 (450 XP) for a green, ...') becomes one Parsed per listed colour."""
    pairs = _challenge_pairs(p.lines)
    ch_text = ""
    for i, l in enumerate(p.lines):
        if l.text.lower().startswith(CHALLENGE_LABEL.lower()):
            cont = [l.text]
            for x in p.lines[i + 1: i + _CHALLENGE_LINES]:
                if not _CR_CONT.match(fix_digits(x.text)):
                    break
                cont.append(x.text)
            ch_text = fix_digits(" ".join(cont))
            break
    segs = _VARIANT_SEGS.findall(ch_text)
    if len(pairs) < 2 or not segs or not p.name:
        return [p]
    out: list[Parsed] = []
    for cr, seg in segs:
        toks = [t.strip() for t in _VARIANT_SPLIT.split(seg) if t.strip()]
        colours = [t.split()[0] for t in toks[:-1]]
        last = toks[-1].split()
        colours.append(last[0])
        for c in colours:
            v = Parsed(type=EntityType.MONSTER, name=f"{p.name} ({c.title()})", fields=deepcopy(p.fields),
                       text=p.text, lines=p.lines, variant_of=p.name)
            v.fields["cr"] = cr
            out.append(v)
    return out or [p]


@dataclass
class MonsterSpan:
    """One stat block found in the book: its lines `L[start:end]`, anchored at the size line `start`; `name_at` is
    the index of its name line (None when no heading was found) and `rel` the lines' heights over the page median."""
    L: list[Line]
    rel: list[float]
    start: int
    name_at: int | None
    end: int


def find_monsters(lines: list[Line]) -> list[MonsterSpan]:
    """Every stat block in `lines` (reading order, pages concatenated).

    A sideways art credit is taken out first: its box is far taller than a line, so it read as a heading and ended the
    block in the middle of a sentence (scc Daemogoth, erlw Bone Knight)."""
    from .charcommon import without_art_credits  # charcommon imports this module

    L = without_art_credits(lines)
    L = _without_page_furniture(L, _rel_heights(L))
    st = _monster_starts(L)
    rel = _rel_heights(L)
    spans: list[MonsterSpan] = []
    for k, i in enumerate(st):
        nj = _pick_name(L, rel, i)
        end = len(L)
        if k + 1 < len(st):
            nn = _pick_name(L, rel, st[k + 1])
            nn = _heading_lines(L, rel, nn)[0] if nn is not None else None
            end = nn if nn is not None and i < nn < st[k + 1] else st[k + 1]
        spans.append(MonsterSpan(L, rel, i, nj, end))
    return spans


def read_monster(span: MonsterSpan) -> list[Parsed]:
    """The stat block as one monster, or one per colour its Challenge line lists; each carries its checks."""
    out: list[Parsed] = []
    for p in _expand_variants(_parse_block(span.L, span.rel, span.start, span.name_at, span.end)):
        p.checks = monster_checks(p)
        out.append(p)
    return out


def parse_monsters(lines: list[Line]) -> list[Parsed]:
    """Parse every stat block found in `lines` (reading order, pages concatenated)."""
    from ..layouts import parse_as  # layouts import this module

    return parse_as(EntityType.MONSTER, lines)


# ---------- checks ----------
# game-mechanics vocabulary: the dice, DCs, attack rolls, durations and plain rules words that every trait, action and
# spell list of a stat block carries somewhere; neighbouring lore prose almost never does
_MECHANICS = re.compile(
    r"\d+d\d+|\bDC \d+|\bAttack\b|\bsaving throw|\bto hit\b|\bHit:|\(\d[\d,]* XP\)|\bRecharge|\bat will\b|\d/day"
    r"|\bslots?\b|\bbonus actions?\b|\bCosts? \d+ Actions?\b|\b\d+[ -]?(?:feet|foot|ft\.?|minutes?|hours?|rounds?|days?)\b"
    r"|\badvantage\b|\bdamage\b|\bhit points?\b|\btarget\b|\bspell\b|\bturn\b|\bactions?\b|\bprone\b|\bparalyzed\b"
    r"|\bcharmed\b|\bpolymorph|\bcondition\b", re.I)
_SENTENCE_END = re.compile(r"[.!?)\"]\s*$")
TAIL_LINES = 12  # prose lines past the stat block that fail the check; a real entry is never this long without rules words


def stat_block_tail(lines: list[Line]) -> tuple[int, str]:
    """(count, first line) of the prose that follows the stat block's last rules text, or (0, "").

    Two signs of the neighbouring column's lore (or the next section) inside the block's lines, both counted
    from the Challenge line on: TAIL_LINES or more lines after the last line with rules vocabulary (and the rest
    of its sentence), or a run of TAIL_LINES lines with no rules vocabulary at all (the lore is followed by rules
    text of its own: a dracolich template below the Doppelganger). The text is never cut: a real entry resumes
    after a column break or an OCR-dropped line, so only the check fails.
    """
    t = [l.text for l in lines]
    start = next((i for i, x in enumerate(t) if has_label(x, "Challenge")), None)
    if start is None:
        return 0, ""
    mech = [bool(_MECHANICS.search(x)) for x in t]
    found: list[tuple[int, str]] = []
    last = max((i for i in range(start + 1, len(t)) if mech[i]), default=None)
    if last is not None:
        k = last
        while k + 1 < len(t) and (not _SENTENCE_END.search(t[k].strip()) or (
                len(t[k + 1]) <= 35 and t[k + 1][:1].islower() and t[k + 1].rstrip().endswith("."))):
            k += 1
        if len(t) - k - 1 >= TAIL_LINES:
            found.append((len(t) - k - 1, t[k + 1].strip()))
    for i in range(start + 1, len(t) - TAIL_LINES + 1):
        if not any(mech[i: i + TAIL_LINES]):
            found.append((len(t) - i, t[i].strip()))
            break
    return max(found) if found else (0, "")


def monster_checks(p: Parsed) -> list[Check]:
    f = p.fields
    hp = f.get("hp") or {}
    cr = f.get("cr") or ""
    pairs = repair_abilities(ability_pairs(p.lines))
    checks: list[Check] = []

    def req(name: str, ok: bool, what: str) -> None:
        checks.append(Check(name, ok, "" if ok else f"{what} missing"))

    req("abilities-present", all(isinstance(f.get(a), int) for a in ABILITIES), "ability scores")
    req("ac-present", bool(f.get("ac")), "armor class")
    req("hp-present", "average" in hp, "hit points")
    req("cr-present", bool(cr), "challenge rating")
    req("speed-present", bool(f.get("speed")), "speed")
    checks.append(hp_dice_check(hp.get("average"), hp.get("formula")))
    checks.append(hp_con_check(hp.get("formula"), f.get("con")))
    checks.append(Check("cr-legal", cr in _LEGAL_CR, "" if cr in _LEGAL_CR else f"{cr!r} is not a legal CR"))

    xps = [x for c, x in _challenge_pairs(p.lines) if c == cr]
    exp = XP_BY_CR.get(cr)
    if exp is None or not xps:
        checks.append(Check("xp-matches-cr", False, f"no printed XP found for CR {cr!r}"))
    else:
        ok = xps[0] == exp or (cr == "0" and xps[0] == 10)
        checks.append(Check("xp-matches-cr", ok, "" if ok else f"CR {cr} is {exp} XP, printed {xps[0]}"))

    # an unreadable sign ("5(3)") is accepted when the magnitude matches the score
    bad = [f"{a} ({m:+d})" for a, m, signed, _n in pairs
           if not 1 <= a <= 30 or ((a - 10) // 2 != m and (signed or abs((a - 10) // 2) != abs(m)))]
    if len(pairs) < 6:
        checks.append(Check("ability-modifiers", False, "fewer than six score/modifier pairs"))
    else:
        checks.append(Check("ability-modifiers", not bad,
                            "" if not bad else "score/modifier mismatch: " + ", ".join(bad)))
    checks += [Check("ability-repaired", True, n) for *_x, n in pairs if n]
    n_tail, first = stat_block_tail(p.lines)
    checks.append(Check("stat-block-tail", not n_tail, "" if not n_tail else
                        f"{n_tail} lines of prose follow the stat block, from {first!r}"))
    return checks
