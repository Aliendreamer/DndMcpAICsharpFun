"""A chapter's summary page of a game master's file, on made-up pages (no book text anywhere)."""
import pytest

from bookextractor.cosmere.lines import Line, PageLines, Shape, Span
from bookextractor.cosmere.reading import assemble
from bookextractor.cosmere.records import magazines
from bookextractor.cosmere.records.build import build_records

BODY = "PlantinMTPro-Regular"
SIDE = "LaskiSans-Regular"
BOLD = "LaskiSans-Bold"
WHITE = 0xFFFFFF


@pytest.fixture(autouse=True)
def listed(monkeypatch):
    monkeypatch.setitem(magazines.SUMMARY_PAGES, "some-tools", (2,))


def span(x, text, font=BODY, size=9.5, color=0):
    return Span(text, font, size, color, tuple(x + i * size * 0.45 for i in range(len(text))))


def line(x, y, text, font=BODY, size=9.5, color=0):
    return Line((x, y, x + len(text) * size * 0.45, y + size + 1), (span(x, text, font, size, color),))


def pill(x, y, text, color=WHITE):
    return line(x, y, text, BOLD, 10.0, color)


def mark(x, y):
    return Shape((x, y, x + 6, y + 7), filled=True, parts=5, rects=(), dark=False)


def progress(x, y, **counts):
    lines = [line(x, y, "endeavor progress", BOLD, 9.0)]
    shapes = []
    for row, (name, count) in enumerate(counts.items(), 1):
        lines.append(line(x, y + 15 * row, name, SIDE, 9.0))
        shapes += [mark(x + 45 + 9 * i, y + 15 * row + 2) for i in range(count)]
    return lines, shapes


def summary(*lines, shapes=()):
    """The second page of a file whose first repeats its book."""
    pages = [PageLines(1, 612, 792, [line(36, 60, "What the book says already, all of it at length.")], []),
             PageLines(2, 612, 792, [line(36, 15, "Chapter 4 ", SIDE, 9.0),
                                     line(36, 28, "Lost at Sea", "PenumbraSerifStd-SemiBold", 18.0), *lines],
                       list(shapes))]
    reading = assemble(pages, [(1, "Lost at Sea", 2)], "some-tools")
    assert reading["report"]["looks"] == []
    made = build_records(reading)
    assert made["report"]["unclaimed"] == []
    (record,) = made["records"]
    return record


def test_a_summary_page_is_one_record_with_its_titles_in_the_text():
    record = summary(line(36, 60, "The crew sets out on a clear and windy morning."),
                     line(36, 84, "Calm Water", BODY, 17.0),
                     line(36, 104, "Nothing moves for days, and the bread runs low."))
    assert (record["kind"], record["name"], record["page"], record["questions"]) == (
        "summary", "Chapter 4: Lost at Sea", 2, [])
    assert record["text"] == ("The crew sets out on a clear and windy morning.\nCalm Water\n"
                              "Nothing moves for days, and the bread runs low.")


def test_a_coloured_label_stays_at_its_place_in_the_sentence():
    record = summary(
        Line((36, 60, 250, 71), (span(36, "The mate hides a map "), span(130, "LATER", BOLD, 10.0, WHITE),
                                 span(170, " under the deck,"))),
        line(36, 72, "and tells it to nobody."),
        # the label is a line of its own, on the row of the words before it, and one more follows
        line(36, 100, "The cook has seen it."), pill(140, 99, "salty Crew ."),
        line(36, 128, "The cat has too."), pill(118, 127, "GREY crew", 0x636466), pill(190, 127, "old Crew"))
    assert record["text"] == ("The mate hides a map [Later] under the deck, and tells it to nobody.\n"
                              "The cook has seen it. [Salty Crew].\nThe cat has too. [Grey Crew] [Old Crew]")


def test_a_progress_box_is_left_out_only_where_the_words_give_its_numbers():
    lines, shapes = progress(200, 90, successes=4, failures=3)
    record = summary(line(36, 60, "Row to the shore (endeavor 4/3) before the tide."), *lines, shapes=shapes)
    assert record["text"] == "Row to the shore (endeavor 4/3) before the tide."

    lines, shapes = progress(200, 90, failures=3)
    # a sign of a label that stands farther right on the row is no box to tick
    record = summary(line(36, 60, "Row to the shore (-/-) before the tide."), *lines,
                     shapes=[*shapes, Shape((300, 107, 306, 114), filled=True, parts=6, rects=(), dark=True)])
    assert record["text"] == "Row to the shore (-/-) before the tide.\nEndeavor progress: failures 3"

    lines, shapes = progress(200, 90, successes=6, failures=4)
    lines.append(Line((272, 104, 300, 117), (span(278, "(", SIDE, 11.0), span(298, ")", SIDE, 11.0))))  # two of six
    record = summary(line(36, 60, "Row to the shore (4/4) before the tide."), *lines, shapes=shapes)
    assert record["text"] == ("Row to the shore (4/4) before the tide.\n"
                              "Endeavor progress: successes 4 (and 2 in brackets), failures 4")


def test_an_events_boxes_are_counted_beside_its_sign():
    head = line(200, 90, "event progress", BOLD, 9.0)
    sign = line(200, 105, "O       ", "CosmereDingbats-Regular", 10.0)
    record = summary(line(36, 60, "The tide comes in without a sound."), head, sign,
                     shapes=[mark(215 + 9 * i, 107) for i in range(5)])
    assert record["text"] == "The tide comes in without a sound.\nEvent progress: 5"


def test_a_label_never_joins_the_words_of_the_other_column():
    left = [line(36, 60 + 12 * i, text) for i, text in enumerate((
        "The keeper of the lamp is fast asleep, and his old brown dog", "is not at all asleep, since he has heard that",
        "somebody walks upon the stairs."))]
    right = [line(318, 72 + 12 * i, text) for i, text in enumerate((
        "Nobody has ever thought of asking the dog about it,", "though he would have told them."))]
    record = summary(*left, pill(318, 60, "odd Crew"), *right)
    assert record["text"] == (
        "The keeper of the lamp is fast asleep, and his old brown dog is not at all asleep, since he has heard that "
        "somebody walks upon the stairs. [Odd Crew] Nobody has ever thought of asking the dog about it, though he would have told them.")


def test_a_charts_boxes_keep_their_words_together():
    def tile(x, y, title, *said):
        lines = [Line((x + 5, y + 2, x + 75, y + 11), (span(x + 5, title, BOLD, 8.0),))]
        lines += [Line((x + 5, y + 12 + 10 * i, x + 75, y + 21 + 10 * i), (span(x + 5, one, SIDE, 8.0),))
                  for i, one in enumerate(said)]
        return lines, Shape((x, y, x + 80, y + 36), filled=True, parts=1, rects=((x, y, x + 80, y + 36),), dark=False)

    tiles = [tile(40, 100, "Old Pier", "Two boats", "and a cat."), tile(160, 100, "Lamp House", "The keeper", "sleeps."),
             tile(100, 180, "Sea Cave", "It is wet", "in there.")]
    way = line(60, 150, "failure", "LaskiSans-SemiBold", 10.8)
    arrow = line(136, 115, "▶", "CosmereDingbats-Regular", 9.5)
    record = summary(line(36, 60, "Go where you like, in any order."), way, arrow, *(ln for t in tiles for ln in t[0]),
                     shapes=[t[1] for t in tiles])
    assert record["text"] == ("Go where you like, in any order.\nOld Pier:\nTwo boats and a cat.\n"
                              "Lamp House:\nThe keeper sleeps.\nSea Cave:\nIt is wet in there.")
