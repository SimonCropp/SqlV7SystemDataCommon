using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

// On net48, SqlDataReader implements IDbColumnSchemaGenerator from
// System.Data.Common which Microsoft.Data.SqlClient 7.0.0 no longer
// references transitively. This causes CS0012 at compile time.
// Workaround: <Reference Include="System.Data.Common" />
// https://github.com/dotnet/SqlClient/issues/4062
static class Program
{
    static async Task Main()
    {
        using (var connection = new SqlConnection("Server=(localdb)\\MSSQLLocalDB"))
        {
            await connection.OpenAsync();
            using (var command = new SqlCommand("select 1", connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    Console.WriteLine(reader.GetInt32(0));
                }
            }
        }
    }
}
