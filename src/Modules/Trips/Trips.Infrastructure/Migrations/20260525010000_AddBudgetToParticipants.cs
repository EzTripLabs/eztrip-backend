using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260525010000)]
public class AddBudgetToParticipants : Migration
{
	public override void Up()
	{
		if (!Schema.Table("participants").Column("budget").Exists())
		{
			Alter.Table("participants")
				.AddColumn("budget").AsDecimal(18, 2).Nullable()
				.AddColumn("budget_currency").AsString(3).Nullable();
		}
	}

	public override void Down()
	{
		if (Schema.Table("participants").Column("budget_currency").Exists())
			Delete.Column("budget_currency").FromTable("participants");

		if (Schema.Table("participants").Column("budget").Exists())
			Delete.Column("budget").FromTable("participants");
	}
}
