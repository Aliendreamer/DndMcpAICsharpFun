"""The records step on made-up readings (no book text anywhere)."""
import json

from bookextractor.cosmere.records.build import build_records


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
    (rule,) = result["records"]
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
    result = records(head("Part", "Twin", page=10), head("Part", "Other", page=10), head("Part", "Twin!", page=11))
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
