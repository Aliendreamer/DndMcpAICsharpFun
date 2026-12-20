# langfuse-traces Specification

## Purpose
Each chat question and eval turn becomes one Langfuse trace that admins can open from the app, and in-app eval runs send per-case scores, a dataset per set and a dataset run per run.

## Requirements

### Requirement: One trace per question
Each chat question and each eval turn SHALL produce one trace, and every model call, tool call, embedding and app-made
lookup of that question SHALL be a span inside it. The trace SHALL be named after the question when sensitive data is
on, and `chat turn` / `eval turn` otherwise. Background work a question starts (conversation notes) SHALL NOT join that
question's trace.

#### Scenario: Blazor chat question
- **WHEN** a player asks "Can a wizard cast Fireball as a bonus action?" in the chat
- **THEN** one trace holds the model calls and tool calls of that answer, and its name is the question

#### Scenario: Sensitive data off
- **WHEN** `OpenTelemetry:AiSensitiveData` is off
- **THEN** the trace is named `chat turn` and no span holds the question text

#### Scenario: Eval turn
- **WHEN** an eval case is run (console tool or Admin ▸ Eval)
- **THEN** that case's turn is one trace named after its prompt

### Requirement: Traces carry Langfuse grouping on every span
Every span of a question's trace SHALL carry `langfuse.session.id`, `langfuse.user.id` and `langfuse.trace.tags`. The
user id SHALL be the internal user id, never an email or name. Every span of the turn SHALL also carry the trace name.
The MCP server-side spans of a question share its trace id but SHALL NOT carry the grouping attributes.

#### Scenario: Chat grouping
- **WHEN** user 7 asks two questions in the chat on 2026-12-21 (UTC)
- **THEN** both traces have session `chat-7-2026-12-21`, user `7` and tag `chat` on every span

#### Scenario: Eval grouping
- **WHEN** Admin ▸ Eval run 41 runs case `ref.spell.fireball` of the reference set
- **THEN** its trace has session `eval-41` and tags `case:ref.spell.fireball` and `set:reference` on every span

### Requirement: App-made lookups are spans
A lookup the app adds on its own (the named-entity backstop and other app-made tool calls) SHALL be recorded as a span
named after the tool, with its arguments and result when sensitive data is on.

#### Scenario: Backstop adds an entry
- **WHEN** the backstop adds `get_entity` for an entry the model did not ask for
- **THEN** the trace has a `get_entity` span for it

### Requirement: Trace links for admins
An eval case result and an assistant chat answer SHALL store their trace id. Admin ▸ Eval SHALL link each case result
that has one to `{PublicUrl}/project/{ProjectId}/traces/{traceId}`, and the chat SHALL show admins a "trace" link under
an answer that has one. Non-admins SHALL never see trace links.

#### Scenario: Failed eval question
- **WHEN** an admin opens a failed case on Admin ▸ Eval
- **THEN** an "Open trace" link opens that case's trace in Langfuse

#### Scenario: Player
- **WHEN** a player without `dnd-admin` reads an answer
- **THEN** no trace link is shown

#### Scenario: Langfuse not configured
- **WHEN** `Langfuse:PublicUrl` is empty or the stored id is null
- **THEN** no link is shown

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

### Requirement: Old traces are deleted
A daily job SHALL delete Langfuse traces of the configured project that are older than `Langfuse:RetentionDays`
(default 30). It SHALL do nothing when Langfuse API keys are not configured. `Langfuse:Enabled=false` SHALL switch off all Langfuse
API use (a no-op client and no worker).

#### Scenario: Daily cleanup
- **WHEN** the job runs and traces from 31 days ago exist
- **THEN** they are deleted and newer traces stay

### Requirement: Dataset items carry authored eval data
Dataset items SHALL carry the authored eval prompts and expected facts regardless of the sensitive-data switch, because
they are test data, not user data.

#### Scenario: Sensitive data is off
- **WHEN** an eval case is sent to a Langfuse dataset with the sensitive-data switch off
- **THEN** its item still holds the prompt and expected facts
