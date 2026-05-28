using System.Data;
using System.Data.Common;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace EzTrip.Api.HealthChecks;

public class PostgresHealthCheck : IHealthCheck
{
	private readonly IDbConnection connection;

	public PostgresHealthCheck(IDbConnection connection) => this.connection = connection;

	public async Task<HealthCheckResult> CheckHealthAsync(
		HealthCheckContext context,
		CancellationToken cancellationToken = default)
	{
		try
		{
			var dbConnection = (DbConnection)connection;
			using var cmd = dbConnection.CreateCommand();
			cmd.CommandText = "SELECT 1";

			await dbConnection.OpenAsync(cancellationToken);
			await cmd.ExecuteScalarAsync(cancellationToken);

			return HealthCheckResult.Healthy();
		}
		catch (Exception ex)
		{
			return HealthCheckResult.Unhealthy("PostgreSQL is not reachable", ex);
		}
		finally
		{
			if (connection.State == ConnectionState.Open)
				connection.Close();
		}
	}
}
