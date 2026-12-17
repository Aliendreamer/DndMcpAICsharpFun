## 1. Actors

- [ ] 1.1 Add `Akka.Hosting`, `Akka.Persistence.Sql.Hosting` and the test kit; journal tables made by the owner login; prove
      the app starts and stops cleanly and one persistent actor test runs
- [ ] 1.2 Table actor and fight actor: started on use, idle stop, changes one at a time, events and snapshots
- [ ] 1.3 `FightService` with the role check and caller id in each message; database user per action; tests with every role
- [ ] 1.4 Background sync to the fight tables: batches, retries, finished before a fight ends
- [ ] 1.5 Restart: the fight returns from the journal, or from the tables when there is none; tests for both
- [ ] 1.6 `LiveWorker` tells the actors before the pages; test with a hero leaving during a fight

## 2. Data and masking

- [ ] 2.1 Migration: name for players, hidden, show everything
- [ ] 2.2 Masked view for players and viewers; a test per rule, and one that no secret is in the result
- [ ] 2.3 Player actions: initiative, hit and heal, end my turn; tests for strangers, viewers, other heroes and double clicks
- [ ] 2.4 End-of-fight log entry holds only what players may know

## 3. Pages

- [ ] 3.1 DM tracker runs on `FightService`, with typed text still protected
- [ ] 3.2 DM controls: name for players (also when adding), hidden, show players everything
- [ ] 3.3 Player and viewer fight panel, live, with half-typed amounts kept; desktop and phone

## 4. Finish

- [ ] 4.1 Full suite green, zero warnings, app rebuilt, CLAUDE.md and README updated and linted
- [ ] 4.2 Live check with DM, two players and a viewer in separate browsers; accounts removed afterwards
