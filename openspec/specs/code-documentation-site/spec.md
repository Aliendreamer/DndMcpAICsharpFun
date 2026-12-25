# code-documentation-site Specification

## Purpose
One script turns the comments in the code into Markdown pages under docs/api, so the documentation in git can be made again at any time.

## Requirements

### Requirement: One script writes the documentation

The repository SHALL have one script that writes the documentation of the code to `docs/api` as Markdown, with a DocFX version pinned in the repository. It
SHALL need no settings file, book file or running service. Two runs on the same code SHALL give the same files.

#### Scenario: A comment changed

- **WHEN** a developer changes a comment and runs the script
- **THEN** only the pages that show this comment change

#### Scenario: A type is gone

- **WHEN** a type was removed and the script runs
- **THEN** its page is gone too

### Requirement: The documentation holds what a reader needs

The pages SHALL be generated from the main project's public types and their comments, with an index of the namespaces. They SHALL leave out database migrations
and the members Razor generates. A reference inside a sentence SHALL be readable where the page is shown in a repository browser.

#### Scenario: Noise

- **WHEN** a reader browses the pages
- **THEN** there is no migration, no `BuildRenderTree` and no `_Imports` page

### Requirement: A broken comment stops the script

The script SHALL fail on any DocFX warning, such as a reference to a type that does not exist, and SHALL then leave the pages as they were.

#### Scenario: A renamed type

- **WHEN** a comment still refers to a type by its old name and the script runs
- **THEN** it fails, and `docs/api` is unchanged

### Requirement: The documentation does not touch the app

The script SHALL NOT be part of the app's build, tests or container image, and no page SHALL be published with the app or hold a path of the machine it was made on.

#### Scenario: Building the app

- **WHEN** the app is published or built into an image
- **THEN** no file of the documentation is in the result
