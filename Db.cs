using Microsoft.Data.SqlClient;

namespace StudentManagementSystem;

internal static class Db
{
    // Change this if your SQL Server instance has a different name.
    // Common options: (localdb)\\MSSQLLocalDB, .\\SQLEXPRESS, localhost
    internal const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Integrated Security=True;TrustServerCertificate=True;";

    internal static SqlConnection GetConnection() => new(ConnectionString);
}
