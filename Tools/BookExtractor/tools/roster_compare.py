"""Compare canonical extraction files against the 5etools 2024 roster by name, per type.

Usage: python3 -I roster_compare.py <5etools dir> <SOURCE> <file.json> [<file2.json>]
Set ROSTER_ALL=1 to list every missing name instead of the first 15.
Prints, per type: roster size, found / missing per file, and names only one file found.
"""
import glob, json, os, re, sys

ALL = bool(os.environ.get('ROSTER_ALL'))

def norm(s):
    return re.sub(r"[^a-z0-9]+", " ", s.lower().replace("’", "'")).strip()

def roster(root, src):
    r = {}
    def add(t, items):
        r.setdefault(t, set()).update(norm(x["name"]) for x in items if x.get("source") == src)
    add("Spell", json.load(open(f"{root}/spells/spells-{src.lower()}.json"))["spell"]) if glob.glob(f"{root}/spells/spells-{src.lower()}.json") else None
    for f in glob.glob(f"{root}/bestiary/bestiary-{src.lower()}.json"):
        add("Monster", json.load(open(f))["monster"])
    add("Feat", json.load(open(f"{root}/feats.json"))["feat"])
    add("Background", json.load(open(f"{root}/backgrounds.json"))["background"])
    items = json.load(open(f"{root}/items.json"))["item"]
    add("MagicItem", [i for i in items if i.get("rarity") not in (None, "none")])
    for f in glob.glob(f"{root}/class/class-*.json"):
        d = json.load(open(f))
        add("Class", d.get("class", []))
        add("Subclass", d.get("subclass", []))
    add("BastionFacility", [x for x in json.load(open(f"{root}/bastions.json"))["facility"] if x.get("facilityType") == "special"])
    sp = json.load(open(f"{root}/races.json"))
    add("Race", sp.get("race", []))
    return {t: s for t, s in r.items() if s}

def extracted(path):
    d = json.load(open(path))
    ents = d.get("entities", d) if isinstance(d, dict) else d
    by = {}
    for e in ents:
        if e.get("disposition") in ("Declined",):
            continue
        by.setdefault(e.get("type"), set()).add(norm(e.get("name", "")))
    return by

def main():
    root, src, files = sys.argv[1], sys.argv[2], sys.argv[3:]
    ro = roster(root, src)
    ex = {f: extracted(f) for f in files}
    alias = {"MagicItem": ("MagicItem", "Weapon", "Armor", "Item")}
    for t, names in sorted(ro.items()):
        print(f"\n## {t}: roster {len(names)}")
        found = {}
        for f, by in ex.items():
            got = set().union(*(by.get(a, set()) for a in alias.get(t, (t,))))
            found[f] = names & got
            miss = sorted(names - got)
            print(f"  {f.split('/')[-1]}: found {len(found[f])}, missing {len(miss)}: {', '.join(miss if ALL else miss[:15])}{' …' if len(miss) > 15 and not ALL else ''}")
        if len(files) == 2:
            a, b = files
            only_a, only_b = sorted(found[a] - found[b]), sorted(found[b] - found[a])
            print(f"  only {a.split('/')[-1]}: {len(only_a)} {', '.join(only_a[:10])}")
            print(f"  only {b.split('/')[-1]}: {len(only_b)} {', '.join(only_b[:10])}")
    for f, by in ex.items():
        print(f"\n{f.split('/')[-1]} types: " + ", ".join(f"{t}={len(s)}" for t, s in sorted(by.items(), key=lambda x: str(x[0]))))

if __name__ == "__main__":
    main()
