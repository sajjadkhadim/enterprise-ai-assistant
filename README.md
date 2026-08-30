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

## Lesson 3 — Implement the Domain Model

We'll now actually write the C# domain code.

### 1. Domain project principle

Our Domain project must remain independent.
```text
EnterpriseAI.Domain
        │
        ├── ❌ EF Core
        ├── ❌ PostgreSQL
        ├── ❌ FastAPI
        ├── ❌ HTTP
        ├── ❌ Angular
        └── ❌ LLM SDK
```
It should contain:
```text
Entities
Value Objects
Enums
Domain Rules
Domain Exceptions
```
This means we could theoretically take:
```text
EnterpriseAI.Domain.dll
```
and use it somewhere else without bringing EF Core or ASP.NET Core with it.

### 2. Create the Common Entity

Go to:
```powershell
cd D:\Projects\Training\enterprise-ai-assistant\backend\dotnet
```
Create:
```text
src\EnterpriseAI.Domain\Common\Entity.cs
```
You can create the folder/file from VS Code, or run:
```powershell
New-Item src\EnterpriseAI.Domain\Common\Entity.cs -ItemType File
```
Add:
```code C#
namespace EnterpriseAI.Domain.Common;

public abstract class Entity
{
    public Guid Id { get; protected set; }

    public DateTimeOffset CreatedAt { get; protected set; }

    public DateTimeOffset UpdatedAt { get; protected set; }

    protected Entity()
    {
    }

    protected Entity(Guid id)
    {
        Id = id;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }
}
```

### 3. Why protected set?

We don't want arbitrary application code doing this:

```code C#
user.CreatedAt = DateTimeOffset.Now;
```
That would allow the domain state to be modified from anywhere.

Instead:
```code C#
public DateTimeOffset CreatedAt { get; protected set; }
```
means:
```text
Anyone can READ
        ↓
Only Entity / derived classes can MODIFY
```
Note:- **This is encapsulation**

### 4. Why DateTimeOffset?

Prefer:
```code C#
DateTimeOffset
```
over:
```code C#
DateTime
```
for our enterprise system.

It represents:
```text
date + time + offset
```
We'll standardize on UTC:
```code C#
DateTimeOffset.UtcNow
```
This is important for a distributed system involving:
```text
UAE
Europe
Cloud
Database
FastAPI
Background workers
```

### 5. Create MessageRole

Create:
```text
src\EnterpriseAI.Domain\Enums\MessageRole.cs
```
You can create the folder/file from VS Code, or run:
```powershell
New-Item src\EnterpriseAI.Domain\Enums\MessageRole.cs -ItemType File
```
Add:
```code C#
namespace EnterpriseAI.Domain.Enums;

public enum MessageRole
{
    System = 1,
    User = 2,
    Assistant = 3,
    Tool = 4
}
```
Why an enum?

Instead of:
```code C#
string Role
```
which allows:
```text
"usr"
"USER"
"blah"
"assistant123"
```
we have a controlled domain concept.


### 6. Create DocumentStatus

Create:
```text
src\EnterpriseAI.Domain\Enums\DocumentStatus.cs
```
You can create the folder/file from VS Code, or run:
```powershell
New-Item src\EnterpriseAI.Domain\Enums\DocumentStatus.cs -ItemType File
```
Add:
```code C#
namespace EnterpriseAI.Domain.Enums;

public enum DocumentStatus
{
    Pending = 1,
    Processing = 2,
    Ready = 3,
    Failed = 4,
    Archived = 5
}
```
The document lifecycle is:
```text
Pending
   ↓
Processing
   ↓
Ready
```
or:
```text
Processing
   ↓
Failed

and eventually:

Ready
   ↓
Archived
```
We'll enforce transitions later.

### 7. Create User

Create:
```text
src\EnterpriseAI.Domain\Entities\User.cs
```
You can create the folder/file from VS Code, or run:
```powershell
New-Item src\EnterpriseAI.Domain\Entities\User.cs -ItemType File
```
Add:
```code C#
using EnterpriseAI.Domain.Common;

namespace EnterpriseAI.Domain.Entities;

public sealed class User : Entity
{
    private User()
    {
    }

    private User(
        Guid id,
        string email,
        string displayName)
        : base(id)
    {
        Email = email;
        DisplayName = displayName;
        IsActive = true;
    }

    public string Email { get; private set; } = null!;

    public string DisplayName { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public static User Create(
        string email,
        string displayName)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException(
                "Email is required.",
                nameof(email));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException(
                "Display name is required.",
                nameof(displayName));

        return new User(
            Guid.NewGuid(),
            email.Trim().ToLowerInvariant(),
            displayName.Trim());
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void UpdateDisplayName(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException(
                "Display name is required.",
                nameof(displayName));

        DisplayName = displayName.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
```

### 8. Important design decision: private constructor

You may wonder:

#### Why not simply use public User()?

Because that allows:
```code C#
var user = new User();
```
and potentially leaves the object in an invalid state.

Instead:
```code C#
private User(...)
```
forces creation through:
```code C#
User.Create(...)
```
So:
```text
User.Create()
      ↓
Validation
      ↓
Valid User
```
Note:- This is a **domain invariant**.

### 9. Create Conversation

Create:
```text
src\EnterpriseAI.Domain\Entities\Conversation.cs
```
You can create the folder/file from VS Code, or run:
```powershell
New-Item src\EnterpriseAI.Domain\Entities\Conversation.cs -ItemType File
```
Add:
```code C#
using EnterpriseAI.Domain.Common;

namespace EnterpriseAI.Domain.Entities;

public sealed class Conversation : Entity
{
    private Conversation()
    {
    }

    private Conversation(
        Guid id,
        Guid userId,
        string title)
        : base(id)
    {
        UserId = userId;
        Title = title;
    }

    public Guid UserId { get; private set; }

    public string Title { get; private set; } = null!;

    public static Conversation Create(
        Guid userId,
        string title = "New conversation")
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "User ID is required.",
                nameof(userId));

        if (string.IsNullOrWhiteSpace(title))
            title = "New conversation";

        return new Conversation(
            Guid.NewGuid(),
            userId,
            title.Trim());
    }

    public void Rename(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(
                "Conversation title is required.",
                nameof(title));

        Title = title.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
```

### 10. Create Message

Create:
```text
src\EnterpriseAI.Domain\Entities\Message.cs
```
You can create the folder/file from VS Code, or run:
```powershell
New-Item src\EnterpriseAI.Domain\Entities\Message.cs -ItemType File
```
Add:
```code C#
using EnterpriseAI.Domain.Common;
using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.Domain.Entities;

public sealed class Message : Entity
{
    private Message()
    {
    }

    private Message(
        Guid id,
        Guid conversationId,
        MessageRole role,
        string content)
        : base(id)
    {
        ConversationId = conversationId;
        Role = role;
        Content = content;
    }

    public Guid ConversationId { get; private set; }

    public MessageRole Role { get; private set; }

    public string Content { get; private set; } = null!;

    public int? InputTokens { get; private set; }

    public int? OutputTokens { get; private set; }

    public static Message Create(
        Guid conversationId,
        MessageRole role,
        string content)
    {
        if (conversationId == Guid.Empty)
            throw new ArgumentException(
                "Conversation ID is required.",
                nameof(conversationId));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException(
                "Message content is required.",
                nameof(content));

        return new Message(
            Guid.NewGuid(),
            conversationId,
            role,
            content.Trim());
    }

    public void SetUsage(
        int inputTokens,
        int outputTokens)
    {
        if (inputTokens < 0)
            throw new ArgumentOutOfRangeException(
                nameof(inputTokens));

        if (outputTokens < 0)
            throw new ArgumentOutOfRangeException(
                nameof(outputTokens));

        InputTokens = inputTokens;
        OutputTokens = outputTokens;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
```

Now our domain already understands an important AI concept:
```text
Message
   ├── Content
   ├── Role
   ├── InputTokens
   └── OutputTokens

```

### 11. Create Document

Create:
```text
src\EnterpriseAI.Domain\Entities\Document.cs
```
You can create the folder/file from VS Code, or run:
```powershell
New-Item src\EnterpriseAI.Domain\Entities\Document.cs -ItemType File
```
Add:
```code C#
using EnterpriseAI.Domain.Common;
using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.Domain.Entities;

public sealed class Document : Entity
{
    private Document()
    {
    }

    private Document(
        Guid id,
        Guid createdBy,
        string fileName,
        string contentType,
        long size)
        : base(id)
    {
        CreatedBy = createdBy;
        FileName = fileName;
        ContentType = contentType;
        Size = size;
        Status = DocumentStatus.Pending;
    }

    public Guid CreatedBy { get; private set; }

    public string FileName { get; private set; } = null!;

    public string ContentType { get; private set; } = null!;

    public long Size { get; private set; }

    public DocumentStatus Status { get; private set; }

    public static Document Create(
        Guid createdBy,
        string fileName,
        string contentType,
        long size)
    {
        if (createdBy == Guid.Empty)
            throw new ArgumentException(
                "Creator ID is required.",
                nameof(createdBy));

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException(
                "File name is required.",
                nameof(fileName));

        if (string.IsNullOrWhiteSpace(contentType))
            throw new ArgumentException(
                "Content type is required.",
                nameof(contentType));

        if (size <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(size));

        return new Document(
            Guid.NewGuid(),
            createdBy,
            fileName.Trim(),
            contentType.Trim(),
            size);
    }

    public void StartProcessing()
    {
        if (Status != DocumentStatus.Pending)
            throw new InvalidOperationException(
                "Only pending documents can start processing.");

        Status = DocumentStatus.Processing;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkReady()
    {
        if (Status != DocumentStatus.Processing)
            throw new InvalidOperationException(
                "Only processing documents can be marked ready.");

        Status = DocumentStatus.Ready;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkFailed()
    {
        if (Status != DocumentStatus.Processing)
            throw new InvalidOperationException(
                "Only processing documents can fail.");

        Status = DocumentStatus.Failed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Archive()
    {
        if (Status != DocumentStatus.Ready)
            throw new InvalidOperationException(
                "Only ready documents can be archived.");

        Status = DocumentStatus.Archived;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
```
Notice something important.

#### We're not allowing:
```code C#
document.Status = DocumentStatus.Ready;
```
Instead:
```code C#
document.StartProcessing();
document.MarkReady();
```
Note:- This is **domain behavior**.

### 12. Create DocumentChunk

Create:
```text
src\EnterpriseAI.Domain\Entities\DocumentChunk.cs
```
You can create the folder/file from VS Code, or run:
```powershell
New-Item src\EnterpriseAI.Domain\Entities\DocumentChunk.cs -ItemType File
```
Add:
```code C#
using EnterpriseAI.Domain.Common;

namespace EnterpriseAI.Domain.Entities;

public sealed class DocumentChunk : Entity
{
    private DocumentChunk()
    {
    }

    private DocumentChunk(
        Guid id,
        Guid documentId,
        string content,
        int chunkIndex,
        int tokenCount)
        : base(id)
    {
        DocumentId = documentId;
        Content = content;
        ChunkIndex = chunkIndex;
        TokenCount = tokenCount;
    }

    public Guid DocumentId { get; private set; }

    public string Content { get; private set; } = null!;

    public int ChunkIndex { get; private set; }

    public int TokenCount { get; private set; }

    public static DocumentChunk Create(
        Guid documentId,
        string content,
        int chunkIndex,
        int tokenCount)
    {
        if (documentId == Guid.Empty)
            throw new ArgumentException(
                "Document ID is required.",
                nameof(documentId));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException(
                "Chunk content is required.",
                nameof(content));

        if (chunkIndex < 0)
            throw new ArgumentOutOfRangeException(
                nameof(chunkIndex));

        if (tokenCount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(tokenCount));

        return new DocumentChunk(
            Guid.NewGuid(),
            documentId,
            content.Trim(),
            chunkIndex,
            tokenCount);
    }
}
```

### 13. Create AIUsage

Create:
```text
src\EnterpriseAI.Domain\Entities\AIUsage.cs
```
```powershell
New-Item src\EnterpriseAI.Domain\Entities\AIUsage.cs -ItemType File
```
Add:
```code C#
using EnterpriseAI.Domain.Common;

namespace EnterpriseAI.Domain.Entities;

public sealed class AIUsage : Entity
{
    private AIUsage()
    {
    }

    private AIUsage(
        Guid id,
        Guid userId,
        Guid? conversationId,
        string provider,
        string model,
        int inputTokens,
        int outputTokens,
        long latencyMs)
        : base(id)
    {
        UserId = userId;
        ConversationId = conversationId;
        Provider = provider;
        Model = model;
        InputTokens = inputTokens;
        OutputTokens = outputTokens;
        LatencyMs = latencyMs;
    }

    public Guid UserId { get; private set; }

    public Guid? ConversationId { get; private set; }

    public string Provider { get; private set; } = null!;

    public string Model { get; private set; } = null!;

    public int InputTokens { get; private set; }

    public int OutputTokens { get; private set; }

    public int TotalTokens => InputTokens + OutputTokens;

    public long LatencyMs { get; private set; }

    public static AIUsage Create(
        Guid userId,
        Guid? conversationId,
        string provider,
        string model,
        int inputTokens,
        int outputTokens,
        long latencyMs)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "User ID is required.",
                nameof(userId));

        if (string.IsNullOrWhiteSpace(provider))
            throw new ArgumentException(
                "Provider is required.",
                nameof(provider));

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException(
                "Model is required.",
                nameof(model));

        if (inputTokens < 0)
            throw new ArgumentOutOfRangeException(
                nameof(inputTokens));

        if (outputTokens < 0)
            throw new ArgumentOutOfRangeException(
                nameof(outputTokens));

        if (latencyMs < 0)
            throw new ArgumentOutOfRangeException(
                nameof(latencyMs));

        return new AIUsage(
            Guid.NewGuid(),
            userId,
            conversationId,
            provider.Trim(),
            model.Trim(),
            inputTokens,
            outputTokens,
            latencyMs);
    }
}
```

### 14. Create AuditLog

Create:
```text
src\EnterpriseAI.Domain\Entities\AuditLog.cs
```
```powershell
New-Item src\EnterpriseAI.Domain\Entities\AuditLog.cs -ItemType File
```
Add:
```code C#
using EnterpriseAI.Domain.Common;

namespace EnterpriseAI.Domain.Entities;

public sealed class AuditLog : Entity
{
    private AuditLog()
    {
    }

    private AuditLog(
        Guid id,
        Guid? userId,
        string action,
        string entityType,
        Guid? entityId,
        string? metadata)
        : base(id)
    {
        UserId = userId;
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        Metadata = metadata;
    }

    public Guid? UserId { get; private set; }

    public string Action { get; private set; } = null!;

    public string EntityType { get; private set; } = null!;

    public Guid? EntityId { get; private set; }

    public string? Metadata { get; private set; }

    public static AuditLog Create(
        Guid? userId,
        string action,
        string entityType,
        Guid? entityId = null,
        string? metadata = null)
    {
        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException(
                "Action is required.",
                nameof(action));

        if (string.IsNullOrWhiteSpace(entityType))
            throw new ArgumentException(
                "Entity type is required.",
                nameof(entityType));

        return new AuditLog(
            Guid.NewGuid(),
            userId,
            action.Trim(),
            entityType.Trim(),
            entityId,
            metadata);
    }
}
```
### 15. Build

Now run:
```powershell
dotnet build
```
We want:

Build succeeded.

At this point, the Domain project contains **real business objects**.

### 16. Now write domain tests

This is important.

Create:
```text
tests\EnterpriseAI.UnitTests\Domain
```
```powershell
mkdir tests\EnterpriseAI.UnitTests\Domain
```
We'll eventually organize:

```text
EnterpriseAI.UnitTests
│
└── Domain
    ├── UserTests.cs
    ├── ConversationTests.cs
    ├── MessageTests.cs
    ├── DocumentTests.cs
    ├── DocumentChunkTests.cs
    └── AIUsageTests.cs
```
Before writing them, add the Domain project reference to UnitTests:

```powershell
dotnet add tests\EnterpriseAI.UnitTests\EnterpriseAI.UnitTests.csproj reference src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj
```

### 17. First domain test

Create:
```text
tests\EnterpriseAI.UnitTests\Domain\UserTests.cs
```
```powershell
New-Item tests\EnterpriseAI.UnitTests\Domain\UserTests.cs -ItemType File
```
Add:
```code C#
using EnterpriseAI.Domain.Entities;

namespace EnterpriseAI.UnitTests.Domain;

public class UserTests
{
    [Fact]
    public void Create_ShouldCreateActiveUser()
    {
        var user = User.Create(
            "  USER@EXAMPLE.COM  ",
            " Sajjad ");

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("user@example.com", user.Email);
        Assert.Equal("Sajjad", user.DisplayName);
        Assert.True(user.IsActive);
    }

    [Fact]
    public void Create_ShouldRejectEmptyEmail()
    {
        var action = () => User.Create(
            "",
            "Sajjad");

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Deactivate_ShouldDeactivateUser()
    {
        var user = User.Create(
            "user@example.com",
            "Sajjad");

        user.Deactivate();

        Assert.False(user.IsActive);
    }
}
```
Run:
```powershell
dotnet test
```
You should now see the new domain tests executing.

### 18. Test Document lifecycle

Create:
```text
tests\EnterpriseAI.UnitTests\Domain\DocumentTests.cs
```
```powershell
New-Item tests\EnterpriseAI.UnitTests\Domain\DocumentTests.cs -ItemType File
```
Add:
```code C#
using EnterpriseAI.Domain.Entities;
using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.UnitTests.Domain;

public class DocumentTests
{
    [Fact]
    public void Create_ShouldStartAsPending()
    {
        var document = Document.Create(
            Guid.NewGuid(),
            "policy.pdf",
            "application/pdf",
            1024);

        Assert.Equal(
            DocumentStatus.Pending,
            document.Status);
    }

    [Fact]
    public void Document_ShouldFollowProcessingLifecycle()
    {
        var document = Document.Create(
            Guid.NewGuid(),
            "policy.pdf",
            "application/pdf",
            1024);

        document.StartProcessing();

        Assert.Equal(
            DocumentStatus.Processing,
            document.Status);

        document.MarkReady();

        Assert.Equal(
            DocumentStatus.Ready,
            document.Status);

        document.Archive();

        Assert.Equal(
            DocumentStatus.Archived,
            document.Status);
    }

    [Fact]
    public void MarkReady_ShouldRejectPendingDocument()
    {
        var document = Document.Create(
            Guid.NewGuid(),
            "policy.pdf",
            "application/pdf",
            1024);

        Assert.Throws<InvalidOperationException>(
            document.MarkReady);
    }
}
```
Run:
```powershell
dotnet test
```

### 19. What you've just implemented

Our Domain now looks like:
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
└── Enums
    ├── MessageRole.cs
    └── DocumentStatus.cs
```
And we've started testing:
```text
EnterpriseAI.UnitTests
└── Domain
    ├── UserTests.cs
    └── DocumentTests.cs
```

### 20. The architecture is now becoming real

We started with:
```text
Empty solution
```
Now we have:
```text
                    EnterpriseAI
                         │
                         ▼
                     Domain
                         │
             ┌───────────┼───────────┐
             ▼           ▼           ▼
            User    Conversation   Document
                         │           │
                         ▼           ▼
                      Message      Chunk
                         │
                         ▼
                      AIUsage

                       +
                    AuditLog
```
The next layer will consume these concepts.

### 21. Very important: don't add EF Core yet

At this stage, you should be able to buil and test without EF Core or PostgreSQL being installed.

That's intentional.

Our dependency graph currently looks like:
```text
UnitTests ───────► Domain
Application ─────► Domain
Infrastructure ──► Application + Domain
API ─────────────► Application + Infrastructure
```
Note:- The **Domain remains clean**.


