"""The Cosmere reader on made-up pages (no book text anywhere)."""
import json
import subprocess
import sys

import pymupdf

from bookextractor.cosmere.lines import Line, PageLines, Shape, Span, read_page
from bookextractor.cosmere.reading import assemble

BODY = "PlantinMTPro-Regular"
SIDE = "LaskiSans-Regular"
BOLD = "LaskiSans-Bold"
HEAD = "PlantinMTPro-Regular"


def line(x, y, text, font=BODY, size=9.5, **kw):
    width = len(text) * size * 0.45
    step = width / max(len(text), 1)
    span = Span(text, font, size, 0, tuple(x + i * step for i in range(len(text))))
    return Line((x, y, x + width, y + size + 1), (span,), **kw)


def page(lines, shapes=(), number=1):
    return PageLines(number, 612, 792, list(lines), list(shapes))


def filled(x0, y0, x1, y1, rects=()):
    return Shape((x0, y0, x1, y1), filled=True, parts=len(rects) or 1, rects=tuple(rects), dark=False)


def read(*pages, toc=()):
    return assemble(list(pages), list(toc), "some-book")


def texts(result, kind=None):
    return [b["text"] for b in result["blocks"] if kind is None or b["kind"] == kind]


def test_two_columns_are_one_paragraph_and_the_foot_is_left_out():
    result = read(page([
        line(318, 60, "and ends in the right column."),
        line(57, 700, "A sentence that starts at the foot of the left"),
        line(460, 752, "Chapter 9: Nowhere"),
        line(565, 752, "35"),
    ]))
    assert texts(result) == ["A sentence that starts at the foot of the left and ends in the right column."]
    assert result["report"]["leftOut"]["foot"] == 1 and result["report"]["leftOut"]["page-number"] == 1
    assert result["report"]["needsLook"] is False


def test_a_sidebar_is_its_own_block_and_the_paragraph_around_it_goes_on():
    result = read(page([
        line(57, 60, "A paragraph that starts above the framed"),
        line(64, 120, "Words inside the framed box.", SIDE),
        line(57, 190, "box and goes on below it."),
    ], [filled(57, 100, 290, 170)]))
    assert [(b["kind"], b["text"]) for b in result["blocks"]] == [
        ("text", "A paragraph that starts above the framed box and goes on below it."),
        ("sidebar", "Words inside the framed box."),
    ]


def test_a_word_split_at_the_line_end_is_joined_and_a_real_hyphen_stays():
    result = read(page([
        line(57, 60, "A well-known thing is wonder-"),
        line(57, 73, "ful and stays well-"),
        line(57, 86, "known to every\xadbo\xad"),
        line(57, 99, "dy."),
    ]))
    assert texts(result) == ["A well-known thing is wonderful and stays well-known to everybody."]


def test_a_title_split_into_letters_is_one_heading():
    letters = [line(57 + i * 14, 60 + (i % 2), ch, BOLD, 24) for i, ch in enumerate("Lantern")]
    result = read(page(letters + [line(57, 110, "Text below the title.")]))
    assert result["blocks"][-1]["headings"] == ["Lantern"]


def test_a_block_names_its_headings_its_page_and_its_place():
    first = page([line(57, 60, "Big Part", HEAD, 18), line(57, 90, "Smaller Part", HEAD, 16),
                  line(57, 115, "An Entry", HEAD, 13), line(57, 140, "What the entry says.")], number=4)
    second = page([line(57, 60, "Next Part", HEAD, 16), line(57, 90, "Other words.")], number=5)
    blocks = [b for b in read(first, second)["blocks"] if b["style"] == "body"]
    assert blocks[0]["headings"] == ["Big Part", "Smaller Part", "An Entry"] and blocks[0]["page"] == 4
    assert blocks[0]["box"][0] == 57 and blocks[0]["box"][1] == 140
    assert blocks[1]["headings"] == ["Big Part", "Next Part"] and blocks[1]["page"] == 5


def test_both_kinds_of_symbols_become_words(tmp_path):
    doc = pymupdf.open()
    p = doc.new_page(width=612, height=792)
    p.insert_text((57, 100), "Activation:", fontsize=9.5)
    x = 57 + pymupdf.get_text_length("Activation: ", fontsize=9.5)
    shape = p.new_shape()  # a three-part arrow, 5.6 wide and 7 high
    for a, b in (((x, 93), (x + 5.6, 96.5)), ((x + 5.6, 96.5), (x, 100)), ((x, 100), (x, 93))):
        shape.draw_line(a, b)
    shape.finish(fill=(0, 0, 0), color=None)
    shape.commit()
    drawn = read_page(p)
    symbol = Span("\u25b7", "CosmereDingbats-Regular", 9.5, 0, (110.0,))
    typed = line(57, 160, "Activation: ")
    typed = Line((57, 160, 117, 171), typed.spans + (symbol,))
    result = read(page([*drawn.lines, typed], drawn.shapes))
    assert texts(result) == ["Activation: [1 action]", "Activation: [free action]"]
    assert result["report"]["symbols"] == {"1 action": 1, "free action": 1}


def test_an_unknown_drawing_is_marked_and_reported():
    odd = Shape((84, 61, 95, 69), filled=True, parts=17, rects=(), dark=True)
    result = read(page([line(57, 60, "Spend ")], [odd]))
    assert texts(result) == ["Spend [?]"]
    looks = result["report"]["looks"]
    assert [(x["page"], x["reason"]) for x in looks] == [(1, "unknown-symbol")]
    assert "Spend" not in looks[0]["detail"] and result["report"]["needsLook"] is True


def test_a_framed_table_keeps_its_cells_title_and_spaces():
    cols = (57, 130, 220, 300)
    grid = [(cols[c], 80 + r * 16, cols[c + 1], 96 + r * 16) for r in range(3) for c in range(3)]
    cells = [["Type", "Damage", "Range"], ["Stick", "1d6 keen", "Near"], ["Stone", "1d4 impact", "Far"]]
    lines = [line(cols[c] + 4, 83 + r * 16, cells[r][c], SIDE, 8.5) for r in range(3) for c in range(3)]
    drawn = Shape((274, 101, 280, 108), filled=True, parts=3, rects=(), dark=True)  # alone at the end of its row
    cells[1][2] += " [1 action]"
    result = read(page([line(57, 62, "Made Up Arms", BOLD, 12), *lines], [filled(57, 80, 300, 128, grid), drawn]))
    table = [b for b in result["blocks"] if b["kind"] == "table"]
    assert table[0]["table"] == {"title": "Made Up Arms", "rows": cells}
    assert table[0]["text"].splitlines()[1] == "Stick | 1d6 keen | Near [1 action]"
    assert result["report"]["tables"] == 1


def test_a_table_without_a_frame_is_read_from_the_places_of_its_cells():
    cells = [["Icon", "Meaning"], ["One", "first of all"], ["Two", "the second one"]]
    lines = [line(x, 80 + r * 12, row[c], SIDE, 8.5) for r, row in enumerate(cells) for c, x in enumerate((60, 140))]
    result = read(page(lines))
    assert [b["table"]["rows"] for b in result["blocks"] if b["kind"] == "table"] == [cells]


def test_a_line_nobody_placed_is_reported_by_its_page():
    stray = line(250, 300, "slanted words in the middle", rotated=True)
    result = read(page([stray, line(57, 60, "Normal words.")], number=7))
    assert texts(result) == ["Normal words."]
    assert [(x["page"], x["reason"]) for x in result["report"]["looks"]] == [(7, "unplaced-line")]
    assert "slanted" not in json.dumps(result)


def test_the_shops_order_line_reaches_no_output():
    result = read(page([line(150, 775, "Made Up Buyer (Order #12345678)"),
                        line(57, 60, "Words."), line(57, 300, "Other Buyer (Order #87654321)")]))
    assert "Buyer" not in json.dumps(result) and "Order" not in json.dumps(result)
    assert result["report"]["leftOut"]["order-line"] == 2


def test_a_buyers_name_on_a_line_of_its_own_goes_with_the_order_line():
    result = read(page([line(57, 60, "Words."), line(5, 782, "Made Up Buyer", "Helvetica", 6),
                        line(57, 300, "buyer@example.org", "Helvetica", 6),
                        line(80, 782, "Order #12345678", "Helvetica", 6)]))
    assert texts(result) == ["Words."]
    assert result["report"]["leftOut"]["order-line"] == 3


def test_a_contents_line_missing_from_its_page_is_asked_about_and_changes_nothing():
    pages = [page([line(57, 60, "Real Part", HEAD, 16), line(57, 90, "Words.")], number=2)]
    plain = read(*pages)
    result = read(*pages, toc=[(1, "Real Part", 2), (1, "Lost Part", 2)])
    assert result["blocks"] == plain["blocks"]
    assert [(x["page"], x["reason"]) for x in result["report"]["looks"]] == [(2, "contents-line")]
    assert "Lost" not in result["report"]["looks"][0]["detail"]


def test_the_reader_imports_nothing_of_the_dnd_reader():
    out = subprocess.run(
        [sys.executable, "-c", "import sys, bookextractor.cosmere.reading; "
         "print([m for m in sys.modules if m.startswith(('bookextractor.parsers', 'bookextractor.layouts', "
         "'bookextractor.checks', 'bookextractor.assemble', 'bookextractor.layout'))])"],
        capture_output=True, text=True, check=True)
    assert out.stdout.strip() == "[]"


def test_two_columns_of_prose_in_a_wide_box_are_no_table_and_a_list_item_with_a_symbol_stays_whole():
    prose = [line(x, 100 + r * 12, f"words of the {side} column that run on and on {r}", SIDE, 8.5)
             for r in range(3) for x, side in ((60, "left"), (330, "right"))]
    lead = Line((57, 300, 200, 311), (
        Span("Acts (", "PlantinMTPro-Bold", 9.5, 0, tuple(57 + i * 4 for i in range(6))),
        Span("[1 action]", "symbol", 9.5, 0, (81.0,) * 10),
        Span(").", "PlantinMTPro-Bold", 9.5, 0, (90.0, 94.0)),
    ))
    rest = [line(69, 313 + i * 13, "and it goes on") for i in range(2)]
    result = read(page([*prose, lead, *rest], [filled(50, 90, 560, 150)]))
    assert [b["kind"] for b in result["blocks"]] == ["sidebar", "text"]
    assert result["blocks"][1]["text"] == "Acts ([1 action]). and it goes on and it goes on"
