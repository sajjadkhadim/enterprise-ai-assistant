mkdir enterprise-ai-assistant
cd enterprise-ai-assistant

mkdir backend
mkdir ai-service
mkdir frontend
mkdir infrastructure
mkdir docs

tree /F /A

cd backend\dotnet

pwd

Remove-Item backend\dotnet\src\EnterpriseAI.Domain\Class1.cs
Remove-Item backend\dotnet\src\EnterpriseAI.Application\Class1.cs
Remove-Item backend\dotnet\src\EnterpriseAI.Infrastructure\Class1.cs

Get-ChildItem backend\dotnet\src\EnterpriseAI.Api

New-Item .gitignore -ItemType File

code .gitignore

New-Item docs\architecture\overview.md -ItemType File

# To Clean Solution

dotnet clean

Get-ChildItem -Path . -Include bin,obj -Directory -Recurse |
    Remove-Item -Recurse -Force

dotnet build

dotnet test