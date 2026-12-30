"""The Cosmere reader on made-up pages (no book text anywhere)."""
import json
import subprocess
import sys

import pymupdf

from bookextractor.cosmere.lines import Line, PageLines, Shape, Span, _without_false_spaces, read_page
from bookextractor.cosmere.reading import assemble, read_book
from bookextractor.cosmere.records.talents import is_box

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
    ]), toc=[(1, "starts at the foot", 1)])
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


def chart_pages():
    """A chart over two facing pages: a title cut by the edge between them, and tiles of one metal each."""
    title = "PenumbraSerifStd-SemiBold"

    def tile(x, name, slanted=""):
        made = [line(x, 150, name, BOLD, 11), line(x, 165, slanted or "Holds it.", SIDE if not slanted else
                                                   "LaskiSans-RegularItalic", 8.5)]
        return made + ([line(x, 177, "Holds it.", SIDE, 8.5)] if slanted else []), filled(x - 6, 144, x + 74, 200)

    left = [tile(60, "Mud", "Sinker"), tile(160, "Silt", "Settler")]
    right = [tile(60, "Clay"), tile(160, "Loam")]
    return (page([line(520, 60, "Table of Glo", title, 23), *(x for lines, _ in left for x in lines)],
                 [shape for _, shape in left], number=1),
            page([line(-8, 60, "ow Lamps", title, 23), *(x for lines, _ in right for x in lines)],
                 [shape for _, shape in right], number=2))


def test_a_title_cut_by_the_edge_between_two_pages_is_one_heading_for_both():
    result = read(*chart_pages())
    assert [b["text"] for b in result["blocks"] if b.get("chart") == "title"] == ["Table of Glow Lamps"]
    assert {tuple(b["headings"]) for b in result["blocks"]} == {("Table of Glow Lamps",)}


def test_the_tiles_of_a_chart_keep_their_name_their_slanted_line_and_their_sentences():
    tiles = [(b["page"], b["tile"], b["text"]) for b in read(*chart_pages())["blocks"] if "tile" in b]
    assert tiles[0] == (1, {"name": "Mud", "title": "Sinker", "marks": []}, "Mud\nSinker\nHolds it.")
    assert tiles[2] == (2, {"name": "Clay", "title": "", "marks": []}, "Clay\nHolds it.")
    assert len(tiles) == 4


def test_a_charts_logo_is_no_chapter_and_its_notes_stand_under_the_chart():
    left, right = chart_pages()
    logo = line(100, 700, "GLOW", "PenumbraSerifStd-SemiBold", 23)
    note = line(70, 300, "Lamps are lit by hand.", SIDE, 8.5)
    blocks = read(left, page([*right.lines, note, logo], right.shapes, number=2))["blocks"]
    assert next(b for b in blocks if b["text"] == "GLOW")["kind"] == "sidebar"
    assert next(b for b in blocks if b["text"] == note.text)["headings"] == ["Table of Glow Lamps"]


def test_a_box_over_most_of_the_page_is_still_one_box():
    result = read(page([line(64, 110, "Mud Crab", SIDE), line(64, 300, "It waits.", SIDE),
                        line(330, 500, "It pinches.", SIDE)], [filled(50, 54, 562, 732)]))
    assert [b["kind"] for b in result["blocks"]] == ["sidebar"]


def test_a_box_holding_the_books_own_type_is_marked_as_more_than_labels():
    result = read(page([line(64, 110, "Moon Kind"), line(64, 122, "Age 1", SIDE), line(64, 134, "Deck", SIDE),
                        line(330, 110, "Ebb", SIDE), line(330, 124, "Flow", SIDE)],
                       [filled(57, 100, 290, 170), filled(320, 100, 550, 170)]))
    assert [b.get("prose", False) for b in result["blocks"]] == [True, False]


def test_a_box_keeps_the_bold_words_that_open_its_lines():
    result = read(page([line(64, 110, "Mud Crab", BOLD), line(64, 140, "Hide in the Mud.", BOLD),
                        line(64, 170, "It waits there.", SIDE)], [filled(57, 100, 290, 200)]))
    assert result["blocks"][0]["leads"] == ["Hide in the Mud."]


def test_a_banner_that_names_an_era_is_the_heading_of_a_part():
    result = read(page([line(150, 110, "Lands of Moss", SIDE), line(160, 130, "in ERA 2", SIDE),
                        line(57, 190, "Moss grows on every one of these made up lands, and then some more.")],
                       [filled(57, 90, 300, 160)]))
    assert [b["headings"] for b in result["blocks"]] == [["Lands of Moss ERA 2"]] * 2


def test_words_wholly_under_something_opaque_drawn_later_are_not_read(tmp_path):
    with pymupdf.open() as document:
        page = document.new_page(width=400, height=300)
        page.insert_text((60, 60), "draft words", fontsize=10, color=(1, 0, 0))
        page.insert_text((60, 200), "kept words", fontsize=10)
        page.draw_rect((40, 40, 300, 100), color=None, fill=(1, 1, 1))
        page.insert_text((60, 90), "words over it", fontsize=10)
        document.save(tmp_path / "made-up.pdf")
    with pymupdf.open(tmp_path / "made-up.pdf") as document:
        read_back = read_page(document[0])
    assert sorted(ln.text for ln in read_back.lines) == ["kept words", "words over it"] and read_back.hidden == 1


def test_a_page_is_drawn_once_however_many_places_are_under_something(tmp_path, monkeypatch):
    with pymupdf.open() as document:
        page = document.new_page(width=400, height=300)
        for row in range(3):
            page.insert_text((60, 60 + 20 * row), f"draft {row}", fontsize=10, color=(1, 0, 0))
        page.insert_text((60, 200), "red on red", fontsize=10, color=(1, 0, 0))
        page.draw_rect((40, 40, 300, 110), color=None, fill=(1, 1, 1))
        page.draw_rect((40, 180, 300, 220), color=None, fill=(1, 0, 0))
        document.save(tmp_path / "made-up.pdf")
    drawn, draw = [], pymupdf.Page.get_pixmap
    monkeypatch.setattr(pymupdf.Page, "get_pixmap", lambda self, **kw: drawn.append(kw) or draw(self, **kw))
    with pymupdf.open(tmp_path / "made-up.pdf") as document:
        read_back = read_page(document[0])
    # words whose colour is still there on the drawn page show
    assert [ln.text for ln in read_back.lines] == ["red on red"] and read_back.hidden == 3
    assert len(drawn) == 1


def test_a_long_book_read_by_two_processes_is_read_as_by_one(tmp_path):
    with pymupdf.open() as document:
        for number in range(50):
            document.new_page(width=400, height=300).insert_text((60, 60), f"words of sheet {number}.", fontsize=10)
        document.save(tmp_path / "made-up.pdf")
    seen = []
    both = read_book(tmp_path / "made-up.pdf", "some-book", lambda done, of: seen.append((done, of)), processes=2)
    assert both == read_book(tmp_path / "made-up.pdf", "some-book", processes=1)
    assert seen == [(number, 50) for number in range(1, 51)]


def test_a_stat_blocks_part_heading_set_larger_and_not_bold_stands_on_a_line_of_its_own():
    result = read(page([
        line(64, 110, "Mud Crab", BOLD, 16), line(64, 140, "Languages: none", BOLD),
        line(150, 154, "Features", SIDE, 11), line(64, 169, "Quick. The crab is quick.", SIDE),
        line(150, 184, "Actions", SIDE, 11), line(64, 199, "Pinch. It pinches.", SIDE)],
        [filled(57, 100, 290, 300)]))
    said = "\n".join(texts(result)).split("\n")
    assert said[1:] == ["Languages: none", "Features", "Quick. The crab is quick.", "Actions", "Pinch. It pinches."]


def map_page(*lines, shapes=()):
    made = page(lines, shapes)
    made.images = [(0, 0, 612, 500)]
    return made


def white(x, y, text, font=BOLD, size=10.5):
    made = line(x, y, text, font, size)
    return Line(made.box, tuple(Span(s.text, s.font, s.size, 0xFFFFFF, s.xs) for s in made.spans))


def test_words_on_a_named_map_are_counted_and_are_no_text():
    result = read(map_page(
        line(200, 40, "Map 1.1: The Mud Flats", BOLD, 12),
        white(100, 200, "Reed Hut"), white(300, 300, "1 square = 5 ft."), white(520, 90, "N", "LaskiSans-ExtraBold", 16),
        white(64, 620, "Result"),  # a table's head stands on its own dark ground
        line(57, 560, "Reed Hut", size=13.5),
        line(57, 580, "The people of the hut sell reeds to whoever asks them nicely."),
        shapes=[filled(57, 610, 290, 640), Shape((96, 198, 160, 214), True, 1, (), True, see_through=True)]))
    assert texts(result) == ["Reed Hut", "The people of the hut sell reeds to whoever asks them nicely.", "Result"]
    assert result["report"]["leftOut"]["map"] == 4


def test_a_scale_in_a_label_of_its_own_on_a_map_is_no_text_though_no_map_is_named():
    scale = white(330, 405, "1 step = 2 paces", "LaskiSans-Regular", 9)
    caption = white(330, 300, "A caption on it", "LaskiSans-Regular", 9)  # on a drawn box only
    result = read(PageLines(1, 612, 792, [scale, caption],
                            [filled(320, 398, 440, 425), filled(320, 293, 440, 320)],
                            images=[(0, 0, 612, 792), (300, 40, 600, 440), (322, 400, 438, 423)]))
    assert texts(result) == ["A caption on it"] and result["report"]["leftOut"]["map"] == 1


def test_the_frame_of_a_maps_picture_that_runs_off_the_page_is_no_ground_of_its_words():
    result = read(map_page(line(200, 40, "Map 2: The Sand Bar", BOLD, 12), white(330, 380, "1 step = 2 paces"),
                           shapes=[filled(320, 370, 640, 800)]))
    assert result["report"]["leftOut"]["map"] == 2


def test_white_words_on_a_picture_that_names_no_map_stay():
    result = read(map_page(white(100, 200, "Reed Hut")))
    assert texts(result) == ["Reed Hut"] and "map" not in result["report"]["leftOut"]


def grey(x, y, text, font=BOLD, size=12.0):
    made = line(x, y, text, font, size)
    return Line(made.box, tuple(Span(s.text, s.font, s.size, 0x665154, s.xs) for s in made.spans))


def test_a_maps_name_with_a_fixed_space_takes_its_next_lines_its_scale_and_every_place_with_it():
    result = read(map_page(
        line(200, 40, "Map\xa03. 1: The Mud Flats", BOLD, 12), line(204, 53, "Lower Marsh", BOLD, 12),
        line(210, 66, "1 square = 5 ft.", BOLD, 10),
        white(100, 200, "t9", "LaskiSans-Black", 9), grey(300, 200, "T3", size=10.5),
        white(100, 250, "way to t9", "LaskiSans-SemiBold", 12),
        white(300, 300, "The hut at dusk, by the river", "LaskiSans-SemiBold", 12),  # a caption on the picture
        white(300, 312, "in the rain", "LaskiSans-SemiBold", 12),
        line(57, 560, "Reed Hut", size=13.5), line(57, 580, "People of the hut sell reeds to whoever asks them.")))
    assert sorted(texts(result)) == ["People of the hut sell reeds to whoever asks them.", "Reed Hut",
                                     "The hut at dusk, by the river in the rain"]
    assert result["report"]["leftOut"]["map"] == 6


def test_a_bold_scale_on_a_picture_tells_a_map_that_goes_on_from_the_page_before():
    result = read(map_page(white(100, 200, "T3: Reed Hut", size=12.6), white(480, 250, "1 square = 5 ft.", size=10)))
    assert texts(result) == [] and result["report"]["leftOut"]["map"] == 2


def test_many_signs_on_one_picture_make_it_a_map_and_a_few_do_not():
    def signs(count):
        places = [(60 + 120 * (i % 4), 60 + 60 * (i // 4)) for i in range(count)]
        made = page([line(x + 4, y + 2, f"Reed Hut {'abcdefgh'[i]}", BOLD, 12.5) for i, (x, y) in enumerate(places)]
                    + [line(60, 400, "The Marsh by Day", BOLD, 10), line(57, 600, "Words under the map.")],
                    [Shape((x, y, x + 90, y + 20), True, 5, (), False) for x, y in places])
        made.images = [(-1, -9, 621, 801), (40, 40, 560, 480)]
        return texts(read(made))

    assert signs(8) == ["Words under the map."]
    assert len(signs(4)) > 1


def test_a_box_of_nothing_but_a_pictures_caption_is_a_caption():
    result = read(page([line(64, 110, "A crab seen at low tide.", "LaskiSans-SemiBold", 12)],
                       [filled(57, 90, 300, 130)]))
    assert [(b["kind"], b["style"]) for b in result["blocks"]] == [("caption", "caption")]


def test_the_badge_beside_a_heading_has_no_say_in_what_the_heading_is():
    head = Line((57, 110, 130, 126), (Span("Crab", HEAD, 13, 0, (57, 64, 71, 78)),
                                      Span(" ERA 1", BOLD, 10, 0, (90, 93, 99, 105, 111, 114))))
    result = read(page([head]))
    assert [b["style"] for b in result["blocks"]] == ["entry-title"]


def test_a_boxs_last_line_is_not_taken_by_a_smaller_shape_that_begins_just_over_it():
    result = read(page([line(64, 120, "Actions", SIDE), line(64, 200, "It hides until", SIDE),
                        line(64, 212, "the tide turns.", SIDE)],
                       [filled(57, 100, 300, 240), filled(58, 213.5, 200, 300)]))
    assert [b["kind"] for b in result["blocks"]] == ["sidebar"]


def test_a_boxs_title_stays_with_the_words_under_it_when_a_shape_holds_the_title_alone():
    result = read(page([line(120, 182, "Take the Hill", BOLD, 10),
                        line(120, 196, "You climb it now, with all the others.", SIDE, 8.5)],
                       [filled(110, 176, 350, 260), filled(100, 100, 220, 222)]))
    assert [b["text"] for b in result["blocks"]] == ["Take the Hill\nYou climb it now, with all the others."]


def test_words_beside_a_chart_and_over_all_running_text_stand_under_the_heading_before_the_page():
    result = read(page([line(57, 50, "Battles", HEAD, 17), line(57, 90, "A battle has many scenes, all told at length here.")],
                       number=1),
                  page([line(330, 60, "Escape at once, as fast as you can go from there.", SIDE),
                        line(57, 300, "Aftermath", HEAD, 13),
                        line(57, 320, "Scenes end in one way or another, as the story goes.")],
                       [filled(320, 50, 560, 90)], number=2))
    escape = next(b for b in result["blocks"] if b["text"].startswith("Escape"))
    assert escape["headings"] == ["Battles"]


def test_a_space_that_begins_inside_a_split_ligature_parts_no_word():
    chars = [{"c": c, "bbox": (x0, 0, x1, 9)} for c, x0, x1 in
             (("f", 0, 4), ("i", 4, 4), (" ", 2, 3), ("n", 4, 8), (" ", 8, 10), ("o", 10, 14))]
    assert "".join(c["c"] for c in _without_false_spaces(chars)) == "fin o"
    # nor does a space part a word when the next letter is drawn over it
    chars = [{"c": c, "bbox": (x0, 0, x1, 9)} for c, x0, x1 in
             (("a", 0, 4), ("t", 4.1, 7.6), (" ", 7.6, 9.4), ("i", 7.6, 9.7), (" ", 9.7, 11.5), ("o", 11.5, 15))]
    assert "".join(c["c"] for c in _without_false_spaces(chars)) == "ati o"
    # the same with one character for both letters, which is read as the two
    chars = [{"c": c, "bbox": (x0, 0, x1, 9)} for c, x0, x1 in
             (("ﬁ", 0, 5), (" ", 2.5, 4.4), ("n", 5, 9), (" ", 9, 11), ("o", 11, 15))]
    text = "".join(c["c"] for c in _without_false_spaces(chars))
    assert texts(read(page([line(57, 60, f"They {text} it.")]))) == ["They fin o it."]


def test_the_signature_of_a_letter_stands_after_it_with_what_is_printed_under_it():
    around = read(page([line(150, 190, "Scholars of the world,", SIDE, 14), line(150, 215, "I write to you all.", SIDE),
                        line(340, 390, "—Ada", SIDE, 20)],
                       [filled(140, 180, 470, 420), filled(145, 210, 465, 370)]))
    assert [b["text"] for b in around["blocks"]] == ["Scholars of the world,", "I write to you all.\n—Ada"]
    under = read(page([line(130, 100, "I write to you all, and I hope you read.", "PlantinMTPro-Italic", 12),
                       line(360, 112, "—Ada", "EmilyAustin", 20), line(340, 133, "Keeper of Things")]))
    assert under["blocks"][-1]["text"].endswith("—Ada\nKeeper of Things")


def test_a_pull_quote_that_opens_upright_is_a_quote_from_its_first_word():
    opening = Line((121, 539, 241, 554), (Span("Oh, well now, ", BODY, 12, 0, tuple(range(121, 135))),
                                          Span("Ada", "PlantinMTPro-Italic", 12, 0, (200, 207, 214))))
    result = read(page([opening, line(121, 555, "thought of the crabs.", "PlantinMTPro-Italic", 12)]))
    assert [b["style"] for b in result["blocks"]] == ["quote"]


def test_a_word_split_at_the_line_end_is_joined_and_a_real_hyphen_stays():
    result = read(page([
        line(57, 60, "A well-known thing is wonder-"),
        line(57, 73, "ful and stays well-"),
        line(57, 86, "known to every\xadbo\xad"),
        line(57, 99, "dy."),
    ]))
    assert texts(result) == ["A well-known thing is wonderful and stays well-known to everybody."]
    # neither form is printed elsewhere: two words of the book keep their hyphen, a syllable does not
    result = read(page([
        line(57, 60, "A lantern burns long and a govern of the harbour waits."),
        line(57, 73, "Its light is lantern-"), line(57, 86, "long, says the govern-"), line(57, 99, "ment."),
    ]))
    assert texts(result)[0].endswith("Its light is lantern-long, says the government.")
    # nor does a prefix that only happens to be a word
    result = read(page([line(57, 60, "Over the hill lies a shadow."),
                        line(57, 73, "Clouds over-"), line(57, 86, "shadow it.")]))
    assert texts(result)[0].endswith("Clouds overshadow it.")
    # "self-" always keeps it
    result = read(page([line(57, 60, "They sit down for a time of self-"), line(57, 73, "reproach together.")]))
    assert texts(result) == ["They sit down for a time of self-reproach together."]


def test_a_title_that_goes_on_in_small_letters_under_itself_is_one_heading():
    title = "PenumbraSerifStd-Semibol"
    result = read(page([line(207, 53, "What is new in", title, 23), line(206, 82, "the old harbour?", title, 23),
                        line(57, 155, "Everything that floats is counted twice in this town.")]))
    assert [(b["text"], b["headings"]) for b in result["blocks"]] == [
        ("What is new in the old harbour?", ["What is new in the old harbour?"]),
        ("Everything that floats is counted twice in this town.", ["What is new in the old harbour?"])]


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
    other = Span("0o", "CosmereDingbats-Regular", 9.5, 0, (110.0, 118.0))
    two = line(57, 190, "Spend: ")
    two = Line((57, 190, 130, 201), two.spans + (other,))
    result = read(page([*drawn.lines, typed, two], drawn.shapes))
    assert texts(result) == ["Activation: [1 action]", "Activation: [free action]",
                             "Spend: [free action] [opportunity]"]
    assert result["report"]["symbols"] == {"1 action": 1, "free action": 2, "opportunity": 1}


def test_an_arrows_head_and_a_piece_of_a_drawing_are_no_symbol():
    doc = pymupdf.open()
    p = doc.new_page(width=612, height=792)

    def triangle(x, y, point, back):
        shape = p.new_shape()
        for a, b in (((back, y), (point, y + 3.5)), ((point, y + 3.5), (back, y + 7)), ((back, y + 7), (back, y))):
            shape.draw_line(a, b)
        shape.finish(fill=(0, 0, 0), color=None)
        shape.commit()

    for y in (100, 200, 300):
        p.insert_text((70, y), "Lantern", fontsize=9.5)
    triangle(57, 93, point=62.6, back=57)
    triangle(57, 193, point=57, back=62.6)  # points back, as at the end of a diagram's line
    triangle(57, 293, point=62.6, back=57)
    p.draw_circle((57, 296), 2, color=None, fill=(0, 0, 0))  # a second piece touching it
    assert texts(read(read_page(p))) == ["[1 action] Lantern", "Lantern", "Lantern"]


def test_a_piece_inside_an_emblem_is_no_symbol():
    piece = Shape((280, 561, 285, 569), True, 3, (), True)
    ring = Shape((221, 513, 295, 588), True, 4, (), True)
    beside = line(318, 559, "Words of the other column.")
    assert texts(read(page([beside], [piece, ring]))) == ["Words of the other column."]


def test_an_unknown_drawing_is_marked_and_reported():
    odd = Shape((84, 61, 95, 69), filled=True, parts=17, rects=(), dark=True)
    result = read(page([line(57, 60, "Spend ")], [odd]), toc=[(1, "Spend", 1)])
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


def test_a_white_badge_in_a_cell_keeps_its_table():
    grid = [(57 + c * 90, 80 + r * 16, 147 + c * 90, 96 + r * 16) for r in range(3) for c in range(2)]
    badge = Line((151, 115, 200, 126), (Span("Crabs +1", "PlantinMTPro-Bold", 8.5, 0xFFFFFF,
                                             tuple(151 + i * 5 for i in range(8))),))
    lines = [line(61 + c * 90, 83 + r * 16, word, SIDE, 8.5)
             for r, row in enumerate([("Result", "Example"), ("Good", "Calm sea")]) for c, word in enumerate(row)]
    result = read(page([*lines, line(61, 115, "Bad", SIDE, 8.5), badge], [filled(57, 80, 237, 128, grid)]))
    assert [b["table"]["rows"][-1] for b in result["blocks"] if b["kind"] == "table"] == [["Bad", "Crabs +1"]]


def test_a_framed_list_of_one_column_under_its_title_is_a_table():
    grid = [(57, 80 + r * 16, 280, 96 + r * 16) for r in range(4)]
    words = ["Craft", "Net Mending", "Reed Weaving", "Shell Sorting"]
    lines = [line(61, 83 + r * 16, word, SIDE, 8.5) for r, word in enumerate(words)]
    result = read(page([line(57, 62, "Other Made Up Crafts", BOLD, 12), *lines], [filled(57, 80, 280, 144, grid)]))
    assert [b["table"]["rows"] for b in result["blocks"] if b["kind"] == "table"] == [[[w] for w in words]]


def test_a_maps_caption_over_a_table_is_no_part_of_its_name():
    grid = [(57 + c * 90, 80 + r * 16, 147 + c * 90, 96 + r * 16) for r in range(3) for c in range(2)]
    lines = [line(61 + c * 90, 83 + r * 16, word, SIDE, 8.5) for r, row in enumerate(
        [("Who", "Where"), ("Crab", "Sand"), ("Eel", "Reef")]) for c, word in enumerate(row)]
    result = read(page([line(57, 48, "Map 1: The Sand Bar", "LaskiSans-SemiBold", 12),
                        line(57, 62, "Made Up Dwellers", BOLD, 12), *lines], [filled(57, 80, 237, 128, grid)]))
    assert [b["table"]["title"] for b in result["blocks"] if b["kind"] == "table"] == ["Made Up Dwellers"]


def test_a_cell_that_is_only_a_character_of_the_symbol_font_keeps_its_table():
    grid = [(57 + c * 90, 80 + r * 16, 147 + c * 90, 96 + r * 16) for r in range(3) for c in range(2)]
    cells = [["Roll", "Result"], ["Blank", "Lamp"], ["O", "Oar"]]
    lines = [line(61 + c * 90, 83 + r * 16, cells[r][c], "CosmereDingbats-Regular" if cells[r][c] == "O" else SIDE, 8.5)
             for r in range(3) for c in range(2)]
    result = read(page(lines, [filled(57, 80, 237, 128, grid)]))
    assert [b["table"]["rows"][-1] for b in result["blocks"] if b["kind"] == "table"] == [["[opportunity]", "Oar"]]


def test_a_cell_whose_frame_spans_rows_gives_its_value_to_each_and_an_empty_one_to_none():
    cells = [(57, 100, 117, 120), (117, 100, 200, 120), (200, 100, 290, 120),
             (57, 120, 117, 160), (117, 120, 200, 140), (117, 140, 200, 160), (200, 120, 290, 140),
             (200, 140, 290, 160)]
    said = [line(x, y, text, SIDE, 7) for x, y, text in (
        (60, 105, "Kind"), (120, 105, "Shell"), (203, 105, "Note"), (60, 135, "Crab"), (120, 125, "Flat"),
        (203, 125, "Wet"), (120, 145, "Round"))]
    result = read(page(said, [filled(57, 100, 290, 160, cells)]))
    (table,) = [b["table"] for b in result["blocks"] if "table" in b]
    assert table["rows"][1:] == [["Crab", "Flat", "Wet"], ["Crab", "Round", ""]]


def test_two_cells_printed_a_space_apart_are_parted_by_their_frames():
    def row(y):
        return [(57, y, 150, y + 16), (150, y, 190, y + 16), (190, y, 250, y + 16)]

    lines = [line(61, 83, "Boat", SIDE, 8.5), line(154, 83, "Hire", SIDE, 8.5), line(194, 83, "Price", SIDE, 8.5),
             line(61, 99, "Barge", SIDE, 8.5), line(154, 99, "Gift only Gift only", SIDE, 8.5)]
    result = read(page(lines, [filled(57, 80, 250, 112, [*row(80), *row(96)])]))
    assert [b["table"]["rows"][-1] for b in result["blocks"] if b["kind"] == "table"] == [
        ["Barge", "Gift only", "Gift only"]]


def test_a_table_without_a_frame_is_read_from_the_places_of_its_cells():
    cells = [["Icon", "Meaning"], ["One", "first of all"], ["Two", "the second one"]]
    lines = [line(x, 80 + r * 12, row[c], SIDE, 8.5) for r, row in enumerate(cells) for c, x in enumerate((60, 140))]
    result = read(page(lines))
    assert [b["table"]["rows"] for b in result["blocks"] if b["kind"] == "table"] == [cells]


def test_the_first_line_of_a_headers_cells_stays_with_its_cells():
    rows = [["Beast", "Speed", "Capacity", "Price"], ["Hound", "fast", "40 lb.", "9 mk"],
            ["Ox", "slow", "90 lb.", "7 mk"]]
    at = (60, 125, 185, 268)
    lines = [line(at[2], 90, "Carrying", BOLD, 8.5), line(257, 90, "Purchase", BOLD, 8.5)]
    lines += [line(at[c], 100 + r * 14, cell, BOLD if r == 0 else SIDE, 8.5)
              for r, row in enumerate(rows) for c, cell in enumerate(row)]
    result = read(page(lines))
    rows[0][2:] = ["Carrying Capacity", "Purchase Price"]
    assert [b["table"]["rows"] for b in result["blocks"] if b["kind"] == "table"] == [rows]
    assert [b["kind"] for b in result["blocks"]] == ["table"]


def test_a_list_with_points_is_no_table():
    made = page([line(57, 40, "Moors", HEAD, 18), line(66, 100, "•", SIDE), line(84, 100, "Bring a shell.", SIDE),
                 line(66, 114, "•", SIDE), line(84, 114, "Wear a hat.", SIDE)], [filled(57, 90, 294, 130)])
    blocks = read(made)["blocks"]
    assert not [b for b in blocks if b["kind"] == "table"]
    assert "Bring a shell." in blocks[-1]["text"] and "Wear a hat." in blocks[-1]["text"]


def test_a_frames_edge_without_a_word_is_no_column():
    cells = [["Name", "Price"], ["Crab", "2"], ["Eel", "3"]]
    lines = [line(x + 4, 84 + r * 20, row[c], SIDE, 8.5) for r, row in enumerate(cells) for c, x in enumerate((60, 140))]
    rects = [(x, 80 + r * 20, x + w, 100 + r * 20) for r in range(3) for x, w in ((60, 80), (140, 80), (220, 20))]
    result = read(page(lines, [filled(60, 80, 240, 140, rects)]))
    assert [b["table"]["rows"] for b in result["blocks"] if b["kind"] == "table"] == [cells]


def test_the_captions_of_pictures_side_by_side_are_no_table():
    lines = [line(x, y, word, "LaskiSans-SemiBold", 12) for y, row in ((640, ("red", "tan")), (652, ("crab", "eel")))
             for x, word in zip((100, 300), row)]
    assert all(b["kind"] != "table" for b in read(page(lines))["blocks"])


def test_the_lettering_of_a_picture_is_no_table():
    grid = [(57 + c * 40, 80 + r * 40, 97 + c * 40, 120 + r * 40) for r in range(2) for c in range(3)]
    lines = [line(57 + c * 40 + 10, 90 + r * 40, "abcdef"[r * 3 + c], BOLD, 13) for r in range(2) for c in range(3)]
    result = read(page(lines, [filled(57, 80, 177, 160, grid)]))
    assert [b for b in result["blocks"] if b["kind"] == "table"] == []


def test_a_line_nobody_placed_is_reported_by_its_page():
    stray = line(250, 300, "slanted words in the middle", rotated=True)
    result = read(page([stray, line(57, 60, "Normal words.")], number=7), toc=[(1, "Normal words", 7)])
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


def reasons(result):
    return [(x["page"], x["reason"]) for x in result["report"]["looks"]]


def test_large_print_is_no_picture_description_and_a_large_sign_beside_words_is_no_part_of_their_line():
    doc = pymupdf.open()
    p = doc.new_page(width=612, height=792)
    p.insert_text((200, 120), "Lantern", fontsize=72)
    assert [ln.text for ln in read_page(p).lines] == ["Lantern"]
    p = doc.new_page(width=612, height=792)
    p.insert_text((60, 300), "choose one of these:", fontsize=10)
    p.insert_text((150, 300), "O", fontsize=72)
    (found,) = read_page(p).lines
    assert found.text.strip() == "choose one of these:" and found.box[3] - found.box[1] < 20


def test_a_foot_printed_once_beside_the_page_number_is_a_foot_like_the_others():
    def foot(number, words):
        return page([line(57, 60, "Made up words."), line(34, 752, str(number)), line(57, 752, words)],
                    number=number)

    result = read(foot(1, "Ferns"), foot(2, "Ferns"), foot(3, "Mosses"),
                  page([line(34, 752, "4"), line(57, 752, "A last line of running words.", size=11)], number=4))
    assert "Mosses" not in texts(result) and "A last line of running words." in texts(result)


def test_a_line_drawn_from_a_picture_makes_its_words_a_label():
    doc = pymupdf.open()
    drawn = doc.new_page(width=612, height=792)
    for color, width in (((1, 1, 1), 0.75), ((0, 0, 0), 0.4)):
        drawn.draw_line((386, 100), (460, 130), color=color, width=width)
    drawn.draw_line((40, 300), (90, 300), color=(0, 0, 0), width=0.4)  # a rule of one colour leads nowhere
    leaders = read_page(drawn).leaders
    assert leaders == [((386, 100), (460, 130))]
    made = page([line(57, 90, "A sentence that the picture's words"), line(330, 92, "Long beak", SIDE),
                 line(330, 104, "of the bird.", SIDE), line(57, 102, "do not break.")])
    made.leaders = leaders
    result = read(made)
    assert texts(result) == ["A sentence that the picture's words do not break.", "Long beak of the bird."]
    assert [b.get("callout", False) for b in result["blocks"]] == [False, True]


def test_a_picture_card_and_the_box_under_its_picture_are_one_and_a_note_on_a_picture_is_a_caption():
    made = page([line(64, 60, "Mud", SIDE, 11.5), line(64, 80, "Wet • Dark • Slow", SIDE, 10),
                 line(64, 310, "It holds the shape of a foot.", SIDE, 10),
                 line(330, 60, "A crab waits in the mud", SIDE, 10), line(330, 72, "by the river.", SIDE, 10),
                 line(330, 400, "A box of a rule's own words.", SIDE, 8.5), line(330, 500, "A lamp at dusk.", SIDE),
                 Line((330, 460, 480, 471), (Span("Newt ", "LaskiSans-Bold", 9.5, 0x6a1f24, (330,) * 5),
                                             Span("in her pool.", SIDE, 9.5, 0xFFFFFF, (356,) * 12)))],
                [filled(57, 54, 290, 100), filled(57, 300, 290, 340), filled(320, 54, 550, 100),
                 filled(320, 390, 550, 430), filled(320, 454, 550, 476)])
    made.images = [(57, 100, 290, 300), (320, 40, 560, 520)]
    made.leaders = [((100, 700), (200, 720))]  # only a book whose pictures are labelled has cards and notes
    assert [(b["kind"], b.get("card", False), b.get("note", False), b["text"]) for b in read(made)["blocks"]] == [
        ("sidebar", True, False, "Mud\nWet • Dark • Slow\nIt holds the shape of a foot."),
        ("caption", False, True, "A crab waits in the mud by the river."),
        ("sidebar", False, False, "A box of a rule's own words."),
        ("caption", False, True, "Newt in her pool."),  # a picture's note may open with a name in colour
        ("caption", False, True, "A lamp at dusk.")]


def test_a_card_does_not_stand_under_a_heading_that_is_not_over_it():
    made = page([line(57, 40, "Moors", "PenumbraSerifStd-SemiBold", 25),
                        line(330, 300, "Pools", HEAD, 18),
                        line(330, 325, "Made up words about the pools of the moor, and more of them."),
                        line(64, 310, "Heron", SIDE, 11.5), line(64, 330, "It stands.", SIDE, 10),
                        line(330, 500, "Frog", SIDE, 11.5), line(330, 520, "It sits.", SIDE, 10)],
                       [filled(57, 304, 290, 350), filled(320, 494, 550, 540)])
    made.leaders = [((100, 700), (200, 720))]
    result = read(made)
    assert {b["text"].split("\n")[0]: b["headings"] for b in result["blocks"] if b.get("card")} == {
        "Heron": ["Moors"], "Frog": ["Moors", "Pools"]}


def test_a_picture_description_nobody_printed_is_left_out_and_counted(monkeypatch):
    described = line(57, 60, "a picture of many made up things", size=80)
    monkeypatch.setattr("bookextractor.cosmere.lines._extract", lambda page, more: [] if more else [described])
    found = read_page(pymupdf.open().new_page(width=612, height=792))
    assert found.lines == []
    assert read(found)["report"]["leftOut"]["description"] == 1


def test_words_laid_over_other_print_are_left_out_and_an_accent_is_not(monkeypatch):
    over, name = line(57, 60, "a tale of a die"), line(57, 90, "Móra of the lamps")
    under = [line(57, 60, "12 34"), line(57, 90, "Mora of the lamps")]
    monkeypatch.setattr("bookextractor.cosmere.lines._extract", lambda page, more: under if more else [over, name])
    found = read_page(pymupdf.open().new_page(width=612, height=792))
    assert [ln.text for ln in found.lines] == ["Móra of the lamps"]


def test_a_page_of_names_and_drawings_lends_no_heading_to_what_follows():
    first = page([line(57, 60, "Old Part", HEAD, 18), line(57, 90, "Words.")])
    chart = page([line(57, 40, "Table of Lamps", "PenumbraSerifStd-SemiBold", 23),
                  *(line(57, 90 + 40 * n, f"lamp {n}", BOLD, 11) for n in range(8))], number=2)
    after = page([line(57, 60, "The table's words stand alone here.", SIDE, 8.5)], number=3)
    assert read(first, chart, after)["blocks"][-1]["headings"] == ["Old Part"]


def test_a_box_under_a_pages_title_follows_it_and_stands_under_it():
    first = page([line(57, 60, "Old Part", HEAD, 18), line(57, 90, "Words.")])
    second = page([
        line(330, 40, "Text of the right column above."),
        line(200, 100, "New Part With A Very Long Centred Name", HEAD, 18),
        line(64, 150, "Words inside the box.", SIDE),
        line(330, 300, "Text of the right column below."),
    ], [filled(57, 130, 290, 200)], number=2)
    blocks = read(first, second)["blocks"]
    box = next(b for b in blocks if b["kind"] == "sidebar")
    assert box["headings"] == ["New Part With A Very Long Centred Name"]
    assert [b["text"] for b in blocks].index(box["text"]) > [b["text"] for b in blocks].index(box["headings"][0])


def test_a_page_with_pictures_and_no_text_and_a_book_without_blocks_are_asked_about():
    art = PageLines(2, 612, 792, [], [], pictures=True)
    result = read(page([line(57, 60, "Words.")]), art, toc=[(1, "Words", 1)])
    assert reasons(result) == [(2, "no-text")] and result["report"]["needsLook"] is True
    assert ("no-text" in [r for _, r in reasons(read(page([])))])


def test_body_text_at_the_foot_or_in_the_artists_type_stays():
    result = read(
        page([line(57, 750, "The last words of a long page."), line(62, 300, "Words of a small box.", SIDE, 8),
              line(460, 770, "Some Chapter Name"), line(3, 700, "Made Up Painter", SIDE, 8)]),
        page([line(460, 770, "Some Chapter Name")], number=2))
    assert sorted(texts(result)) == ["The last words of a long page.", "Words of a small box."]
    assert result["report"]["leftOut"]["foot"] == 2 and result["report"]["leftOut"]["artist"] == 1


def test_letters_that_reach_no_block_are_counted_by_page(monkeypatch):
    real = assemble.__globals__["paragraphs"]
    monkeypatch.setattr("bookextractor.cosmere.reading.paragraphs", lambda *a, **kw: real(*a, **kw)[:-1])
    result = read(page([line(57, 60, "Kept words."), line(57, 200, "Vanishing words.")], number=3),
                  toc=[(1, "Kept words", 3)])
    assert reasons(result) == [(3, "unplaced-line")]
    assert "Vanishing" not in result["report"]["looks"][0]["detail"]


def test_a_book_without_a_table_of_contents_is_asked_about():
    result = read(page([line(57, 60, "Words.")]))
    assert result["report"]["contentsLines"] == 0 and reasons(result) == [(1, "contents-line")]


def test_the_stamps_type_is_known_from_any_page_and_a_short_number_is_prose():
    result = read(page([line(5, 782, "Made Up Buyer", "Helvetica", 6), line(57, 60, "Take order #3 first.")]),
                  page([line(80, 782, "Order #12345678", "Helvetica", 6)], number=2))
    assert texts(result) == ["Take order #3 first."]
    assert result["report"]["leftOut"]["order-line"] == 2


def test_a_short_order_number_is_a_stamp_unless_the_book_printed_it_in_its_text():
    result = read(page([line(150, 300, "Made Up Buyer (Order #1234)", "Helvetica", 6),
                        line(57, 60, "Take order #3 first."),
                        line(57, 400, "Order #12 and Order #12345678")]),
                  page([line(150, 775, "Other Buyer (Order #5678)", "Helvetica", 6),
                        line(150, 782, "Third Buyer (Order #9012)")], number=2))
    assert texts(result) == ["Take order #3 first."]
    assert result["report"]["leftOut"]["order-line"] == 4


def test_three_columns_are_read_one_after_another_and_an_entry_is_one_block():
    def entries(x, name):
        out = []
        for i in range(4):
            y = 100 + i * 45
            lead = f"{name} term {i} of a long kind"
            out += [line(x, y, lead, BOLD, 9.5), line(x + 12, y + 13, "goes on (kind):", BOLD, 9.5),
                    line(x + 12, y + 26, "and says what it is.", SIDE, 9.5)]
        return out

    result = read(page([*entries(57, "first"), *entries(227, "second"), *entries(397, "third")]))
    found = texts(result)
    assert len(found) == 12
    assert [t.split()[0] for t in found] == ["first"] * 4 + ["second"] * 4 + ["third"] * 4
    assert found[0] == "first term 0 of a long kind goes on (kind): and says what it is."
    # a sub-entry is set in as a whole, and an entry whose first line ends a sentence still has its set-in lines
    sub = Line((69, 126, 200, 137), (Span("sub:", BOLD, 9.5, 0, (69.0, 73.0, 77.0, 81.0)),
                                     Span(" a part", SIDE, 9.5, 0, tuple(90 + i * 4 for i in range(7)))))
    more = [line(57, 100, "Term: what it is", BOLD), line(69, 113, "and more.", SIDE),
            sub, line(69, 139, "of the term", SIDE),
            line(57, 152, "Next one. It is this.", BOLD), line(69, 165, "And this too.", SIDE)]
    assert texts(read(page(more))) == ["Term: what it is and more.", "sub: a part of the term",
                                       "Next one. It is this. And this too."]
    # a column of sub-entries only: each one's term may run over two lines, and a page number ends no sentence
    def led(y, lead, more):
        xs = tuple(57 + i * 4 for i in range(len(lead) + len(more)))
        return Line((57, y, 250, y + 11), (Span(lead, BOLD, 9.5, 0, xs[:len(lead)]),
                                           Span(more, SIDE, 9.5, 0, xs[len(lead):])))

    column = [line(57, 100, "One, Long (kind,", BOLD), led(113, "tree):", " words 12"),
              line(57, 126, "Two, Long (kind,", BOLD), led(139, "tree):", " words 15")]
    assert texts(read(page(column))) == ["One, Long (kind, tree): words 12", "Two, Long (kind, tree): words 15"]


def test_boxes_joined_by_a_drawn_arrow_are_no_table_and_an_off_page_frame_joins_no_titles():
    left, right, arrow = (60, 200, 200, 260), (215, 200, 355, 260), (120, 215, 300, 240)
    lines = [line(64, 205, "Left box title", BOLD, 9.5), line(219, 205, "Right box title", BOLD, 9.5),
             line(64, 245, "Left words.", SIDE), line(219, 245, "Right words.", SIDE),
             line(70, 310, "One Tree", BOLD, 12), line(230, 310, "Two Tree", BOLD, 12)]
    shapes = [filled(*r, [r]) for r in (left, right, arrow)]
    shapes += [filled(-180, 300, 300, 340), filled(60, 300, 200, 700), filled(215, 300, 355, 700),
               filled(150, 238, 240, 270)]  # a shadow across both boxes, smaller than either
    result = read(page(lines, shapes))
    assert result["report"]["tables"] == 0
    assert sorted(texts(result, "sidebar")) == [
        "Left box title\nLeft words.", "One Tree", "Right box title\nRight words.", "Two Tree"]


def test_a_tall_last_row_belongs_to_its_table():
    cols = (57, 130, 220)
    rows = ((80, 96), (96, 112), (112, 210))
    grid = [(cols[c], top, cols[c + 1], bottom) for top, bottom in rows for c in range(2)]
    lines = [line(cols[c] + 4, top + 3, f"cell {r} {c}", SIDE, 8.5)
             for r, (top, _) in enumerate(rows) for c in range(2)]
    lines.append(line(61, 195, "last words", SIDE, 8.5))
    result = read(page(lines, [filled(57, 80, 220, 210, grid)]))
    assert [b["kind"] for b in result["blocks"]] == ["table"]
    assert result["blocks"][0]["table"]["rows"][-1] == ["cell 2 0 last words", "cell 2 1"]


def test_a_pull_quote_does_not_split_the_paragraph_that_goes_on_in_the_next_column():
    result = read(page([
        line(57, 600, "A sentence that starts in the left"),
        line(70, 660, "Made up saying.", "PlantinMTPro-LightItalic", 14),
        line(90, 677, "\u2014Speaker", "PlantinMTPro-Light", 12),
        line(318, 60, "column and ends in the right."),
    ]))
    assert [(b["style"], b["text"]) for b in result["blocks"]] == [
        ("body", "A sentence that starts in the left column and ends in the right."),
        ("quote", "Made up saying. \u2014Speaker")]


CHAPTER = "PenumbraSerifStd-SemiBold"


def headings_of(result, text):
    return next(b["headings"] for b in result["blocks"] if b["text"] == text)


def test_a_chapter_number_opens_the_next_chapter_and_is_no_entry_of_the_one_before():
    first = page([line(250, 70, "Old Land", CHAPTER, 23), line(57, 140, "A Part", HEAD, 18), line(57, 170, "Words.")])
    second = page([line(274, 46, "Chapter 2", BOLD, 16), line(250, 70, "New Land", CHAPTER, 23),
                   line(57, 140, "Other words.")], number=2)
    result = read(first, second)
    assert headings_of(result, "Chapter 2") == ["Chapter 2"]
    assert headings_of(result, "Other words.") == ["Chapter 2: New Land"]


HAND = "Houschka-Medium"


def handouts():
    """A page of an appendix: each letter stands beside, under or before its title."""
    return page([line(274, 40, "Appendix D", BOLD, 16), line(250, 70, "Letters", CHAPTER, 23),
                 line(90, 215, "Reed Letter", HEAD, 18), grey(90, 233, "chapter 1"),
                 line(252, 213, "The reeds are cut and dry.", SIDE),
                 line(318, 425, "Rush Letter", HEAD, 18), grey(318, 443, "chapter\xa01"),
                 line(64, 422, "The rushes are still wet.", SIDE),
                 line(394, 504, "Moss Letter", HEAD, 18), grey(480, 522, "chapter 2"),
                 line(345, 560, "The moss is gone.", SIDE)],
                [filled(245, 205, 485, 363), filled(50, 415, 293, 702), filled(338, 550, 549, 701)])


def test_a_handout_stands_under_its_own_title_and_the_chapter_it_names_heads_nothing():
    result = read(handouts())
    place = ["Appendix D: Letters"]
    assert headings_of(result, "The reeds are cut and dry.") == [*place, "Reed Letter"]
    assert headings_of(result, "The rushes are still wet.") == [*place, "Rush Letter"]
    assert headings_of(result, "The moss is gone.") == [*place, "Moss Letter"]
    assert headings_of(result, "chapter 2") == [*place, "Moss Letter"]
    assert {b["kind"] for b in result["blocks"]} == {"text"}  # the letter is its title's words, no box beside them
    said = texts(result)
    assert said.index("Reed Letter") < said.index("The reeds are cut and dry.") < said.index("Rush Letter")
    ids = [b["id"] for b in result["blocks"]]
    assert ids == [f"some-book.p1.{i + 1}" for i in range(len(ids))]


def test_a_chapter_named_on_the_line_of_a_handouts_title_is_no_part_of_the_title():
    title = Line((57, 50, 215, 71), (Span("Marsh Traps ", HEAD, 18, 0, tuple(57 + i * 8 for i in range(12))),
                                     Span("chapter\xa0", BOLD, 12, 0x665154, tuple(160 + i * 6 for i in range(8))),
                                     Span("4", "LaskiSans-ExtraBold", 8.9, 0x665154, (208,))))
    made = page([title, line(57, 80, "The traps of the marsh are listed on this page for you."),
                 line(325, 210, "Another trap?", BOLD, 11), line(325, 226, "Ask for it.", SIDE)],
                [filled(312, 204, 554, 244)])
    made.leaders = [((100, 700), (200, 720))]
    result = read(page([line(250, 70, "Letters", CHAPTER, 23)]), made)
    result["blocks"] = result["blocks"][1:]
    assert result["blocks"][-1]["headings"] == ["Letters", "Marsh Traps"]
    assert texts(result)[:2] == ["Marsh Traps", "chapter 4"]
    assert result["blocks"][1]["headings"] == ["Letters", "Marsh Traps"] and result["blocks"][1]["style"] == "body"
    assert [b["kind"] for b in result["blocks"]][-1] == "sidebar"  # a box beside running words stays a box


def test_a_handout_goes_on_over_a_numbered_page_and_a_page_without_a_number_is_another_one():
    foot = [line(460, 752, "Appendix D: Letters"), line(565, 752, "35")]
    longer = page([line(57, 100, "And this is how the letter about the moss goes on and ends."), *foot], number=2)
    news = page([line(57, 100, "News of the marsh and of everyone who lives in it.")], number=3)
    result = read(handouts(), longer, news)
    assert [b["headings"] for b in result["blocks"][-2:]] == [["Appendix D: Letters", "Moss Letter"],
                                                             ["Appendix D: Letters"]]


def test_a_handouts_title_on_the_page_before_it_stands_over_that_page():
    first = page([line(250, 70, "Letters", CHAPTER, 23), line(160, 700, "opposite: Marsh Map", HEAD, 18),
                  grey(500, 721, "chapter\xa06"), line(565, 752, "35")])
    result = read(first, page([line(200, 100, "HUT", "OldPress-Roman")], number=2))
    assert headings_of(result, "HUT") == ["Letters", "Marsh Map"]
    assert texts(result)[1:3] == ["Marsh Map", "opposite: chapter 6"]


def test_a_lines_first_words_drawn_once_more_over_it_are_read_once():
    result = read(page([line(87, 169, "Good news:", "OldPress-Script", 30),
                        line(87, 169, "Good news: the reeds are dry.", "OldPress-Script", 30)]))
    assert texts(result) == ["Good news: the reeds are dry."]


def test_a_chapters_number_printed_in_small_letters_is_a_chapter_like_the_others():
    result = read(page([line(274, 46, "chapter 7", BOLD, 16), line(250, 70, "New Land", CHAPTER, 23)]))
    assert result["blocks"][-1]["headings"] == ["Chapter 7: New Land"]


def test_a_box_that_fills_a_column_of_running_words_is_no_card_and_stands_under_their_heading():
    made = page([line(57, 40, "Moors", "PenumbraSerifStd-SemiBold", 25), line(57, 100, "Pools", HEAD, 18),
                 line(57, 125, "Made up words about the pools of the moor, and more of them."),
                 line(318, 100, "More made up words about the pools, in the other column."),
                 line(325, 310, "Heron", SIDE, 11.5), line(325, 330, "It stands.", SIDE, 10)],
                [filled(318, 304, 554, 350)])
    made.leaders, made.images = [((100, 700), (200, 720))], [(-1, -9, 621, 801)]
    box = next(b for b in read(made)["blocks"] if b["kind"] == "sidebar")
    assert box["headings"] == ["Moors", "Pools"] and "card" not in box
    made.images.append((317, 200, 555, 303))  # its picture stands right on it: a card after all
    assert next(b for b in read(made)["blocks"] if b["kind"] == "sidebar")["card"]


def test_a_box_over_the_tables_of_its_column_is_no_card():
    made = page([line(57, 40, "Moors", "PenumbraSerifStd-SemiBold", 25), line(57, 100, "Pools", HEAD, 18),
                 line(57, 125, "Made up words about the pools of the moor, and more of them."),
                 line(325, 110, "Heron", SIDE, 11.5), line(325, 130, "It stands.", SIDE, 10), *cells(318, 300)],
                [filled(318, 104, 554, 150), *frames(318, 300)])
    made.leaders, made.images = [((100, 700), (200, 720))], [(-1, -9, 621, 801)]
    result = read(made)
    assert [b["kind"] for b in result["blocks"]].count("table") == 1
    assert next(b for b in result["blocks"] if b["kind"] == "sidebar")["headings"] == ["Moors", "Pools"]


def test_a_box_alone_in_one_of_the_books_columns_is_no_card():
    words = "Made up words about the pools of the moor, and more of them."
    others = [page([line(57, 100, words), line(318, 100, words)], number=n) for n in range(2, 12)]
    made = page([line(57, 40, "Moors", "PenumbraSerifStd-SemiBold", 25), line(57, 100, "Pools", HEAD, 18),
                 line(57, 125, words), line(325, 110, "Heron", SIDE, 11.5), line(325, 130, "It stands.", SIDE, 10)],
                [filled(318, 104, 554, 150)])
    made.leaders, made.images = [((100, 700), (200, 720))], [(-1, -9, 621, 801)]
    assert "card" in next(b for b in read(made)["blocks"] if b["kind"] == "sidebar")
    box = next(b for b in read(made, *others)["blocks"] if b["kind"] == "sidebar")
    assert box["headings"] == ["Moors", "Pools"] and "card" not in box


def test_a_box_to_read_out_is_the_columns_text_though_a_picture_lies_under_the_whole_page():
    words = "Made up words about the pools of the moor, and more of them."
    others = [page([line(57, 100, words), line(318, 100, words)], number=n) for n in range(2, 12)]
    made = page([line(57, 40, "Moors", "PenumbraSerifStd-SemiBold", 25), line(57, 100, "Pools", HEAD, 18),
                 line(57, 125, words), line(66, 160, "The water of the pool lies still before you.", SIDE, 9.5),
                 line(66, 172, "Nothing moves on it.", SIDE, 9.5),
                 line(57, 220, "Herons", HEAD, 18), line(57, 245, words),
                 line(66, 270, "A heron calls.", SIDE, 9.5),  # on a strip too low for a box
                 line(318, 100, "Cranes", HEAD, 18), line(318, 125, words),
                 line(318, 150, "The crane strikes once, and whoever it hits is wet until morning.", SIDE, 9.5)],
                [filled(57, 154, 294, 190), filled(57, 265, 294, 286)])
    made.leaders, made.images = [((400, 700), (500, 720))], [(-1, -9, 621, 801)]
    blocks = read(made, *others)["blocks"]
    found = {start: next(b for b in blocks if start in b["text"]) for start in ("The water", "A heron", "The crane")}
    assert {start: (b["kind"], b["headings"]) for start, b in found.items()} == {
        "The water": ("sidebar", ["Moors", "Pools"]), "A heron": ("text", ["Moors", "Herons"]),
        "The crane": ("text", ["Moors", "Cranes"])}


def cells(x, y, title="Birds"):
    return [line(x, y, title, BOLD, 12), line(x + 7, y + 20, "d4", BOLD, 8.5), line(x + 60, y + 20, "Bird", BOLD, 8.5),
            line(x + 7, y + 38, "1", SIDE, 8.5), line(x + 60, y + 38, "Heron", SIDE, 8.5),
            line(x + 7, y + 54, "2", SIDE, 8.5), line(x + 60, y + 54, "Crane", SIDE, 8.5)]


def frames(x, y):
    rows = [(x, y + 17, x + 236, y + 33), (x, y + 33, x + 236, y + 49), (x, y + 49, x + 236, y + 65)]
    return [filled(*row, rects=[(row[0], row[1], x + 50, row[3]), (x + 50, row[1], row[2], row[3])]) for row in rows]


def test_a_table_named_like_the_section_before_the_one_it_landed_in_stands_under_that_section():
    result = read(page([line(57, 50, "Moors", HEAD, 18), line(57, 80, "Birds", HEAD, 13.5),
                        line(57, 100, "Roll for the birds of the moor on the Birds table."),
                        line(57, 300, "Fish", HEAD, 13.5),
                        line(57, 320, "There are no fish in the moor, as everyone there knows."), *cells(318, 80)],
                       frames(318, 80)))
    assert next(b for b in result["blocks"] if b["kind"] == "table")["headings"] == ["Moors", "Birds"]


def test_the_small_grey_name_under_a_persons_picture_is_a_caption():
    result = read(page([line(57, 100, "Words of the moor that run on for more than forty letters."),
                        grey(234, 669, "Ann Reed,", "LaskiSans-SemiBold", 10.6),
                        grey(240, 680, "ferrier", "LaskiSans-SemiBold", 10.6)]))
    assert result["blocks"][-1]["kind"] == "caption"


def test_a_title_drawn_twice_at_one_place_is_read_once():
    title = line(96, 111, "Lantern Hall", CHAPTER, 24)
    cap = line(55, 204, "O ", BOLD, 57)
    result = read(page([title, title, cap, cap, line(97, 215, "nce there was a lamp that burned all night.")]))
    assert texts(result) == ["Lantern Hall", "Once there was a lamp that burned all night."]
    assert headings_of(result, texts(result)[1]) == ["Lantern Hall"]


def test_a_first_letter_drawn_in_two_colours_that_is_a_word_of_its_own_stays_one():
    cap = Span("A ", BOLD, 57, 0, (57.0, 90.0))
    both = Line((57, 204, 101, 262), (cap, Span("A ", BOLD, 57, 1, (57.0, 90.0))))
    result = read(page([line(96, 111, "Lantern Hall", CHAPTER, 24), both,
                        line(94, 215, "lamp burned all night in the hall.")]))
    assert texts(result) == ["Lantern Hall", "A lamp burned all night in the hall."]


def test_a_line_of_figures_set_in_a_headings_type_is_no_heading():
    result = read(page([line(57, 90, "Rolling Dice", HEAD, 18), line(57, 130, "1 2 3 4", BOLD, 16),
                        line(57, 160, "Words about the dice.")]))
    assert headings_of(result, "Words about the dice.") == ["Rolling Dice"]
    assert any("1 2 3 4" in text for text in texts(result))


def test_a_box_that_lists_actions_is_no_talents_box():
    listed = {"kind": "sidebar", "text": "[1 action] Chasing a Crab\n[1 action] Asking around (DC 10)"}
    talent = {"kind": "sidebar", "text": "[1 action] Crab Lore\nPrerequisite: none"}
    assert not is_box(listed) and is_box(talent)


def test_a_contents_line_that_leads_back_to_the_cover_is_led_to_its_title_or_reported():
    cover = page([line(57, 90, "Lost Piece and Made Up Tale")])
    letter = page([line(250, 70, "A Letter", CHAPTER, 23), line(57, 140, "Words.")], number=2)
    tale = page([line(250, 70, "Made Up Tale", CHAPTER, 23), line(57, 140, "More words.")], number=3)
    result = read(cover, letter, tale, toc=[[1, "A Letter", 2], [1, "Made Up Tale", 1], [1, "Lost Piece", 1]])
    assert [c["page"] for c in result["contents"]] == [2, 3, 1]
    assert [look["detail"] for look in result["report"]["looks"] if look["reason"] == "contents-line"] \
        == ["contents line 3 leads to the cover"]


def test_a_box_that_words_announce_at_a_columns_end_comes_before_the_next_column():
    result = read(page([line(57, 600, "Say what the old ferryman tells them,"), line(57, 613, "which is this:"),
                        line(66, 650, "The river is high tonight.", SIDE), line(320, 100, "Then they cross over.")],
                       [filled(57, 640, 290, 700)]))
    assert [b["text"] for b in result["blocks"]] == [
        "Say what the old ferryman tells them, which is this:", "The river is high tonight.", "Then they cross over."]


def test_the_line_under_a_title_that_says_what_adventure_it_is_heads_nothing():
    result = read(page([line(250, 70, "Old Lantern", CHAPTER, 23), line(230, 90, "A Tier 2 Adventure by Some One", BOLD, 11),
                        line(57, 140, "The lamp goes out.")]),
                  page([line(250, 70, "New Lantern", CHAPTER, 23), line(230, 90, "An Adventure for Young Crabs", BOLD, 11),
                        line(235, 103, "in a Made Up Setting", BOLD, 11), line(57, 140, "The crab wakes.")], number=2))
    assert headings_of(result, "The lamp goes out.") == ["Old Lantern"]
    assert headings_of(result, "The crab wakes.") == ["New Lantern"]
    assert "A Tier 2 Adventure by Some One" in texts(result)


def test_words_ending_in_a_colon_go_on_with_the_line_printed_right_under_them():
    lines = [line(57, 400, "A long made up line that runs over both halves of the page, so here are the isles:"),
             line(57, 413, "Reed and Sand."), line(66, 650, "A box further down.", SIDE)]
    result = read(page(lines, [filled(57, 640, 290, 700)]))
    assert texts(result)[0].endswith("the isles: Reed and Sand.")


def test_a_small_label_in_the_chapters_type_replaces_no_chapter():
    result = read(page([line(250, 70, "Old Land", CHAPTER, 23), line(57, 140, "SAMPLE", CHAPTER, 11),
                        line(57, 300, "Words below the sample.")]))
    assert headings_of(result, "Words below the sample.") == ["Old Land"]


def test_a_groups_title_still_stands_over_what_follows_the_chapters_tree():
    before = page([line(250, 70, "Lantern Order", CHAPTER, 23), line(57, 140, "Order Gifts", HEAD, 16),
                   line(57, 170, "First Gift", HEAD, 13), line(57, 200, "Words.")])
    tree = page([line(96, 111, "Lantern Order", CHAPTER, 24), line(132, 140, "Order Tree", HEAD, 14),
                 line(64, 250, "Box words.", SIDE)], [filled(57, 230, 290, 300)], number=2)
    after = page([line(57, 60, "Second Gift", HEAD, 13), line(57, 90, "Other words.")], number=3)
    result = read(before, tree, after)
    assert headings_of(result, "Box words.")[0] == "Lantern Order" and "Order Gifts" not in headings_of(result, "Box words.")
    assert headings_of(result, "Other words.") == ["Lantern Order", "Order Gifts", "Second Gift"]


def test_an_entry_goes_on_after_a_tree_page_with_a_title_of_its_own():
    before = page([line(250, 70, "Old Land", CHAPTER, 23), line(57, 170, "First Gift", HEAD, 13),
                   line(57, 200, "Words.")])
    tree = page([line(132, 140, "Other Shapes", HEAD, 16), line(64, 250, "Box words.", SIDE)],
                [filled(57, 230, 290, 300)], number=2)
    rest = "The rest of the gift, told at some length over there."
    after = page([line(57, 60, rest), line(57, 100, "Next Gift", HEAD, 13), line(57, 130, "Other words.")], number=3)
    result = read(before, tree, after)
    assert headings_of(result, "Box words.")[-1] == "Other Shapes"
    assert headings_of(result, rest) == ["Old Land", "First Gift"]
    assert headings_of(result, "Other words.") == ["Old Land", "Next Gift"]


def test_the_reading_says_how_printed_pages_run_how_large_they_are_and_what_the_contents_list():
    pages = [page([line(57, 60, "Words."), line(565, 752, str(number - 4))], number=number) for number in (5, 6, 7)]
    pages.append(page([line(565, 752, "99")], number=8))
    result = read(*pages, toc=[(1, "Chapter 1: \nNew Land ", 5), (2, "A Part", 6), (1, "Nowhere", -1)])
    assert result["pageOffset"] == 4 and result["pageSize"] == [612, 792]
    assert result["contents"] == [{"title": "Chapter 1: New Land", "level": 1, "page": 5},
                                  {"title": "A Part", "level": 2, "page": 6}]
    assert read(page([line(57, 60, "Words.")]))["pageOffset"] is None


def test_a_parts_number_large_light_titles_and_bylines_of_small_books_are_read():
    light, folio = "PlantinMTPro-Light", "Gibson-Regular"
    words = "Made up words that run on for more than forty letters of a line."
    result = read(page([line(130, 40, "Part 2", BOLD, 13), line(130, 70, "Wading", "PenumbraSerifStd-SemiBold", 23),
                        line(57, 130, words)], number=1),
                  page([line(57, 40, "Deep Water", light, 40), line(57, 100, "Shallow Water", light, 24),
                        line(57, 130, words), line(57, 700, "BY ADA LOW", folio, 10),
                        line(500, 756, "ADA PAINTER", "Gibson-Book", 10)], number=2),
                  page([line(57, 40, "Ripples", light, 40), line(57, 90, "By Ada Low", BOLD, 11),
                        line(57, 130, words)], number=3))
    assert headings_of(result, words) == ["Part 2: Wading"] and "ADA PAINTER" not in texts(result)
    assert [b["headings"] for b in result["blocks"] if b["text"] == words][1:] == [
        ["Deep Water", "Shallow Water"], ["Ripples"]]
    assert [b["style"] for b in result["blocks"] if b["text"].upper() == "BY ADA LOW"] == ["byline", "byline"]


def test_an_action_whose_bold_name_runs_over_two_lines_opens_its_own_line():
    def of(x, y, *parts):
        spans, at_x = [], x
        for text, font in parts:
            spans.append(Span(text, font, 9.5, 0, tuple(at_x + i * 4 for i in range(len(text)))))
            at_x += len(text) * 4
        return Line((x, y, at_x, y + 10), tuple(spans))

    result = read(page([of(70, 100, ("It may rest there.", SIDE)),
                        of(70, 112, ("3", "CosmereDingbats-Regular"), (" Great Burst (Costs ", BOLD)),
                        of(70, 124, ("two). ", BOLD), ("It bursts.", SIDE))],
                       [filled(60, 90, 300, 200)]))
    assert texts(result) == ["It may rest there.\n[3 actions] Great Burst (Costs two). It bursts."]


def test_headings_of_one_label_and_colon_stand_side_by_side():
    words = "Made up words that run on for more than forty letters of a line."
    result = read(page([line(57, 40, "Great Part", "PenumbraSerifStd-SemiBold", 23),
                        line(57, 90, "Folk: Reeds", HEAD, 18), line(57, 130, words),
                        line(57, 180, "Folk: Rushes", HEAD, 16), line(57, 220, "Habits", HEAD, 16),
                        line(57, 260, words)]))
    assert [b["headings"] for b in result["blocks"] if b["text"] == words][1] == ["Great Part", "Folk: Rushes",
                                                                                  "Habits"]


def test_a_list_entry_whose_bold_lead_ends_in_a_quotation_mark_stays_whole():
    bold = "PlantinMTPro-Bold"

    def entry(y, lead):
        head = Span(lead, bold, 9.5, 0, tuple(57 + i * 4 for i in range(len(lead))))
        rest = Span(" and words", BODY, 9.5, 0, tuple(150 + i * 4 for i in range(10)))
        return [Line((57, y, 290, y + 11), (head, rest)), line(69, y + 13, "go on here."), ]

    result = read(page([*entry(100, "Plain Lead."), *entry(126, "Foil the \u201cOnes.\u201d")]))
    assert len(texts(result)) == 2 and texts(result)[1].endswith("and words go on here.")
