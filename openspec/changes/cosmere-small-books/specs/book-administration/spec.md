# book-administration

## ADDED Requirements

### Requirement: A Cosmere book has a world

An admin who adds a Cosmere book SHALL say whether it is about Stormlight, Mistborn or more than one world. The app SHALL NOT take the world from the
title. A D&D book has no world.

#### Scenario: Adding a book without a world

- **WHEN** an admin adds a Cosmere book and names no world, or one the app does not know
- **THEN** the book is refused and the message names the worlds

#### Scenario: A book about more than one world

- **WHEN** a book is added for more than one world
- **THEN** its entries are found whichever world a question is about, and none of them claims one world

#### Scenario: The books already there

- **WHEN** the app starts with the four main books from before
- **THEN** each has the world it had until now
