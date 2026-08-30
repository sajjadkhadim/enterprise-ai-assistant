# Architecture Overview

## Purpose

Enterprise AI Assistant is designed as a production-oriented AI-enabled
enterprise application.

The system separates enterprise business capabilities from AI-specific
processing.

## High-Level Architecture

```text
Angular
   |
   v
ASP.NET Core API
   |
   +-- Authentication
   +-- Authorization
   +-- Users
   +-- Conversations
   +-- Documents
   +-- Audit
   |
   v
FastAPI AI Service
   |
   +-- LLM
   +-- Prompt Management
   +-- Embeddings
   +-- RAG
   +-- Guardrails