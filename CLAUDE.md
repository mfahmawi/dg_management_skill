# CLAUDE.md — Skills Matrix

Read `SPEC.md` before any feature work. It is the source of truth for scope, rules and slice order.
Build one slice at a time. Do not start the next slice unless asked.

## Stack
- **API**: ASP.NET Core (.NET 10), minimal APIs, EF Core + SQL Server
- **Web**: React + TypeScript + Vite, React Router, TanStack Query, Tailwind CSS
- **Tests**: xUnit + WebApplicationFactory (API, integration-first); Vitest + Testing Library (web)

## Structure
```
api/
  SkillsMatrix.Api/
    Features/<Feature>/     # endpoints, DTOs, validators, handlers per feature
    Data/                   # DbContext, entity configs, migrations, seed
    Auth/                   # policies, dev auth
  SkillsMatrix.Api.Tests/
web/
  src/
    features/<feature>/     # pages, components, hooks per feature
    api/                    # typed API client + TanStack Query hooks
    components/             # shared UI only
```

## Commands
```bash
# API
cd api && dotnet build
dotnet run --project SkillsMatrix.Api
dotnet test
dotnet ef migrations add <Name> --project SkillsMatrix.Api
dotnet ef database update --project SkillsMatrix.Api

# Web
cd web && npm install
npm run dev
npm test
npm run lint
```

## API conventions
- Group endpoints per feature with `MapGroup("/api/<feature>")`; register via an extension method per feature.
- Never return EF entities. Use record DTOs.
- Validate input (FluentValidation or endpoint filters); return `ValidationProblem` for 400s, `Problem` for others.
- Authorization via named policies (`Admin`, `Manager`, `Engineer`), never inline role string checks.
- Business rules (effective level, gap, stale, history writes) live in one place per rule — not duplicated in endpoints or UI.
- Every level change writes `SkillHistory` in the same transaction.
- Async all the way; pass `CancellationToken`.
- Use `TimeProvider` for current time so tests can control "stale".

## Web conventions
- Function components + hooks only. No `any`.
- All server calls go through `src/api`; components never call `fetch` directly.
- Server state in TanStack Query; local UI state with `useState`. No global store unless asked.
- Level 0–5 shown with the names from SPEC.md, in one shared component.

## Testing rules
- Each endpoint: at least one happy-path and one authorization test.
- Business rules from SPEC.md each get a test (effective level, gap, stale, manager-only-direct-reports, history written).
- Run `dotnet test` and `npm test` before saying a slice is done.

## Working rules
- Plan first; wait for approval before large changes.
- Keep changes scoped to the current slice. Do not refactor unrelated code.
- Do not add packages without saying why.
- After a slice: summarize what changed and what to test manually; suggest a commit message.
- Never commit secrets. Use user-secrets locally and app settings / Key Vault in Azure.
