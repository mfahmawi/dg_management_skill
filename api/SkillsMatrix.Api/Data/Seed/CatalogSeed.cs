using SkillsMatrix.Api.Data.Entities;

namespace SkillsMatrix.Api.Data.Seed;

/// <summary>
/// Starter catalog and role profiles. Goes into the migration (HasData), so every
/// database, production included, starts with it. Ids are fixed: never renumber,
/// only append. Admins edit the catalog through the app from slice 3 on.
/// </summary>
public static class CatalogSeed
{
    public static readonly SkillCategory[] Categories =
    [
        new() { Id = 1, Name = "Backend (.NET)", SortOrder = 1 },
        new() { Id = 2, Name = "Frontend (React)", SortOrder = 2 },
        new() { Id = 3, Name = "Data (SQL, EF Core)", SortOrder = 3 },
        new() { Id = 4, Name = "Cloud & DevOps", SortOrder = 4 },
        new() { Id = 5, Name = "AI Engineering", SortOrder = 5 },
    ];

    public static readonly Skill[] Skills =
    [
        S(1, 1, "C#", "Language features, LINQ, generics, nullable reference types."),
        S(2, 1, "ASP.NET Core Web APIs", "Minimal APIs, routing, middleware, validation, ProblemDetails."),
        S(3, 1, "Application design", "Dependency injection, layering, clean feature structure."),
        S(4, 1, ".NET testing", "xUnit, integration tests with WebApplicationFactory, test design."),
        S(5, 1, "Async and performance", "async/await, cancellation, profiling, memory use."),
        S(6, 1, "API security", "Authentication, authorization policies, OWASP basics."),

        S(7, 2, "TypeScript", "Types, generics, strict mode, typing API contracts."),
        S(8, 2, "React", "Components, hooks, state, rendering behaviour."),
        S(9, 2, "Data fetching and server state", "TanStack Query, caching, mutations, error states."),
        S(10, 2, "CSS and Tailwind", "Layout, responsive design, Tailwind utility classes."),
        S(11, 2, "Accessibility", "Semantic HTML, keyboard use, screen readers, WCAG."),
        S(12, 2, "Frontend testing", "Vitest, Testing Library, testing user behaviour."),

        S(13, 3, "SQL querying", "Joins, grouping, window functions, CTEs."),
        S(14, 3, "Database design", "Normalisation, keys, indexes, constraints."),
        S(15, 3, "EF Core", "Modelling, configuration, querying, change tracking."),
        S(16, 3, "Query performance tuning", "Execution plans, indexing strategy, N+1 problems."),
        S(17, 3, "Migrations and data changes", "Schema migrations, safe data fixes, rollbacks."),
        S(18, 3, "Reporting and BI", "Report queries, Power BI or similar tools."),

        S(19, 4, "Azure App Service", "Hosting web apps and APIs, configuration, scaling."),
        S(20, 4, "Azure data and storage", "Azure SQL, Storage accounts, Key Vault."),
        S(21, 4, "CI/CD pipelines", "GitHub Actions or Azure DevOps build and release."),
        S(22, 4, "Docker", "Images, Dockerfiles, compose, container basics."),
        S(23, 4, "Monitoring and logging", "Application Insights, structured logs, alerts."),
        S(24, 4, "Infrastructure as code", "Bicep or Terraform."),

        S(25, 5, "LLM APIs", "Calling model APIs, streaming, tokens, cost and limits."),
        S(26, 5, "Prompt design", "Writing and testing prompts and system instructions."),
        S(27, 5, "Retrieval-augmented generation (RAG)", "Embeddings, vector search, chunking, grounding."),
        S(28, 5, "Agents and tool use", "Tool calling, multi-step agents, MCP."),
        S(29, 5, "LLM evaluation", "Test sets, graders, measuring quality over time."),
        S(30, 5, "AI safety and data privacy", "Prompt injection, PII handling, responsible use."),
    ];

    public static readonly RoleProfile[] RoleProfiles =
    [
        new() { Id = 1, Name = "Junior Backend" },
        new() { Id = 2, Name = "Senior Full-Stack" },
        new() { Id = 3, Name = "AI Engineer" },
    ];

    public static readonly RoleProfileSkill[] RoleProfileSkills =
    [
        // Junior Backend
        T(1, 1, 2), T(1, 2, 2), T(1, 4, 2), T(1, 13, 2), T(1, 15, 2), T(1, 21, 1),
        // Senior Full-Stack
        T(2, 1, 4), T(2, 2, 4), T(2, 3, 4), T(2, 4, 4), T(2, 6, 3), T(2, 7, 4), T(2, 8, 4),
        T(2, 9, 3), T(2, 14, 3), T(2, 15, 4), T(2, 21, 3), T(2, 22, 3),
        // AI Engineer
        T(3, 1, 3), T(3, 2, 3), T(3, 25, 4), T(3, 26, 4), T(3, 27, 3), T(3, 28, 3),
        T(3, 29, 3), T(3, 30, 3),
    ];

    private static Skill S(int id, int categoryId, string name, string description)
        => new() { Id = id, CategoryId = categoryId, Name = name, Description = description, IsActive = true };

    private static RoleProfileSkill T(int roleProfileId, int skillId, int targetLevel)
        => new() { RoleProfileId = roleProfileId, SkillId = skillId, TargetLevel = targetLevel };
}
