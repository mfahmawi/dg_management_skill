# Skills Matrix — Spec (v1)

Internal tool to map, track and develop our software engineers' skills.
Users: < 25 people. Not for matching people to client requests.

## Goals
1. One place listing every engineer's skills and level.
2. Self-assessment confirmed by a manager.
3. See gaps against role expectations, to plan training.
4. Keep history so growth over time is visible.

## Non-goals (v1)
- Client/project staffing or resourcing
- Performance reviews / PDR scoring
- Learning content or course hosting
- Mobile app

## Roles
| Role | Can do |
|---|---|
| Engineer | View catalog, rate own skills, see own gaps and history |
| Manager | Everything Engineer can + review/adjust ratings of direct reports, view matrix and gap reports for their team |
| Admin | Everything + manage catalog, role profiles, employees, managers |

## Level scale (fixed, 0–5)
| Level | Name | Meaning |
|---|---|---|
| 0 | None | No experience |
| 1 | Aware | Understands concepts, has not used it in real work |
| 2 | Basic | Can do simple tasks with guidance |
| 3 | Independent | Delivers production work alone |
| 4 | Advanced | Handles complex cases, reviews others' work |
| 5 | Expert | Can teach it, sets standards for the team |

## Domain model
**Employee** — Id, FullName, Email (unique), JobTitle, RoleProfileId, ManagerId (nullable, self-ref), IsActive, ExternalHrId (nullable, unique — for HR sync)

**SkillCategory** — Id, Name (unique), SortOrder

**Skill** — Id, CategoryId, Name (unique within category), Description, IsActive

**EmployeeSkill** (one row per employee+skill, unique)
- EmployeeId, SkillId
- SelfLevel (0–5), SelfRatedAt
- ManagerLevel (0–5, nullable), ManagerRatedAt (nullable), ManagerId (nullable)
- Status: `PendingReview` | `Confirmed`
- EvidenceUrl (nullable), Notes (nullable, max 1000)

**SkillHistory** (append-only, never updated or deleted)
- Id, EmployeeId, SkillId, OldLevel (nullable), NewLevel, ChangedByEmployeeId, ChangeType (`Self` | `Manager`), ChangedAt

**RoleProfile** — Id, Name (e.g. Junior Backend, Senior Full-Stack)

**RoleProfileSkill** — RoleProfileId, SkillId, TargetLevel (1–5); unique per pair

## Business rules
1. **Effective level** = ManagerLevel if set, else SelfLevel.
2. A self-rating change sets Status = `PendingReview`.
3. Manager confirm/adjust sets ManagerLevel and Status = `Confirmed`.
4. Managers can only review their direct reports. Nobody reviews their own skills.
5. Every level change writes a SkillHistory row.
6. **Stale**: LastAssessed (latest of SelfRatedAt / ManagerRatedAt) older than 180 days. Show as stale in all views.
7. **Gap** = TargetLevel − EffectiveLevel, only where > 0. Missing EmployeeSkill counts as level 0.
8. Deactivating a skill hides it from rating but keeps its data and history.
9. Deleting is soft (IsActive) for Employee and Skill.

## Screens
1. **Skill catalog** (Admin) — CRUD categories and skills.
2. **My skills** (all) — list by category, set level 0–5, evidence link, notes; shows status and stale flag.
3. **Review queue** (Manager) — pending ratings from direct reports; confirm or adjust with a note.
4. **Skills matrix** (Manager, Admin) — heatmap of employees × skills (effective level); filters: category, team/manager, role profile; stale cells marked.
5. **Gap report** (all for self; Manager/Admin for others) — per employee: skills below role target sorted by gap size; team view: top gaps across the team.
6. **Employee profile** — skills, role, manager, history timeline.
7. **Admin: role profiles & employees** — manage role targets, assign roles and managers.

## API (REST, JSON, prefix `/api`)
- `GET/POST/PUT/DELETE /categories`, `/skills`
- `GET /employees`, `GET /employees/{id}`, `POST/PUT /employees` (Admin)
- `GET /me/skills`, `PUT /me/skills/{skillId}`
- `GET /reviews/pending`, `POST /reviews/{employeeId}/{skillId}` (confirm/adjust)
- `GET /employees/{id}/history`
- `GET /matrix?categoryId&managerId&roleProfileId`
- `GET /gaps/{employeeId}`, `GET /gaps/team/{managerId}`
- `GET/POST/PUT /role-profiles`, `PUT /role-profiles/{id}/skills`
- `POST /sync/employees` (Admin or API key — HR import, upsert by ExternalHrId)

## Delivery slices (build in order, one at a time)
Each slice is done when: API + UI work end to end, integration tests pass, committed.

1. **Data model** — entities, EF config, migration, seed (5 categories, ~30 skills, 3 role profiles, 6 sample employees with a manager).
2. **Dev auth** — fake auth that lets you pick a seeded user; roles enforced via policies.
3. **Skill catalog** — CRUD API + admin page.
4. **My skills** — self-rating, history written, status PendingReview.
5. **Review queue** — manager confirm/adjust, direct reports only.
6. **Matrix** — heatmap with filters and stale markers.
7. **Gap report** — individual and team.
8. **Role profiles & employee admin.**
9. **Real auth** — Microsoft Entra ID (Microsoft.Identity.Web + MSAL React); Entra groups → roles.
10. **HR sync** — `/sync/employees` upsert from our in-house HR system.
11. **Export** — matrix and gaps to CSV.

## Seed categories (starter)
Backend (.NET) · Frontend (React) · Data (SQL, EF Core) · Cloud & DevOps (Azure, CI/CD, Docker) · AI Engineering (LLM APIs, RAG, agents, prompt design)
