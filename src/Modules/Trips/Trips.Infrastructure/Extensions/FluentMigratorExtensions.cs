using FluentMigrator.Builders.Create.Table;
using FluentMigrator.Builders.Alter.Table;

namespace Trips.Infrastructure.Extensions;

public static class JsonExtensions
{
	#region CREATE TABLE
	public static ICreateTableColumnOptionOrWithColumnSyntax AsJson(
		this ICreateTableColumnAsTypeSyntax column)
	{
		return column.AsCustom("jsonb");
	}
	#endregion


	#region ALTER TABLE
	public static IAlterTableColumnOptionOrAddColumnOrAlterColumnSyntax AsJson(
		this IAlterTableColumnAsTypeSyntax column)
	{
		return column.AsCustom("jsonb");
	}
	#endregion
}
