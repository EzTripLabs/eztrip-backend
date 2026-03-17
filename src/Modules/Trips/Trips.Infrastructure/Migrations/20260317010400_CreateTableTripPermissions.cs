using FluentMigrator;
using Trips.Infrastructure.Extensions;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317010400)]
public class CreateTripPermissionsTable : Migration
{
	public override void Up()
	{
		if (!Schema.Table("trip_permissions").Exists())
		{
			Create.Table("trip_permissions")
				.WithColumn("trip_id").AsGuid().PrimaryKey().NotNullable()
				.WithColumn("permissions").AsJson().NotNullable().WithDefaultValue("[]");

			// foreign key
			Create.ForeignKey("FK_trip_permissions_trips")
				.FromTable("trip_permissions").ForeignColumn("trip_id")
				.ToTable("trips").PrimaryColumn("id");
		}
	}

	public override void Down()
	{
		if (Schema.Table("trip_permissions").Exists())
			Delete.Table("trip_permissions");
	}
}
