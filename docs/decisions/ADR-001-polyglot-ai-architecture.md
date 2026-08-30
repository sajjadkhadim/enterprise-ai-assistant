# ADR-001: Polyglot AI Architecture

## Status

Accepted

## Context

The application requires both enterprise application capabilities and
AI-specific capabilities.

ASP.NET Core is well suited for enterprise APIs, authentication,
authorization, business logic, and integration.

Python provides a strong ecosystem for AI, LLM, embeddings, RAG, and
machine-learning workloads.

## Decision

Use ASP.NET Core as the enterprise application/API layer and Python/FastAPI
as an independent AI service.

## Architecture

```text
Angular
   |
   v
ASP.NET Core
   |
   v
FastAPI
   |
   v
LLM / AI Infrastructure
```

