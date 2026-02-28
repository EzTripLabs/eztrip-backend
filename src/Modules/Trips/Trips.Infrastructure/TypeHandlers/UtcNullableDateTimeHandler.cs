using System.Data;
using Dapper;

namespace Trips.Infrastructure.TypeHandlers;

public class UtcNullableDateTimeHandler : SqlMapper.TypeHandler<DateTime?>
{
	public override void SetValue(IDbDataParameter parameter, DateTime? value)
	{
		if (value.HasValue)
		{
			parameter.Value = value.Value.ToUniversalTime();
		}
		else
		{
			parameter.Value = DBNull.Value;
		}
	}

	public override DateTime? Parse(object value)
	{
		if (value == null || value is DBNull)
		{
			return null;
		}

		var dateValue = (DateTime)value;
		return DateTime.SpecifyKind(dateValue, DateTimeKind.Utc);
	}
}
