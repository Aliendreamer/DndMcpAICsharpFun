# Project Overview

**DndMcpAICsharpFun** is a single .NET 11 host (port 5101) serving the ingestion/RAG API, the MCP server (`/mcp`) and the Blazor Server UI. The root CLAUDE.md is authoritative for architecture.

## Rules
1. A class with a `private static partial class Log` and `[LoggerMessage]` methods must be `public sealed partial class`.
2. Never create launchSettings.json; configure via appsettings plus the ASPNETCORE_ENVIRONMENT Docker build arg.
3. Dev URL: http://localhost:5101 (also http://dnd.pcc.localhost).
