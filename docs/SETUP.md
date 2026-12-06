# Local setup

## Requirements
- .NET 10 SDK (10.0.1xx or newer; `global.json` rolls forward within 10.0)
- Node.js 22 LTS or newer (Vite 8 needs Node 20.19+ / 22.12+)
- SQL Server Express LocalDB (Windows only), instance `MSSQLLocalDB`, to run the app
- Docker, to run the API tests (they start a real SQL Server container)

## One-time: connection string in user-secrets
The connection string is never committed. Set it once per machine:

```bash
cd api
dotnet user-secrets set "ConnectionStrings:SkillsMatrix" "Server=(localdb)\MSSQLLocalDB;Database=SkillsMatrix;Trusted_Connection=True;TrustServerCertificate=True" --project SkillsMatrix.Api
```

## Database
In Development, `dotnet run` applies EF Core migrations on startup and adds
6 sample employees (Omar Khalil manages the other 5) if the database has none.
The skill catalog (5 categories, 30 skills) and 3 role profiles come from the
migration itself, so every environment gets them. Outside Development, apply
migrations explicitly:

```bash
cd api
dotnet tool restore                      # installs dotnet-ef from dotnet-tools.json
dotnet ef database update --project SkillsMatrix.Api
dotnet ef migrations add <Name> --project SkillsMatrix.Api --output-dir Data/Migrations
```

To start from a clean database: `dotnet ef database drop --project SkillsMatrix.Api`, then `dotnet run`.

## Dev login (Development only)
There is no real login until slice 9. In Development the top bar has a
"Signed in as" dropdown: pick a seeded person and the web app sends their id
in the `X-Dev-User` header. Roles: everyone is Engineer; Omar Khalil is Manager
(he has direct reports); Maya Hamdan is Admin (`DevAuth:AdminEmails` in
appsettings.Development.json). Outside Development dev login is off, and the
app refuses to start if `DevAuth:Enabled` is true. Every endpoint needs a
signed-in user unless it opts out (only `/api/health` and `/api/dev-auth/users`).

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

API tests use Testcontainers: each run starts a SQL Server 2022 container in
Docker, applies the migrations and seed, runs the tests, then removes it.
This checks real SQL Server rules (unique indexes, CHECK constraints, the
SkillHistory append-only trigger) and runs on Linux CI. LocalDB is not used
by tests. Without Docker only the health test can pass.
