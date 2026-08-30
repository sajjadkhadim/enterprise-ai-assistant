# ADR-002: Domain-First Design

## Status

Accepted

## Context

The Enterprise AI Assistant contains multiple business capabilities
including users, conversations, messages, documents, AI usage and auditing.

## Decision

The domain model will be designed independently of the database and
persistence technology.

The Domain project must not depend on:

- Entity Framework Core
- PostgreSQL
- FastAPI
- HTTP clients
- AI providers

## Rationale

This keeps business rules independent from infrastructure concerns and
allows infrastructure technologies to change without changing the core
business model.

## Consequences

Persistence mapping will be implemented in the Infrastructure layer.

AI provider integration will be implemented outside the Domain layer.

The Domain layer remains independently testable.