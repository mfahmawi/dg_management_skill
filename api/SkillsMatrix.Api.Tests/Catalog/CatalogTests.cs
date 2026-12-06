using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillsMatrix.Api.Data.Entities;
using SkillsMatrix.Api.Features.Catalog;
using SkillsMatrix.Api.Tests.Infrastructure;

namespace SkillsMatrix.Api.Tests.Catalog;

[Collection(CatalogCollection.Name)]
public sealed class CatalogTests(ApiFactory factory)
{
    private static string Unique(string prefix) => $"{prefix} {Guid.NewGuid():N}"[..(prefix.Length + 9)];

    private Task<HttpClient> Admin() => factory.CreateClientAsAsync(SeedPeople.Admin);
    private Task<HttpClient> Engineer() => factory.CreateClientAsAsync(SeedPeople.Engineer);
    private Task<HttpClient> Manager() => factory.CreateClientAsAsync(SeedPeople.Manager);

    private async Task<CategoryResponse> CreateCategoryAsync(HttpClient admin, string? name = null)
    {
        var response = await admin.PostAsJsonAsync("/api/categories", new CategoryRequest(name ?? Unique("Cat"), 50));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CategoryResponse>())!;
    }

    private async Task<SkillResponse> CreateSkillAsync(HttpClient admin, int categoryId, string? name = null)
    {
        var response = await admin.PostAsJsonAsync("/api/skills", new CreateSkillRequest(categoryId, name ?? Unique("Skill"), "desc"));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<SkillResponse>())!;
    }

    // ---------- categories ----------

    [Fact]
    public async Task Engineer_can_list_categories_in_sort_order()
    {
        var list = await (await Engineer()).GetFromJsonAsync<List<CategoryResponse>>("/api/categories");

        Assert.NotNull(list);
        Assert.Equal("Backend (.NET)", list[0].Name);
        Assert.Equal(6, list[0].ActiveSkillCount);
        Assert.Equal(list.OrderBy(c => c.SortOrder).Select(c => c.Id), list.Select(c => c.Id));
    }

    [Fact]
    public async Task Anonymous_cannot_list_categories()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync("/api/categories")).StatusCode);
    }

    [Fact]
    public async Task Admin_creates_category()
    {
        var admin = await Admin();
        var name = Unique("Testing");

        var created = await CreateCategoryAsync(admin, "  " + name + "  ");

        Assert.Equal(name, created.Name); // trimmed
        var list = await admin.GetFromJsonAsync<List<CategoryResponse>>("/api/categories");
        Assert.Contains(list!, c => c.Id == created.Id);
    }

    [Fact]
    public async Task Engineer_and_manager_cannot_change_categories()
    {
        foreach (var client in new[] { await Engineer(), await Manager() })
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/categories", new CategoryRequest("X", 1))).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PutAsJsonAsync("/api/categories/1", new CategoryRequest("X", 1))).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.DeleteAsync("/api/categories/1")).StatusCode);
        }
    }

    [Fact]
    public async Task Category_with_empty_name_is_400()
    {
        var response = await (await Admin()).PostAsJsonAsync("/api/categories", new { name = "", sortOrder = 1 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotEmpty(problem!.Errors);
    }

    [Fact]
    public async Task Duplicate_category_name_is_409()
    {
        var response = await (await Admin()).PostAsJsonAsync("/api/categories", new CategoryRequest("Backend (.NET)", 9));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Admin_renames_and_reorders_category()
    {
        var admin = await Admin();
        var created = await CreateCategoryAsync(admin);
        var newName = Unique("Renamed");

        var response = await admin.PutAsJsonAsync($"/api/categories/{created.Id}", new CategoryRequest(newName, 99));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<CategoryResponse>();
        Assert.Equal(newName, updated!.Name);
        Assert.Equal(99, updated.SortOrder);
    }

    [Fact]
    public async Task Update_unknown_category_is_404()
    {
        var response = await (await Admin()).PutAsJsonAsync("/api/categories/99999", new CategoryRequest("X", 1));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Admin_deletes_empty_category()
    {
        var admin = await Admin();
        var created = await CreateCategoryAsync(admin);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/categories/{created.Id}")).StatusCode);
        var list = await admin.GetFromJsonAsync<List<CategoryResponse>>("/api/categories");
        Assert.DoesNotContain(list!, c => c.Id == created.Id);
    }

    [Fact]
    public async Task Deleting_category_with_skills_is_409_even_if_all_hidden()
    {
        var admin = await Admin();
        var category = await CreateCategoryAsync(admin);
        var skill = await CreateSkillAsync(admin, category.Id);
        await admin.DeleteAsync($"/api/skills/{skill.Id}");

        var response = await admin.DeleteAsync($"/api/categories/{category.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // ---------- skills ----------

    [Fact]
    public async Task Engineer_lists_active_skills_with_category_names()
    {
        var skills = await (await Engineer()).GetFromJsonAsync<List<SkillResponse>>("/api/skills?categoryId=5");

        Assert.NotNull(skills);
        Assert.Equal(6, skills.Count);
        Assert.All(skills, s => Assert.Equal("AI Engineering", s.CategoryName));
    }

    [Fact]
    public async Task Hidden_skills_are_only_listed_for_admins_who_ask()
    {
        var admin = await Admin();
        var category = await CreateCategoryAsync(admin);
        var skill = await CreateSkillAsync(admin, category.Id);
        await admin.DeleteAsync($"/api/skills/{skill.Id}");

        var normal = await admin.GetFromJsonAsync<List<SkillResponse>>($"/api/skills?categoryId={category.Id}");
        var all = await admin.GetFromJsonAsync<List<SkillResponse>>($"/api/skills?categoryId={category.Id}&includeInactive=true");
        var engineerAsks = await (await Engineer()).GetAsync("/api/skills?includeInactive=true");

        Assert.Empty(normal!);
        Assert.Single(all!, s => s.Id == skill.Id && !s.IsActive);
        Assert.Equal(HttpStatusCode.Forbidden, engineerAsks.StatusCode);
    }

    [Fact]
    public async Task Anonymous_cannot_list_skills()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync("/api/skills")).StatusCode);
    }

    [Fact]
    public async Task Admin_creates_skill()
    {
        var admin = await Admin();

        var created = await CreateSkillAsync(admin, 1, Unique("gRPC"));

        Assert.True(created.IsActive);
        Assert.Equal("Backend (.NET)", created.CategoryName);
    }

    [Fact]
    public async Task Engineer_and_manager_cannot_change_skills()
    {
        foreach (var client in new[] { await Engineer(), await Manager() })
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/skills", new CreateSkillRequest(1, "X", null))).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PutAsJsonAsync("/api/skills/1", new UpdateSkillRequest(1, "X", null, true))).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.DeleteAsync("/api/skills/1")).StatusCode);
        }
    }

    [Fact]
    public async Task Skill_with_too_long_name_is_400()
    {
        var response = await (await Admin()).PostAsJsonAsync("/api/skills", new CreateSkillRequest(1, new string('x', 101), null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Skill_in_unknown_category_is_400()
    {
        var response = await (await Admin()).PostAsJsonAsync("/api/skills", new CreateSkillRequest(99999, "X", null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("categoryId", problem!.Errors.Keys);
    }

    [Fact]
    public async Task Duplicate_skill_in_same_category_is_409_but_other_category_is_fine()
    {
        var admin = await Admin();

        var duplicate = await admin.PostAsJsonAsync("/api/skills", new CreateSkillRequest(1, "C#", null));
        var otherCategory = await CreateCategoryAsync(admin);
        await CreateSkillAsync(admin, otherCategory.Id, "C#");

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task Admin_edits_moves_and_reactivates_skill()
    {
        var admin = await Admin();
        var from = await CreateCategoryAsync(admin);
        var to = await CreateCategoryAsync(admin);
        var skill = await CreateSkillAsync(admin, from.Id);
        await admin.DeleteAsync($"/api/skills/{skill.Id}");

        var response = await admin.PutAsJsonAsync($"/api/skills/{skill.Id}", new UpdateSkillRequest(to.Id, "Renamed", "  new text ", true));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<SkillResponse>();
        Assert.Equal(to.Id, updated!.CategoryId);
        Assert.Equal("Renamed", updated.Name);
        Assert.Equal("new text", updated.Description);
        Assert.True(updated.IsActive);
    }

    [Fact]
    public async Task Update_unknown_skill_is_404()
    {
        var response = await (await Admin()).PutAsJsonAsync("/api/skills/99999", new UpdateSkillRequest(1, "X", null, true));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Deleting_a_skill_hides_it_but_keeps_ratings_and_history()
    {
        var admin = await Admin();
        var category = await CreateCategoryAsync(admin);
        var skill = await CreateSkillAsync(admin, category.Id);
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;
        var karim = await db.Employees.SingleAsync(e => e.Email == SeedPeople.Engineer);
        db.EmployeeSkills.Add(new EmployeeSkill { EmployeeId = karim.Id, SkillId = skill.Id, SelfLevel = 2, SelfRatedAt = DateTimeOffset.UtcNow });
        db.SkillHistory.Add(new SkillHistory
        {
            EmployeeId = karim.Id, SkillId = skill.Id, NewLevel = 2, ChangedByEmployeeId = karim.Id,
            ChangeType = ChangeType.Self, ChangedAt = DateTimeOffset.UtcNow,
        });
        await db.SaveChangesAsync();

        var response = await admin.DeleteAsync($"/api/skills/{skill.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var stored = await db.Skills.AsNoTracking().SingleAsync(s => s.Id == skill.Id);
        Assert.False(stored.IsActive);
        Assert.True(await db.EmployeeSkills.AnyAsync(es => es.SkillId == skill.Id));
        Assert.True(await db.SkillHistory.AnyAsync(h => h.SkillId == skill.Id));
    }

    [Fact]
    public async Task Delete_unknown_skill_is_404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await (await Admin()).DeleteAsync("/api/skills/99999")).StatusCode);
    }
}
