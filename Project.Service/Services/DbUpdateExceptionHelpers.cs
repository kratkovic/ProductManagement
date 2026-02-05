using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Project.Service.Services;

public static class DbUpdateExceptionHelpers
{
    public static bool IsUniqueViolation(DbUpdateException ex)
    {
        // SQL Server
        if (ex.InnerException is SqlException sqlEx)
            return sqlEx.Number is 2601 or 2627;

        // SQLite
        if (ex.InnerException is SqliteException sqliteEx)
            return sqliteEx.SqliteErrorCode == 19; // SQLITE_CONSTRAINT

        return false;
    }
}