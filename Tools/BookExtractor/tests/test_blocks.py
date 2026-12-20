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
    assert items[0] == {"type": "section_header", "text": "Arcane Spellcasting", "page": 1, "level": 1}
    assert items[1]["type"] == "text" and items[1]["page"] == 1 and items[1]["level"] is None
    assert items[1]["text"].startswith(PROSE[0] + " " + PROSE[1])


def test_sub_heading_level():
    items = build_blocks(two_page_book()[:1], "t")
    heads = texts(items, "section_header")
    assert [(h["text"], h["level"]) for h in heads] == [("Arcane Spellcasting", 1), ("Cantrips", 2)]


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
    assert levels["Inside the Senate"] == 3
