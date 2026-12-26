# D&D AI Companion — Self-Hosted AI Platform with .NET, RAG and MCP

D&D AI Companion is a full-stack, self-hosted application designed to combine traditional software engineering with modern artificial intelligence. It supports the 2014 and 2024 Dungeons & Dragons rulesets, providing campaign management, character progression, encounter simulation, real-time combat, AI-assisted session preparation and rules consultation with source citations.

**Architecture and technology decisions**

The application is built using C#, .NET 11, ASP.NET Core and Blazor Server. A modular monolithic architecture brings the user interface, API and Model Context Protocol (MCP) server into a single application, reducing deployment complexity while maintaining separation of responsibilities.

Real-time collaboration is implemented through SignalR, while Akka.NET provides actor-based combat management. Each combat encounter has independent state management and sequential command processing, backed by PostgreSQL persistence to support recovery following application restarts.

**Artificial intelligence and knowledge retrieval**

The AI architecture uses Retrieval-Augmented Generation (RAG), with Ollama providing local inference through a customized Ministral 3 8B text model and mxbai-embed-large generating embeddings. This approach reduces external API dependencies, improves privacy and enables operation on consumer-grade hardware.

Qdrant provides hybrid search combining dense vector embeddings and BM25 sparse retrieval, complemented by quantization and cross-encoder reranking using ONNX Runtime. A dedicated Python microservice, built with FastAPI, PyMuPDF and RapidOCR, performs deterministic document extraction rather than relying on potentially unreliable LLM-generated structured data.

The MCP C# SDK exposes application capabilities to external AI agents. The internal AI assistant consumes the same MCP tools, avoiding duplicate implementations and maintaining consistent behavior.

**Security and infrastructure**

PostgreSQL and Entity Framework Core provide relational persistence, with database-level Row-Level Security enforcing user authorization. Keycloak handles identity management through OpenID Connect. SeaweedFS provides S3-compatible object storage, while ComfyUI enables optional local image generation.

The infrastructure is containerized using Docker Compose, with Traefik providing reverse proxy capabilities.

**Observability and software quality**

OpenTelemetry, Prometheus, Grafana, Tempo and Serilog provide application monitoring, distributed tracing and structured logging. Langfuse enables detailed AI observability, including model execution, retrieval performance, tool calls and evaluation results.

Automated testing incorporates xUnit, Testcontainers, bUnit, Playwright and axe accessibility testing. OpenSpec supports specification-driven development, complemented by documented architectural decisions.

The project demonstrates how local AI models, deterministic business logic, secure data access and modern .NET technologies can be integrated into a maintainable application without requiring a cloud-based AI provider. Its architecture prioritizes privacy, reliability, operational simplicity and extensibility over premature distributed-system complexity.

**Source code:** <https://github.com/Aliendreamer/DndMcpAICsharpFun>
