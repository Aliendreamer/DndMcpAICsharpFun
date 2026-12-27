"""Where one paragraph ends and the next begins."""
from __future__ import annotations

from dataclasses import dataclass, field

from .lines import Line
from .styles import FREE_PLACED, HEADING_LEVELS, is_bold, is_bullet_font, is_symbol_font, line_style

_STOPS = (".", ":", "!", "?", "”", ")", "…", "]")
_INDENT = 6.0
_PART_HEADS = ("features", "traits", "actions", "opportunities and complications")


@dataclass
class Paragraph:
    style: str
    lines: list[Line] = field(default_factory=list)
    hanging: bool = False  # a list item or run-in title at the margin: its next lines are set in
    bold_lead: bool = False  # opens in bold at the margin, as a glossary's entry does


def _starts_bullet(line: Line) -> bool:
    first = next(s for s in line.spans if s.text.strip())
    return is_bullet_font(first.font) or first.text.lstrip().startswith(("◆", "•"))


def _opens_bold(line: Line) -> bool:
    return is_bold(next(s for s in line.spans if s.text.strip()))


def _all_bold(line: Line) -> bool:
    return all(is_bold(s) for s in line.spans if s.text.strip())


def run_in(line: Line) -> str:
    """The bold words that open a line, when they end like a title: "Name." or "Label:"."""
    bold, color = "", None
    for span in line.spans:
        if span.text.strip() and not (span.font == "symbol" or is_symbol_font(span.font)):
            # bold words of another colour are no part of the title, as a page number after a glossary's term
            if not is_bold(span) or color not in (None, span.color):
                break
            color = span.color
        bold += span.text
    bold = bold.strip()
    return bold if bold.rstrip("”’\"'").endswith((".", ":")) else ""


def _opens_action(line: Line) -> bool:
    """A symbol and a bold name after it: an action, though its name may run on over the next line."""
    said = [s for s in line.spans if s.text.strip()]
    return len(said) > 1 and (said[0].font == "symbol" or is_symbol_font(said[0].font)) \
        and said[0].text.startswith("[") and is_bold(said[1])


def _heads_a_part(line: Line, beside: Line) -> bool:
    """A stat block's part heading, set larger than the words next to it; one book does not set it in bold."""
    return line.text.strip().casefold() in _PART_HEADS \
        and max(s.size for s in line.spans) - max(s.size for s in beside.spans) >= 1


def _announced(previous: Line, line: Line, floats) -> bool:
    """Words that announce a box, with the box under them or over what comes next: they end there."""
    def over(box, other: Line) -> bool:
        return box[0] < other.box[2] and box[2] > other.box[0]

    # a line printed right under the words goes on with them, though one of the two counts as full width
    under = -1 < line.box[1] - previous.box[3] < (previous.box[3] - previous.box[1]) * 0.8 and over(line.box, previous)
    return not under and previous.text.rstrip().endswith(":") and any(
        over(f, previous) and f[1] >= previous.box[3] - 1 or over(f, line) and f[3] <= line.box[1] + 1
        for f in floats)


def paragraphs(ordered: list[tuple[Line, tuple[int, int]]], floats: list[tuple] = ()) -> list[Paragraph]:
    """`floats` are boxes standing in a column; a gap that one of them makes ends no paragraph."""
    margins: dict[tuple[int, int], float] = {}
    for line, column in ordered:
        margins[column] = min(margins.get(column, line.box[0]), line.box[0])
    out: list[Paragraph] = []
    previous, previous_column = None, None
    for line, column in ordered:
        style = line_style(line)
        indent = line.box[0] - margins[column]
        if previous is None or _breaks(out[-1], previous, line, style, indent, column == previous_column, floats):
            hanging = indent <= _INDENT and style not in HEADING_LEVELS and bool(_starts_bullet(line) or run_in(line))
            bold_lead = indent <= _INDENT and style not in HEADING_LEVELS and _opens_bold(line)
            listed = bold_lead and bool(out) and out[-1].bold_lead and out[-1].hanging  # one entry after another
            out.append(Paragraph(style, hanging=hanging or listed, bold_lead=bold_lead))
        elif indent > _INDENT and out[-1].bold_lead:
            out[-1].hanging = True
        out[-1].lines.append(line)
        previous, previous_column = line, column
    return out


def _breaks(current: Paragraph, previous: Line, line: Line, style: str, indent: float, same_column: bool,
            floats) -> bool:
    ended = previous.text.rstrip().endswith(_STOPS)
    size = max(s.size for s in line.spans)
    gap = line.box[1] - previous.box[3]
    if _heads_a_part(line, previous) or _heads_a_part(previous, line):
        return True
    if not same_column and _announced(previous, line, floats):
        return True
    if current.style != style:
        return ended or not {current.style, style} <= {"body", "flavour"}
    if style in HEADING_LEVELS:
        return not same_column or gap > size * 0.6
    if _starts_bullet(line) or ended and _opens_action(line):
        return True
    lead = run_in(line)
    # "Long term (kind," and "kind):" under it, set in or, in a box, level with it
    glossary = style == "sidebar" and _opens_bold(current.lines[0])
    term_goes_on = (glossary or indent > _INDENT and current.bold_lead) and not ended and _all_bold(previous)
    if not term_goes_on and (lead.endswith(":") and len(lead) < 40 or (lead and ended)):
        return True
    if same_column and gap > size * 0.55:
        jumped = any(f[1] < line.box[1] and f[3] > previous.box[3] and f[0] < line.box[2] and f[2] > line.box[0]
                     for f in floats)
        if not jumped or ended:
            return True
    if style in FREE_PLACED or term_goes_on and _opens_bold(line):
        return False
    first = current.lines[0]
    if style == "sidebar" and _opens_bold(first):
        number = line.text.lstrip()[:1].isdigit()  # page numbers, bold or not, are no term
        term = _opens_bold(line) and not number
        if term and not _all_bold(previous) and (_all_bold(line) or run_in(line).endswith(":")):
            return True  # the next entry of a glossary, in this column or the next
        if same_column:
            # a sub-entry is set in as a whole, so its lines stand under its first one
            level = abs(line.box[0] - first.box[0]) <= 1.5
            if level and not term and (indent > _INDENT or not ended or number):
                return False
            if _opens_bold(line) and line.box[0] < first.box[0] - _INDENT:
                return True  # back at the margin
    if indent > _INDENT:
        return not (current.hanging or (current.bold_lead and not ended))
    return current.hanging
