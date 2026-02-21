using System.Data;
using Dapper;

namespace Trips.Infrastructure.TypeHandlers;

public class UtcDateTimeHandler : SqlMapper.TypeHandler<DateTime>
{
	public override void SetValue(IDbDataParameter parameter, DateTime value)
		=> parameter.Value = value.ToUniversalTime();

	public override DateTime Parse(object value)
		=> DateTime.SpecifyKind((DateTime)value, DateTimeKind.Utc);
}
