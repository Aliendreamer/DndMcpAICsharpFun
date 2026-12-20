## MODIFIED Requirements

### Requirement: Eval results reach Langfuse
After an Admin ▸ Eval case is graded, the system SHALL send a `passed` score (1 or 0) and an `outcome` score to that
case's trace, attached to the item's root observation, and keep one Langfuse dataset per eval set with one item per
case id. Every eval turn that carries a session SHALL be recorded as part of a Langfuse experiment through trace
attributes: experiment id = the session, name = `<session> · <set> · <model>`, dataset id = the set's dataset (or its
name when it can't be found), item id = the case id. A Langfuse failure SHALL be logged and SHALL NOT fail or slow the
eval run beyond the call's timeout.

#### Scenario: Graded case
- **WHEN** case `ref.spell.fireball` passes in run 41
- **THEN** its trace has score `passed` = 1 on its root observation, and every span of the trace carries experiment
  id `eval-41` and item id `ref.spell.fireball`

#### Scenario: Console run
- **WHEN** the console tool runs case `ref.spell.fireball` with session `eval-console-20261220-120000`
- **THEN** the turn's spans carry experiment id `eval-console-20261220-120000` and item id `ref.spell.fireball`

#### Scenario: Ad-hoc turn
- **WHEN** `/admin/eval/turn` is called without a session
- **THEN** the trace carries no experiment attributes

#### Scenario: Langfuse down
- **WHEN** Langfuse does not answer during a run
- **THEN** the run finishes with its normal results and one warning is logged
