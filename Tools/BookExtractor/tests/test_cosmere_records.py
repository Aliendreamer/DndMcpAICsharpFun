"""The records step on made-up readings (no book text anywhere)."""
import json

from bookextractor.cosmere.records.build import build_records
from bookextractor.cosmere.records.talents import parse_prerequisites


def block(headings, text, page=10, style="body", kind="text", box=None, rows=None, title=""):
    made = {"kind": kind, "style": style, "headings": list(headings), "page": page, "box": box, "text": text}
    if rows is not None:
        made["kind"] = made["style"] = "table"
        made["table"] = {"title": title, "rows": rows}
        made["text"] = "\n".join(" | ".join(row) for row in rows)
    return made


def head(*headings, page=10, style="section", box=None):
    """The title block of the last heading."""
    return block(headings, headings[-1], page=page, style=style, box=box)


def table(headings, title, rows, page=10):
    return block(headings, "", page=page, rows=rows, title=title)


def reading(*blocks, contents=(), pages=100, offset=4):
    counts = {}
    for number, made in enumerate(blocks):
        page = made["page"]
        counts[page] = counts.get(page, 0) + 1
        made["id"] = f"some-book.p{page}.{counts[page]}"
        if made["box"] is None:
            made["box"] = [57, 60 + number * 10 % 600, 290, 68 + number * 10 % 600]
    return {"game": "cosmere", "book": "some-book", "pageOffset": offset, "pageSize": [612, 792],
            "contents": list(contents), "blocks": list(blocks), "report": {"pages": pages}}


def records(*blocks, **kw):
    return build_records(reading(*blocks, **kw))


def of_kind(result, kind):
    return [r for r in result["records"] if r["kind"] == kind]


def named(result, name):
    return next(r for r in result["records"] if r["name"] == name)


def checks(record):
    return [q["check"] for q in record["questions"]]


def test_a_section_nobody_claims_is_one_rule_with_everything_it_holds():
    result = records(
        head("Weather", "Storms"),
        block(("Weather", "Storms"), "Made up first paragraph."),
        block(("Weather", "Storms"), "A made up aside.", kind="sidebar", style="sidebar"),
        table(("Weather", "Storms"), "", [["Kind", "Force"], ["Gust", "Small"]]))
    (rule,) = of_kind(result, "rule")  # the table is a record of its own too, and stays in the rule's words
    assert rule["kind"] == "rule" and rule["name"] == "Storms" and rule["place"] == ["Weather"]
    assert rule["text"] == "Made up first paragraph.\nA made up aside.\nKind | Force\nGust | Small"
    assert rule["blocks"] == ["some-book.p10.1", "some-book.p10.2", "some-book.p10.3", "some-book.p10.4"]
    assert rule["id"] == "some-book.rule.weather.storms"


def test_every_block_is_in_one_record_or_left_out_for_a_reason_or_listed():
    contents = [{"title": "Start", "level": 1, "page": 5}, {"title": "Acknowledgments", "level": 1, "page": 40}]
    made = [
        block(("Big Title",), "Made up cover words.", page=1),
        head("Contents", page=3, style="chapter"),
        block(("Contents",), "Made up list of parts.", page=3),
        head("Start", page=5, style="chapter"),
        block(("Start",), "Words."),
        block((), "Words under no heading.", page=12),
        head("Acknowledgments", page=40, style="chapter"),
        block(("Acknowledgments",), "Made up names.", page=40),
    ]
    result = records(*made, contents=contents)
    held = [b for r in result["records"] for b in r["blocks"]]
    assert len(held) == len(set(held))
    assert result["report"]["leftOut"] == {"contents": 2, "credits": 3}
    assert result["report"]["unclaimed"] == [{"page": 12, "block": "some-book.p12.1"}]
    assert len(held) + 5 + 1 == len(made)


def test_two_records_with_one_id_get_numbers_by_their_order_and_ask():
    result = records(head("Part", "Twin", page=10), block(("Part", "Twin"), "One."), head("Part", "Other", page=10),
                     block(("Part", "Other"), "Two."), head("Part", "Twin!", page=11),
                     block(("Part", "Twin!"), "Three.", page=11))
    twins = [r for r in result["records"] if r["name"].startswith("Twin")]
    assert [r["id"] for r in twins] == ["some-book.rule.part.twin-1", "some-book.rule.part.twin-2"]
    assert all(checks(r) == ["name"] for r in twins)
    assert result["report"]["questions"] == {"name": 2}


def test_marks_cover_each_page_and_column_of_a_record_and_a_second_run_writes_the_same():
    made = lambda: reading(
        head("Part", page=10, box=[57, 600, 290, 620]),
        block(("Part",), "Left column.", box=[57, 630, 290, 700]),
        block(("Part",), "Right column.", box=[318, 60, 550, 100]),
        block(("Part",), "Next page.", page=11, box=[57, 60, 290, 90]))
    first = build_records(made())
    assert first["records"][0]["page"] == 10
    assert first["records"][0]["marks"] == [
        {"page": 10, "box": [57, 600, 290, 700]}, {"page": 10, "box": [318, 60, 550, 100]},
        {"page": 11, "box": [57, 60, 290, 90]}]
    assert json.dumps(build_records(made())) == json.dumps(first)
    assert (first["game"], first["book"], first["pageOffset"], first["pageSize"]) == ("cosmere", "some-book", 4, [612, 792])


def test_prerequisites_are_read_into_skills_talents_and_other_words():
    def made(skills=(), talents=(), other=()):
        return ({"skills": [{"skill": s, "rank": r} for s, r in skills], "talents": [list(t) for t in talents],
                 "other": list(other)}, None)

    table = {
        "Lore 2+": made(skills=[("Lore", 2)]),
        "Lantern talent": made(talents=[["Lantern"]]),
        "Lantern or Candle talent": made(talents=[["Lantern", "Candle"]]),
        "either the Lantern, Candle, or Wick talent": made(talents=[["Lantern", "Candle", "Wick"]]),
        "either Lantern talent or Candle talent": made(talents=[["Lantern", "Candle"]]),
        "Lantern key talent": made(talents=[["Lantern"]]),
        "Speed 3+; Lantern talent": made(skills=[("Speed", 3)], talents=[["Lantern"]]),
        "Level 4+, Speak the Old Words": made(other=["Level 4+", "Speak the Old Words"]),
        "none": made(),
        "Own a boat, a cart, or both": made(other=["Own a boat, a cart, or both"]),
    }
    assert {text: parse_prerequisites(text) for text in table} == table
    assert parse_prerequisites("Lore 2+ or better")[1] == "Lore 2+ or better"


def talent(owner, group, name, prerequisite="", activation="[1 action]", page=10):
    path = (owner, group, name)
    made = [head(*path, page=page, style="entry-title")]
    if prerequisite:
        made.append(block(path, f"Prerequisite: {prerequisite}", page=page))
    return made + [block(path, f"Activation: {activation}", page=page),
                   block(path, "A made up flavour.", page=page, style="flavour"),
                   block(path, f"What {name} does.", page=page)]


def box(headings, name, symbol="1 action", more="", page=9):
    return block(headings, f"[{symbol}] {name}\n{more} Words.", page=page, kind="sidebar", style="sidebar")


def test_a_talent_takes_its_fields_from_its_entry_and_keeps_its_box():
    tree = ("Tinker", "Lampwright")
    result = records(head(*tree, page=9, style="title"), box(tree, "Trim Wick"),
                     *talent("Tinker", "Lampwright Specialty", "Trim Wick", "Lore 2+"))
    made = named(result, "Trim Wick")
    assert made["kind"] == "talent" and made["place"] == ["Tinker", "Lampwright"] and made["page"] == 10
    assert made["id"] == "some-book.talent.tinker.lampwright.trim-wick"
    assert made["fields"] == {
        "tree": "Lampwright", "activation": "1 action", "keyTalent": "no", "flavour": "A made up flavour.",
        "prerequisites": {"skills": [{"skill": "Lore", "rank": 2}], "talents": [], "other": []}}
    assert made["text"] == "What Trim Wick does." and made["questions"] == [
        {"check": "second-print", "page": 9, "detail": "the tree asks for no skill, the talent for Lore 2+"}]
    assert [mark["page"] for mark in made["marks"]] == [9, 10]


def test_words_printed_on_the_activation_line_belong_to_the_talents_text():
    result = records(*talent("Tinker", "Lampwright Specialty", "Trim Wick",
                             activation="[1 action] You trim a made up wick. Then [reaction] follows."))
    made = named(result, "Trim Wick")
    assert made["fields"]["activation"] == "1 action"
    assert made["text"] == "You trim a made up wick. Then [reaction] follows.\nWhat Trim Wick does."


def test_a_surge_talent_printed_in_two_trees_is_one_record_in_its_surge():
    order = ("Glow Order", "Order Tree")
    made = records(
        head(*order, page=9, style="entry-title"),
        block(order, "Heat", page=9, style="title", box=[100, 100, 200, 120]),
        box(order, "Bright Hands"),
        head("Surges", "Heat", "heat", page=11, style="title"),
        box(("Surges", "Heat", "heat"), "Bright Hands", page=11),
        *talent("Surges", "Heat", "Heat Surge", page=12),
        *talent("Surges", "Heat Talents", "Bright Hands", page=12))
    (found,) = [r for r in of_kind(made, "talent") if r["name"] == "Bright Hands"]
    assert found["place"] == ["Heat"] and [mark["page"] for mark in found["marks"]] == [9, 11, 12]
    assert checks(found) == [] and checks(named(made, "Heat Surge")) == []


def test_a_box_finds_its_talent_by_its_column_and_with_its_key_printed():
    order = ("Glow Order", "Order Tree")
    made = records(
        head(*order, page=9, style="entry-title"),
        block(order, "Heat\n1 action", page=9, kind="sidebar", style="sidebar", box=[100, 100, 200, 120]),
        block(order, "Cold", page=9, kind="sidebar", style="sidebar", box=[360, 100, 460, 120]),
        box(order, "Bright Hands") | {"box": [100, 200, 200, 240]},
        box(("Tinker", "Lampwright"), "Lamp (Tinker Key)"),
        *talent("Tinker", "Tinker Key Talent", "Lamp (Tinker Key)"),
        *talent("Surges", "Heat", "Heat Surge", page=12), *talent("Surges", "Cold", "Cold Surge", page=12),
        *talent("Surges", "Heat Talents", "Bright Hands", page=12),
        *talent("Surges", "Cold Talents", "Bright Hands", page=13),
        head("Surges", "Heat", "heat", page=13, style="title"),
        *talent("Surges", "Heat", "Warm Feet", page=13)[1:],
        head("Surges", "Heat", "heat", "Cool Head", page=13, style="entry-title"),
        block(("Surges", "Heat", "heat", "Cool Head"), "Activation: [1 action]", page=13),
        head("Chapter 2: Origins", "Ancestry", "Folk forms", "Shape of Flow", style="entry-title"),
        block(("Chapter 2: Origins", "Ancestry", "Folk forms", "Shape of Flow"), "Activation: [1 action]"))
    hands = [r for r in of_kind(made, "talent") if r["name"] == "Bright Hands"]
    assert [(r["place"], len(r["marks"]) > 1) for r in hands] == [(["Heat"], True), (["Cold"], False)]
    assert [mark["page"] for mark in named(made, "Lamp (Tinker Key)")["marks"]] == [9, 10]
    assert named(made, "Cool Head")["place"] == ["Heat"] and named(made, "Shape of Flow")["place"] == ["Folk"]


def test_a_tree_that_differs_from_its_talents_asks_and_changes_nothing():
    tree = ("Tinker", "Lampwright")
    result = records(
        head(*tree, page=9, style="title"),
        box(tree, "Trim Wick", "reaction", "Prerequisite: Lore 3+"),
        box(tree, "Banked Fires"),
        box(tree, "Nothing Known"),
        *talent("Tinker", "Lampwright Specialty", "Trim Wick", "Lore 2+"),
        *talent("Tinker", "Lampwright Specialty", "Banked Fire"),
        *talent("Tinker", "Lampwright Specialty", "No Box", "Banked Fire talent"),
        *talent("Tinker", "Lampwright Specialty", "Basic Power"))
    assert checks(named(result, "Basic Power")) == []  # it asks for nothing, so no tree has to show it
    wick = named(result, "Trim Wick")
    assert wick["fields"]["activation"] == "1 action"
    assert wick["fields"]["prerequisites"]["skills"] == [{"skill": "Lore", "rank": 2}]
    assert [(q["check"], q["page"]) for q in wick["questions"]] == [("second-print", 9)] * 2
    assert checks(named(result, "Banked Fire")) == ["second-print"]  # the tree spells it otherwise
    assert checks(named(result, "No Box")) == ["second-print"]
    loose = next(r for r in result["records"] if "Nothing Known" in r["text"])
    assert loose["kind"] != "talent" and checks(loose) == ["second-print"]


def test_a_box_without_a_symbol_is_found_in_the_column_of_its_specialty():
    order = ("Tinker",)
    title = lambda name, x: block(order, name, page=9, kind="sidebar", style="sidebar", box=[x, 100, x + 100, 120])
    unsigned = block(order, "Slow Burn\nPrerequisite: Lore 2+ Words.", page=9, kind="sidebar", style="sidebar",
                     box=[360, 200, 460, 240])
    result = records(
        head(*order, page=9, style="title"), title("Lampwright", 100), title("Chandler", 360), unsigned,
        *talent("Tinker", "Lampwright Specialty", "Slow Burn", "Lore 2+"),
        *talent("Tinker", "Chandler Specialty", "Slow Burn", "Lore 2+", page=11))
    first, second = [r for r in of_kind(result, "talent") if r["name"] == "Slow Burn"]
    assert [m["page"] for m in first["marks"]] == [10] and checks(first) == ["second-print"]
    assert [m["page"] for m in second["marks"]] == [9, 11] and "second-print" not in checks(second)


def test_a_box_with_its_symbol_under_the_name_is_compared_like_any_other():
    tree = ("Tinker", "Lampwright")
    low = block(tree, "Slow Burn\n[2 actions]\nPrerequisite: Lore 2+ Words.", page=9, kind="sidebar",
                style="sidebar")
    result = records(head(*tree, page=9, style="title"), low,
                     *talent("Tinker", "Lampwright Specialty", "Slow Burn", "Lore 2+"))
    made = named(result, "Slow Burn")
    assert [m["page"] for m in made["marks"]] == [9, 10]
    assert [q["detail"] for q in made["questions"]] == ["the tree prints [2 actions]"]


def test_a_requirement_with_two_ways_is_one_and_its_tree_says_the_same():
    either = {"anyOf": [{"skill": "Mending", "rank": 2}, {"skill": "Lore", "rank": 2}]}
    assert parse_prerequisites("Sewing 1+; Mending 2+ or Lore 2+") == (
        {"skills": [{"skill": "Sewing", "rank": 1}, either], "talents": [], "other": []}, None)
    tree = ("Tinker", "Lampwright")
    result = records(head(*tree, page=9, style="title"),
                     box(tree, "Trim Wick", more="Prerequisite: Lore 2+ or\nMending 2+"),
                     *talent("Tinker", "Lampwright Specialty", "Trim Wick", "Mending 2+ or Lore 2+"))
    assert checks(named(result, "Trim Wick")) == []


def test_a_requirement_in_plain_words_stays_words_and_a_printing_mistake_asks():
    words = ["you have no other Flicker or Ember talent", "your Lamp talent’s wicks match"]
    assert parse_prerequisites("; ".join(words)) == ({"skills": [], "talents": [], "other": words}, None)
    assert parse_prerequisites("Lore 2+, Lantern talent")[0] == {
        "skills": [{"skill": "Lore", "rank": 2}], "talents": [["Lantern"]], "other": []}
    assert parse_prerequisites("Lore +1")[1] == "Lore +1"
    result = records(*talent("Tinker", "Lampwright Specialty", "Oil", "Lore 1+: Lantern talent"))
    assert checks(named(result, "Oil")) == ["name"]


def test_an_era_mark_is_a_field_and_no_part_of_a_name_or_a_text():
    part = ("Tools", "Lamps")
    result = records(
        head("Tools", "Glow Lamp Era 2", page=10), block(("Tools", "Glow Lamp Era 2"), "It glows."),
        head("Tools", "Wax Lamp E ra 2", page=11), block(("Tools", "Wax Lamp E ra 2"), "It drips.", page=11),
        head("Tools", "Old Lamp", page=12),
        block(("Tools", "Old Lamp"), "ERA 1\nIt smokes.", page=12, kind="sidebar", style="sidebar"),
        head("Tools", "Era 1 Lamp Lore", page=13), block(("Tools", "Era 1 Lamp Lore"), "Made in Era 2", page=13),
        head("Tools", "End of Era 1", page=14), head("Tools", "Both Lamps Era 1 Era 2", page=14),
        head("Tools", "Halls", page=14), block(("Tools", "Halls"), "Made up words.", page=14),
        block(("Tools", "Halls"), "ERA 2\nThe Glow Age", page=14, kind="sidebar", style="sidebar") | {"prose": True},
        head(*part, page=15), table(part, "Weapons: Flares Era 2",
                                    [["Type", "Damage", "Price"], ["Flare", "1d4", "2 mk"]], page=15),
        head("Tools", "Carts", page=16),
        table(("Tools", "Carts"), "Vehicles", [["Vehicle", "Price"], ["Cart E ra 2", "5 mk"],
                                              ["Barge", "9 mk Era 1"], ["Raft", "1 mk Era 1 or 2 mk Era 2"]], page=16))
    made = lambda name: (named(result, name)["fields"].get("era"), named(result, name)["text"])
    assert made("Glow Lamp") == (2, "It glows.") and made("Wax Lamp") == (2, "It drips.")
    assert named(result, "Glow Lamp")["id"] == "some-book.rule.tools.glow-lamp"
    assert made("Old Lamp") == (1, "It smokes.")
    assert made("Era 1 Lamp Lore") == (None, "Made in Era 2") and made("End of Era 1")[0] is None
    assert made("Both Lamps")[0] is None and made("The Glow Age")[0] == 2 and made("Halls")[0] is None
    assert made("Flare")[0] == 2 and named(result, "Flare")["place"] == ["Flares"]
    assert made("Cart")[0] == 2 and made("Barge")[0] == 1 and named(result, "Barge")["fields"]["price"] == "9 mk"
    assert made("Raft")[0] is None and result["report"]["unclaimed"] == []


def test_a_row_with_only_its_first_cell_names_the_group_of_the_rows_after_it():
    nets = ("Weapons", "Nets")
    result = records(head(*nets), table(nets, "Weapons: Nets", [
        ["Type", "Damage"], ["Old Net", "1d4"], ["Small Nets", ""], ["Hand Net", "1d6"], ["Cast Net", "1d8"]]))
    assert sorted((r["name"], r["fields"].get("group", ""), len(r["questions"])) for r in of_kind(result, "weapon")) == [
        ("Cast Net", "Small Nets", 0), ("Hand Net", "Small Nets", 0), ("Old Net", "", 0)]


def test_a_tile_of_a_chart_is_an_entry_of_the_group_whose_banner_is_over_it():
    chart = ("Part", "Table of Lamps")

    def banner(name, x, y, page=10):
        return head(*chart, name, page=page, style="entry-title", box=[x, y, x + 60, y + 15]) \
            | {"headings": list(chart), "chart": "group"}

    def tile(name, x, y, title="Sinker", marks=(), page=10):
        text = "\n".join([name, *marks, *filter(None, [title]), "Holds it."])
        return block(chart, text, page=page, kind="sidebar", style="sidebar", box=[x, y, x + 80, y + 60]) \
            | {"tile": {"name": name, "title": title, "marks": list(marks)}}

    result = records(
        head(*chart, style="chapter", box=[400, 50, 610, 80]) | {"chart": "title"},
        banner("Heavy", 100, 110), banner("Light", 100, 360), banner("Odd", 100, 110, page=11),
        tile("Mud", 60, 150, marks=["z"]), tile("Silt", 60, 400), tile("Clay", 100, 150, "", page=11))
    made = {r["name"]: (r["place"], r["fields"], r["text"]) for r in of_kind(result, "chart-entry")}
    assert made == {
        "Mud": (["Table of Lamps", "Heavy"], {"group": "Heavy", "title": "Sinker"}, "Holds it."),
        "Silt": (["Table of Lamps", "Light"], {"group": "Light", "title": "Sinker"}, "Holds it."),
        "Clay": (["Table of Lamps", "Odd"], {"group": "Odd"}, "Holds it.")}
    assert [r["kind"] for r in result["records"]] == ["chart-entry"] * 3 and result["report"]["unclaimed"] == []


def test_a_page_of_names_and_drawings_without_a_sentence_is_left_out_as_a_chart():
    names = [block(("Table of Lamps",), f"lamp {n}", page=10, kind="sidebar", style="sidebar") for n in range(8)]
    spoken = [block(("Words",), f"word {n}", page=11, kind="sidebar", style="sidebar") for n in range(8)]
    result = records(*names, *spoken, block(("Words",), "A made up sentence.", page=11))
    assert result["report"]["leftOut"]["chart"] == 8


def test_an_index_under_an_appendix_gives_terms_and_no_rules_of_its_letters():
    index = "Appendix B: Index of Things"

    def entry(letter, text):
        return block((index, letter), text, page=90, kind="sidebar", style="sidebar")

    result = records(
        block(("Sailing",), "The mud crab is here.", page=12), block(("Sailing",), "Another.", page=51),
        head(index, page=90), block((index,), "Made up opening: all things in order:", page=90),
        head(index, "M", page=90), entry("M", "mud crab: 8, 47"), entry("M", "mast: 8"),
        head(index, "N", page=90), entry("N", "net: See mast."), entry("N", "nail-fish See mast."))
    assert [(r["name"], r["fields"], checks(r)) for r in of_kind(result, "term")] == [
        ("mud crab", {"pages": ["8", "47"]}, []), ("mast", {"pages": ["8"]}, ["glossary"]),
        ("net", {"see": "mast"}, []), ("nail-fish", {"see": "mast"}, [])]
    assert [r["name"] for r in of_kind(result, "rule") if r["name"] in ("M", "N")] == []
    assert result["report"]["unclaimed"] == []


def test_an_indented_line_of_an_index_stands_under_the_entry_above_it():
    index = "Appendix B: Index of Things"

    def entry(x, y, text):
        return block((index, "H"), text, page=90, kind="sidebar", style="sidebar", box=[x, y, x + 90, y + 10])

    result = records(
        head(index, page=90), block((index,), "Made up opening: all things in order.", page=90),
        head(index, "H", page=90), entry(57, 100, "Hook of the Iron Kind: 8"), entry(67, 112, "Tin Kind: 8"), entry(67, 124, "Gut Kind: 8"),
        entry(57, 136, "nets: 8"), entry(69, 148, "nets, torn: 8"), entry(57, 160, "oar: 8"))
    assert [(r["name"], r["place"][1:]) for r in of_kind(result, "term")] == [
        ("Hook of the Iron Kind", []), ("Tin Kind", ["Hook of the"]), ("Gut Kind", ["Hook of the"]),
        ("nets", []), ("nets, torn", ["nets"]), ("oar", [])]


def test_a_whole_entry_of_an_index_joins_no_other_and_its_pages_may_end_in_a_mark():
    index = "Appendix B: Index of Things"

    def entry(text):
        return block((index, "M"), text, page=90, kind="sidebar", style="sidebar")

    result = records(
        head(index, page=90), block((index,), "Made up opening: all things in order.", page=90),
        head(index, "M", page=90), entry("mud crab: 8–9,"), entry("mast: 12,"), entry("47"), entry("net: 8, 12."),
        entry("oar: 8–9. See also mast."))
    assert [(r["name"], r["fields"]) for r in of_kind(result, "term")] == [
        ("mud crab", {"pages": ["8–9"]}), ("mast", {"pages": ["12", "47"]}), ("net", {"pages": ["8", "12"]}),
        ("oar", {"see": "mast", "pages": ["8–9"]})]


def test_two_parts_of_one_name_and_two_eras_are_two_records():
    result = records(block(("Lands ERA 1",), "The old lands lie here."), block(("Lands ERA 2",), "The new lands."))
    made = of_kind(result, "rule")
    assert [(r["name"], r["fields"]["era"], checks(r)) for r in made] == [("Lands", 1, []), ("Lands", 2, [])]
    assert made[0]["id"] != made[1]["id"]


def test_the_badge_of_a_banner_marks_all_that_stands_under_its_heading():
    result = records(
        block(("Glow Metal",), "Made Metal\nERA 1", kind="sidebar", style="sidebar"),
        block(("Glow Metal",), "It glows."),
        block(("Glow Metal", "Using It"), "Hold it to the light."),
        block(("Glow Metal", "Later"), "ERA 2\nThe New Way", kind="sidebar", style="sidebar"),
        block(("Glow Metal", "Later"), "It glows brighter."),
        block(("Dull Metal",), "It does nothing."))
    eras = {r["name"]: r["fields"].get("era") for r in of_kind(result, "rule") if r["name"] != "Made Metal"}
    assert (eras["Glow Metal"], eras["Using It"], eras["Later"], eras["Dull Metal"]) == (1, 1, 2, None)


def test_a_badge_read_out_of_order_is_the_words_the_page_shows():
    result = records(table(("Gear",), "Gifts by Rank", [["Rank", "Gift"], ["1", "Cloak ra 2 E"], ["2", "Cart E ra 1"]]))
    assert "Cloak Era 2" in result["records"][0]["text"] and "Cart Era 1" in result["records"][0]["text"]


def test_a_badge_that_opens_a_description_is_no_part_of_its_words():
    gear = ("Items", "Equipment")
    result = records(head(*gear), table(gear, "Equipment", [["Name", "Weight", "Price"], ["Chair ERA 2", "5 lb.", "3 mk"]]),
                     block(gear, "Chair. ERA 2 It floats."))
    chair = named(result, "Chair")
    assert (chair["text"], chair["fields"]["era"]) == ("It floats.", 2)


def test_a_caption_beside_a_letter_in_a_box_is_an_aside_like_any_other():
    result = records(block(("Scholars",), "I write these words in metal, for no reason at all.", kind="sidebar",
                           style="sidebar"),
                     block(("Scholars",), "A made up crab at low tide.", kind="caption", style="caption"))
    (rule,) = of_kind(result, "rule")
    assert rule["fields"]["asides"] == ["A made up crab at low tide."] and "low tide" not in rule["text"]


def test_a_boxs_first_sentence_is_no_title_and_the_title_over_it_is():
    def boxed(heading, text, y0, y1):
        return block((heading,), text, kind="sidebar", style="sidebar", box=[300, y0, 500, y1])

    result = records(block(("Scholars",), "Made up words of the section."),
                     boxed("Scholars", "If there are crabs, then my mind\nsays that it is so.", 100, 150),
                     boxed("Scholars", "Crabs are to be had at low tide.\nSigh.", 200, 250),
                     boxed("Scholars", "A Word From Ada", 300, 314) | {"prose": True},
                     boxed("Scholars", "I like crabs very much, and so\nshould you.", 316, 400),
                     boxed("Scholars", "A card comes up when the last shell is filled.\nThe Crabs Arrive", 500, 560))
    rules = {r["name"]: r for r in of_kind(result, "rule")}
    assert set(rules) == {"Scholars", "A Word From Ada"}
    assert rules["A Word From Ada"]["text"] == "I like crabs very much, and so should you."
    assert "If there are crabs" in rules["Scholars"]["text"] and "Sigh." in rules["Scholars"]["text"]
    assert rules["Scholars"]["fields"]["asides"] == ["A card comes up when the last shell is filled.\nThe Crabs Arrive"]


def test_a_table_on_a_page_of_its_own_or_under_a_box_is_not_in_the_words_of_the_rule_before_it():
    rows = [["d20", "Found"], ["1", "shell"]]
    result = records(
        block(("Shores",), "A made up paragraph that runs on long enough to be the words of a page."),
        table(("Shores",), "Shells by Chance", rows, page=11),
        block(("Tides",), "Another made up paragraph that runs on long enough to be the words of a page.", page=12),
        block(("Tides",), "Finding Shells\nRoll for one.", page=12, kind="sidebar", style="sidebar",
              box=[57, 100, 290, 200]),
        table(("Tides",), "Tides by Chance", rows, page=12) | {"box": [57, 205, 290, 300]})
    words = {r["name"]: r["text"] for r in of_kind(result, "rule")}
    assert "shell" not in words["Shores"] and "shell" not in words["Tides"]
    assert [r["name"] for r in of_kind(result, "table")] == ["Shells by Chance", "Tides by Chance"]
    assert result["report"]["unclaimed"] == []
    # the second column of a titled table has the same head and no title of its own
    second = table(("Shores",), "", [["d20", "Found"], ["2", "weed"]], page=11)
    halves = records(block(("Shores",), "Made up words of the shore."),
                     table(("Shores",), "Shells by Chance", rows, page=11), second)
    assert "weed" not in named(halves, "Shores")["text"]


def test_the_last_page_with_the_games_logo_is_the_back_cover():
    result = records(block(("Start",), "Made up words."), block(("Lamps",), "Buy this made up book.", page=100),
                     block(("Lamps",), "roleplaying game", page=100, kind="sidebar", style="sidebar"))
    assert result["report"]["leftOut"] == {"advertising": 2}


def test_a_heading_with_nothing_under_it_is_asked_about():
    result = records(head("Sea", "Tides"), block(("Sea", "Tides"), "They rise."),
                     head("Sea", "Moonrises", style="minor-title"),
                     block(("Sea", "Moonrises"), "The Dim Hour", kind="sidebar", style="sidebar"))
    assert checks(named(result, "Moonrises")) == ["complete"]
    assert not checks(named(result, "Tides"))


def test_a_footnote_right_under_a_table_is_in_its_record():
    result = records(
        head("Gods"), table(("Gods",), "Shards", [["Shard", "World"], ["Ambit*", "Ode"]]) | {"box": [57, 100, 290, 300]},
        block(("Gods",), "* Broken.", kind="sidebar", style="sidebar", box=[57, 306, 100, 316]))
    (shards,) = of_kind(result, "table")
    assert shards["text"].endswith("* Broken.") and result["report"]["unclaimed"] == []


def test_the_line_under_a_paths_banner_is_no_words_of_the_path():
    result = records(head("Sneak"), block(("Sneak",), "Heroic Path"), block(("Sneak",), "They hide."))
    assert named(result, "Sneak")["text"] == "They hide." and result["report"]["leftOut"] == {"label": 1}


def test_a_word_split_in_an_entry_of_a_stat_block_is_joined():
    card = "Ash Hound\nTier 1 Rival – Medium Animal\nACTIONS\n[1 action] Bite. It may unwill-\ningly yield."
    result = records(head("Beasts"), block(("Beasts",), card, kind="sidebar", style="sidebar"))
    (hound,) = of_kind(result, "stat-block")
    assert hound["fields"]["actions"][0]["text"] == "It may unwillingly yield."


def test_a_line_that_goes_on_in_small_letters_is_one_sentence_in_the_text():
    result = records(block(("Lamps",), "Name:\nIt glows all\nnight, unwill-\ningly.\nA new one | 2\nof two | 3"))
    assert named(result, "Lamps")["text"] == "Name:\nIt glows all night, unwillingly.\nA new one | 2\nof two | 3"


def test_a_part_of_sheets_named_in_the_plural_is_left_out():
    contents = [{"title": "Start", "level": 1, "page": 5}, {"title": "Character Sheets", "level": 1, "page": 90}]
    result = records(block(("Start",), "Made up words."), block(("Lamps",), "Made up boxes.", page=90),
                     block(("Lamps",), "Made up advertising.", page=100), contents=contents)
    assert result["report"]["leftOut"] == {"character-sheet": 1, "advertising": 1}


def test_tables_of_an_appendix_without_titles_are_named_by_what_their_first_column_holds():
    part = ("Appendix A: Saying Names",)
    rows = lambda *names: [["Name", "Said"], *([n, n.upper()] for n in names)]
    result = records(head(*part), table(part, "", rows("Abb", "Cad")), table(part, "", rows("Dob", "Fen")))
    assert [(r["name"], checks(r)) for r in of_kind(result, "table")] == [
        ("Appendix A: Saying Names: Abb to Cad", []), ("Appendix A: Saying Names: Dob to Fen", [])]


def test_a_name_cut_off_a_longer_word_or_starting_low_is_asked_about():
    def rule(name, words="Made up words."):
        return head("Part", name), block(("Part", name), words)

    said = "A lamplighter lights a lamp and keeps allotments. Zed met Orr's lamps; lampshades vary. Glows, glowworms."
    result = records(*rule("Lamplig", said), *rule("lost lamps"),
                     *rule("Lamp", "Made up."), *rule("Zed"), *rule("Orr's Lamp"), *rule("Allotment"),
                     *rule("Marsh Glow"))  # the word is said in another form, so it is whole
    assert {r["name"]: checks(r) for r in of_kind(result, "rule")} == {
        "Lamplig": ["name"], "lost lamps": ["name"], "Lamp": [], "Zed": [], "Orr's Lamp": [], "Allotment": [],
        "Marsh Glow": []}


def test_a_talent_named_as_prerequisite_that_has_no_record_is_asked_about():
    result = records(*talent("Tinker", "Lampwright Specialty", "Trim Wick", "Missing talent"),
                     *talent("Tinker", "Lampwright Specialty", "Lamp (Tinker Key)"),
                     *talent("Tinker", "Lampwright Specialty", "Oil", "Lamp key talent"),
                     *talent("Tinker", "Lampwright Specialty", "Flame", "Lore 1+; Trim Wick"))
    assert checks(named(result, "Trim Wick")) == ["name"] and checks(named(result, "Oil")) == []
    asked = named(result, "Flame")["fields"]["prerequisites"]  # a talent named without the word "talent"
    assert asked["talents"] == [["Trim Wick"]] and asked["other"] == []
    assert named(result, "Lamp (Tinker Key)")["fields"]["keyTalent"] == "yes"


def test_an_ancestry_a_culture_and_a_singer_form_keep_what_they_give():
    chosen = ("Origins", "Ancestry", "Tall Ancestry", "Choosing Tall Ancestry")
    culture = ("Origins", "Culture", "Lakers")
    form = ("Origins", "Folk", "Folk forms", "Forms of Flow", "Riverform")
    result = records(
        head("Origins", "Ancestry", "Tall Ancestry"), head(*chosen, style="entry-title"),
        block(chosen, "You are tall."),
        block(chosen, "Long Arms (Level 1, 6, and 11). You reach far."),
        block(chosen, "Deep Voice (Level 1). You are heard."),
        head(*culture, style="entry-title"), block(culture, "They fish."),
        block((*culture, "Lakers Names"), "Ab, Cad, Ef"), block((*culture, "Lakers Expertise"), "You know nets."),
        head(*form, style="minor-title"), block(form, "A made up flavour.", style="flavour"),
        block(form, "You swim."))
    folk = named(result, "Tall")
    assert folk["kind"] == "ancestry" and folk["fields"]["benefits"] == [
        {"name": "Long Arms", "levels": [1, 6, 11], "text": "You reach far."},
        {"name": "Deep Voice", "levels": [1], "text": "You are heard."}]
    lakers = named(result, "Lakers")
    assert lakers["kind"] == "culture" and lakers["fields"] == {"expertise": "You know nets.", "names": ["Ab", "Cad", "Ef"]}
    river = named(result, "Riverform")
    assert river["kind"] == "singer-form" and river["place"] == ["Folk", "Forms of Flow"]
    assert river["fields"] == {"talent": "Forms of Flow", "flavour": "A made up flavour."} and river["text"] == "You swim."


def test_a_cultures_expertise_may_be_named_without_the_article_its_own_name_has():
    place = ("Cultures", "The Flats")
    result = records(block(place, "They live flat."), head(*place, "Flats Expertise", style="minor-title"),
                     block((*place, "Flats Expertise"), "You know flats."),
                     head(*place, "Flats Names", style="minor-title"), block((*place, "Flats Names"), "Ada, Bo."))
    (flats,) = of_kind(result, "culture")
    assert (flats["name"], flats["fields"]) == ("The Flats", {"expertise": "You know flats.", "names": ["Ada", "Bo"]})


def test_attributes_skills_expertises_and_the_level_table():
    header = ["Tier", "Character Level", "Health Gained"]
    rows = [["1" if level == 3 else "", str(level), f"+{level}"] for level in range(1, 21) if level != 7]
    result = records(
        head("Stats", "Attributes", "Speed", style="subsection"), block(("Stats", "Attributes", "Speed"), "Fast."),
        head("Stats", "Skills", "Net Casting (Speed)", style="subsection"),
        block(("Stats", "Skills", "Net Casting (Speed)"), "Cast."),
        table(("Stats", "Skills", "Net Casting (Speed)"), "Casting Examples", [["DC", "Task"], ["5", "Pond"]]),
        head("Stats", "Expertise Categories", "Boat Expertises", style="entry-title"),
        table(("Start", "Tiers"), "Character Advancement", [header, *rows, ["5", "21+", "+1"]]))
    assert named(result, "Speed")["kind"] == "attribute" and named(result, "Boat Expertises")["kind"] == "expertise"
    skill = named(result, "Net Casting")
    assert skill["kind"] == "skill" and skill["fields"] == {"attribute": "Speed"} and "Pond" not in skill["text"]
    levels = named(result, "Character Advancement")
    assert levels["kind"] == "level-table" and len(levels["fields"]["levels"]) == 20
    assert levels["fields"]["levels"][0] == {"characterLevel": "1", "healthGained": "+1"}
    assert [(q["check"], q["detail"]) for q in levels["questions"]] == [
        ("complete", "the tier is printed once for several levels and is in no row"),
        ("complete", "no row for level 7")]


def test_an_empty_cell_of_the_level_table_is_asked_about_by_level_and_column():
    header = ["Tier", "Character Level", "Skill Ranks", "Gifts"]
    rows = [["", str(level), "+1", "+1"] for level in range(1, 21)] + [["", "21+", "+1 rank or gift", ""]]
    rows[2][0] = "1"
    result = records(table(("Start", "Tiers"), "Advancement", [header, *rows]))
    assert [q["detail"] for q in named(result, "Advancement")["questions"]][1:] == ["level 21+ has no value for Gifts"]


def test_a_row_is_a_weapon_with_its_columns_and_its_traits_are_checked():
    traits = ("Weapons", "Weapon Traits")
    header = ["Type", "Damage", "Traits", "Expert Traits", "Price"]
    result = records(
        head(*traits, style="subsection"),
        block(traits, "These rules apply to weapons."),
        block(traits, "Heavy [X]. It is heavy."),
        table(traits, "Weapons: Nets", [header,
                                       ["Big Net*", "1d4", "Heavy [3]", "—", "5 mk"],
                                       ["Old Net", "", "Heavy [2], Sharp", "Unique: loses Heavy trait", "[?]"]]))
    big, old = of_kind(result, "weapon")
    assert big["name"] == "Big Net" and big["place"] == ["Nets"] and big["blocks"] == []
    assert big["fields"] == {"damage": "1d4", "traits": ["Heavy [3]"], "expertTraits": [], "price": "5 mk"}
    assert big["questions"] == [] and big["page"] == 10 and len(big["marks"]) == 1
    assert old["fields"] == {"traits": ["Heavy [2]", "Sharp"], "expertTraits": ["Unique: loses Heavy trait"]}
    assert [q["check"] for q in old["questions"]] == ["complete", "complete", "name"]
    (trait,) = of_kind(result, "trait")
    assert trait["name"] == "Heavy [X]" and trait["text"] == "It is heavy." and trait["place"] == ["Weapons"]


def test_an_item_takes_its_description_and_a_fabrial_is_checked_against_it():
    gear, fabrials = ("Items", "Equipment"), ("Fabrials", "Standard Fabrials")
    unique = ("Crafting", "Unique Fabrial Effects")
    result = records(
        head(*gear),
        table(gear, "Equipment", [["Name", "Weight", "Price"], ["Rope (50 feet)", "5 lb.", "3 mk"],
                                  ["Oil (weak, 1 dose)", "1 lb.", "1 mk"], ["Oil (potent, 1 dose)", "1 lb.", "9 mk"]]),
        block(gear, "Rope. It holds."), block(gear, "It also ties."),
        block(gear, "Oil. It burns."), block(gear, "Potent Oil. It burns long."),
        table(fabrials, "Standard Fabrials", [["Name", "Charges", "Price"], ["Lamp (red)", "3", "5 mk"]]),
        block(fabrials, "Lamp (red; 4 charges). It glows."),
        table(unique, "Unique Fabrial Effects", [["Tier", "Type", "Charges"], ["1", "Ascender", "5"]]),
        head(*unique, "Ascender", style="entry-title"),
        block((*unique, "Ascender"), "Tier 2 Unique Fabrial Effect It lifts you.", style="flavour"),
        block((*unique, "Ascender"), "Charges. This fabrial has 5 charges."))
    rope = named(result, "Rope (50 feet)")
    assert rope["kind"] == "equipment" and rope["text"] == "It holds.\nIt also ties."
    assert rope["fields"] == {"weight": "5 lb.", "price": "3 mk"} and len(rope["blocks"]) == 2
    assert named(result, "Oil (weak, 1 dose)")["text"] == "It burns."
    assert named(result, "Oil (potent, 1 dose)")["text"] == "It burns.\nIt burns long."
    lamp = named(result, "Lamp (red)")
    assert lamp["kind"] == "fabrial" and lamp["text"] == "It glows." and checks(lamp) == ["second-print"]
    ascender = named(result, "Ascender")
    assert ascender["kind"] == "fabrial" and ascender["fields"] == {"tier": 2, "charges": 5}
    assert ascender["text"] == "It lifts you." and checks(ascender) == ["second-print"]


def test_a_footnote_star_is_off_the_values_and_gives_a_bare_item_its_words():
    gear, more = ("Items", "Equipment"), ("Items", "More")
    result = records(
        head(*gear),
        table(gear, "Equipment", [["Name", "Weight", "Price"], ["Drum*", "5 lb.", "3 mk*"]]),
        block(gear, "*Made up footnote."),
        head(*more, page=11),
        table(more, "Equipment", [["Name", "Weight", "Price"], ["Horn*", "1 lb.", "1 mk"]], page=11),
        block(more, "*One note.", page=11), block(more, "*Another note.", page=11))
    drum, horn = named(result, "Drum"), named(result, "Horn")
    assert drum["fields"]["price"] == "3 mk" and drum["text"] == "Made up footnote." and checks(drum) == []
    assert horn["text"] == "" and checks(horn) == ["complete"]


def test_a_starting_kit_and_a_reward_keep_their_lines_and_tiers():
    kit = ("Starting Kits", "Fisher Kit")
    patron = ("Reward Categories", "Patrons", "Example Patron: Old Captain")
    result = records(
        head(*kit, style="entry-title"), block(kit, "Weapons: One net"), block(kit, "Additional Expertise: Knots."),
        head(*patron, style="entry-title"), block(patron, "A made up patron."),
        table(patron, "Captain's Reach", [["PC Tier", "Bonus (pick one)"], ["1", "+1"]]),
        table(patron, "Titles by Tier", [["PC Tier", "Examples", ""], ["1", "Mate", ""]]))
    fisher = named(result, "Fisher Kit")
    assert fisher["kind"] == "starting-kit"
    assert fisher["fields"] == {"weapons": "One net", "additionalExpertise": "Knots."}
    captain = named(result, "Old Captain")
    assert captain["kind"] == "reward" and captain["place"] == ["Patrons"]
    assert captain["fields"] == {"tiers": [{"pcTier": "1", "bonusPickOne": "+1"}]}
    titles = named(result, "Titles by Tier")
    assert titles["kind"] == "reward" and titles["fields"] == {"tiers": [{"pcTier": "1", "examples": "Mate"}]}


def test_a_stat_block_is_read_and_its_defences_are_added_up():
    place = ("Animals", "Tier 1")
    head_row = ["str", "def", "spd", "int", "def", "wil", "awa", "def", "pre"]
    sidebar = "\\n".join([
        "Mud Crab", "Tier 3 Boss – Huge Construct", "Health: 31 (27–35) Focus: 7 Investiture: 1", "Movement: 5 ft.",
        "Physical Skills: Digging +7, Lurking +6", "Languages: none", "Traits", "Hard Shell. It is hard.", "Actions",
        "[1 action] Strike: Pinch. Attack +4, one target. Graze:", "2 damage.",
        "[reaction] Hide (Costs 1 Focus). It hides."]).replace("\\n", chr(10))
    result = records(
        block(place, sidebar, kind="sidebar", style="sidebar", box=[57, 100, 290, 500]),
        block(place, "Physical Cognitive Spiritual", kind="sidebar", style="sidebar", box=[69, 110, 274, 120]),
        block(place, "", rows=[head_row, ["1", "13", "2", "0", "11", "1", "3", "14", "0"]], box=[57, 120, 288, 140]),
        head("Animals", "MUD Crab"), block(("Animals", "MUD Crab"), "Made up words."))
    (crab,) = of_kind(result, "stat-block")
    assert crab["name"] == "MUD Crab" and len(crab["blocks"]) == 3  # as its part's title prints it
    fields = crab["fields"]
    assert (fields["tier"], fields["role"], fields["size"], fields["type"]) == (3, "Boss", "Huge", "Construct")
    assert (fields["health"], fields["focus"], fields["investiture"]) == ("31 (27–35)", 7, 1)
    assert fields["attributes"] == {"strength": 1, "speed": 2, "intellect": 0, "willpower": 1, "awareness": 3,
                                    "presence": 0}
    assert fields["defenses"] == {"physical": 13, "cognitive": 11, "spiritual": 14}
    assert fields["skills"] == ["Digging +7", "Lurking +6"]
    assert fields["features"] == [{"name": "Hard Shell", "text": "It is hard."}]
    assert fields["actions"] == [
        {"activation": "1 action", "name": "Strike: Pinch", "text": "Attack +4, one target. Graze: 2 damage."},
        {"activation": "reaction", "name": "Hide (Costs 1 Focus)", "text": "It hides."}]
    assert [(q["check"], q["detail"]) for q in crab["questions"]] == [
        ("stat-block", "Spiritual defense is 14; 10 + Awareness + Presence is 13")]


def test_a_stat_blocks_unknown_line_and_missing_focus_are_asked_about():
    def stat_block(name, *lines):
        text = "\n".join([name, "Tier 3 Boss – Huge Construct", "Health: 31", *lines])
        return block(("Animals",), text, kind="sidebar", style="sidebar")

    result = records(stat_block("Mud Crab", "Focus: 2", "Fears: gulls"), stat_block("Sand Flea"))
    crab, flea = named(result, "Mud Crab"), named(result, "Sand Flea")
    assert crab["fields"]["focus"] == 2 and crab["fields"]["health"] == "31"
    asked = lambda r: [q["detail"] for q in r["questions"] if "table" not in q["detail"]]
    assert asked(crab) == ["the line Fears is in no field"] and asked(flea) == ["focus was not found"]


def stat_block(name, *lines, attributes=None):
    """A stat block's box and, when `attributes` are given, the table inside it."""
    text = "\n".join([name, "Tier 3 Boss – Huge Construct", "Health: 31 Focus: 2", *lines])
    made = [block(("Animals",), text, kind="sidebar", style="sidebar", box=[57, 100, 290, 500])]
    if attributes:
        head_row = ["str", "def", "spd", "int", "def", "wil", "awa", "def", "pre"]
        made.append(block(("Animals",), "", rows=[head_row, attributes], box=[57, 120, 288, 140]))
    return made


def test_a_creature_of_one_of_two_sizes_keeps_both_and_its_type():
    text = "\n".join(["Mud Crab", "Tier 3 Boss – Large or Huge Animal", "Health: 31 Focus: 2"])
    fields = named(records(block(("Animals",), text, kind="sidebar", style="sidebar")), "Mud Crab")["fields"]
    assert (fields["size"], fields["type"]) == ("Large or Huge", "Animal")


def test_a_stat_blocks_lists_and_a_name_with_brackets_are_read_whole():
    result = records(*stat_block(
        "Mud Crab", "Immunities: Soaked, Lost", "Surge Skills: Ebbing +11 (4 ranks)",
        "Metallic Art Skills: Sinking +11 (5 ranks; mud, silt)",
        "Features", "Tin Shell (4 Charges). It is hard.", "Shout Back! It shouts.", "Keen for Mud. It digs."))
    fields = named(result, "Mud Crab")["fields"]
    assert fields["immunities"] == ["Soaked", "Lost"]
    assert fields["surgeSkills"] == ["Ebbing +11 (4 ranks)"]
    assert fields["metallicArtSkills"] == ["Sinking +11 (5 ranks; mud, silt)"]
    assert [f["name"] for f in fields["features"]] == ["Tin Shell (4 Charges)", "Shout Back!", "Keen for Mud"]


def test_a_starred_attribute_is_its_number_and_asks_when_nothing_says_what_the_star_means():
    row = ["4*", "16", "2", "0", "10", "0", "0", "10", "0"]
    said = "Shell. While it breaks, these statistics are marked with an asterisk (*)."
    result = records(*stat_block("Mud Crab", "Features", said, attributes=row),
                     *stat_block("Sand Flea", attributes=row))
    crab, flea = named(result, "Mud Crab"), named(result, "Sand Flea")
    assert crab["fields"]["attributes"]["strength"] == 4 and crab["fields"]["reducedWithoutArmor"] == ["strength"]
    assert checks(crab) == []
    assert flea["fields"]["attributes"]["strength"] == 4 and "reducedWithoutArmor" not in flea["fields"]
    assert checks(flea) == ["complete"]


def test_a_part_of_a_stat_block_is_known_however_its_heading_is_cased():
    result = records(*stat_block("Mud Crab", "features", "Hard Shell. It is hard."))
    assert named(result, "Mud Crab")["fields"]["features"] == [{"name": "Hard Shell", "text": "It is hard."}]


def test_a_line_without_a_label_before_the_first_part_is_asked_about():
    result = records(*stat_block("Mud Crab", "Sharp Claws. They cut."))
    assert any("in no field" in q["detail"] for q in named(result, "Mud Crab")["questions"])


def test_a_features_name_is_what_the_book_opens_the_line_with_in_bold():
    box, = stat_block("Mud Crab", "Features", "Hide in the Mud. It hides.")
    result = records(box | {"leads": ["Hide in the Mud."]})
    assert named(result, "Mud Crab")["fields"]["features"] == [{"name": "Hide in the Mud", "text": "It hides."}]


def test_a_stat_blocks_opportunities_are_entries_of_their_own_and_not_its_last_actions_words():
    result = records(*stat_block(
        "Mud Crab", "Actions", "[1 action] Pinch. It pinches.", "Opportunities and Complications",
        "These may be used here:", "Opportunity. It slips", "on the mud.", "Complication. It sinks."))
    crab = named(result, "Mud Crab")
    assert crab["fields"]["actions"] == [{"activation": "1 action", "name": "Pinch", "text": "It pinches."}]
    assert crab["fields"]["opportunities"] == [{"name": "Opportunity", "text": "It slips on the mud."},
                                               {"name": "Complication", "text": "It sinks."}]
    assert "These may be used here:" in crab["text"] and result["report"]["unclaimed"] == []


def test_a_stat_blocks_table_is_known_with_the_groups_names_in_its_head():
    box, numbers = stat_block("Mud Crab", attributes=["2", "15", "3", "0", "11", "1", "3", "13", "0"])
    head_row = ["STR", "Physical DEF", "SPD", "INT", "Cognitive DEF", "WIL", "AWA", "Spiritual DEF", "PRE"]
    numbers["table"]["rows"][0] = head_row
    crab = named(records(box, numbers), "Mud Crab")
    assert crab["fields"]["defenses"] == {"physical": 15, "cognitive": 11, "spiritual": 13}
    assert checks(crab) == []


def test_a_stat_blocks_surges_are_a_list_of_their_own():
    crab = named(records(*stat_block("Mud Crab", "Surges: Ebbing +6 (3 ranks), Sinking +5 (2 ranks)")), "Mud Crab")
    assert crab["fields"]["surges"] == ["Ebbing +6 (3 ranks)", "Sinking +5 (2 ranks)"]
    assert not any("Surges" in q["detail"] for q in crab["questions"])


def test_actions_under_a_heading_of_their_own_say_what_they_stand_under():
    result = records(*stat_block(
        "Mud Crab", "Actions", "[1 action] Pinch. It pinches.", "High Tide Actions", "In a flood it gains these:",
        "[1 action] Snap. It snaps.", "Opportunities and Complications", "Complication. It sinks."))
    crab = named(result, "Mud Crab")
    assert crab["fields"]["actions"] == [
        {"activation": "1 action", "name": "Pinch", "text": "It pinches."},
        {"activation": "1 action", "name": "Snap", "text": "It snaps.",
         "under": "High Tide Actions: In a flood it gains these:"}]
    assert crab["fields"]["opportunities"] == [{"name": "Complication", "text": "It sinks."}]
    assert not any("opens no entry" in q["detail"] for q in crab["questions"])


def test_only_a_magazines_game_pages_give_records():
    made = reading(head("Talk", page=2), block(("Talk",), "Made up chatter.", page=2),
                   head("Gear", page=19), block(("Gear",), "Made up rules.", page=19), offset=0)
    result = build_records(made | {"book": "chasmfiend-magazine-1"})
    assert [r["name"] for r in result["records"]] == ["Gear"]
    assert result["report"]["leftOut"] == {"article": 2}


def test_a_weapon_in_a_box_and_a_table_of_its_states_are_weapons():
    path = ("Odd Tool",)
    box = "Reed Pole\nSkill: Heavy or Light\nDamage: 2d4 impact\nTraits: Long, Wet\n" \
          "Expert Traits (Poles): Loses Wet\nWeight: 3 lb.\nIt bends."
    result = records(
        head(*path), block(path, box, kind="sidebar", style="sidebar"),
        table(path, "Forms", [["State", "Weapon Skill", "Damage"], ["Folded", "Heavy", "1d4"]]))
    pole, folded = named(result, "Reed Pole"), named(result, "Odd Tool (Folded)")
    assert pole["kind"] == folded["kind"] == "weapon" and folded["fields"]["weaponSkill"] == "Heavy"
    assert pole["fields"] == {"skill": "Heavy or Light", "damage": "2d4 impact", "traits": ["Long", "Wet"],
                              "expertTraits": ["Loses Wet"], "expertise": "Poles", "weight": "3 lb."}
    assert pole["text"] == "It bends." and checks(pole) == []  # no trait is asked where no table of traits is


def test_an_action_that_names_a_cost_without_a_symbol_is_an_action_of_its_own_and_asks():
    box, = stat_block("Mud Crab", "Actions", "[1 action] Pinch. It pinches.", "Big Rush, Costs 2 Focus. It runs.")
    result = records(box | {"leads": ["Big Rush, Costs 2 Focus."]})
    crab = named(result, "Mud Crab")
    assert crab["fields"]["actions"] == [{"activation": "1 action", "name": "Pinch", "text": "It pinches."},
                                         {"name": "Big Rush, Costs 2 Focus", "text": "It runs."}]
    assert any("activation symbol" in q["detail"] for q in crab["questions"])


def test_a_skill_shaped_part_with_actions_is_one_rule_with_all_under_it():
    path = ("Modules", "Ebbing (Speed)")
    result = records(head(*path), block(path, "It ebbs."), head(*path, "Actions", style="minor-title"),
                     block((*path, "Actions"), "[1 action] Ebb. It goes."))
    assert [(r["kind"], r["name"]) for r in result["records"]] == [("rule", "Ebbing (Speed)")]


def test_a_cards_list_is_no_label_and_credits_bylines_and_web_addresses_are_no_records():
    path = ("Faces",)
    result = records(
        head("Credits", page=2), block(("Credits",), "Made Up Person", page=2),
        head(*path), block(path, "Made up words."),
        block(path, "Ada\nMud \u2022 Salt", kind="sidebar", style="sidebar"),
        block(path, "By Ada Low", style="byline"),
        block(path, "To learn more, visit\nSomeGame.com", kind="sidebar", style="sidebar"),
        contents=[{"title": "Credits", "level": 1, "page": 2}, {"title": "Faces", "level": 1, "page": 10}])
    assert [r["name"] for r in result["records"]] == ["Faces", "Ada"]
    assert result["report"]["leftOut"] == {"credits": 3, "advertising": 1}


def test_conditions_actions_damage_types_injuries_and_other_tables():
    types = ("Harm", "Damage", "Damage Types")
    injuries = ("Harm", "Injuries", "Injury Rolls")
    result = records(
        head("Harm", "Conditions", "Soaked", style="subsection"), block(("Harm", "Conditions", "Soaked"), "Wet."),
        head("Harm", "Actions", "Row Hard ([2 actions] *)", style="entry-title"),
        block(("Harm", "Actions", "Row Hard ([2 actions] *)"), "Pull."),
        head(*types, style="entry-title"), block(types, "There are two."),
        block(types, "Rope. Burns from rope."), block(types, "Water. Harm from water."),
        table(injuries, "Injury Duration", [["Injury Roll", "Duration"], ["1–5", "Deep Cut. It lasts."]]),
        table(injuries, "Weather", [["d4", "Sky"], ["1", "Fog"]]))
    assert named(result, "Soaked")["kind"] == "condition" and named(result, "Soaked")["text"] == "Wet."
    row = named(result, "Row Hard")
    assert row["kind"] == "action" and row["fields"] == {"cost": "2 actions"}
    assert [(r["name"], r["text"]) for r in of_kind(result, "damage-type")] == [
        ("Rope", "Burns from rope."), ("Water", "Harm from water.")]
    cut = named(result, "Deep Cut")
    assert cut["kind"] == "injury" and cut["fields"] == {"injuryRoll": "1–5"} and cut["text"] == "It lasts."
    weather = named(result, "Weather")
    assert weather["kind"] == "table" and weather["fields"] == {"rows": [["d4", "Sky"], ["1", "Fog"]]}
    assert len(weather["blocks"]) == 1


def test_a_glossary_entry_is_a_term_that_stands_on_its_pages():
    place = ("Glossary and Index",)

    def entry(text):
        return block(place, text, page=90, kind="sidebar", style="sidebar")

    result = records(
        block(("Sailing",), "Every boat has sails, and an anchor line.", page=12),
        entry("boat (noun): A thing that floats. 8"),
        entry("anchor, line: See line. anchor: Holds a boat. See also line. 7–9"),
        entry("Haul [1 action] (rowing"), entry("action): Pull a line. 8"),
        entry("gale: Strong wind. 8"), entry("keel: See boat."))
    boat = named(result, "boat")
    assert boat["kind"] == "term" and boat["fields"] == {"note": "noun", "pages": ["8"]}
    assert boat["text"] == "A thing that floats." and checks(boat) == []
    anchor = named(result, "anchor")
    assert anchor["fields"] == {"see": "line", "pages": ["7–9"]} and anchor["text"] == "Holds a boat."
    assert named(result, "anchor, line")["fields"] == {"see": "line"}
    assert named(result, "keel")["fields"] == {"see": "boat"} and checks(named(result, "keel")) == []
    assert named(result, "Haul")["text"] == "Pull a line." and len(named(result, "Haul")["blocks"]) == 2
    assert [r["name"] for r in of_kind(result, "term") if checks(r)] == ["Haul", "gale"]
    assert checks(named(result, "gale")) == ["glossary"]


def test_a_misread_page_range_is_asked_about_and_never_counted_through():
    def entry(text):
        return block(("Glossary and Index",), text, page=90, kind="sidebar", style="sidebar")

    result = records(
        block(("Sailing",), "boat anchor gale keel", page=12),
        entry("boat: Floats. 3–9999"), entry("anchor: Holds. 9–3"), entry("gale: Blows. 500"),
        entry("keel: Steadies. 3–99999999"), pages=100)
    assert [(r["name"], checks(r)) for r in of_kind(result, "term")] == [
        ("boat", ["glossary"]), ("anchor", ["glossary"]), ("gale", ["glossary"]), ("keel", ["glossary"])]


def test_a_path_an_order_and_a_surge_gather_their_chapter():
    glance = [["Path", "Notes", "Specialties", "Starting Skill", "First Gift"],
              ["Tinker", "Makes things.", "Lampwright Ropemaker", "Lore", "Lamp: lights."]]
    orders = [["Order", "Spren", "Surges", "Philosophy"], ["Glows", "Glowspren", "Heat and Cold", "Shine."]]
    result = records(
        table(("Choosing", "Paths"), "Paths at a Glance", glance, page=5),
        table(("Orders",), "Orders", orders, page=5),
        head("Tinker", page=8, style="chapter"), head("Tinker", "Heroic Path", page=8, style="entry-title"),
        head("Tinker", "Lampwright", page=9, style="title"),
        *talent("Tinker", "Tinker Key Talent", "Lamp (Tinker Key)"),
        head("Tinker", "Lampwright Specialty"), block(("Tinker", "Lampwright Specialty"), "Intro words."),
        *talent("Tinker", "Lampwright Specialty", "Trim Wick"),
        head("Glow", page=20, style="chapter"), head("Glow", "Radiant Path", page=20, style="entry-title"),
        head("Glow", "The Second Ideal", page=21, style="entry-title"),
        block(("Glow", "The Second Ideal"), "I will shine.", page=21, style="flavour"),
        head("Glow", "The Third Ideal", page=21, style="entry-title"),
        block(("Glow", "The Third Ideal"), "Each says their own.", page=21),
        head("Surges", "Heat", page=28, style="title"),  # the list of surges on the chapter's first page
        head("Surges", "Heat", page=30), head("Surges", "Heat", "speed", page=30, style="minor-title"),
        block(("Surges", "Heat", "speed"), "Heat warms.", page=30),
        *talent("Surges", "Heat", "Heat Surge", page=30))
    path = named(result, "Tinker")
    assert path["kind"] == "path" and path["fields"] == {
        "startingSkill": "Lore", "specialties": ["Lampwright", "Ropemaker"], "keyTalent": "Lamp (Tinker Key)",
        "talents": ["Lamp (Tinker Key)", "Trim Wick"]}
    specialty = named(result, "Lampwright")
    assert specialty["kind"] == "specialty" and specialty["fields"] == {"talents": ["Trim Wick"]}
    assert "Intro words." in specialty["text"]
    order = named(result, "Glow")
    assert order["kind"] == "order" and order["fields"] == {
        "spren": "Glowspren", "surges": ["Heat", "Cold"], "philosophy": "Shine.",
        "ideals": [{"ideal": "The Second Ideal", "words": "I will shine."}, {"ideal": "The Third Ideal", "words": ""}],
        "talents": []}
    surge = named(result, "Heat")
    assert surge["kind"] == "surge" and surge["fields"] == {"attribute": "Speed", "talents": ["Heat Surge"]}
    assert "speed" not in surge["text"]  # printed under the title of each tree's page
    assert surge["page"] == 30


def test_words_a_record_holds_and_says_nowhere_are_unclaimed():
    path = ("Tinker", "Tinker Talents", "Trim Wick")
    result = records(*talent("Tinker", "Tinker Talents", "Trim Wick", "Lore 2+; Level 4+"),
                     block(path, "Activation: [2 actions]"))  # a second one has no place to stand
    assert result["report"]["unclaimed"] == [{"page": 10, "block": "some-book.p10.6"}]


def test_what_a_rule_leaves_out_and_a_title_printed_twice_are_not_unclaimed():
    path = ("Weather", "Storms")
    result = records(head(*path), head(*path), block(path, "Made up storms."))
    assert result["report"]["unclaimed"] == []


def test_a_sidebar_beside_a_talent_is_a_rule_of_its_own():
    path = ("Tinker", "Tinker Talents", "Trim Wick")
    result = records(*talent("Tinker", "Tinker Talents", "Trim Wick"),
                     block(path, "Made Up Advice\nMind the flame.", kind="sidebar", style="sidebar"))
    made = named(result, "Made Up Advice")
    assert made["kind"] == "rule" and made["place"] == ["Tinker"] and made["text"] == "Mind the flame."
    assert made["blocks"] == ["some-book.p10.5"]
    assert "flame" not in named(result, "Trim Wick")["text"]
    assert result["report"]["unclaimed"] == []


def test_a_word_of_a_diagram_is_no_rule_and_in_no_text_but_a_titles_second_line_stays():
    path = ("Weather", "Storms")
    banner = head("Tides", style="chapter", page=20)
    result = records(
        head(*path), block(path, "Made up storms."),
        block(path, "ebbing", kind="sidebar", style="sidebar"),
        block((*path, "Sketch"), "Lost\nTake the Hill", kind="sidebar", style="sidebar"),
        block(path, "Mind the flame.", kind="sidebar", style="sidebar"),
        banner, block(("Tides",), "Moon Kind\nAge 1", page=20, kind="sidebar", style="sidebar") | {"prose": True},
        block(("Tides",), "Made up tide words.", page=20))
    assert named(result, "Storms")["text"] == "Made up storms.\nMind the flame."
    assert [r["name"] for r in result["records"]] == ["Storms", "Tides", "Moon Kind"]
    assert result["report"]["leftOut"] == {"label": 2} and result["report"]["unclaimed"] == []
    assert result["report"]["labels"] == [{"page": 10, "block": "some-book.p10.3"},
                                          {"page": 10, "block": "some-book.p10.4"}]
    pointed = block(path, "A long beak, of the bird.", kind="sidebar", style="sidebar") | {"callout": True}
    result = records(head(*path), block(path, "Made up storms."), pointed)
    assert named(result, "Storms")["text"] == "Made up storms." and result["report"]["leftOut"] == {"label": 1}


def test_a_note_on_a_picture_goes_to_the_card_of_its_spread_or_to_its_chapter():
    def note(headings, text, page):
        return block(headings, text, page=page, kind="caption", style="caption") | {"note": True}

    def card(headings, text, page):
        return block(headings, text, page=page, kind="sidebar", style="sidebar") | {"card": True}

    fen = ("Fens", "Frogs")
    result = records(
        head("Fens", style="chapter"), block(("Fens",), "Made up fens."),
        head(*fen), block(fen, "Made up frogs."), note(fen, "A frog at dusk.", 10),
        card(fen, "Old Map\nThe map is old.", 12), note(fen, "The far shore.", 13),
        card(("Moors",), "Heron\nIt stands.", 20))  # a card keeps its own rule though its chapter says nothing
    assert {r["name"]: (r["fields"].get("asides"), r["text"]) for r in result["records"]} == {
        "Fens": (["A frog at dusk."], "Made up fens."), "Frogs": (None, "Made up frogs."),
        "Old Map": (["The far shore."], "The map is old."), "Heron": (None, "It stands.")}
    assert result["report"]["unclaimed"] == []


def test_a_caption_goes_to_the_record_it_names_and_else_to_its_sections_rule():
    def caption(headings, text, page=10):
        return block(headings, text, page=page, kind="caption", style="caption")

    part = ("Lands", "Peoples")
    lake, hill = (*part, "Lakers"), (*part, "Hillers")
    result = records(
        head(*part), block(part, "Made up peoples."),
        head(*lake), block((*lake, "Lakers Expertise"), "Nets."),
        head(*hill), block(hill, "They climb."), caption(hill, "a young lakers child"),
        caption(hill, "A banner of no one"), block((*hill, "Hillers Expertise"), "Ropes."),
        head("Tools", "Gear", page=40), block(("Tools", "Gear"), "Hillers make it.", page=40),
        caption(("Tools", "Gear"), "Hillers at work", page=40))
    assert {r["name"]: r["fields"].get("asides") for r in result["records"]} == {
        "Peoples": ["A banner of no one"], "Lakers": ["a young lakers child"], "Hillers": None,
        "Gear": ["Hillers at work"]}  # a name from another chapter draws no caption there
    assert result["report"]["unclaimed"] == []


def test_a_paragraph_cut_by_a_column_or_a_picture_is_one_again():
    path = ("Weather", "Storms")
    said = lambda text, **kw: block(path, text, **kw)
    result = records(
        head(*path), said("The wind turns the weather-"),
        said("A made up picture.", kind="caption", style="caption"),
        said("cock and the water-", page=11), said("wheel, then a well-", page=11),
        said("known sail, and it", page=11), said("A made up saying.", style="quote", page=11),
        said("goes on. A weathercock and the weather.", page=12), said("Its words", page=12),
        table(path, "", [["Kind", "Force"], ["Gust", "Small"]], page=12), said("stay apart", page=12),
        head("Weather", "Calm", page=13), block(("Weather", "Calm"), "nothing before.", page=13),
        block(("Weather", "Calm"), "A gust (a small one)", page=13, style="flavour"),
        block(("Weather", "Calm"), "passes by.", page=13))
    storms = named(result, "Storms")
    assert storms["text"].split("\n")[:3] == [
        "The wind turns the weathercock and the water-wheel, then a well-known sail, and it goes on. "
        "A weathercock and the weather.", "Its words", "Kind | Force"]
    assert storms["text"].endswith("stay apart")
    assert named(result, "Calm")["text"] == "nothing before.\nA gust (a small one) passes by."
    # a page of tables, with its footnote, lies between the two halves of a sentence
    sizes = [["Kind", "Force"], ["Gust", "Small"]]
    cut = records(head(*path), said("The wind is stronger than a"), table(path, "Winds", sizes, page=11),
                  said("*Made up footnote.", style="sidebar", page=11), said("gust.", page=12))
    assert named(cut, "Storms")["text"].startswith("The wind is stronger than a gust.")
    assert len(storms["blocks"]) == 11 and [m["page"] for m in storms["marks"]] == [10, 11, 12]
    assert result["report"]["unclaimed"] == []


def test_a_quote_or_caption_beside_a_record_is_an_aside_not_its_words():
    result = records(
        *talent("Tinker", "Tinker Talents", "Trim Wick"),
        block(("Tinker", "Tinker Talents", "Trim Wick"), "A made up saying.", style="quote"),
        head("Weather", "Storms", page=20),
        block(("Weather", "Storms"), "Made up paragraph.", page=20),
        block(("Weather", "Storms"), "A made up picture.", page=20, kind="caption", style="caption"))
    assert [(r["name"], r["fields"].get("asides")) for r in result["records"]] == [
        ("Trim Wick", ["A made up saying."]), ("Storms", ["A made up picture."])]
    assert not any("made up saying" in r["text"] or "made up picture" in r["text"] for r in result["records"])
    assert result["report"]["unclaimed"] == []
