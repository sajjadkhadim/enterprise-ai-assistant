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

# The ASP.NET Core backend follows Clean Architecture:

API
 ↓
Application
 ↓
Domain
 ↑
Infrastructure

## AI Architecture

# The AI capabilities are isolated in a Python/FastAPI service.

Angular
   ↓
ASP.NET Core
   ↓
FastAPI AI Service
   ↓
LLM / RAG

### Lesson 1 — Part 4: Clean the Foundation

## Now we'll remove the generated template code and establish the repository standards.

# 1. Go to the repository root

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

D:\..\..\enterprise-ai-assistant

# 2. Remove generated template classes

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

# 3. Create .gitignore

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

# 4. Create .editorconfig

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

# 5. Create README

At the root:

```powershell
New-Item README.md -ItemType File
```

# 6. Create architecture documentation

Let's start documenting architectural decisions from day one.

Run:

```powershell
New-Item docs\architecture\overview.md -ItemType File

code docs\architecture\overview.md
```


# 7. Create an Architecture Decision Record

This is a very useful professional practice.

Create:

```powershell
New-Item docs\decisions\ADR-001-polyglot-ai-architecture.md -ItemType File

code docs\decisions\ADR-001-polyglot-ai-architecture.md
```

# 8. Build again

Now go back into the .NET project:

```powershell
cd backend\dotnet

dotnet build

dotnet test

cd ..\..

git status
```

# 10. First commit

Once dotnet build and dotnet test both succeed:

```powershell
git add .

git status

git commit -m "chore: initialize enterprise AI assistant architecture"

git log --oneline -1
```
