# Enterprise AI Assistant

Enterprise-grade AI assistant built using a polyglot microservice architecture.

## Architecture

- Angular — Frontend
- ASP.NET Core — Enterprise API
- Python / FastAPI — AI Service
- PostgreSQL — Primary Database
- Vector Store — Semantic Search / RAG
- Docker — Containerization
- OpenTelemetry — Observability

## Project Structure

```text
enterprise-ai-assistant/
├── backend/
│   └── dotnet/
├── ai-service/
│   └── fastapi/
├── frontend/
│   └── angular/
├── infrastructure/
├── docs/
├── .editorconfig
├── .gitignore
└── README.md
```

## Backend Architecture

### The ASP.NET Core backend follows Clean Architecture:

```text
API
 ↓
Application
 ↓
Domain
 ↑
Infrastructure
```

## Setup .Net Projects
Create Root Directory
```powershell
mkdir enterprise-ai-assistant
cd enterprise-ai-assistant
```
Initialize Git
```powershell
git init
```
Create Sub-Directories
```powershell
mkdir backend
mkdir ai-service
mkdir frontend
mkdir infrastructure
mkdir docs

mkdir backend\dotnet
mkdir ai-service\fastapi
mkdir frontend\angular
mkdir infrastructure\docker
mkdir infrastructure\database
mkdir docs\architecture
mkdir docs\api
mkdir docs\decisions
```
To Check Folder Tree Structure
```powershell
tree /F /A
```

### To Check .Net Version & SDK
```powershell
dotnet --version
dotnet --list-sdks
```
### Switch to beckend Directory
```powershell
cd backend\dotnet
```
### Create the Solution "EnterpriseAI"
```powershell
dotnet new sln -n EnterpriseAI
```
### Create Clean Architecture Layers
```powershell
mkdir src
mkdir tests
```
### Create Class Libraries (Domain, Application and Infrastructure) Projects
```powershell
dotnet new classlib -n EnterpriseAI.Domain -o src\EnterpriseAI.Domain
dotnet new classlib -n EnterpriseAI.Application -o src\EnterpriseAI.Application
dotnet new classlib -n EnterpriseAI.Infrastructure -o src\EnterpriseAI.Infrastructure
```
### Create WebApi Project
```powershell
dotnet new webapi -n EnterpriseAI.Api -o src\EnterpriseAI.Api
```
### Create Tests (UnitTest, IntegrationTest) Projects
```powershell
dotnet new xunit -n EnterpriseAI.UnitTests -o tests\EnterpriseAI.UnitTests
dotnet new xunit -n EnterpriseAI.IntegrationTests -o tests\EnterpriseAI.IntegrationTests
```
### Add all Projects to Solution
```powershell
dotnet sln add src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj
dotnet sln add src\EnterpriseAI.Application\EnterpriseAI.Application.csproj
dotnet sln add src\EnterpriseAI.Infrastructure\EnterpriseAI.Infrastructure.csproj
dotnet sln add src\EnterpriseAI.Api\EnterpriseAI.Api.csproj
dotnet sln add tests\EnterpriseAI.UnitTests\EnterpriseAI.UnitTests.csproj
dotnet sln add tests\EnterpriseAI.IntegrationTests\EnterpriseAI.IntegrationTests.csproj
```
### Add Project References

### Application -> Domain
```powershell
dotnet add src\EnterpriseAI.Application\EnterpriseAI.Application.csproj reference src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj
```
### Infrastructure -> Application & Domain
```powershell
dotnet add src\EnterpriseAI.Infrastructure\EnterpriseAI.Infrastructure.csproj reference src\EnterpriseAI.Application\EnterpriseAI.Application.csproj
dotnet add src\EnterpriseAI.Infrastructure\EnterpriseAI.Infrastructure.csproj reference src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj
```
### API -> Application & Infrastructure
```powershell
dotnet add src\EnterpriseAI.Api\EnterpriseAI.Api.csproj reference src\EnterpriseAI.Application\EnterpriseAI.Application.csproj
```
### To Build & Test
```powershell
dotnet build 
dotnet test
```

# AI Architecture

## The AI capabilities are isolated in a Python/FastAPI service.
```text
Angular
   ↓
ASP.NET Core
   ↓
FastAPI AI Service
   ↓
LLM / RAG
```

## Lesson 1 — Part 4: Clean the Foundation

### Now we'll remove the generated template code and establish the repository standards.

#### 1. Go to the repository root

You should currently be in:

```powershell
D:\Projects\Training\enterprise-ai-assistant\backend\dotnet
```

Go back to the root:
```powershell
cd ..\..
```

Verify:
```powershell
pwd
```
You should get:

```text
D:\..\..\enterprise-ai-assistant
```

#### 2. Remove generated template classes

From the repository root, run:

```powershell
Remove-Item backend\dotnet\src\EnterpriseAI.Domain\Class1.cs
Remove-Item backend\dotnet\src\EnterpriseAI.Application\Class1.cs
Remove-Item backend\dotnet\src\EnterpriseAI.Infrastructure\Class1.cs
```
For the API, inspect what was generated:
```powershell
Get-ChildItem backend\dotnet\src\EnterpriseAI.Api
```

#### 3. Create .gitignore

At the repository root:

```powershell
New-Item .gitignore -ItemType File
code .gitignore
```

```text
# .NET
**/bin/
**/obj/
*.user
*.suo
*.userosscache
*.sln.docstates

# Test results
TestResults/
*.trx
.coverage
coverage/

# Visual Studio
.vs/
*.user
*.rsuser

# Rider
.idea/
*.sln.iml

# VS Code
.vscode/

# Node / Angular
node_modules/
dist/
.angular/
.nx/

# Python
__pycache__/
*.py[cod]
*.pyo
.pytest_cache/
.mypy_cache/
.ruff_cache/
.venv/
venv/
ENV/

# Environment files
.env
.env.*
!.env.example

# OS
.DS_Store
Thumbs.db

# Logs
*.log

# Local databases
*.db
*.sqlite
*.sqlite3

# Secrets
*.pem
*.key
*.pfx
secrets.json
```

This is intentionally covering all three technologies we'll eventually have:

.NET
Python
Angular

#### 4. Create .editorconfig

This is important in a multi-language project.

Run:

```powershell
New-Item .editorconfig -ItemType File

code .editorconfig

```

```text
root = true

[*]
charset = utf-8
end_of_line = crlf
insert_final_newline = true
indent_style = space
indent_size = 4
trim_trailing_whitespace = true

[*.cs]
indent_size = 4

[*.csproj]
indent_size = 2

[*.json]
indent_size = 2

[*.md]
trim_trailing_whitespace = false

[*.py]
indent_size = 4

[*.ts]
indent_size = 2

[*.html]
indent_size = 2

[*.yml]
indent_size = 2

[*.yaml]
indent_size = 2
```

This gives the repository consistent formatting rules.

#### 5. Create README

At the root:

```powershell
New-Item README.md -ItemType File
```

#### 6. Create architecture documentation

Let's start documenting architectural decisions from day one.

Run:

```powershell
New-Item docs\architecture\overview.md -ItemType File

code docs\architecture\overview.md
```


#### 7. Create an Architecture Decision Record

This is a very useful professional practice.

Create:

```powershell
New-Item docs\decisions\ADR-001-polyglot-ai-architecture.md -ItemType File

code docs\decisions\ADR-001-polyglot-ai-architecture.md
```

#### 8. Build again

Now go back into the .NET project:

```powershell
cd backend\dotnet

dotnet build

dotnet test

cd ..\..

git status
```

#### 9. First commit

Once dotnet build and dotnet test both succeed:

```powershell
git add .

git status

git commit -m "chore: initialize enterprise AI assistant architecture"

git log --oneline -1
```

#### Business rules

##### Now let's define rules.

##### User
A user must have a unique email.
An inactive user cannot use the application.
##### Conversation
A conversation must belong to a user.
A user can only access their own conversations.
A conversation cannot exist without an owner.
##### Message
A message must belong to a conversation.
Content cannot be empty.
A message must have a valid role.
##### Document
A document must have an owner/uploader.
Unsupported file types must be rejected.
A document must have a processing status.
##### DocumentChunk
A chunk must belong to a document.
ChunkIndex must be unique within a document.
Content cannot be empty.
##### AI Usage
AI usage must belong to a user.
Token counts cannot be negative.
Latency cannot be negative.

## Lesson 2 — Domain Design & Enterprise Requirements

#### 1. Our first business scope

##### The Enterprise AI Assistant will initially support five major capabilities:
```text
Enterprise AI Assistant
│
├── Identity & Access
│   ├── Users
│   ├── Roles
│   └── Permissions
│
├── Conversations
│   ├── Conversations
│   └── Messages
│
├── Knowledge
│   ├── Documents
│   └── Document Chunks
│
├── AI
│   ├── Chat
│   ├── RAG
│   └── AI Usage
│
└── Governance
    └── Audit Logs
```

#### 2. Domain vs database

This distinction is important for your senior .NET development skills.

Don't start with:

"What tables do I need?"

Start with:

"What concepts exist in the business?"

For us:

User
Conversation
Message
Document
DocumentChunk
AuditLog    

#### 3. User

A User represents someone using the platform.

Conceptually:
```text
User
-------------------------
Id
Email
DisplayName
IsActive
CreatedAt
UpdatedAt
```
Later we'll add:
```text
Roles
Permissions
LastLoginAt
```
Important rule

A user can have many conversations:
```text
User 1 ──────────── * Conversation
```

#### 4. Conversation

A conversation represents one AI chat session.

```text
Conversation
-------------------------
Id
UserId
Title
CreatedAt
UpdatedAt
```
Relationship:

```text
User
 │
 ├── Conversation
 │      ├── Message
 │      ├── Message
 │      └── Message
 │
 └── Conversation
        └── Message
```
A conversation belongs to exactly one user in our initial version.

#### 5. Message

A message is an individual interaction.
```text
Message
-------------------------
Id
ConversationId
Role
Content
CreatedAt

The Role is important.

We'll support:

System
User
Assistant
Tool

# For example:

Conversation
│
├── User:
│   "What is our leave policy?"
│
├── Assistant:
│   "According to the employee handbook..."
│
├── User:
│   "What about sick leave?"
│
└── Assistant:
    "The policy states..."
```

#### 6. Why Message should be separate

Don't store the whole conversation as:
```text
Conversation
----------------
Content = "everything..."

Instead:

Conversation
     │
     ├── Message
     ├── Message
     ├── Message
     └── Message    
```

#### 7. Document

Now we introduce the knowledge side of the application.

A user or administrator can upload documents.

Examples:
```text
employee-handbook.pdf
company-policy.pdf
technical-guide.docx

Domain concept:

Document
-------------------------
Id
Name
FileName
ContentType
Size
Status
CreatedBy
CreatedAt
UpdatedAt

Possible statuses:

Pending
Processing
Ready
Failed
Archived     
```

#### 8. DocumentChunk

This is particularly important for AI/RAG.

A large document might contain:

100 pages

We don't send the entire document to the LLM every time.

Instead:
```text
Document
   │
   ├── Chunk 1
   ├── Chunk 2
   ├── Chunk 3
   ├── ...
   └── Chunk N

A chunk might contain:

DocumentChunk
-------------------------
Id
DocumentId
Content
ChunkIndex
TokenCount

Later we'll add:

Embedding
Metadata
VectorId
```
But we'll deliberately postpone those details.

#### 9. RAG relationship

Our eventual RAG pipeline becomes:

```text
PDF
 │
 ▼
Document
 │
 ▼
DocumentChunk
 │
 ▼
Embedding
 │
 ▼
Vector Store
```

Then:

```text
User Question
      │
      ▼
   Embedding
      │
      ▼
Vector Search
      │
      ▼
Relevant Chunks
      │
      ▼
     LLM
```
This is why the document domain belongs in our architecture from the beginning.

#### 10. AuditLog

Enterprise systems need accountability.

We need to know:

Who did what, and when?

So:
```text
AuditLog
-------------------------
Id
UserId
Action
EntityType
EntityId
Timestamp
IpAddress
Metadata
```
Examples:
```text
USER_LOGIN
CONVERSATION_CREATED
MESSAGE_SENT
DOCUMENT_UPLOADED
DOCUMENT_DELETED
AI_REQUESTED
```
We don't need to implement the complete auditing framework yet.

We're defining the domain first.

#### 11. AI Usage

This is something I strongly recommend adding to this project.

AI isn't free.

We should track usage.

Conceptually:
```text
AIUsage
-------------------------
Id
UserId
ConversationId
Provider
Model
InputTokens
OutputTokens
TotalTokens
LatencyMs
CreatedAt
```

#### 12. Final domain model

Our initial model becomes:
```text
                       ┌──────────────┐
                       │     User     │
                       └──────┬───────┘
                              │
                 ┌────────────┼────────────┐
                 │            │            │
                 ▼            ▼            ▼
          Conversations   Documents    AuditLogs
                 │            │
                 ▼            ▼
             Messages    DocumentChunks
                 │
                 ▼
              AIUsage
```
More precisely:
```text
User
 │
 ├──────< Conversation
 │             │
 │             └──────< Message
 │
 ├──────< Document
 │             │
 │             └──────< DocumentChunk
 │
 ├──────< AIUsage
 │
 └──────< AuditLog
 ```

#### 13. Business rules

Now let's define rules.

User
```text
A user must have a unique email.
An inactive user cannot use the application.
```
Conversation
```text
A conversation must belong to a user.
A user can only access their own conversations.
A conversation cannot exist without an owner.
```
Message
```text
A message must belong to a conversation.
Content cannot be empty.
A message must have a valid role.
```
Document
```text
A document must have an owner/uploader.
Unsupported file types must be rejected.
A document must have a processing status.
```
DocumentChunk
```text
A chunk must belong to a document.
ChunkIndex must be unique within a document.
Content cannot be empty.
```
AI Usage
```text
AI usage must belong to a user.
Token counts cannot be negative.
Latency cannot be negative.
```
These rules will eventually become code.

For a distributed architecture:

```text
ASP.NET Core
       +
FastAPI
       +
Potential future services
```

### Domain project structure

Now we're ready to create the structure.

Navigate to:
```powershell
cd D:\Projects\Training\enterprise-ai-assistant\backend\dotnet
```
Create folders:
```powershell
mkdir src\EnterpriseAI.Domain\Entities
mkdir src\EnterpriseAI.Domain\Enums
mkdir src\EnterpriseAI.Domain\Exceptions
mkdir src\EnterpriseAI.Domain\Common
```

Eventually:
```text
EnterpriseAI.Domain
│
├── Common
│   └── Entity.cs
│
├── Entities
│   ├── User.cs
│   ├── Conversation.cs
│   ├── Message.cs
│   ├── Document.cs
│   ├── DocumentChunk.cs
│   ├── AIUsage.cs
│   └── AuditLog.cs
│
├── Enums
│   ├── MessageRole.cs
│   └── DocumentStatus.cs
│
└── Exceptions
```

### First Architecture Decision

Let's record another ADR.

Create:
```powershell
New-Item ..\..\docs\decisions\ADR-002-domain-first-design.md -ItemType File
```
Open it:
```powershell
code ..\..\docs\decisions\ADR-002-domain-first-design.md
```
Add:
```text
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
```
