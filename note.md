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