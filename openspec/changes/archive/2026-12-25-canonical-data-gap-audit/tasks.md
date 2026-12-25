## 1. Corpus, matching, comparison

- [x] 1.1 Console project; load `books/canonical` without declined entities, with review removals and file-list values. Match by type, name, edition (and race,
  book tag); list unmatched and ambiguous. Tests.
- [x] 1.2 Field classifier: agree / added / disagree / held elsewhere / removed by review. Tests with one of each.

## 2. Readers and report, one source at a time

- [x] 2.1 Report writer and Foundry reader; arguments for folders, types and fields; licence per source; samples; read-only test. First report.
- [x] 2.2 Aurora reader (names and scalar facts only). Report again.
- [x] 2.3 Reader for both MPMB sources, from the syntax tree, nothing executed. Report again.

## 3. Deliver

- [x] 3.1 Commit the report under `docs/audits/`. Spot-check known facts: Wand of Fireballs weight and price, Bag of Holding weight.
- [x] 3.2 Commit and archive. Filling any gap is a separate later change per the owner's picks.


Result: of 25 rows picked at random from the report, 10 were real gaps. The owner accepted that; no more work on the tool.
