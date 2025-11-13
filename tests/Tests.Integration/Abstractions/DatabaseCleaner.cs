using System.Data;
using Dapper;

namespace Tests.Integration.Abstractions;

public static class DatabaseCleaner
{
	public static async Task ClearDatabaseAsync(IDbConnection connection)
	{
		var tables = await connection.QueryAsync<string>(
			"SELECT tablename FROM pg_tables WHERE schemaname = 'public' and tablename != 'VersionInfo';"
		);

		foreach (var table in tables)
		{
			await connection.ExecuteAsync($"TRUNCATE TABLE \"{table}\" RESTART IDENTITY CASCADE;");
		}
	}
}
