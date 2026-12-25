# Project Overview

**DndMcpAICsharpFun** is a single .NET 11 host (port 5101) serving the ingestion/RAG API, the MCP server (`/mcp`) and the Blazor Server UI. The root CLAUDE.md is authoritative for architecture.

## Goal

A D&D companion agent that plans, recommends, designs and answers questions about the rules themselves; retrieval, extraction and rule procedures are means to it. Scope is full level-by-level progression (decided 2026-05-03), not flat search or level-1 builds. The model ranks and recommends; data quality limits what it can do.

Test a design against: multiclass feats for a cleric/fighter after level 10; three amphibian monsters for a level-5 party; Eberron gods by influence, good and neutral only; a swashbuckler rogue plan level by level; which book introduced the artificer. So entities need per-level features, subclass progression, ASI/feat slots, setting tags, monster types and keywords, and where each was first published.

## Rules

1. A class with a `private static partial class Log` and `[LoggerMessage]` methods must be `public sealed partial class`.
2. Never create launchSettings.json (`mem:code/conventions`).
3. Dev URL: http://localhost:5101 (also http://dnd.pcc.localhost).

## Other memories

Owner habits `mem:workflow/working_with_the_owner`, open decisions `mem:workflow/open_threads`, gotchas `mem:operations/gotchas`, data repair `mem:extraction/canonical_repair`, chat quality `mem:eval/chat_quality`.
