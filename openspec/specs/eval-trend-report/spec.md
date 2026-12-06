# eval-trend-report Specification

## Purpose
Lets the owner see how chat quality moves across eval runs: every full-chain run is recorded into a report store and
rendered as an HTML page with per-case history, without changing how cases are scored.

## Requirements

### Requirement: Every full-chain run MUST be recorded into the trend report

After a full-chain run saves its JSON report, the one-command eval SHALL record that run into the report store of its
question set and regenerate the HTML report, with no manual step. Recording MUST NOT change the run's scoring, its JSON
report, the baseline comparison, or its exit code; a recording failure MUST be reported but MUST NOT turn a passing run
into a failing one.

#### Scenario: A reference run appears in the report

- **WHEN** the owner runs the one-command eval for the reference set and it saves a report
- **THEN** the reference report store MUST contain that run and the HTML report MUST show it as the latest run

#### Scenario: Recording fails

- **WHEN** the report store cannot be written after a run that passed its baseline comparison
- **THEN** the eval MUST print the recording error and MUST still exit with the run's own exit code

### Requirement: Each case MUST carry the eval's own checks as report metrics

Each case of a recorded run SHALL appear in the report with: its outcome label as the eval assigned it; whether the
right tools were chosen; whether the tool data held the expected evidence; whether the answer held the expected facts;
the tools called; and the answer text when the JSON report saved it. Pass/fail in the report MUST equal pass/fail in the
JSON report. No metric may come from a language-model judge.

#### Scenario: Wrong answer with good tool data

- **WHEN** a case's outcome in the JSON report is `wrong-answer`
- **THEN** the report MUST show the case failed, tools chosen right, evidence present, and answer facts missing

#### Scenario: Old report without answer text

- **WHEN** a recorded JSON report has no per-run detail for a case
- **THEN** the case MUST still appear with its outcome and pass/fail, without answer text or called tools

### Requirement: Question sets MUST keep separate histories

Runs of the reference, cross-check and core sets SHALL be stored and reported separately, so a report never mixes
cases or pass rates of different sets.

#### Scenario: Cross-check run does not appear in the reference history

- **WHEN** a cross-check run is recorded
- **THEN** the reference report MUST be unchanged

### Requirement: The report MUST be rebuildable from the saved JSON reports

A single command SHALL rebuild a set's report store and HTML from every saved JSON report of that set, in run-date
order, ordering runs by the JSON report's own run time rather than the time of loading. Rebuilding twice MUST give the
same history (no duplicate runs). The report store and HTML MUST NOT be tracked in git; the JSON reports and baselines
stay tracked.

#### Scenario: Backfill of history

- **WHEN** the rebuild command is run for the reference set with 50 saved reports
- **THEN** the reference HTML report MUST show 50 runs, the oldest first in its history, each dated by its own run time

#### Scenario: Rebuild is repeatable

- **WHEN** the rebuild command is run twice in a row
- **THEN** the report MUST show each saved run exactly once
