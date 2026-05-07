using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260507010000)]
public class AddDeletedAtToTrips : Migration
{
	public override void Up()
	{
		if (Schema.Table("trips").Column("deleted_at").Exists() is false)
		{
			Alter.Table("trips")
				.AddColumn("deleted_at")
				.AsDateTime()
				.Nullable();
		}
	}

	public override void Down()
	{
		if (Schema.Table("trips").Column("deleted_at").Exists())
		{
			Delete.Column("deleted_at").FromTable("trips");
		}
	}
}
