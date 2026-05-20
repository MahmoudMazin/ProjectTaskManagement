FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["ProjectTaskManagement.sln", "./"]
COPY ["src/Api/ProjectTaskManagement.Api.csproj", "src/Api/"]
COPY ["src/Application/ProjectTaskManagement.Application.csproj", "src/Application/"]
COPY ["src/Domain/ProjectTaskManagement.Domain.csproj", "src/Domain/"]
COPY ["src/Infrastructure/ProjectTaskManagement.Infrastructure.csproj", "src/Infrastructure/"]
COPY ["tests/ProjectTaskManagement.Application.UnitTests/ProjectTaskManagement.Application.UnitTests.csproj", "tests/ProjectTaskManagement.Application.UnitTests/"]

RUN dotnet restore "src/Api/ProjectTaskManagement.Api.csproj"

COPY . .
WORKDIR /src/src/Api
RUN dotnet publish "ProjectTaskManagement.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProjectTaskManagement.Api.dll"]
