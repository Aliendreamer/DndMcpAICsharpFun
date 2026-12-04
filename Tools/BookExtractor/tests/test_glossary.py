"""The 2024 PHB's Rules Glossary: its Lore entries become Rules, and Conditions when tagged "[Condition]"."""
from bookextractor.entity_types import EntityType
from bookextractor.glossary import glossary_pages, retype_glossary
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
