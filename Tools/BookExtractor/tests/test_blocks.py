from bookextractor.blocks import build_blocks
from bookextractor.model import Line, Page

PROSE = ("The wizard studies the arcane arts for many long years and learns to shape the weave of magic itself.",
         "Each spell is a careful working that demands patience and a steady hand, and it is never cast lightly.",
         "A cantrip needs no slot to cast, and a wizard may prepare as many of them as the class table allows.",
         "Rituals take longer to perform but cost nothing, so a careful caster often keeps a few close at hand.")


def line(text, x, y, page, h=10.0, w=None):
    w = w or len(text) * h * 0.5
    return Line(text, (x, y, x + w, y + h), h, page)


def prose(n, x, y, page):
    """n body lines starting at y, one line every 14 points; returns (lines, next y)."""
    ls = [line(PROSE[i % len(PROSE)], x, y + 14 * i, page, w=230) for i in range(n)]
    return ls, y + 14 * n


def page(number, lines):
    return Page(number, 612, 792, lines, "ocr")


def heading(text, x, y, page, h=18.0):
    return line(text, x, y, page, h=h, w=len(text) * h * 0.55)


def texts(items, kind):
    return [i for i in items if i["type"] == kind]


def two_page_book():
    """Page 1: a big heading with prose and a smaller sub-heading with prose; page 2: prose only."""
    a, y = prose(8, 50, 100, 1)
    h1 = heading("Arcane Spellcasting", 50, 60, 1)
    h2 = heading("Cantrips", 50, y + 10, 1, h=14.0)
    b, y2 = prose(8, 50, y + 40, 1)
    c, _ = prose(6, 50, 100, 2)
    return [page(1, [h1, *a, h2, *b]), page(2, c)]


def test_heading_then_text():
    items = build_blocks(two_page_book()[:1], "t")
    assert items[0] == {"type": "section_header", "text": "Arcane Spellcasting", "page": 1, "level": 2}
    assert items[1]["type"] == "text" and items[1]["page"] == 1 and items[1]["level"] is None
    assert items[1]["text"].startswith(PROSE[0] + " " + PROSE[1])


def test_sub_heading_level():
    items = build_blocks(two_page_book()[:1], "t")
    heads = texts(items, "section_header")
    assert [(h["text"], h["level"]) for h in heads] == [("Arcane Spellcasting", 2), ("Cantrips", 3)]


def test_wrapped_heading_is_one_header():
    # the section reader's heading text rejects a comma inside a heading, so the wrapped title here has none
    h = [heading("Cantrips for Sorcerers and", 50, 60, 1), heading("Wizards Alike", 50, 80, 1)]
    a, y = prose(8, 50, 125, 1)
    items = build_blocks([page(1, [*h, *a])], "t")
    heads = texts(items, "section_header")
    assert [x["text"] for x in heads] == ["Cantrips for Sorcerers and Wizards Alike"]
    assert items[1]["text"].startswith(PROSE[0])


def test_text_breaks_at_page():
    items = build_blocks(two_page_book(), "t")
    t = texts(items, "text")
    assert [x["page"] for x in t] == [1, 1, 2]
    assert t[-1]["text"].startswith(PROSE[0])


def test_two_columns_in_order():
    left = [line(f"Left column sentence number {i} is plain body text of a fair length.", 50, 100 + 14 * i, 1, w=230)
            for i in range(8)]
    right = [line(f"Right column sentence number {i} is plain body text of a fair length.", 340, 100 + 14 * i, 1,
                  w=230) for i in range(8)]
    items = build_blocks([page(1, [*right, *left])], "t")
    joined = " ".join(i["text"] for i in texts(items, "text"))
    assert joined.index("Left column sentence number 7") < joined.index("Right column sentence number 0")


def test_empty_page_gives_nothing():
    assert build_blocks([page(1, [])], "t") == []
    assert build_blocks([], "t") == []


def test_running_head_dropped():
    a, _ = prose(10, 50, 100, 1)
    head = line("CHAPTER 3 | SPELLS", 50, 8, 1, h=8.0, w=150)
    foot = line("117", 300, 780, 1, h=8.0, w=20)
    items = build_blocks([page(1, [head, *a, foot])], "t")
    alltext = " ".join(i["text"] for i in items)
    assert "CHAPTER 3" not in alltext and "117" not in alltext


def test_hyphen_joined():
    a, y = prose(8, 50, 100, 1)
    a[3] = line("The school of trans-", 50, a[3].box[1], 1, w=230)
    a[4] = line("mutation changes the shape of things.", 50, a[4].box[1], 1, w=230)
    items = build_blocks([page(1, a)], "t")
    assert "transmutation changes" in items[0]["text"] and "trans-" not in items[0]["text"]


def test_chapter_title_is_level_one_and_sections_go_down():
    from pathlib import Path
    from bookextractor.model import load_ocr_page
    fix = Path(__file__).parent / "fixtures" / "ocr" / "ggr"
    pages = [load_ocr_page(fix / f"{n:03d}.json", n) for n in (30, 31, 32, 33, 34, 35, 36, 37, 38, 39)]
    items = build_blocks(pages, "ggr")
    levels = {i["text"]: i["level"] for i in items if i["type"] == "section_header"}
    assert levels["Chapter 2: Guilds of Ravnica"] == 1
    assert levels["Azorius Senate"] == 2
    assert levels["Inside the Senate"] == 3  # ggr levels 1, 2 under the chapter, plus one


def test_chapter_title_without_sections_ignores_removed_lines():
    # no section heading is read, and a sideways art credit (in the body, not in the lines the reader read) sits
    # before the chapter title: the title must be found by line, not by index into the other list
    credit = Line("BRIAN VALEZA", (20, 60, 30, 110), 10.0, 1)
    chapter = heading("Chapter 1: Spells", 50, 120, 1)
    a, _ = prose(8, 50, 160, 1)
    items = build_blocks([page(1, [credit, chapter, *a])], "t")
    assert [i["type"] for i in items] == ["text", "section_header", "text"]  # the credit stays text, like a sidebar
    assert items[1] == {"type": "section_header", "text": "Chapter 1: Spells", "page": 1, "level": 1}
    assert items[2]["text"].startswith(PROSE[0])


def test_heading_is_not_swallowed_with_following_same_height_line():
    # a two-word heading, then a body line set as tall as the heading: only the heading is the header
    h = heading("Arcane Study", 50, 100, 1, h=14.0)
    follow = line("is a long and patient pursuit that rewards the careful student.", 50, 118, 1, h=14.0, w=230)
    a, _ = prose(8, 50, 140, 1)
    before, _ = prose(4, 50, 30, 1)
    items = build_blocks([page(1, [*before, h, follow, *a])], "t")
    heads = texts(items, "section_header")
    assert [x["text"] for x in heads] == ["Arcane Study"]
    assert any(t["text"].startswith("is a long and patient") for t in texts(items, "text"))


def test_section_without_chapter_is_level_two_chapter_is_one():
    a, _ = prose(4, 50, 100, 1)
    h = heading("Arcane Study", 50, 160, 1)
    b, _ = prose(8, 50, 190, 1)
    items = build_blocks([page(1, [*a, h, *b])], "t")
    assert [(x["text"], x["level"]) for x in texts(items, "section_header")] == [("Arcane Study", 2)]


def test_drop_cap_opening_is_joined():
    from bookextractor.model import Fragment
    def dline(text, box, pg):
        return Line(text, box, box[3] - box[1], pg, frags=[Fragment(text, 0.99, box)])
    a, y = prose(8, 50, 200, 1)
    cap = dline("M", (50, 100, 100, 190), 1)
    rest = dline("AGiC is everywhere", (110, 100, 400, 114), 1)
    known = dline("magic is everywhere", (50, y + 5, 300, y + 19), 1)
    items = build_blocks([page(1, [cap, rest, *a, known])], "test-book")
    joined = " ".join(i["text"] for i in texts(items, "text"))
    assert "MAGiC is everywhere" in joined
    assert "AGiC is everywhere" not in joined.replace("MAGiC is everywhere", "")


FOOT = "86 CHAPTER 2 | DUNGEON MASTER'S TOOLS"


def test_running_foot_dropped():
    a, y = prose(10, 50, 100, 1)
    foot = line(FOOT, 50, 500, 1, w=200)  # mid-page, so the edge filter does not catch it
    items = build_blocks([page(1, [*a, foot])], "t")
    assert "CHAPTER 2 |" not in " ".join(i["text"] for i in items)


def test_running_foot_glued_to_body_line_stripped():
    a, y = prose(10, 50, 100, 1)
    a[9] = line("the end of the template. " + FOOT + " DIAgRAm 2.1: Cone Template", 50, a[9].box[1], 1, w=230)
    items = build_blocks([page(1, a)], "t")
    alltext = " ".join(i["text"] for i in items)
    assert "CHAPTER 2 |" not in alltext and "86 " not in alltext
    assert "the end of the template. DIAgRAm 2.1: Cone Template" in alltext


def test_mirrored_running_foot_stripped():
    a, y = prose(10, 50, 100, 1)
    a[9] = line("the end of the template. CHAPTER 2 | DUNGEON MASTER'S TOOLS 87", 50, a[9].box[1], 1, w=230)
    alltext = " ".join(i["text"] for i in build_blocks([page(1, a)], "t"))
    assert "CHAPTER 2" not in alltext and "87" not in alltext and "the end of the template." in alltext


def test_paragraph_gap_starts_new_item():
    a, y = prose(5, 50, 100, 1)
    b, _ = prose(5, 50, y + 15, 1)  # a gap of 19 points, 1.9 line heights
    items = texts(build_blocks([page(1, [*a, *b])], "t"), "text")
    assert len(items) == 2 and items[1]["text"].startswith(PROSE[0])


def test_table_rows_stay_together():
    rows = [line(f"{i + 1} Row {i} entry", 50, 100 + 14 * i, 1, w=120) for i in range(8)]
    assert len(texts(build_blocks([page(1, rows)], "t"), "text")) == 1


def test_column_change_starts_new_item():
    left = [line(f"Left column sentence number {i} is plain body text of a fair length.", 50, 100 + 14 * i, 1, w=230)
            for i in range(8)]
    right = [line(f"Right column sentence number {i} is plain body text of a fair length.", 340, 100 + 14 * i, 1,
                  w=230) for i in range(8)]
    items = texts(build_blocks([page(1, [*left, *right])], "t"), "text")
    assert len(items) == 2 and items[1]["text"].startswith("Right column sentence number 0")
