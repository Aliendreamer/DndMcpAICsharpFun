# companion-toolset Specification

## Purpose
The companion tools the chat and MCP offer a signed-in user, and the guarantees that keep them the same for the model
while the code behind them changes.

## Requirements

### Requirement: The tools the model sees change only on purpose

The names, descriptions, parameters and order of the companion tools SHALL be recorded, and a test SHALL fail when any of
them differs from the record. The record SHALL be updated only together with a chat-quality eval.

#### Scenario: A description changed by accident

- **WHEN** one word of a tool's description changes
- **THEN** the test fails and names the tool

#### Scenario: The code is reorganised

- **WHEN** the code behind the tools is moved without touching what they say
- **THEN** the record is unchanged and no eval is needed

### Requirement: No tool lets the model choose the user

A companion tool SHALL act for the signed-in caller only. Its parameters SHALL NOT include a user, and SHALL NOT include
the edition the chat has already chosen.

#### Scenario: Parameters of every tool

- **WHEN** the parameters of the 14 tools are listed
- **THEN** none is a user id or the chat's edition

### Requirement: Each tool can be tested on its own

Every companion tool SHALL be usable in a test without creating the others or the services only they need.

#### Scenario: Testing crafting

- **WHEN** the crafting tool is tested
- **THEN** no hero, campaign, encounter or lore service has to be set up

### Requirement: Crafting answers exactly or says what is wrong

The crafting tool SHALL accept either a market value or a rarity, use the rules of the chosen edition and name its source.
Any other input SHALL give an error that says what to supply.

#### Scenario: A nonmagical item in 2024

- **WHEN** a market value is given in a 2024 chat
- **THEN** the answer holds the material cost, days and crafters by the 2024 rules and cites the 2024 Player's Handbook

#### Scenario: Both or neither

- **WHEN** both a market value and a rarity are given, or neither
- **THEN** the answer is an error asking for exactly one

#### Scenario: Unknown rarity

- **WHEN** the rarity is not one the rules know
- **THEN** the answer is an error listing the accepted ones

### Requirement: An invented hero or campaign id reveals nothing

When the model passes the id of a hero or campaign the caller may not use, the level-up and setting lore tools SHALL
read nothing of it, and SHALL answer from the class and level or the books alone, or say what is missing.

#### Scenario: Unknown hero with class and level

- **WHEN** level-up planning gets a hero id that is not the caller's, with a class and level
- **THEN** the plan uses only the class and level and says so

#### Scenario: Unknown hero without them

- **WHEN** it gets only such a hero id
- **THEN** the answer asks for the class and level
