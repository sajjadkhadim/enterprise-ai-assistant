dotnet --version
dotnet --list-sdks
dotnet new sln -n EnterpriseAI
dotnet new classlib -n EnterpriseAI.Domain -o src\EnterpriseAI.Domain
dotnet new classlib -n EnterpriseAI.Infrastructure -o src\EnterpriseAI.Infrastructure
dotnet new classlib -n EnterpriseAI.Application -o src\EnterpriseAI.Application
dotnet new webapi -n EnterpriseAI.Api -o src\EnterpriseAI.Api
dotnet new xunit -n EnterpriseAI.UnitTests -o tests\EnterpriseAI.UnitTests
dotnet new xunit -n EnterpriseAI.IntegrationTests -o tests\EnterpriseAI.IntegrationTests

dotnet sln add src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj
dotnet sln add src\EnterpriseAI.Infrastructure\EnterpriseAI.Infrastructure.csproj
dotnet sln add src\EnterpriseAI.Application\EnterpriseAI.Application.csproj
dotnet sln add src\EnterpriseAI.Api\EnterpriseAI.Api.csproj
dotnet sln add tests\EnterpriseAI.UnitTests\EnterpriseAI.UnitTests.csproj
dotnet sln add tests\EnterpriseAI.IntegrationTests\EnterpriseAI.IntegrationTests.csproj

# Application -> Domain
dotnet add src\EnterpriseAI.Application\EnterpriseAI.Application.csproj reference src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj

# Infrastructure -> Application & Domain
dotnet add src\EnterpriseAI.Infrastructure\EnterpriseAI.Infrastructure.csproj reference src\EnterpriseAI.Application\EnterpriseAI.Application.csproj
dotnet add src\EnterpriseAI.Infrastructure\EnterpriseAI.Infrastructure.csproj reference src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj

# API -> Application & Infrastructure
dotnet add src\EnterpriseAI.Api\EnterpriseAI.Api.csproj reference src\EnterpriseAI.Application\EnterpriseAI.Application.csproj

# To Check References
dotnet list src\EnterpriseAI.Domain\EnterpriseAI.Domain.csproj reference
dotnet list src\EnterpriseAI.Application\EnterpriseAI.Application.csproj reference
dotnet list src\EnterpriseAI.Infrastructure\EnterpriseAI.Infrastructure.csproj reference
dotnet list src\EnterpriseAI.Api\EnterpriseAI.Api.csproj reference

dotnet clean
dotnet restore
dotnet build
dotnet test

dotnet run --project src\EnterpriseAI.Api

dotnet add src\EnterpriseAI.Infrastructure package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add src\EnterpriseAI.Infrastructure package BCrypt.Net-Next
dotnet add src\EnterpriseAI.Infrastructure package System.IdentityModel.Tokens.Jwt
