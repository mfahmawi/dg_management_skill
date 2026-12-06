using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace SkillsMatrix.Api.Data;

public static class DbErrors
{
    /// <summary>SQL Server 2601/2627: a unique index or key was violated.</summary>
    public static bool IsUniqueViolation(this DbUpdateException ex)
        => ex.InnerException is SqlException { Number: 2601 or 2627 };
}
