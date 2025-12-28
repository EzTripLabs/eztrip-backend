using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(0004)]
public class CreateTripPermissionsTable : Migration
{
	public override void Up()
	{
		if (!Schema.Table("trip_permissions").Exists())
		{
			Create.Table("trip_permissions")
				.WithColumn("trip_id").AsGuid().NotNullable()
				.WithColumn("module").AsString(200).NotNullable()
				.WithColumn("value").AsString(50).NotNullable();

			// chave primária composta
			Create.PrimaryKey("PK_trip_permissions")
				.OnTable("trip_permissions")
				.Columns("trip_id", "module");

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
