"""The only place that names a font or a size: what each means in the Mistborn and Stormlight books."""
from __future__ import annotations

import re
from collections import Counter

from .lines import Line, Span

_BADGE_LETTERS = re.compile(r"E|E\s?RA|(?:E\s?)?RA\s?[12](?:\s?E)?|[12]", re.I)  # "ERA 1", also read apart
_MAP_NAME = re.compile(r"map\s\d+(?:\. ?\d+)?:", re.I)  # "Map 2.1: …", also with a space after the point
_MAP_SCALE = re.compile(r"\d+ \w+ = \d+ \w+\.?")  # "1 square = 5 ft."
_PLACE_CODE = re.compile(r"[A-Z]\d{1,2}")  # "T3", a room's number on a map
_CHAPTER_MENTION = re.compile(r"chapter\s\d{1,2}", re.I)
_LABEL = 16  # the most letters of a map's label in a caption's type
_GREY = 0x665154  # of the small words that say what stands beside or over them

# A talent's or entry's name, which the two book lines set differently
ENTRY_TITLE_SIZES = {"mistborn": 13.0, "stormlight": 13.5}
CHAPTER_SIZE = 20.0  # the least size of a chapter's title; the books set theirs at 21 and more
HEADING_LEVELS = {"chapter": 1, "section": 2, "subsection": 3, "title": 3, "entry-title": 4, "minor-title": 5}
FREE_PLACED = {"quote", "caption"}  # centred or ragged text: an indent means nothing
# these stand beside the running text, even at the foot of a column in the middle of a paragraph
ASIDE = {"quote", "caption"}


def is_symbol_font(font: str) -> bool:
    return font.startswith("CosmereDingbats")


def is_bullet_font(font: str) -> bool:
    return font.startswith("ZapfDingbats")


def is_bold(span: Span) -> bool:
    return "Bold" in span.font


def is_box_font(font: str) -> bool:
    """The family of sidebars, talent boxes and tables."""
    return font.startswith("LaskiSans")


def is_body_family(font: str) -> bool:
    return font.startswith("PlantinMTPro")


def is_note(span: Span) -> bool:
    """The type of words laid on or under a picture, larger than a rule's box is set in."""
    return is_box_font(span.font) and "Semi" not in span.font and 9.3 <= span.size <= 10.2


def is_card_title(span: Span) -> bool:
    """The name in the band of a card that stands on a picture."""
    return is_box_font(span.font) and "Semi" not in span.font and 11.0 <= span.size <= 12.0


def is_prose_font(font: str) -> bool:
    """The body's type and the handwriting of letters and quotes, which no diagram is labelled in."""
    return is_body_family(font) or font.startswith(("EmilyAustin", "Houschka"))


def is_decoration(span: Span) -> bool:
    """A symbol set as large as a picture, such as the faces in the plot die's diagram."""
    return is_symbol_font(span.font) and span.size >= 20


def is_map_name(line: Line) -> bool:
    """A map's number and name, printed on the map or beside it."""
    return all(is_box_font(s.font) for s in line.spans if s.text.strip()) and bool(_MAP_NAME.match(line.text.strip()))


def is_map_word(span: Span) -> bool:
    """The type of a place's name, a scale or an arrow's words on a map: white and bold in the boxes' family."""
    return is_sign_word(span) and span.color == 0xFFFFFF and span.size < 40  # larger is a drop cap


def is_sign_word(span: Span) -> bool:
    """The type of the words on a map and in its signs, in any colour."""
    return is_box_font(span.font) and ("Bold" in span.font or "Black" in span.font) and "Semi" not in span.font


def is_place_code(line: Line) -> bool:
    """A room's number on a map, which may be printed dark on a light floor."""
    return bool(_PLACE_CODE.fullmatch(line.text.strip())) and all(is_sign_word(s) for s in line.spans if s.text.strip())


def is_map_scale(line: Line) -> bool:
    return bool(_MAP_SCALE.fullmatch(line.text.strip())) and all(is_sign_word(s) for s in line.spans if s.text.strip())


def chapter_mention(line: Line) -> int | None:
    """Where in a line the small words begin that say which chapter a handout belongs to; None without them."""
    at = len(line.spans)
    while at and (not line.spans[at - 1].text.strip() or _is_mention_type(line.spans[at - 1])):
        at -= 1
    return at if _CHAPTER_MENTION.fullmatch("".join(s.text for s in line.spans[at:]).strip()) else None


def _is_mention_type(span: Span) -> bool:
    return is_box_font(span.font) and is_bold(span) and span.size < 14 and span.color == _GREY


def is_map_label(line: Line) -> bool:
    """A few white words of a caption's type, as a door's or a stair's on a map; a caption is longer."""
    said = [s for s in line.spans if s.text.strip()]
    return len(line.text.strip()) <= _LABEL and not line.text.strip().endswith(".") \
        and all(is_box_font(s.font) and "Bold" in s.font and s.color == 0xFFFFFF for s in said)


def is_scale_word(span: Span) -> bool:
    """The type of a map's scale: white and upright, not bold, set small."""
    return span.font == "LaskiSans-Regular" and span.color == 0xFFFFFF and span.size < 12


def is_artist(span: Span) -> bool:
    # the second is a magazine's, at the foot of its page
    return is_box_font(span.font) and abs(span.size - 8.0) < 0.1 \
        or span.font == "Gibson-Book" and abs(span.size - 10.0) < 0.1


def is_drop_cap(span: Span) -> bool:
    return is_box_font(span.font) and span.size >= 40 and len(span.text.strip()) == 1


def is_letter_of_a_title(span: Span) -> bool:
    return span.size >= 6 and len(span.text.strip()) <= 2 and not is_symbol_font(span.font)


def is_title_sized(span: Span) -> bool:
    """Small upright letters are cells, not a title, unless some of their row are set slanted."""
    return span.size >= 11


def is_table_title(line: Line) -> bool:
    return all(is_box_font(s.font) and is_bold(s) and s.size >= 9.9 for s in line.spans if s.text.strip())


def is_sheet_label(line: Line) -> bool:
    """A label of a character sheet, black or, over a value that changes in play, light grey."""
    return all(is_box_font(s.font) and (11.0 <= s.size <= 13.0 or s.size == 9.0 and s.color == 0x939598)
               for s in line.spans if s.text.strip())


def is_sheet_name(line: Line) -> bool:
    """A bold name on a character sheet; its first letter may have lost the bold."""
    said = [s for s in line.spans if s.text.strip()]
    letters = sum(len(s.text.strip()) for s in said)
    return all(is_box_font(s.font) for s in said) and sum(len(s.text.strip()) for s in said if is_bold(s)) >= letters * 0.8


def is_inline_label(span: Span) -> bool:
    """A coloured label inside a sentence of a summary: white on its colour, or grey on white."""
    return span.font == "LaskiSans-Bold" and span.size == 10.0 and span.color in (0xFFFFFF, 0x636466, 0x595A5C)


def is_chart_way(line: Line) -> bool:
    """A word on the way between two boxes of a summary's chart."""
    return all(s.font == "LaskiSans-SemiBold" and s.size == 10.8 for s in line.spans if s.text.strip())


def is_progress_label(line: Line) -> bool:
    """The type of a box to tick: its title in bold, and what is counted."""
    return all(is_box_font(s.font) and (s.size == 9.0 or s.size == 11.0 and is_bold(s))
               for s in line.spans if s.text.strip())


def _span_style(span: Span) -> str:
    font, size = span.font, span.size
    if font.startswith("Penumbra"):
        # set small it is a label inside a diagram, a card or a sample sheet, never a chapter
        return "chapter" if size >= CHAPTER_SIZE else "sidebar"
    if font.startswith(("EmilyAustin", "Houschka")):
        return "quote"
    if font == "Gibson-Regular":
        return "byline"  # a magazine's line under an article that names its writer
    if is_body_family(font):
        if "Light" in font and size >= 20:  # a magazine's titles
            return "chapter" if size >= 30 else "section"
        if "Light" in font and size >= 11.5:  # a pull quote and, upright, the name of who said it
            return "quote"
        if "Italic" in font:
            return "quote" if size >= 11.5 else "flavour"
        if "Bold" in font or size < 12.3:
            return "body"
        if size >= 17:
            return "section"
        if size >= 15:
            return "subsection"
        return "entry-title" if size <= max(ENTRY_TITLE_SIZES.values()) + 0.7 else "subsection"
    if is_box_font(font):
        if size >= 19:
            return "caption" if "SemiBold" in font else "title"
        if "SemiBold" in font and (size >= 11.5 or span.color == _GREY):
            return "caption"
        if "Bold" in font and size >= 15:
            return "entry-title"
        if "Bold" in font and size >= 9.9:
            return "minor-title"
        return "sidebar"
    return "body"


def line_style(line: Line) -> str:
    """The style of most of a line's letters; flavour text only when the whole line is italic."""
    weights: Counter[str] = Counter()
    badges: Counter[str] = Counter()  # an era's badge beside a heading has no say in what the heading is
    for span in line.spans:
        letters = len(span.text.strip())
        if letters and not (is_symbol_font(span.font) or is_bullet_font(span.font) or span.font == "symbol"):
            badge = is_box_font(span.font) and _BADGE_LETTERS.fullmatch(span.text.strip())
            (badges if badge else weights)[_span_style(span)] += letters
    weights = weights or badges
    if not weights:
        return "body"
    if "flavour" in weights and len(weights) > 1:
        del weights["flavour"]
    # a pull quote may open upright: nothing else on such a line is as large
    if "quote" in weights and all(s.size >= 11.5 and "Bold" not in s.font for s in line.spans if s.text.strip()):
        return "quote"
    style = weights.most_common(1)[0][0]
    if style in HEADING_LEVELS and not any(c.isalpha() for c in line.text):
        return "body"  # figures set large, as on drawn dice, head nothing
    return style
