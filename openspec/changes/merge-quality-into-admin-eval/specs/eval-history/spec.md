## MODIFIED Requirements

### Requirement: Quality page shows the history

The app SHALL show the chat-quality history only to admins, on Admin ▸ Eval (`/admin/eval`) below the run controls:
the latest pass rate per set, a line chart of pass rate over time per set with a 90% goal line, and a table of runs
newest first, paged 20 per page. Selecting a run SHALL show its failed questions with their outcome labels. The page
SHALL fit one screen. `/quality` SHALL redirect admins to `/admin/eval`, and the sidebar SHALL have no Quality link.

#### Scenario: A player views the history

- **WHEN** a signed-in user without the admin role opens `/quality` or `/admin/eval`
- **THEN** the not-allowed page is shown and no eval data is shown

#### Scenario: An admin sees history and controls together

- **WHEN** an admin opens `/admin/eval`
- **THEN** the run controls, the chart and the run table are on the same page

#### Scenario: Failed questions of a run

- **WHEN** the admin selects a run with 6 failed questions
- **THEN** the six question ids are listed with their category and outcome labels
