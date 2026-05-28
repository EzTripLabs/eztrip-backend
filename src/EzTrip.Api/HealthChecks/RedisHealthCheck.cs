using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace EzTrip.Api.HealthChecks;

public class RedisHealthCheck : IHealthCheck
{
	private readonly IConnectionMultiplexer multiplexer;

	public RedisHealthCheck(IConnectionMultiplexer multiplexer) => this.multiplexer = multiplexer;

	public async Task<HealthCheckResult> CheckHealthAsync(
		HealthCheckContext context,
		CancellationToken cancellationToken = default)
	{
		try
		{
			var db = multiplexer.GetDatabase();
			await db.PingAsync();

			return HealthCheckResult.Healthy();
		}
		catch (Exception ex)
		{
			return HealthCheckResult.Unhealthy("Valkey/Redis is not reachable", ex);
		}
	}
}
