using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317010300)]
public class CreateTripsTable : Migration
{
	public override void Up()
	{
		if (!Schema.Table("trips").Exists())
		{
			Create.Table("trips")
				.WithColumn("id").AsGuid().PrimaryKey()
				.WithColumn("name").AsString(200).NotNullable()
				.WithColumn("destination").AsString(255).NotNullable()
				.WithColumn("start_at").AsDateTime().NotNullable()
				.WithColumn("end_at").AsDateTime().NotNullable()
				.WithColumn("finished").AsBoolean().NotNullable().WithDefaultValue(false)
				.WithColumn("created_by").AsGuid().NotNullable()
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
				.WithColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			// foreign keys
			Create.ForeignKey("FK_trips_users")
				.FromTable("trips").ForeignColumn("created_by")
				.ToTable("users").PrimaryColumn("id");
		}
	}

	public override void Down()
	{
		if (Schema.Table("trips").Exists())
			Delete.Table("trips");
	}
}
