using System.Data;
using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260402011500)]
public class CreateTableEventParticipants : Migration
{
	public override void Up()
	{
		if (Schema.Table("event_participants").Exists() == false)
		{
			Create.Table("event_participants")
				.WithColumn("event_id").AsGuid().NotNullable()
				.WithColumn("user_id").AsGuid().NotNullable();

			Create.PrimaryKey("pk_event_participants")
				.OnTable("event_participants")
				.Columns("event_id", "user_id");

			Create.ForeignKey("fk_event_participants_events")
				.FromTable("event_participants").ForeignColumn("event_id")
				.ToTable("events").PrimaryColumn("id")
				.OnDelete(Rule.Cascade);

			Create.ForeignKey("fk_event_participants_users")
				.FromTable("event_participants").ForeignColumn("user_id")
				.ToTable("users").PrimaryColumn("id")
				.OnDelete(Rule.Cascade);
		}
	}

	public override void Down()
	{
		if (Schema.Table("event_participants").Exists())
			Delete.Table("event_participants");
	}
}
