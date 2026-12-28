"""Ready-made heroes on a made-up sheet (no book text anywhere)."""
from bookextractor.cosmere.lines import Line, PageLines, Shape, Span
from bookextractor.cosmere.reading import assemble
from bookextractor.cosmere.records.build import build_records

SIDE = "LaskiSans-Regular"
BOLD = "LaskiSans-Bold"
SYMBOL = "CosmereDingbats-Regular"
ATTRIBUTES = {"strength": (29, 2), "speed": (149, 4), "intellect": (229, 1), "willpower": (338, 3),
              "awareness": (427, 2), "presence": (542, 0)}


def span(x, text, font=SIDE, size=10.0, color=0):
    return Span(text, font, size, color, tuple(x + i * size * 0.45 for i in range(len(text))))


def line(x, y, text, font=SIDE, size=10.0, color=0):
    return Line((x, y, x + len(text) * size * 0.45, y + size + 1), (span(x, text, font, size, color),))


def label(x, y, text):
    return line(x, y, text, size=11.0)


def activation(x, y, symbol):
    head = span(x, "Activation: ", "LaskiSans-RegularItalic")
    return Line((x, y, x + 60, y + 11), (head, span(x + 54, symbol, SYMBOL)))


def entry(x, y, name, text):
    """A bold name with its words after it."""
    said = (span(x, name, BOLD), span(x + len(name) * 4.5, text))
    return Line((x, y, x + (len(name) + len(text)) * 4.5, y + 11), said)


def frame(x0, y0, x1, y1):
    return Shape((x0, y0, x1, y1), filled=True, parts=8, rects=(), dark=False)


def circle(x, y, full):
    return Shape((x, y, x + 6, y + 6), filled=full, parts=4, rects=(), dark=full)


def top(name, paths="Mover (Lifter) 1", defense="16"):
    lines = [label(254, 17, "character name"), line(264, 29, name, size=12.0), label(543, 17, "level"),
             line(552, 31, "3", size=12.0), label(254, 49, "paths"), line(264, 72, paths, size=12.0),
             label(535, 49, "ancestry"), line(536, 72, "Human", size=12.0), label(95, 76, "player name"),
             label(85, 115, "physical"), label(280, 115, "cognitive"), label(482, 115, "spiritual")]
    for x, value in ((88, defense), (288, "14"), (488, "12")):
        lines += [label(x, 126, "defense"), line(x + 9, 152, value, size=18.0)]
    for name_, (x, value) in ATTRIBUTES.items():
        lines += [label(x, 132, name_), line(x + 16, 152, str(value), size=18.0)]
    return lines


def front(name, defense="16", mud="6"):
    grey = {"size": 9.0, "color": 0x939598}
    lines = top(name, defense=defense) + [
        label(39, 189, "health"), line(38, 196, "maximum", **grey), line(48, 208, "25"), line(101, 189, "current", **grey),
        label(262, 189, "focus"), line(274, 208, "5"), label(450, 189, "investiture"), line(473, 208, "4"),
        line(170, 194, "1", size=18.0), label(157, 216, "deflect"),
        # a skill the sheet prints, and one written on its empty line
        label(48, 240, "mud craft (spd)"), line(28, 242, mud), label(248, 240, "calm (wil)"), line(228, 242, "3"),
        label(48, 378, "_____________ ( ___ )"), label(48, 378, "sinking"), line(123, 378, "str"), line(28, 379, "3"),
        label(248, 378, "_____________ ( ___ )"),
        label(21, 405, "lifting capacity"), line(37, 429, "200 lb.", size=14.0),
        label(130, 405, "movement"), line(137, 429, "30 ft.", size=14.0),
        label(279, 405, "recovery die"), line(292, 427, "1d8", size=18.0),
        label(477, 405, "senses range"), line(481, 429, "10 feet", size=14.0),
        label(60, 468, "conditions & injuries"), label(383, 468, "expertises"),
        entry(220, 482, "Ponds and Pools: ", "You know each"), line(220, 494, "of them and how deep it is."),
        line(412, 482, "Reeds, Rushes,", BOLD), entry(412, 494, "Moss: ", "You know"), line(412, 506, "where they grow."),
        label(87, 543, "weapons"), line(20, 555, "Paddle", BOLD), line(20, 567, "+6 vs. Physical (1d8 + 6 wet dmg)"),
        line(20, 582, "Without it, you fight with", "LaskiSans-RegularItalic"),
        line(20, 594, "your hands.", "LaskiSans-RegularItalic"),
        label(389, 543, "talents"),
        line(221, 555, "Slow Sink", BOLD), activation(221, 567, "1"), line(221, 579, "You sink so slowly that nobody"),
        line(221, 591, "sees it."),
        # small print, so close that one line stands in the next
        line(221, 610, "Swim", BOLD, 8.0), activation(221, 617, "8"), line(221, 624, "You choose:", size=8.0),
        line(224, 631, "• Under: You swim a 5-foot-", size=8.0), line(239, 638, "square pond.", size=8.0),
        line(231, 645, "Over: You swim on", size=8.0), line(241, 652, "top.", size=8.0),
        line(413, 555, "Fast Rise", BOLD), line(413, 567, "You rise at once."),
    ]
    dots = [circle(165 + 8.4 * i, y, i < full) for y, full in ((244, 2), (382, 1)) for i in range(5)]
    frames = [frame(212, 468, 600, 543), frame(212, 543, 600, 768), frame(12, 543, 200, 768), frame(12, 468, 200, 535)]
    return lines, frames + dots


def back(name, paths="Mover (Lifter) 1"):
    lines = top(name, paths) + [
        line(60, 397, f"{name} (Lifter)", BOLD, 11.0),
        label(264, 197, "armor & equipment"), line(220, 211, "Oiled coat (Deflect 1, a coat that holds"),
        line(220, 222, "Water off) and dry: Presentable"), line(220, 234, "Ointment: You can put it on"),
        line(232, 246, "2 feet."), line(221, 258, "◆Dry socks"), line(220, 280, "Note: The coat is borrowed"),
        line(220, 292, "from a friend."),
        label(222, 447, "marks"), line(257, 448, "10", size=12.0),
        label(488, 197, "purpose"), line(431, 212, "To keep the ponds clean."),
        label(486, 249, "obstacle"), line(424, 263, "You fear the deep."),
        label(493, 298, "goals"), line(421, 320, "Find the lost pond."), label(421, 321, "___________________________"),
        label(421, 344, "___________________________"),
        label(61, 427, "running [character]"), label(68, 427, "talents, continued"),
        # small print at the edge, as an artist's name is set in the books
        line(21, 442, "Hum", BOLD, 8.0), activation(21, 451, "11"), line(21, 459, "Low", size=8.0),
        entry(21, 467, "High:", " Louder"),
        label(283, 483, "backstory"), line(222, 498, "You grew up beside a pond and never"),
        line(222, 510, "left it."), line(222, 530, "Then it dried up."),
        label(478, 533, "connections"), line(419, 553, "An old heron trusts you."),
    ]
    goals = [circle(568 + 8.4 * i, 325, i < 1) for i in range(3)]
    return lines, [frame(212, 197, 400, 474), frame(219, 442, 393, 466), frame(212, 483, 400, 768),
                   frame(412, 197, 600, 525), frame(412, 533, 600, 768), frame(12, 427, 200, 768)] + goals


def heroes(*pages):
    made = [PageLines(number, 612, 792, list(lines), list(shapes)) for number, (lines, shapes) in enumerate(pages, 1)]
    reading = assemble(made, [(1, "Weapons", 1)], "some-heroes")
    return reading, build_records(reading)


def asked(record):
    return [q["detail"] for q in record["questions"]]


def test_two_pages_of_a_sheet_are_one_hero_with_each_value_from_its_own_box():
    reading, made = heroes(front("Ada"), back("Ada"), front("Bo"), back("Bo"))
    assert [(r["kind"], r["name"], r["page"]) for r in made["records"]] == [("hero", "Ada", 1), ("hero", "Bo", 3)]
    ada = made["records"][0]
    assert asked(ada) == []
    assert ada["fields"] == {
        "level": 3, "paths": "Mover (Lifter) 1", "ancestry": "Human",
        "attributes": {"strength": 2, "speed": 4, "intellect": 1, "willpower": 3, "awareness": 2, "presence": 0},
        "defenses": {"physical": 16, "cognitive": 14, "spiritual": 12},
        "health": 25, "focus": 5, "investiture": 4, "deflect": 1,
        "skills": ["Mud Craft 6 (2 ranks)", "Sinking 3 (1 rank)", "Calm 3"],
        "movement": "30 ft.", "sensesRange": "10 feet", "recoveryDie": "1d8", "liftingCapacity": "200 lb.",
        "expertises": [{"name": "Ponds and Pools", "text": "You know each of them and how deep it is."},
                       {"name": "Reeds, Rushes, Moss", "text": "You know where they grow."}],
        "weapons": [{"name": "Paddle", "text": "+6 vs. Physical (1d8 + 6 wet dmg)"},
                    {"text": "Without it, you fight with your hands."}],
        "talents": [{"name": "Slow Sink", "activation": "[1 action]", "text": "You sink so slowly that nobody sees it."},
                    {"name": "Swim", "activation": "[always active]",
                     "text": "You choose:\n• Under: You swim a 5-foot-square pond.\nOver: You swim on top."},
                    {"name": "Fast Rise", "text": "You rise at once."},
                    {"name": "Hum", "activation": "[1 action] [1 action]", "text": "Low\nHigh: Louder"}],
        "equipment": ["Oiled coat (Deflect 1, a coat that holds Water off) and dry: Presentable",
                      "Ointment: You can put it on 2 feet.", "Dry socks", "Note: The coat is borrowed from a friend."],
        "marks": 10,
        "purpose": "To keep the ponds clean.", "obstacle": "You fear the deep.",
        "goals": ["Find the lost pond. (1 of 3)"], "connections": "An old heron trusts you."}
    assert ada["text"] == "Backstory\nYou grew up beside a pond and never left it.\nThen it dried up."
    # nothing printed is lost, and a word left over from the empty form is no part of the hero
    assert reading["report"]["looks"] == [] and made["report"]["unclaimed"] == []


def test_printed_numbers_that_do_not_add_up_stay_and_ask():
    _, made = heroes(front("Ada", defense="17", mud="7"), back("Ada", paths="Mover (Lifter)"))
    (ada,) = made["records"]
    assert ada["fields"]["defenses"]["physical"] == 17 and "Mud Craft 7 (2 ranks)" in ada["fields"]["skills"]
    assert ada["fields"]["paths"] == "Mover (Lifter) 1"
    assert asked(ada) == ["Physical defense is 17; 10 + Strength + Speed is 16", "Mud Craft is 7; Speed + ranks is 6",
                          "paths is not the same on both pages", "physical defense is not the same on both pages"]


def test_an_empty_sheet_is_no_hero():
    lines, shapes = front("")
    _, made = heroes(([ln for ln in lines if ln.text.strip()], shapes))
    assert [r for r in made["records"] if r["kind"] == "hero"] == []
