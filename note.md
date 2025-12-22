## Device API

You shall add API headear to HTTP POST requests coming from your device and verify it.

You shall make sure that device remember its own id (serial) and API.

## EF Core Migrations

### Add Migration

```bash
dotnet ef migrations add {name} --project Atrioc.Infrastructure --startup-project Atrioc.Api --output-dir Migrations
```

> Run from solution directory

### Update Database

```bash
dotnet ef database update --project Atrioc.Infrastructure --startup-project Atrioc.Api
```

> Run from solution directory

### Remove Migration

```bash
dotnet ef migrations remove --project Atrioc.Infrastructure --startup-project Atrioc.Api
```

> Run from solution directory

## Secrets

### Init Local Secrets Storage

```bash
dotnet user-secrets init
```

> Run from API project level

### Add Secret

```bash
dotnet user-secrets set "Key" "Value"
```

## Docker

### Dockerfile

```dockerfile
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files to restore dependencies
COPY ["Atrioc.sln", "./"]
COPY ["Atrioc.Api/Atrioc.Api.csproj", "Atrioc.Api/"]
COPY ["Atrioc.Infrastructure/Atrioc.Infrastructure.csproj", "Atrioc.Infrastructure/"]

RUN dotnet restore

# Copy everything else and build
COPY . .
WORKDIR "/src/Atrioc.Api"
RUN dotnet build -c Debug -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish -c Debug -o /app/publish /p:UseAppHost=false

# Stage 3: Final Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .a
ENTRYPOINT ["dotnet", "Atrioc.Api.dll"]
```

### Docker Compose

```yml
services:
  db:
    image: postgis/postgis:17-3.5
    environment:
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
      POSTGRES_DB: atrioc
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

  api:
    build:
      context: .
      dockerfile: Dockerfile
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Host=db;Port=5432;Database=atrioc;Username=postgres;Password=postgres
    ports:
      - "5000:8080"
    depends_on:
      - db

volumes:
  postgres_data:
```

### Building and Running

To start the containers, run this command from root directory

```bash
docker compose up --build
```

up: Starts the services.
--build: Ensures that Web API image is rebuilt with latest code changes.