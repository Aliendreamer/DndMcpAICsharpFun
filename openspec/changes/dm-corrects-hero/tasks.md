# Tasks

## 1. Database and rules

- [ ] 1.1 `SheetChanges.Between`: one line per changed value. Test: one table over every kind of value (number, text, list, class, item, feature, spell).
- [ ] 1.2 Migration: `Kind`, `Secret` and `HeroId` on the history, the row-level rules, `app_correct_hero`. Tests: every role; own hero; open session; running fight;
      archived; stale version; dead hero; an automatic entry can't be changed or deleted; who reads a secret
      entry (player, owner of the hero, Viewer, reader of a public campaign, Co-DM, admin).
- [ ] 1.3 `HeroRepository.CorrectAsync`. Tests: version, hit points and entry together or not at all; nothing changed; a secret item and what it alone
      changes are only in the secret entry; announced to the party and the history.

## 2. Pages

- [ ] 2.1 Hero page model: "Correct hero", blocked by a session or fight, "End session", refusals keep what was typed. Tests on the model.
- [ ] 2.2 Hero page: the button, hit points and reason in the save question.
- [ ] 2.3 History tab and session journal: automatic entries, without buttons, with the name for members. Test: who sees the name.

## 3. Finish

- [ ] 3.1 CLAUDE.md, the help page (hero, history).
- [ ] 3.2 One review, affected tests, live, one look, archive.