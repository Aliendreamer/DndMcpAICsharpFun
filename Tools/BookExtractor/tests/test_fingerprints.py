import os

import pytest

from fingerprint import check_books, diff, load_data


def test_diff_names_changed_ids():
    added, removed, changed = diff({"a": "1", "b": "2"}, {"a": "1", "b": "3", "c": "4"})
    assert (added, removed, changed) == (["c"], [], ["b"])


@pytest.mark.skipif(not os.environ.get("BOOKEXTRACTOR_OCR_CACHE"), reason="set BOOKEXTRACTOR_OCR_CACHE to run the 2014 fingerprint gate")
def test_2014_books_unchanged():
    slugs = sorted(load_data())
    results, _ = check_books(os.environ["BOOKEXTRACTOR_OCR_CACHE"], slugs)
    moved = {s: {"added": a[:20], "removed": r[:20], "changed": c[:20]} for s, (a, r, c) in results.items() if a or r or c}
    assert not moved, f"2014 output moved: {moved}"
