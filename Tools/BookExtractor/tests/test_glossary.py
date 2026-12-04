"""The 2024 PHB's Rules Glossary: its Lore entries become Rules, and Conditions when tagged "[Condition]"."""
from bookextractor.entity_types import EntityType
from bookextractor.glossary import chapter_pages, glossary_pages, retype_glossary
from bookextractor.model import Fragment, Line, Page
from bookextractor.parsers import Parsed


def _line(text, page, h=30.0):
    box = (100, 100, 100 + 20 * len(text), 100 + h)
    return Line(text=text, box=box, height=h, page=page, frags=[Fragment(text, 1.0, box)])


def _page(n, *titles, body=("Some text of a rule.", "More text here.", "And a third line.")):
    lines = [_line(t, n, 70.0) for t in titles] + [_line(t, n) for t in body]
    return Page(number=n, width=1600, height=2200, lines=lines, source="ocr")


def _book():
    return {358: _page(358, "WARHORSE"), 359: _page(359, "RULES", "GLOSSARY"), 360: _page(360),
            377: _page(377, "INDEX"), 378: _page(378)}


def _lore(name, page, fields=None):
    return Parsed(type=EntityType.LORE, name=name, fields=fields or {"entries": ["x"]}, text=f"{name}\nx",
                  lines=[_line(name, page)])


def test_the_span_runs_from_the_glossary_title_to_the_index_title():
    assert glossary_pages(_book()) == {359, 360}


def test_tagged_conditions_become_conditions_and_other_entries_rules_with_their_printed_names():
    got = retype_glossary([_lore("Exhaustion [condition]", 360, {"entries": ["e"], "category": "Enemy"}),
                           _lore("Advantage", 359), _lore("Dash [Action]", 360)], _book())
    assert [(p.type, p.name) for p in got] == [(EntityType.CONDITION, "Exhaustion [condition]"),
                                              (EntityType.RULE, "Advantage"), (EntityType.RULE, "Dash [Action]")]
    assert got[0].fields == {"entries": ["e"]}  # the junk category taken from the heading before is gone


def test_lore_outside_the_glossary_and_other_types_stay():
    monster = Parsed(type=EntityType.MONSTER, name="Wolf", fields={}, text="Wolf", lines=[_line("Wolf", 360)])
    got = retype_glossary([_lore("Worlds of Adventure", 358), _lore("Index entry", 378), monster], _book())
    assert [p.type for p in got] == [EntityType.LORE, EntityType.LORE, EntityType.MONSTER]


def test_a_book_without_the_title_is_untouched():
    book = {1: _page(1, "CHAPTER 1"), 2: _page(2)}
    assert retype_glossary([_lore("Advantage", 2)], book)[0].type == EntityType.LORE


def test_the_front_matter_stays_lore():
    got = retype_glossary([_lore("Glossary Conventions", 359), _lore("Rules Definitions", 359)], _book())
    assert [p.type for p in got] == [EntityType.LORE, EntityType.LORE]


def test_an_entry_that_ran_on_past_a_tagged_heading_is_cut_there():
    host = Parsed(type=EntityType.LORE, name="INITIATIVE", fields={"entries": ["Initiative orders turns.",
                  "See also chapter 1. Invisible [Condition] While you have the Invisible condition, you are unseen."]},
                  text="INITIATIVE\nInitiative orders turns.\nSee also chapter 1.\nInvisible [Condition]\nWhile you have the "
                       "Invisible condition,\nyou are unseen.",
                  lines=[_line(t, 369) for t in ("INITIATIVE", "Initiative orders turns.", "See also chapter 1.",
                                                 "Invisible [Condition]", "While you have the Invisible condition,",
                                                 "you are unseen.")])
    got = retype_glossary([host], {**_book(), 369: _page(369)})
    assert [(p.type, p.name) for p in got] == [(EntityType.RULE, "INITIATIVE"), (EntityType.CONDITION, "Invisible [condition]")]
    assert got[0].text == "INITIATIVE\nInitiative orders turns.\nSee also chapter 1."
    assert got[1].text == "Invisible [condition]\nWhile you have the Invisible condition,\nyou are unseen."
    assert got[0].fields["entries"] == ["Initiative orders turns.", "See also chapter 1."]
    assert got[1].fields["entries"] == ["While you have the Invisible condition, you are unseen."]
    assert [len(p.lines) for p in got] == [3, 3]


def test_a_heading_joined_into_running_text_is_cut_too():
    host = Parsed(type=EntityType.LORE, name="HIT POINTS", fields={"entries": ["Hit Points measure toughness. HOSTILE [ATTITUDE] A Hostile creature opposes you."]},
                  text="HIT POINTS\nHit Points measure toughness. HOSTILE [ATTITUDE] A Hostile creature opposes you.",
                  lines=[_line(t, 360) for t in ("HIT POINTS", "Hit Points measure toughness.", "HOSTILE [ATTITUDE]",
                                                 "A Hostile creature opposes you.")])
    got = retype_glossary([host], _book())
    assert [(p.name, p.text) for p in got] == [("HIT POINTS", "HIT POINTS\nHit Points measure toughness."),
                                               ("Hostile [attitude]", "Hostile [attitude]\nA Hostile creature opposes you.")]


def test_playing_the_game_is_a_rules_chapter_up_to_the_next_chapter_title():
    book = {5: _page(5, "WELCOME"), 6: _page(6, "PLAYING THE", "GAME"), 10: _page(10, "20"), 20: _page(20, "D&"),
            31: _page(31), 32: _page(32, "CREATING A CHARACTER"), 33: _page(33)}
    assert chapter_pages(book, "playingthegame") == {6, 10, 20, 31}
    got = retype_glossary([_lore("Travel Pace", 20, {"entries": ["t"], "category": "Hazards"}), _lore("Ability Scores", 33),
                           _lore("Welcome", 5)], book)
    assert [(p.type, p.fields) for p in got] == [(EntityType.RULE, {"entries": ["t"]}), (EntityType.LORE, {"entries": ["x"]}),
                                                 (EntityType.LORE, {"entries": ["x"]})]


def test_equipment_gear_with_a_price_is_an_item_and_the_rest_rules_up_to_the_spells_chapter():
    book = {212: _page(212, "EQuipmenT"), 216: _page(216, "Martial Melee WeaponS"), 226: _page(226),
            234: _page(234, "SPELLS"), 235: _page(235), 343: _page(343, "THE MULTIVERSE"), 344: _page(344)}
    assert chapter_pages(book, "equipment") == {212, 216, 226}
    got = retype_glossary([_lore("Caltrops (1 GP)", 226), _lore("Net (I Gp)", 226), _lore("Topple", 216),
                           _lore("Casting Time", 235), _lore("Planes", 344)], book)
    assert [p.type for p in got] == [EntityType.ITEM, EntityType.ITEM, EntityType.RULE, EntityType.RULE, EntityType.LORE]


def test_the_spells_chapter_rules_end_at_the_spell_descriptions():
    book = {234: _page(234, "SPELLS"), 235: _page(235), 238: _page(238), 250: _page(250), 343: _page(343, "THE MULTIVERSE")}
    got = retype_glossary([_lore("Casting Time", 235), _lore("Spell Descriptions", 238), _lore("Aberrant Spirit", 250)], book)
    assert [p.type for p in got] == [EntityType.RULE, EntityType.LORE, EntityType.LORE]
