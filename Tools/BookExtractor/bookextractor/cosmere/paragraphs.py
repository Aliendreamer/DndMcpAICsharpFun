"""Where one paragraph ends and the next begins."""
from __future__ import annotations

from dataclasses import dataclass, field

from .lines import Line
from .styles import FREE_PLACED, HEADING_LEVELS, is_bold, is_bullet_font, is_symbol_font, line_style

_STOPS = (".", ":", "!", "?", "”", ")", "…", "]")
_INDENT = 6.0


@dataclass
class Paragraph:
    style: str
    lines: list[Line] = field(default_factory=list)
    hanging: bool = False  # a list item or run-in title at the margin: its next lines are set in


def _starts_bullet(line: Line) -> bool:
    first = next(s for s in line.spans if s.text.strip())
    return is_bullet_font(first.font) or first.text.lstrip().startswith(("◆", "•"))


def _run_in(line: Line) -> str:
    """The bold words that open a line, when they end like a title: "Name." or "Label:"."""
    bold = ""
    for span in line.spans:
        if span.text.strip() and not (is_bold(span) or span.font == "symbol" or is_symbol_font(span.font)):
            break
        bold += span.text
    bold = bold.strip()
    return bold if bold.endswith((".", ":")) else ""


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
            hanging = indent <= _INDENT and style not in HEADING_LEVELS and bool(_starts_bullet(line) or _run_in(line))
            out.append(Paragraph(style, hanging=hanging))
        out[-1].lines.append(line)
        previous, previous_column = line, column
    return out


def _breaks(current: Paragraph, previous: Line, line: Line, style: str, indent: float, same_column: bool,
            floats) -> bool:
    ended = previous.text.rstrip().endswith(_STOPS)
    size = max(s.size for s in line.spans)
    gap = line.box[1] - previous.box[3]
    if current.style != style:
        return ended or not {current.style, style} <= {"body", "flavour"}
    if style in HEADING_LEVELS:
        return not same_column or gap > size * 0.6
    if _starts_bullet(line):
        return True
    run_in = _run_in(line)
    if run_in.endswith(":") and len(run_in) < 40 or (run_in and ended):
        return True
    if same_column and gap > size * 0.55:
        jumped = any(f[1] < line.box[1] and f[3] > previous.box[3] and f[0] < line.box[2] and f[2] > line.box[0]
                     for f in floats)
        if not jumped or ended:
            return True
    if style in FREE_PLACED:
        return False
    if indent > _INDENT:
        return not current.hanging
    return current.hanging
