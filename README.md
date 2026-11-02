# DocApi (.NET Clean Architecture + PostgreSQL)

This folder contains a Clean Architecture style .NET API:

- `src/DocApi.Domain`: domain entities
- `src/DocApi.Application`: contracts, interfaces, and application services
- `src/DocApi.Infrastructure`: EF Core + PostgreSQL persistence and repository implementations
- `src/DocApi.Api`: minimal API host and endpoints

## Prerequisites

- .NET SDK (matching `net10.0` target in this project)
- Docker Desktop (recommended for local PostgreSQL)

## Run PostgreSQL

From `docAPI`:

```bash
docker compose up -d
```

## Run API

From `docAPI/src/DocApi.Api`:

```bash
dotnet run
```

API endpoints:

- `GET /api/health`
- `GET /api/documents`
- `GET /api/documents/{id}`
- `POST /api/documents`

## Sample POST body

```json
{
  "name": "Contract - KIA EV6",
  "category": "Contract",
  "fileType": "pdf",
  "size": "245 KB",
  "expiresAtUtc": "2027-05-01T00:00:00Z",
  "eventTitle": "KIA EV6 Purchase",
  "sectionName": "Purchase Documents",
  "tags": "vehicle,contract"
}
```

## Connection String

Configured in `src/DocApi.Api/appsettings.json`:

`Host=localhost;Port=5432;Database=docapi_db;Username=postgres;Password=postgres`
