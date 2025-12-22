# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY Atrioc.sln .
COPY Atrioc.Infrastructure/Atrioc.Infrastructure.csproj Atrioc.Infrastructure/
COPY Atrioc.Api/Atrioc.Api.csproj Atrioc.Api/

RUN dotnet restore

COPY . .
RUN dotnet publish Atrioc.Api/Atrioc.Api.csproj -c Debug -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Atrioc.Api.dll"]
