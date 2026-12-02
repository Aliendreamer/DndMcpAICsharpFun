"""Fingerprint gate: a hash per entity of every 2014 book's extractor output (a dev tool plus one pytest gate).

    python tests/fingerprint.py capture --cache <ocr-cache-dir> [slug ...]
    python tests/fingerprint.py check   --cache <ocr-cache-dir> [slug ...]

`capture` records `{slug: {entity id: sha256(entity dict)}}` (plus `__left_out__`) in `tests/data/fingerprints.json.gz`;
`check` re-extracts and prints what was added, removed or changed. A refactor of the extractor must keep 2014 output
identical, so `check` must end with `0 changed`. Never re-capture to make a check pass.
"""
from __future__ import annotations

import argparse
import glob
import gzip
import hashlib
import json
import os
import sys
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

HERE = Path(__file__).resolve().parent
PKG_ROOT = HERE.parent  # Tools/BookExtractor
DATA = HERE / "data" / "fingerprints.json.gz"
LEFT_OUT = "__left_out__"
LISTED = 20

for _p in (str(PKG_ROOT), str(HERE)):
    if _p not in sys.path:
        sys.path.insert(0, _p)

from fullbook_compare import _repo_root, file_hash_of  # noqa: E402


def _file_hash(slug: str, repo) -> str:
    """The book's fileHash: from HEAD's canonical file, else the working-tree one (2024 books are not committed yet)."""
    import subprocess
    try:
        return file_hash_of(slug, repo)
    except subprocess.CalledProcessError:
        return json.loads((repo / "books" / "canonical" / f"{slug}.json").read_text(encoding="utf-8"))["book"]["fileHash"]


def _hash(value: object) -> str:
    return hashlib.sha256(json.dumps(value, sort_keys=True, ensure_ascii=False).encode("utf-8")).hexdigest()


def book_fingerprint(cache: str, file_hash: str, slug: str) -> dict[str, str]:
    """Extract one book from its cached OCR pages; hash every entity dict and the left-out text."""
    from bookextractor.assemble import ALL_TYPES, extract_book
    from bookextractor.model import load_ocr_page

    files = sorted(glob.glob(f"{cache}/{file_hash}/ocr/*.json"))
    pages = [load_ocr_page(f, int(os.path.basename(f)[:3])) for f in files]
    result = extract_book(pages, slug, set(ALL_TYPES))
    prints: dict[str, str] = {}
    for e in result.entities:
        if e["id"] in prints:
            raise ValueError(f"{slug}: two entities share the id {e['id']!r}")
        prints[e["id"]] = _hash(e)
    prints[LEFT_OUT] = _hash(result.left_out)
    return prints


def diff(old: dict[str, str], new: dict[str, str]) -> tuple[list[str], list[str], list[str]]:
    """Ids added, removed and changed from `old` to `new`."""
    added = sorted(set(new) - set(old))
    removed = sorted(set(old) - set(new))
    changed = sorted(i for i in set(old) & set(new) if old[i] != new[i])
    return added, removed, changed


def default_slugs(cache: str) -> list[str]:
    """Every slug in SOURCE_BY_SLUG (2014 and 2024) whose OCR is cached."""
    from bookextractor.assemble import SOURCE_BY_SLUG

    repo = _repo_root()
    slugs = []
    for slug in SOURCE_BY_SLUG:
        fh = _file_hash(slug, repo)  # a lookup error surfaces
        if glob.glob(f"{cache}/{fh}/ocr/*.json"):
            slugs.append(slug)
        else:
            print(f"skipping {slug}: no OCR cache under {cache}/{fh}")
    return slugs


def _run(args: tuple[str, str, str]) -> tuple[str, dict[str, str]]:
    cache, file_hash, slug = args
    return slug, book_fingerprint(cache, file_hash, slug)


def fingerprint_books(cache: str, slugs: list[str]) -> dict[str, dict[str, str]]:
    repo = _repo_root()
    jobs = [(cache, _file_hash(s, repo), s) for s in slugs]
    with ProcessPoolExecutor(max_workers=4) as pool:
        return dict(pool.map(_run, jobs))


def _book_field_keys(args: tuple[str, str, str]) -> dict[str, set[str]]:
    """Per entity type, the field keys present in every parsed entity of the book (before the builder sees them)."""
    cache, file_hash, slug = args
    from bookextractor import assemble
    from bookextractor.model import load_ocr_page

    seen: dict[str, set[str] | None] = {}

    def record(layout, body, ctx):
        out = []
        for blk in layout.find(body, ctx):
            for b in layout.read(blk, ctx):
                p = b.build(ctx.system)
                keys = set(p.fields)
                seen[p.type] = keys if seen.get(p.type) is None else seen[p.type] & keys
                out.append(p)
        return out

    assemble.parse_with = record
    files = sorted(glob.glob(f"{cache}/{file_hash}/ocr/*.json"))
    pages = [load_ocr_page(f, int(os.path.basename(f)[:3])) for f in files]
    assemble.extract_book(pages, slug, set(assemble.ALL_TYPES))
    return {str(t): keys for t, keys in seen.items() if keys is not None}


def field_stats(cache: str, slugs: list[str]) -> dict[str, set[str]]:
    """Per entity type, the field keys present in every entity of that type across the books."""
    from bookextractor.assemble import ALL_TYPES

    repo = _repo_root()
    jobs = [(cache, _file_hash(s, repo), s) for s in slugs]
    with ProcessPoolExecutor(max_workers=4) as pool:
        per_book = list(pool.map(_book_field_keys, jobs))
    stats: dict[str, set[str]] = {str(t): set() for t in ALL_TYPES}
    started: set[str] = set()
    for book in per_book:
        for t, keys in book.items():
            stats[t] = set(keys) if t not in started else stats[t] & keys
            started.add(t)
    return stats


def load_data() -> dict[str, dict[str, str]]:
    with gzip.open(DATA, "rt", encoding="utf-8") as f:
        return json.load(f)


def check_books(cache: str, slugs: list[str]) -> tuple[dict[str, tuple[list[str], list[str], list[str]]], dict[str, int]]:
    old = load_data()
    new = fingerprint_books(cache, slugs)
    return {s: diff(old[s], new[s]) for s in slugs}, {s: len(new[s]) - 1 for s in slugs}


def main(argv: list[str] | None = None) -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("mode", choices=["capture", "check", "field-stats"])
    ap.add_argument("--cache", required=True)
    ap.add_argument("slugs", nargs="*")
    args = ap.parse_args(argv)

    if args.mode == "field-stats":
        stats = field_stats(args.cache, args.slugs or sorted(load_data()))
        for t, keys in stats.items():
            print(f"{t}: {sorted(keys)}")
        return 0

    if args.mode == "capture":
        slugs = args.slugs or default_slugs(args.cache)
        data = load_data() if DATA.exists() and args.slugs else {}
        data.update(fingerprint_books(args.cache, slugs))
        DATA.parent.mkdir(parents=True, exist_ok=True)
        with gzip.open(DATA, "wt", encoding="utf-8") as f:
            json.dump(data, f, sort_keys=True)
        for s in slugs:
            print(f"{s}: {len(data[s]) - 1} entities captured")
        print(f"captured {len(slugs)} books")
        return 0

    slugs = args.slugs or sorted(load_data())
    results, counts = check_books(args.cache, slugs)
    total_changed = 0
    dirty = False
    for s in slugs:
        added, removed, changed = results[s]
        print(f"{s}: {counts[s]} entities, {len(added)} added, {len(removed)} removed, {len(changed)} changed")
        for label, ids in (("added", added), ("removed", removed), ("changed", changed)):
            if ids:
                print(f"  {label}: {ids[:LISTED]}")
        total_changed += len(changed)
        dirty = dirty or bool(added or removed or changed)
    if dirty:
        print(f"{total_changed} changed (with additions/removals above)")
        return 1
    print("0 changed")
    return 0


if __name__ == "__main__":
    sys.exit(main())
