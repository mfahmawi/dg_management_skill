# Local setup

## Requirements
- .NET 10 SDK (10.0.1xx or newer; `global.json` rolls forward within 10.0)
- Node.js 22 LTS or newer (Vite 8 needs Node 20.19+ / 22.12+)
- SQL Server Express LocalDB (Windows only), instance `MSSQLLocalDB`

## One-time: connection string in user-secrets
The connection string is never committed. Set it once per machine:

```bash
cd api
dotnet user-secrets set "ConnectionStrings:SkillsMatrix" "Server=(localdb)\MSSQLLocalDB;Database=SkillsMatrix;Trusted_Connection=True;TrustServerCertificate=True" --project SkillsMatrix.Api
```

## Run
```bash
# API on http://localhost:5237
cd api && dotnet run --project SkillsMatrix.Api

# Web on http://localhost:5173 (proxies /api to the API)
cd web && npm install && npm run dev
```

## Test
```bash
cd api && dotnet test
cd web && npm test && npm run lint
```

`GET /api/health` is a liveness check only. It does not touch the database,
so the tests run on any OS, including Linux CI. The database is first used in slice 1.
