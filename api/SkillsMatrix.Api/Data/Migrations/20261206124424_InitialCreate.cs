using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SkillsMatrix.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoleProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SkillCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RoleProfileId = table.Column<int>(type: "int", nullable: true),
                    ManagerId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    ExternalHrId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.CheckConstraint("CK_Employees_NotOwnManager", "[ManagerId] IS NULL OR [ManagerId] <> [Id]");
                    table.ForeignKey(
                        name: "FK_Employees_Employees_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Employees_RoleProfiles_RoleProfileId",
                        column: x => x.RoleProfileId,
                        principalTable: "RoleProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Skills_SkillCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "SkillCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeSkills",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    SkillId = table.Column<int>(type: "int", nullable: false),
                    SelfLevel = table.Column<int>(type: "int", nullable: false),
                    SelfRatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ManagerLevel = table.Column<int>(type: "int", nullable: true),
                    ManagerRatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ManagerId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EvidenceUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeSkills", x => new { x.EmployeeId, x.SkillId });
                    table.CheckConstraint("CK_EmployeeSkills_ManagerLevel", "[ManagerLevel] IS NULL OR [ManagerLevel] BETWEEN 0 AND 5");
                    table.CheckConstraint("CK_EmployeeSkills_NotSelfReviewed", "[ManagerId] IS NULL OR [ManagerId] <> [EmployeeId]");
                    table.CheckConstraint("CK_EmployeeSkills_SelfLevel", "[SelfLevel] BETWEEN 0 AND 5");
                    table.ForeignKey(
                        name: "FK_EmployeeSkills_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeSkills_Employees_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeSkills_Skills_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleProfileSkills",
                columns: table => new
                {
                    RoleProfileId = table.Column<int>(type: "int", nullable: false),
                    SkillId = table.Column<int>(type: "int", nullable: false),
                    TargetLevel = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleProfileSkills", x => new { x.RoleProfileId, x.SkillId });
                    table.CheckConstraint("CK_RoleProfileSkills_TargetLevel", "[TargetLevel] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_RoleProfileSkills_RoleProfiles_RoleProfileId",
                        column: x => x.RoleProfileId,
                        principalTable: "RoleProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleProfileSkills_Skills_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SkillHistory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    SkillId = table.Column<int>(type: "int", nullable: false),
                    OldLevel = table.Column<int>(type: "int", nullable: true),
                    NewLevel = table.Column<int>(type: "int", nullable: false),
                    ChangedByEmployeeId = table.Column<int>(type: "int", nullable: false),
                    ChangeType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ChangedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillHistory", x => x.Id);
                    table.CheckConstraint("CK_SkillHistory_NewLevel", "[NewLevel] BETWEEN 0 AND 5");
                    table.CheckConstraint("CK_SkillHistory_OldLevel", "[OldLevel] IS NULL OR [OldLevel] BETWEEN 0 AND 5");
                    table.ForeignKey(
                        name: "FK_SkillHistory_Employees_ChangedByEmployeeId",
                        column: x => x.ChangedByEmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SkillHistory_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SkillHistory_Skills_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "RoleProfiles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Junior Backend" },
                    { 2, "Senior Full-Stack" },
                    { 3, "AI Engineer" }
                });

            migrationBuilder.InsertData(
                table: "SkillCategories",
                columns: new[] { "Id", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Backend (.NET)", 1 },
                    { 2, "Frontend (React)", 2 },
                    { 3, "Data (SQL, EF Core)", 3 },
                    { 4, "Cloud & DevOps", 4 },
                    { 5, "AI Engineering", 5 }
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "CategoryId", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Language features, LINQ, generics, nullable reference types.", true, "C#" },
                    { 2, 1, "Minimal APIs, routing, middleware, validation, ProblemDetails.", true, "ASP.NET Core Web APIs" },
                    { 3, 1, "Dependency injection, layering, clean feature structure.", true, "Application design" },
                    { 4, 1, "xUnit, integration tests with WebApplicationFactory, test design.", true, ".NET testing" },
                    { 5, 1, "async/await, cancellation, profiling, memory use.", true, "Async and performance" },
                    { 6, 1, "Authentication, authorization policies, OWASP basics.", true, "API security" },
                    { 7, 2, "Types, generics, strict mode, typing API contracts.", true, "TypeScript" },
                    { 8, 2, "Components, hooks, state, rendering behaviour.", true, "React" },
                    { 9, 2, "TanStack Query, caching, mutations, error states.", true, "Data fetching and server state" },
                    { 10, 2, "Layout, responsive design, Tailwind utility classes.", true, "CSS and Tailwind" },
                    { 11, 2, "Semantic HTML, keyboard use, screen readers, WCAG.", true, "Accessibility" },
                    { 12, 2, "Vitest, Testing Library, testing user behaviour.", true, "Frontend testing" },
                    { 13, 3, "Joins, grouping, window functions, CTEs.", true, "SQL querying" },
                    { 14, 3, "Normalisation, keys, indexes, constraints.", true, "Database design" },
                    { 15, 3, "Modelling, configuration, querying, change tracking.", true, "EF Core" },
                    { 16, 3, "Execution plans, indexing strategy, N+1 problems.", true, "Query performance tuning" },
                    { 17, 3, "Schema migrations, safe data fixes, rollbacks.", true, "Migrations and data changes" },
                    { 18, 3, "Report queries, Power BI or similar tools.", true, "Reporting and BI" },
                    { 19, 4, "Hosting web apps and APIs, configuration, scaling.", true, "Azure App Service" },
                    { 20, 4, "Azure SQL, Storage accounts, Key Vault.", true, "Azure data and storage" },
                    { 21, 4, "GitHub Actions or Azure DevOps build and release.", true, "CI/CD pipelines" },
                    { 22, 4, "Images, Dockerfiles, compose, container basics.", true, "Docker" },
                    { 23, 4, "Application Insights, structured logs, alerts.", true, "Monitoring and logging" },
                    { 24, 4, "Bicep or Terraform.", true, "Infrastructure as code" },
                    { 25, 5, "Calling model APIs, streaming, tokens, cost and limits.", true, "LLM APIs" },
                    { 26, 5, "Writing and testing prompts and system instructions.", true, "Prompt design" },
                    { 27, 5, "Embeddings, vector search, chunking, grounding.", true, "Retrieval-augmented generation (RAG)" },
                    { 28, 5, "Tool calling, multi-step agents, MCP.", true, "Agents and tool use" },
                    { 29, 5, "Test sets, graders, measuring quality over time.", true, "LLM evaluation" },
                    { 30, 5, "Prompt injection, PII handling, responsible use.", true, "AI safety and data privacy" }
                });

            migrationBuilder.InsertData(
                table: "RoleProfileSkills",
                columns: new[] { "RoleProfileId", "SkillId", "TargetLevel" },
                values: new object[,]
                {
                    { 1, 1, 2 },
                    { 1, 2, 2 },
                    { 1, 4, 2 },
                    { 1, 13, 2 },
                    { 1, 15, 2 },
                    { 1, 21, 1 },
                    { 2, 1, 4 },
                    { 2, 2, 4 },
                    { 2, 3, 4 },
                    { 2, 4, 4 },
                    { 2, 6, 3 },
                    { 2, 7, 4 },
                    { 2, 8, 4 },
                    { 2, 9, 3 },
                    { 2, 14, 3 },
                    { 2, 15, 4 },
                    { 2, 21, 3 },
                    { 2, 22, 3 },
                    { 3, 1, 3 },
                    { 3, 2, 3 },
                    { 3, 25, 4 },
                    { 3, 26, 4 },
                    { 3, 27, 3 },
                    { 3, 28, 3 },
                    { 3, 29, 3 },
                    { 3, 30, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ExternalHrId",
                table: "Employees",
                column: "ExternalHrId",
                unique: true,
                filter: "[ExternalHrId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ManagerId",
                table: "Employees",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_RoleProfileId",
                table: "Employees",
                column: "RoleProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkills_ManagerId",
                table: "EmployeeSkills",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkills_SkillId",
                table: "EmployeeSkills",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkills_Status",
                table: "EmployeeSkills",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_RoleProfiles_Name",
                table: "RoleProfiles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoleProfileSkills_SkillId",
                table: "RoleProfileSkills",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillCategories_Name",
                table: "SkillCategories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillHistory_ChangedByEmployeeId",
                table: "SkillHistory",
                column: "ChangedByEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillHistory_EmployeeId_ChangedAt",
                table: "SkillHistory",
                columns: new[] { "EmployeeId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SkillHistory_SkillId",
                table: "SkillHistory",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_CategoryId_Name",
                table: "Skills",
                columns: new[] { "CategoryId", "Name" },
                unique: true);

            // SPEC.md: SkillHistory is append-only. Block UPDATE and DELETE in the database too,
            // so raw SQL or bulk updates cannot rewrite history either.
            migrationBuilder.Sql("""
                CREATE TRIGGER [dbo].[TR_SkillHistory_AppendOnly]
                ON [dbo].[SkillHistory]
                AFTER UPDATE, DELETE
                AS
                BEGIN
                    SET NOCOUNT ON;
                    IF EXISTS (SELECT 1 FROM deleted)
                        THROW 50001, 'SkillHistory is append-only: rows cannot be updated or deleted.', 1;
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS [dbo].[TR_SkillHistory_AppendOnly];");

            migrationBuilder.DropTable(
                name: "EmployeeSkills");

            migrationBuilder.DropTable(
                name: "RoleProfileSkills");

            migrationBuilder.DropTable(
                name: "SkillHistory");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "RoleProfiles");

            migrationBuilder.DropTable(
                name: "SkillCategories");
        }
    }
}
