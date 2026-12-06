using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using SkillsMatrix.Api.Auth;
using SkillsMatrix.Api.Data;
using SkillsMatrix.Api.Data.Entities;
using System.Security.Claims;

namespace SkillsMatrix.Api.Features.Catalog;

/// <summary>Skill catalog (SPEC.md screen 1): everyone reads, Admins change.</summary>
public static class CatalogEndpoints
{
    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        var categories = app.MapGroup("/api/categories").WithTags("Catalog").RequireAuthorization(Policies.Engineer);
        categories.MapGet("/", ListCategories).WithName("ListCategories");
        categories.MapPost("/", CreateCategory).WithName("CreateCategory").RequireAuthorization(Policies.Admin);
        categories.MapPut("/{id:int}", UpdateCategory).WithName("UpdateCategory").RequireAuthorization(Policies.Admin);
        categories.MapDelete("/{id:int}", DeleteCategory).WithName("DeleteCategory").RequireAuthorization(Policies.Admin);

        var skills = app.MapGroup("/api/skills").WithTags("Catalog").RequireAuthorization(Policies.Engineer);
        skills.MapGet("/", ListSkills).WithName("ListSkills");
        skills.MapPost("/", CreateSkill).WithName("CreateSkill").RequireAuthorization(Policies.Admin);
        skills.MapPut("/{id:int}", UpdateSkill).WithName("UpdateSkill").RequireAuthorization(Policies.Admin);
        skills.MapDelete("/{id:int}", DeactivateSkill).WithName("DeactivateSkill").RequireAuthorization(Policies.Admin);

        return app;
    }

    private static async Task<Ok<List<CategoryResponse>>> ListCategories(AppDbContext db, CancellationToken ct)
    {
        var list = await db.SkillCategories.AsNoTracking()
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.SortOrder, c.Skills.Count(s => s.IsActive), c.Skills.Count))
            .ToListAsync(ct);
        return TypedResults.Ok(list);
    }

    private static async Task<Results<Created<CategoryResponse>, ProblemHttpResult>> CreateCategory(
        CategoryRequest request, AppDbContext db, CancellationToken ct)
    {
        var name = request.Name.Trim();
        if (await db.SkillCategories.AnyAsync(c => c.Name == name, ct))
        {
            return DuplicateCategory(name);
        }

        var category = new SkillCategory { Name = name, SortOrder = request.SortOrder };
        db.SkillCategories.Add(category);
        if (!await TrySaveAsync(db, ct))
        {
            return DuplicateCategory(name);
        }

        return TypedResults.Created($"/api/categories/{category.Id}", new CategoryResponse(category.Id, category.Name, category.SortOrder, 0, 0));
    }

    private static async Task<Results<Ok<CategoryResponse>, NotFound, ProblemHttpResult>> UpdateCategory(
        int id, CategoryRequest request, AppDbContext db, CancellationToken ct)
    {
        var category = await db.SkillCategories.Include(c => c.Skills).SingleOrDefaultAsync(c => c.Id == id, ct);
        if (category is null)
        {
            return TypedResults.NotFound();
        }

        var name = request.Name.Trim();
        if (await db.SkillCategories.AnyAsync(c => c.Name == name && c.Id != id, ct))
        {
            return DuplicateCategory(name);
        }

        category.Name = name;
        category.SortOrder = request.SortOrder;
        if (!await TrySaveAsync(db, ct))
        {
            return DuplicateCategory(name);
        }

        return TypedResults.Ok(new CategoryResponse(category.Id, category.Name, category.SortOrder,
            category.Skills.Count(s => s.IsActive), category.Skills.Count));
    }

    /// <summary>Only an empty category can be deleted. Skills are never hard-deleted (SPEC.md rule 9).</summary>
    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> DeleteCategory(int id, AppDbContext db, CancellationToken ct)
    {
        var category = await db.SkillCategories.SingleOrDefaultAsync(c => c.Id == id, ct);
        if (category is null)
        {
            return TypedResults.NotFound();
        }

        if (await db.Skills.AnyAsync(s => s.CategoryId == id, ct))
        {
            return TypedResults.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Category is not empty",
                detail: "Move its skills to another category first. Skills are hidden, never deleted, so they keep their history.");
        }

        db.SkillCategories.Remove(category);
        await db.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<List<SkillResponse>>, ForbidHttpResult>> ListSkills(
        int? categoryId, bool? includeInactive, ClaimsPrincipal user, IAuthorizationService authorization,
        AppDbContext db, CancellationToken ct)
    {
        // Hidden skills (rule 8) are for Admins only.
        if (includeInactive == true && !(await authorization.AuthorizeAsync(user, Policies.Admin)).Succeeded)
        {
            return TypedResults.Forbid();
        }

        var query = db.Skills.AsNoTracking();
        if (includeInactive != true)
        {
            query = query.Where(s => s.IsActive);
        }
        if (categoryId is not null)
        {
            query = query.Where(s => s.CategoryId == categoryId);
        }

        var list = await query
            .OrderBy(s => s.Category!.SortOrder).ThenBy(s => s.Name)
            .Select(s => new SkillResponse(s.Id, s.CategoryId, s.Category!.Name, s.Name, s.Description, s.IsActive))
            .ToListAsync(ct);
        return TypedResults.Ok(list);
    }

    private static async Task<Results<Created<SkillResponse>, ValidationProblem, ProblemHttpResult>> CreateSkill(
        CreateSkillRequest request, AppDbContext db, CancellationToken ct)
    {
        var category = await db.SkillCategories.AsNoTracking().SingleOrDefaultAsync(c => c.Id == request.CategoryId, ct);
        if (category is null)
        {
            return UnknownCategory();
        }

        var name = request.Name.Trim();
        if (await db.Skills.AnyAsync(s => s.CategoryId == request.CategoryId && s.Name == name, ct))
        {
            return DuplicateSkill(name, category.Name);
        }

        var skill = new Skill { CategoryId = request.CategoryId, Name = name, Description = Clean(request.Description) };
        db.Skills.Add(skill);
        if (!await TrySaveAsync(db, ct))
        {
            return DuplicateSkill(name, category.Name);
        }

        return TypedResults.Created($"/api/skills/{skill.Id}",
            new SkillResponse(skill.Id, skill.CategoryId, category.Name, skill.Name, skill.Description, skill.IsActive));
    }

    /// <summary>Edit, move to another category, or hide/show (IsActive).</summary>
    private static async Task<Results<Ok<SkillResponse>, NotFound, ValidationProblem, ProblemHttpResult>> UpdateSkill(
        int id, UpdateSkillRequest request, AppDbContext db, CancellationToken ct)
    {
        var skill = await db.Skills.SingleOrDefaultAsync(s => s.Id == id, ct);
        if (skill is null)
        {
            return TypedResults.NotFound();
        }

        var category = await db.SkillCategories.AsNoTracking().SingleOrDefaultAsync(c => c.Id == request.CategoryId, ct);
        if (category is null)
        {
            return UnknownCategory();
        }

        var name = request.Name.Trim();
        if (await db.Skills.AnyAsync(s => s.CategoryId == request.CategoryId && s.Name == name && s.Id != id, ct))
        {
            return DuplicateSkill(name, category.Name);
        }

        skill.CategoryId = request.CategoryId;
        skill.Name = name;
        skill.Description = Clean(request.Description);
        skill.IsActive = request.IsActive;
        if (!await TrySaveAsync(db, ct))
        {
            return DuplicateSkill(name, category.Name);
        }

        return TypedResults.Ok(new SkillResponse(skill.Id, skill.CategoryId, category.Name, skill.Name, skill.Description, skill.IsActive));
    }

    /// <summary>Soft delete (SPEC.md rules 8 and 9): hides the skill from rating, keeps ratings and history.</summary>
    private static async Task<Results<NoContent, NotFound>> DeactivateSkill(int id, AppDbContext db, CancellationToken ct)
    {
        var skill = await db.Skills.SingleOrDefaultAsync(s => s.Id == id, ct);
        if (skill is null)
        {
            return TypedResults.NotFound();
        }

        skill.IsActive = false;
        await db.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    /// <summary>Saves; returns false if a unique index was hit by a concurrent change.</summary>
    private static async Task<bool> TrySaveAsync(AppDbContext db, CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return false;
        }
    }

    private static ValidationProblem UnknownCategory()
        => TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["categoryId"] = ["Category does not exist."] });

    private static ProblemHttpResult DuplicateCategory(string name)
        => TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: "Duplicate category",
            detail: $"A category named '{name}' already exists.");

    private static ProblemHttpResult DuplicateSkill(string name, string category)
        => TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: "Duplicate skill",
            detail: $"'{category}' already has a skill named '{name}'.");
}
