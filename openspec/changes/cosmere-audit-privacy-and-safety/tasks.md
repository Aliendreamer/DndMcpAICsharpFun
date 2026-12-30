# Tasks

## 1. Book words in logs

- [x] 1.1 Log only slug and error type in `CosmereReview.razor` (load, page, save, remove); verify with a component test, seen failing first
- [x] 1.2 Reader: a Cosmere job error is type, file and line; verify with a Python test, seen failing first

## 2. Adventure pages

- [x] 2.1 Refuse an unknown Chasmfiend title at registration; verify with a service test, seen failing first
- [x] 2.2 Change the help page's part for adding a book if it names titles; verify by reading it

## 3. Catalog

- [x] 3.1 Cache an empty book only for a broken file; verify with a catalog test whose store fails once, seen failing first

## 4. Purge list and API examples

- [x] 4.1 Add the three Cosmere types to `GlobalEntityTypes`; verify with `Purge_covers_every_entity_with_UserId` (needs Docker: the owner runs it)
- [x] 4.2 Correct the Cosmere reading's sentence in `.http` and Insomnia; verify by reading both
