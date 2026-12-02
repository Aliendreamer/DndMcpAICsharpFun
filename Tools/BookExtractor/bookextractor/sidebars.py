"""Text no entity holds, printed after a stat block: a boxed sidebar the section reader strips, lore a stop rule
(`_starts_next_entity`, `_running_foot`, the interleave cut, the second-header break) cut off the block's tail.

The stat block used to swallow it by accident. Kept now as a Lore entity of its own, failing `sidebar-detached` so it
goes to review: never dropped in silence, never glued back into the block. A headingless quote box or epigraph (the
design's D3 #5: left out) and the art text `drop_art` recognises stay out."""
from __future__ import annotations

import re
import statistics
from dataclasses import dataclass

from .entity_types import EntityType
from .checks import Check
from .model import Line
from .parsers import ParseContext, Parsed
from .parsers.charcommon import PAGE_NO, RUNNING_HEAD, prose_entries
from .parsers.sections import drop_art, drop_pull_quotes, heading_words, prose

PAGES_AFTER = 3  # a sidebar is looked for on the pages of a stat block and the ones after it (the block ran on)
MIN_LINE = 30  # a printed line this long is content, not a label or a page number
_CHAPTER_TITLE = re.compile(r"(?i)^(?:ch[a-z]{4,7}|appendix|part)\s+\w+\s*:")  # a title, not the running head "CHAPTER 6 | ..."
_FRAGMENT = 120  # a run this short beside a margin note is a stray line of the note
_QUOTE_START = ("\"", "“", "‘", "—", "–")


@dataclass
class _Run:
    lines: list[Line]


def quote_box(lines: list[Line]) -> bool:
    """A headingless quote box or epigraph: opens with a quotation mark or a dash, ends in a closing quote, or is set
    in capitals (small-caps OCR: "ADVENTURERS LOYAL ..."), with no heading over it. The capitals test never fires on
    a run that goes on into lower-case prose: a chapter's drop-cap opening is set in small caps too."""
    text = " ".join(l.text.strip() for l in lines)
    if text.startswith(_QUOTE_START) or text.endswith(("\u201d", "\"")):
        return True
    if any(prose(l.text) for l in lines):
        return False
    letters = [c for c in text if c.isalpha()]
    return len(letters) > 8 and sum(c.isupper() for c in letters) >= 0.35 * len(letters)


def _name(L: list[Line], heads: int, previous_name) -> str:
    """The box's own heading, else its first line when that opens a sentence, else "<previous entity> sidebar"."""
    first = L[0].text.strip()
    if heads:
        return first
    if first[:1].isupper():
        return " ".join(re.sub(r"[.,;:!?\"]+$", "", first).split()[:8])
    return f"{previous_name(L[0])} sidebar"


def left_out_art(lines: list[Line], ctx: ParseContext) -> list[Line]:
    """The lines `drop_art` takes out that are art or a margin note: set taller than the text (a handwritten note), or
    no prose (a map label, a picture's words). A prose line set in from the edge after a gap is a chapter's drop-cap
    opening, not art: it is no exemption."""
    kept = {id(l) for l in drop_art(lines, ctx)}
    openers = {n for n in {l.page for l in lines}  # a chapter's first page: its text is the chapter's, not art
               if any(_CHAPTER_TITLE.match(x.text.strip()) for x in getattr(ctx.pages.get(n), "lines", ()))}
    dropped = [i for i, l in enumerate(lines) if id(l) not in kept and l.page not in openers]
    out: list[Line] = []
    i = 0
    while i < len(dropped):
        j = i
        while j + 1 < len(dropped) and dropped[j + 1] == dropped[j] + 1:
            j += 1
        run = [lines[k] for k in dropped[i:j + 1]]
        nxt = lines[dropped[j] + 1] if dropped[j] + 1 < len(lines) else None
        # a run set in from the edge whose last line stops mid-sentence and which the kept text carries on in lower
        # case, directly beneath and out at the margin, is a paragraph's drop-cap opening (it flows on), not a note
        flows = (nxt is not None and id(nxt) in kept and nxt.page == run[-1].page and nxt.text.strip()[:1].islower()
                 and not run[-1].text.rstrip().endswith((".", "!", "?", "\"", "\u201d")) and any(prose(l.text) for l in run)
                 and -0.3 * nxt.height <= nxt.box[1] - run[-1].box[3] <= 1.2 * nxt.height
                 and nxt.box[0] <= run[-1].box[0] + 0.3 * nxt.height)
        if not flows and not _drop_cap_opening(run):  # (a section's drop-cap opening is no art: the keep-all net holds it)
            out += run
        i = j + 1
    return out


_PERSON = re.compile(r"[A-Z][A-Za-z']+(?: [A-Z][a-z']+)?")  # a commentator's name; an epigraph's attribution is not
_SIGNATURE = re.compile(r"^[-\u2014\u2013]+\s*(\S.*)$")
_LARGE_PAGE = 1.6  # a page whose own text (asides aside) is this many times the book's median line is set in large type (ggr p6: 1.8; bgg pages with a scaled side box: up to 1.5)
_NOTE_SHARE = 0.4  # a page whose "notes" are more than this share of its text is a letter or a foreword, not a margin


@dataclass
class Note:
    lines: list[Line]
    by: str | None
    text: str
    signature: Line | None = None  # the dash line (kept out of `text`)

    @property
    def page(self) -> int:
        return self.lines[0].page

    def as_dict(self) -> dict:
        return {"by": self.by, "text": self.text, "page": self.page}


def _join(texts: list[str]) -> str:
    out = ""
    for t in texts:
        out = out[:-1] + t if out.endswith("-") and t[:1].islower() else (f"{out} {t}" if out else t)
    return out


def _epigraph(run: list[Line]) -> bool:
    """An epigraph or quote box, which is no aside: a quote box, or text set mostly in capitals even through OCR
    casing noise ("ThE teMple IVAS strewn WiTH BODy pARTS"), where an aside's own letters are almost all lower case."""
    if quote_box(run):
        return True
    ratios = []
    for l in run:
        letters = [c for c in l.text if c.isalpha()]
        if len(letters) > 3:
            ratios.append(sum(c.isupper() for c in letters) / len(letters))
    # every line must lean to capitals, not just the first, and on average: a drop-cap opening is no epigraph
    return bool(ratios) and min(ratios) >= 0.1 and sum(ratios) / len(ratios) >= 0.25


def _large_type_page(lines: list[Line], ctx: ParseContext) -> bool:
    """The page's median line is much taller than the book's: a foreword or letter, not a column with a margin."""
    book = ctx.cache.get("line_height_median")
    if book is None:
        book = ctx.cache["line_height_median"] = statistics.median(
            l.height for pg in ctx.pages.values() for l in getattr(pg, "lines", ()) if l.height) if ctx.pages else 0
    return bool(book) and statistics.median(l.height for l in lines) > _LARGE_PAGE * book


def _drop_cap_opening(run: list[Line]) -> bool:
    """A chapter's or section's opening: its first line is set in capitals (the drop cap took the first letter) and the
    lines after it are plain lower-case prose. It is no aside and no epigraph; whichever entity owns it holds it."""
    first = [c for c in run[0].text if c.isalpha()]
    rest = [c for x in run[1:] for c in x.text if c.isalpha()]
    return (len(run) > 1 and len(first) > 8 and sum(c.isupper() for c in first) >= 0.8 * len(first)
            and bool(rest) and sum(c.isupper() for c in rest) <= 0.1 * len(rest))


def _signature_below(run: list[Line], full: list[Line], lines: list[Line], at: dict, ids: set) -> tuple[list[Line], Line | None]:
    """A signature line set below the box, too small to be read as part of it: (the box's last-word fragments, the
    signature). The fragments ("kettte") are kept only when a signature follows right after: it is the box's end."""
    k = at[id(full[-1])] + 1
    tail: list[Line] = []
    while k < len(lines) and len(tail) < 3 and id(lines[k]) not in ids and lines[k].page == run[-1].page \
            and len(lines[k].text.strip()) <= 70 and not _SIGNATURE.match(lines[k].text.strip()):
        tail.append(lines[k])
        k += 1
    if k < len(lines) and id(lines[k]) not in ids and _SIGNATURE.match(lines[k].text.strip()) \
            and lines[k].page == run[-1].page and len(lines[k].text.strip()) <= 40:
        return tail, lines[k]
    return [], None


def _signed_box(run: list[Line], full: list[Line], lines: list[Line], at: dict, ids: set) -> bool:
    """A box a commentator signed is a note whatever its capitals (OCR sets a hand-set letter in noisy capitals: mtf p5,
    "-QORT"): a quote box (quotation marks, no prose) is not, and neither is an attribution that is no one's name."""
    if quote_box(run) or len(run) < 3:
        return False
    tail, sig = _signature_below(run, full, lines, at, ids)
    last = _SIGNATURE.match(run[-1].text.strip())
    by = _SIGNATURE.match(sig.text.strip()).group(1).strip() if sig is not None else (last.group(1).strip() if last else None)
    return by is not None and bool(_PERSON.fullmatch(by))


def _between(l: Line, tall_lines: list[Line], page_lines: list[Line]) -> bool:
    """A smaller line (a letter's "yours in reason,") right under a tall line of the box and right above a line set
    larger than itself (the signer's name), a line's gap each way."""
    above = [t for t in tall_lines if 0 <= l.box[1] - t.box[3] <= 1.5 * l.height and t.box[0] <= l.box[2] and t.box[2] >= l.box[0]]
    below = [t for t in page_lines if t is not l and 0 <= t.box[1] - l.box[3] <= 1.5 * l.height and t.height > 1.2 * l.height
             and t.box[0] <= l.box[2] and t.box[2] >= l.box[0]]
    return bool(above and below)


def _box_fragments(lines: list[Line], tall: set[int]) -> set[int]:
    """Lines of a hand-set box that the pull-quote rule left out because the OCR read them smaller (xge p126: "when minions
    come back from", "minions", "where"): by the box's geometry, a line inside the column of a chain of tall lines, between
    two of them, or right above or below the chain and set taller than the page's text, belongs to the box. Body text
    wider than the column never joins."""
    out: set[int] = set()
    by_page: dict[int, list[Line]] = {}
    for l in lines:
        by_page.setdefault(l.page, []).append(l)
    for pl in by_page.values():
        t = sorted((l for l in pl if id(l) in tall), key=lambda l: l.box[1])
        if not t:
            continue
        t_sorted = t
        rest = [l.height for l in pl if id(l) not in tall]
        body = statistics.median(rest) if rest else 0
        chains: list[list[Line]] = []
        for l in t:
            if chains and l.box[1] - max(x.box[3] for x in chains[-1]) <= 1.5 * l.height \
                    and l.box[0] < max(x.box[2] for x in chains[-1]) and l.box[2] > min(x.box[0] for x in chains[-1]):
                chains[-1].append(l)
            else:
                chains.append([l])
        for ch in chains:
            x0, x1 = min(x.box[0] for x in ch), max(x.box[2] for x in ch)
            top, bottom = min(x.box[1] for x in ch), max(x.box[3] for x in ch)
            slack = 0.1 * (x1 - x0)
            cand = [l for l in pl if id(l) not in tall and l.box[0] >= x0 - slack and l.box[2] <= x1 + slack
                    and not PAGE_NO.fullmatch(l.text.strip()) and not RUNNING_HEAD.match(l.text.strip())
                    and not _SIGNATURE.match(l.text.strip())]  # (a signature ends its box: it is not a fragment of it)
            grew = True
            while grew:
                grew = False
                for l in cand:
                    if id(l) in out:
                        continue
                    inside = top <= l.box[1] and l.box[3] <= bottom or _between(l, t_sorted, pl)
                    near = (l.box[1] - bottom <= 1.5 * l.height and l.box[1] >= bottom - l.height) or \
                           (top - l.box[3] <= 1.5 * l.height and l.box[3] <= top + l.height)
                    if inside or (near and body and l.height > 1.1 * body):
                        out.add(id(l))
                        top, bottom = min(top, l.box[1]), max(bottom, l.box[3])
                        grew = True
    return out


def margin_notes(lines: list[Line], ctx: ParseContext, held=lambda line: False,
                 left_lines: list[Line] | None = None, openings: list[list[Line]] | None = None) -> list[Note]:
    """The writers' margin notes of a page (Bigby's and Diancastra's asides, Mordenkainen's notes): the blocks of tall,
    hand-set prose that the pull-quote rule takes out of the column, each a box of its own. A dash line right under a
    box is its signature (`by`) and is not part of the text, whether or not an entity claimed or glued it in. Epigraphs
    and quote boxes, captions (no prose), and a page that is mostly such text are no notes: the lines of an epigraph or a
    caption are appended to `left_lines`. Inset prose (a chapter's opening, rules text, table cells) is no note."""
    openers = {n for n in {l.page for l in lines}
               if any(_CHAPTER_TITLE.match(x.text.strip()) for x in getattr(ctx.pages.get(n), "lines", ()))}
    # the first line of a page is read as a heading by the pull-quote rule: re-read the page with none, so a note
    # that opens the page (bgg p127) is the whole box
    tall = {id(l) for l in lines} - {id(l) for l in drop_pull_quotes(lines, 0)} - {id(l) for l in lines if l.page in openers}
    tall |= _box_fragments(lines, tall)
    art = [l for l in lines if id(l) in tall]
    ids = {id(l) for l in art}
    gone = {id(l) for l in art if held(l)}  # glued into an entity's text: it keeps them, the box's rest is the note
    page_chars = sum(len(l.text) for l in lines)
    if not art or sum(len(l.text) for l in art) > _NOTE_SHARE * max(page_chars, 1):
        return []
    rest = [l for l in lines if id(l) not in ids]  # (the page's own text: the asides are the tall lines, not the page)
    if rest and _large_type_page(rest, ctx):
        return []  # a page set in larger type than the book throughout (a foreword's letter) has no margin
    at = {id(l): i for i, l in enumerate(lines)}
    notes: list[Note] = []
    run: list[Line] = []
    skipped = False
    for l in [*lines, None]:
        if l is not None and run and id(l) not in ids and l.page == run[-1].page \
                and (l.box[2] < min(x.box[0] for x in run) or l.box[0] > max(x.box[2] for x in run)):
            skipped = True  # a line of the other column, read between the box's lines (vrgr p9): the box goes on
            continue
        if l is not None and id(l) in ids and (not run or l.page == run[-1].page) \
                and not (skipped and run and l.box[1] - run[-1].box[3] > 2.5 * l.height):
            run.append(l)
            skipped = False
            continue
        skipped = False
        full = run
        run = [x for x in run if id(x) not in gone]
        if full and not run:
            # the whole tall box is glued into an entity, but its last words and its signature are not (bgg p187:
            # "Excellent. But these trolls are loathsome." -Diancastra): those lines are the note
            k = at[id(full[-1])] + 1
            tail = []
            while k < len(lines) and len(tail) < 3 and id(lines[k]) not in ids and lines[k].page == full[-1].page \
                    and len(lines[k].text.strip()) <= 70 and not _SIGNATURE.match(lines[k].text.strip()) \
                    and not held(lines[k]):
                tail.append(lines[k])
                k += 1
            if tail and k < len(lines) and _SIGNATURE.match(lines[k].text.strip()) and lines[k].page == full[-1].page \
                    and len(lines[k].text.strip()) <= 40 and any(prose(x.text) or len(x.text.split()) > 2 for x in tail):
                by = _SIGNATURE.match(lines[k].text.strip()).group(1).strip()
                if _PERSON.fullmatch(by):
                    notes.append(Note(lines=[*tail, lines[k]], by=by, text=_join([x.text.strip() for x in tail]),
                                      signature=lines[k]))
        if run:
            if _drop_cap_opening(run):
                if openings is not None:  # an opening: no note, no exemption; kept by an entity (assemble)
                    openings.append(run)
            elif any(prose(x.text) for x in run) and (not _epigraph(run) or _signed_box(run, full, lines, at, ids)):
                tail, sig = _signature_below(run, full, lines, at, ids)
                run = [*run, *tail]
                body = run
                m = _SIGNATURE.match(run[-1].text.strip())
                by = None
                if sig is not None:
                    by = _SIGNATURE.match(sig.text.strip()).group(1).strip()
                elif m and len(run) > 1:
                    by, body = m.group(1).strip(), run[:-1]
                if by is not None and not _PERSON.fullmatch(by):
                    if left_lines is not None:  # an epigraph's attribution ("Rakshasa maxim", "... of the Emerald Enclave")
                        left_lines += [*run, *([sig] if sig is not None else [])]
                    run = [l] if l is not None and id(l) in ids else []
                    continue
                all_lines = [*run, sig] if sig is not None else run
                notes.append(Note(lines=all_lines, by=by, text=_join([x.text.strip() for x in body]),
                                  signature=(sig or (run[-1] if m and len(run) > 1 else None))))
            elif left_lines is not None:
                left_lines += run
        run = [l] if l is not None and id(l) in ids else []
    return notes


def _runs(lines: list[Line], eligible: set[int]) -> list[_Run]:
    runs: list[_Run] = []
    cur: list[Line] = []
    for l in lines:
        if id(l) in eligible:
            cur.append(l)
        elif cur:
            runs.append(_Run(cur))
            cur = []
    if cur:
        runs.append(_Run(cur))
    return runs


def detached_sidebars(ordered: dict[int, list[Line]], pages_with_blocks: set[int], pages_by_number: dict,
                      ctx: ParseContext, claimed: set, key, previous_name,
                      left_out: list | None = None, known_names: set | None = None) -> list[Parsed]:
    """One Lore per run of unclaimed content lines on a page at or after a stat block (same page or the next).

    `key(line)` is the printed-line identity the entities claim by; `previous_name(line)` names the entity printed
    before a line, for a sidebar with no heading of its own ("<name> sidebar")."""
    out: list[Parsed] = []
    for number, lines in ordered.items():
        near = any(number - k in pages_with_blocks for k in range(PAGES_AFTER + 1))
        art = left_out_art(lines, ctx)  # art text and margin notes: left out on purpose
        recognised = {id(l) for l in lines} - {id(l) for l in art}
        if left_out is not None:
            left_out += [(number, l.text.strip()) for l in art]
        eligible = {id(l) for l in lines
                    if id(l) in recognised and key(l) not in claimed and len(l.text.strip()) >= 3
                    and not PAGE_NO.fullmatch(l.text.strip()) and not RUNNING_HEAD.match(l.text.strip())}
        at = {id(l): i for i, l in enumerate(lines)}
        for run in _runs(lines, eligible):
            L = run.lines
            if not any(len(l.text.strip()) >= MIN_LINE and prose(l.text) for l in L):
                if left_out is not None and (quote_box(L) or all(heading_words(l.text) for l in L)):
                    left_out += [(l.page, l.text.strip()) for l in L]  # a label, a caption: not a table's cells
                continue
            before, after = at[id(L[0])] - 1, at[id(L[-1])] + 1
            beside_note = any(0 <= j < len(lines) and id(lines[j]) not in recognised for j in (before, after))
            if beside_note and sum(len(l.text.strip()) for l in L) < _FRAGMENT and not (len(L) > 1 and heading_words(L[0].text) and not prose(L[0].text)):
                if left_out is not None:
                    left_out += [(l.page, l.text.strip()) for l in L]  # a stray line of the margin note beside it
                continue
            heads = 1 if len(L) > 1 and heading_words(L[0].text) and not prose(L[0].text) else 0
            if not heads and quote_box(L):
                if left_out is not None:
                    left_out += [(l.page, l.text.strip()) for l in L]
                continue
            if not near:
                continue  # (only runs after a stat block are emitted)
            name = _name(L, heads, previous_name)
            if heads and known_names and re.sub(r"[^a-z0-9]+", "", L[0].text.lower()) in known_names:
                # the box opens with a title an entity already carries (the section's running head): its own heading is
                # the line after it, else "<title> sidebar"; never the title itself (the id would repeat the section's)
                name = L[1].text.strip().title() if len(L) > 1 and heading_words(L[1].text) and not prose(L[1].text) \
                    else f"{L[0].text.strip()} sidebar"
            entries = prose_entries(L, heads, len(L))
            flat = [x if isinstance(x, str) else "\n".join(x.get("items", [])) for x in entries]
            text = "\n".join(([L[0].text.strip()] if heads else []) + flat)
            why = ("text printed after a stat block that no entity holds (a boxed sidebar or lore the block's end "
                   f"rules cut off, p{L[0].page}): kept for review, " + ("under its own heading" if heads
                                                                        else "with no heading of its own"))
            out.append(Parsed(type=EntityType.LORE, name=name, fields={"entries": entries}, text=text, lines=L,
                              checks=[Check("sidebar-detached", False, why)]))
    return out


_ENTRIES_TYPES = (EntityType.LORE, EntityType.FACTION, EntityType.LOCATION, EntityType.RULE, EntityType.PLANE)
CHAPTER_TITLE = _CHAPTER_TITLE


def run_title(run: list[Line], page_lines: list[Line]) -> str:
    """The name of an unowned run: the chapter or section title printed on its page ("Chapter 1: The Blood War"), else
    its own first line."""
    for i, l in enumerate(page_lines):
        if _CHAPTER_TITLE.match(l.text.strip()):
            nxt = page_lines[i + 1].text.strip() if i + 1 < len(page_lines) else ""
            return f"{l.text.strip()} {nxt}".strip() if nxt and len(nxt) < 60 else l.text.strip()
    return " ".join(run[0].text.split()[:8]).rstrip(".,;:")
