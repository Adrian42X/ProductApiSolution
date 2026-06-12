@echo off

dotnet sln add src/API/API.csproj
dotnet sln add src/Application/Application.csproj
dotnet sln add src/Domain/Domain.csproj
dotnet sln add src/Infrastructure/Infrastructure.csproj

dotnet sln add tests/API.Tests/API.Tests.csproj
dotnet sln add tests/Application.Tests/Application.Tests.csproj
dotnet sln add tests/Infrastructure.Tests/Infrastructure.Tests.csproj