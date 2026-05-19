using System.Data;
using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260428010000)]
public class AddEventIdToExpenses : Migration
{
	public override void Up()
	{
		if (!Schema.Table("expenses").Column("event_id").Exists())
		{
			Alter.Table("expenses")
				.AddColumn("event_id").AsGuid().Nullable();

			Create.ForeignKey("fk_expenses_event")
				.FromTable("expenses").ForeignColumn("event_id")
				.ToTable("events").PrimaryColumn("id")
				.OnDelete(Rule.SetNull);
		}
	}

	public override void Down()
	{
		if (Schema.Table("expenses").Constraint("fk_expenses_event").Exists())
			Delete.ForeignKey("fk_expenses_event").OnTable("expenses");

		if (Schema.Table("expenses").Column("event_id").Exists())
			Delete.Column("event_id").FromTable("expenses");
	}
}
