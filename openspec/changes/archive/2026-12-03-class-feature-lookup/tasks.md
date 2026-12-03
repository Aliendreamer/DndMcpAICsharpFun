## 1. Feature sections

- [x] 1.1 `FeatureSections.Heads/Section` with tests on phb14 and phb24 Monk/Paladin excerpts and a subclass mention
- [x] 1.2 `NamedEntityLookup` uses it for the heading bonus; `FindMatchesAsync` returns the heading; tests (Monk outranks Open Hand)

## 2. Lookup and backstop

- [x] 2.1 `get_entity` `section` parameter; tests
- [x] 2.2 Backstop adds the section for heading matches; tests

## 3. Search

- [x] 3.1 `search_entities` puts the heading entry first with its section; `type` joins the guessed-filter fallback; tests

## 4. Live check

- [x] 4.1 Rebuild, the four reference cases with `--manual`, then reference and cross-check full runs; record
