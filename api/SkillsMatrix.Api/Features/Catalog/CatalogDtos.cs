using System.ComponentModel.DataAnnotations;

namespace SkillsMatrix.Api.Features.Catalog;

public sealed record CategoryResponse(int Id, string Name, int SortOrder, int ActiveSkillCount, int TotalSkillCount);

public sealed record CategoryRequest(
    [property: Required, StringLength(100, MinimumLength = 1)] string Name,
    [property: Range(0, 1000)] int SortOrder);

public sealed record SkillResponse(int Id, int CategoryId, string CategoryName, string Name, string? Description, bool IsActive);

public sealed record CreateSkillRequest(
    [property: Range(1, int.MaxValue)] int CategoryId,
    [property: Required, StringLength(100, MinimumLength = 1)] string Name,
    [property: StringLength(500)] string? Description);

public sealed record UpdateSkillRequest(
    [property: Range(1, int.MaxValue)] int CategoryId,
    [property: Required, StringLength(100, MinimumLength = 1)] string Name,
    [property: StringLength(500)] string? Description,
    bool IsActive);
