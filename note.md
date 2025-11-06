## Device API

You shall add API headear to HTTP POST requests coming from your device and verify it.

You shall make sure that device remember its own id (serial) and API.

## EF Core Migrations

### Where Do I Run?

Run from solution directory

### Add Migration

```bash
dotnet ef migrations add {name} --project Atrioc.Infrastructure --startup-project Atrioc.Api --output-dir Migrations
```

### Update Database

```bash
dotnet ef database update --project Atrioc.Infrastructure --startup-project Atrioc.Api
```

### Remove Migration

```bash
dotnet ef migrations remove --project Atrioc.Infrastructure --startup-project Atrioc.Api
```