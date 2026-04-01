using FluentMigrator;

[Migration(20260317011100)]
public class CreateEventsTable : Migration
{
	public override void Up()
	{
		Create.Table("events")
			.WithColumn("id").AsGuid().PrimaryKey()
			.WithColumn("trip_id").AsGuid().NotNullable()
			.WithColumn("start_at").AsDateTime().NotNullable()
			.WithColumn("end_at").AsDateTime().Nullable()
			.WithColumn("name").AsString().NotNullable()
			.WithColumn("address").AsString().Nullable()
			.WithColumn("description").AsCustom("TEXT").Nullable()
			.WithColumn("created_by").AsGuid().Nullable()
			.WithColumn("location_details").AsCustom("JSONB").Nullable()
			.WithColumn("created_at").AsDateTime().NotNullable()
			.WithColumn("updated_at").AsDateTime().NotNullable();

		Create.Table("event_participants")
			.WithColumn("event_id").AsGuid().NotNullable()
			.WithColumn("user_id").AsGuid().NotNullable();

		Create.PrimaryKey("PK_event_participants")
			.OnTable("event_participants")
			.Columns("event_id", "user_id");

		Create.ForeignKey("FK_event_participants_events")
			.FromTable("event_participants").ForeignColumn("event_id")
			.ToTable("events").PrimaryColumn("id")
			.OnDelete(System.Data.Rule.Cascade);

		Create.ForeignKey("FK_event_participants_users")
			.FromTable("event_participants").ForeignColumn("user_id")
			.ToTable("users").PrimaryColumn("id");
	}

	public override void Down()
	{
		Delete.Table("event_participants");
		Delete.Table("events");
	}
}
