import json
from pathlib import Path

from bookextractor.boundary import BLine, approvable, cut
from bookextractor.boundary_align import drop_runs, remove, section_lines
from bookextractor.boundary_score import entries_text, f1

ROWS = json.loads((Path(__file__).parent / "data" / "boundary_regression.json").read_text())


def run(row):
    L = [BLine(l["text"], l["page"], l["col"], l["h"], tuple(l["box"]), l.get("shade", 0.0)) for l in row["lines"]]
    idx = section_lines(L, [row["heading_line"]] + row["entries"])
    S = [L[i] for i in idx]
    c = cut(S, row["name"], first_page=min(l.page for l in L)) if S else cut([], row["name"], 1)
    after = remove(row["entries"], drop_runs([l.text for l in S], c.drop)) if c.drop else row["entries"]
    after = after if after is not None else row["entries"]
    return c, after


RESULTS = [(r, *run(r)) for r in ROWS]


def test_match_entries_keep_f1():
    bad = [(r["id"], round(f1(entries_text(a), entries_text(r["entries"])), 3))
           for r, c, a in RESULTS if r["verdict"] == "MATCH"
           and f1(entries_text(a), entries_text(r["entries"])) < 0.95]
    assert not bad, bad


def test_approvable_fixed_never_worse():
    bad = []
    for r, c, a in RESULTS:
        if r["verdict"] != "FIXED" or not approvable(r["entries"], a, c, r["name"], r["checks"]):
            continue
        b, n = f1(entries_text(r["entries"]), r["corrected"]), f1(entries_text(a), r["corrected"])
        if n < b - 0.005:
            bad.append((r["id"], round(b, 3), round(n, 3)))
    assert not bad, bad


def test_cut_brings_fixed_rows_closer():
    """The two tests above also pass when nothing is cut; on the rows a reviewer corrected, the cut must bring the
    text closer to the correction."""
    fixed = [(r, a) for r, c, a in RESULTS if r["verdict"] == "FIXED"]
    before = sum(f1(entries_text(r["entries"]), r["corrected"]) for r, a in fixed)
    after = sum(f1(entries_text(a), r["corrected"]) for r, a in fixed)
    assert after > before, (before / len(fixed), after / len(fixed))
