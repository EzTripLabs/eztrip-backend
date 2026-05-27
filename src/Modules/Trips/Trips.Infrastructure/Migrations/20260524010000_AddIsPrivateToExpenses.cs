using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260524010000)]
public class AddIsPrivateToExpenses : Migration
{
	public override void Up()
	{
		if (!Schema.Table("expenses").Column("is_private").Exists())
		{
			Alter.Table("expenses")
				.AddColumn("is_private").AsBoolean().NotNullable().WithDefaultValue(false);
		}
	}

	public override void Down()
	{
		if (Schema.Table("expenses").Column("is_private").Exists())
			Delete.Column("is_private").FromTable("expenses");
	}
}
