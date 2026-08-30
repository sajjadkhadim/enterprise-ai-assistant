# Create Root Directory
mkdir enterprise-ai-assistant
cd enterprise-ai-assistant
# Initialize Git
git init

# Create Sub-Directories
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

# To Check Folder Tree Structure
tree /F /A

# To Check Git Status
git status

# To Check Git Brach
git branch --show-current

# To Check .Net Version & SDK
dotnet --version
dotnet --list-sdks

# Switch to beckend Directory
cd backend\dotnet

# Create the Solution "EnterpriseAI"
dotnet new sln -n EnterpriseAI

# Create Clean Architecture Layers
mkdir src
mkdir tests

# Create Class Libraries (Domain, Application and Infrastructure) Projects
dotnet new classlib -n EnterpriseAI.Domain -o src\EnterpriseAI.Domain
dotnet new classlib -n EnterpriseAI.Application -o src\EnterpriseAI.Application
dotnet new classlib -n EnterpriseAI.Infrastructure -o src\EnterpriseAI.Infrastructure

# Create WebApi Project
dotnet new webapi -n EnterpriseAI.Api -o src\EnterpriseAI.Api

# Create Tests (UnitTest, IntegrationTest) Projects
dotnet new xunit -n EnterpriseAI.UnitTests -o tests\EnterpriseAI.UnitTests
dotnet new xunit -n EnterpriseAI.IntegrationTests -o tests\EnterpriseAI.IntegrationTests

# Add all Projects to Solution
dotnet sln add src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj
dotnet sln add src\EnterpriseAI.Application\EnterpriseAI.Application.csproj
dotnet sln add src\EnterpriseAI.Infrastructure\EnterpriseAI.Infrastructure.csproj
dotnet sln add src\EnterpriseAI.Api\EnterpriseAI.Api.csproj
dotnet sln add tests\EnterpriseAI.UnitTests\EnterpriseAI.UnitTests.csproj
dotnet sln add tests\EnterpriseAI.IntegrationTests\EnterpriseAI.IntegrationTests.csproj

# Add Project References -----------------------------------

# Application -> Domain
dotnet add src\EnterpriseAI.Application\EnterpriseAI.Application.csproj reference src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj

# Infrastructure -> Application & Domain
dotnet add src\EnterpriseAI.Infrastructure\EnterpriseAI.Infrastructure.csproj reference src\EnterpriseAI.Application\EnterpriseAI.Application.csproj
dotnet add src\EnterpriseAI.Infrastructure\EnterpriseAI.Infrastructure.csproj reference src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj

# API -> Application & Infrastructure
dotnet add src\EnterpriseAI.Api\EnterpriseAI.Api.csproj reference src\EnterpriseAI.Application\EnterpriseAI.Application.csproj

# To Build & Test
dotnet build 
dotnet test

# Go To Root Directory to Clean the Projects
cd ../..
# To Verify the current working directory
pwd

# Remove generated template classes
Remove-Item backend\dotnet\src\EnterpriseAI.Domain\Class1.cs
Remove-Item backend\dotnet\src\EnterpriseAI.Application\Class1.cs
Remove-Item backend\dotnet\src\EnterpriseAI.Infrastructure\Class1.cs

# Get All files and folders in EnterpriseAI.Api
Get-ChildItem backend\dotnet\src\EnterpriseAI.Api

# Create .gitignore 
New-Item .gitignore -ItemType File

# Open it in VS Code: 
code .gitignore

# Create .editorconfig
New-Item .editorconfig -ItemType File

# Open it in VS Code: 
code .editorconfig

# Create README
New-Item README.md -ItemType File

code README.md

# Create overview.md
New-Item docs\architecture\overview.md -ItemType File

code docs\architecture\overview.md

# Create ADR-001-polyglot-ai-architecture.md
New-Item docs\decisions\ADR-001-polyglot-ai-architecture.md -ItemType File

code docs\decisions\ADR-001-polyglot-ai-architecture.md

# 8. Build again

Now go back into the .NET project:

cd backend\dotnet

dotnet build

dotnet test

cd ..\..

git status

# 10. First commit

git add .

git status

git commit -m "chore: initialize enterprise AI assistant architecture"

git log --oneline -1