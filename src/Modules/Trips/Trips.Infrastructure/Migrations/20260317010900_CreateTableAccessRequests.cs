using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317010900)]
public class CreateTableAccessRequests : Migration
{
	public override void Up()
	{
		if (!Schema.Table("access_requests").Exists())
		{
			Create.Table("access_requests")
				.WithColumn("id").AsGuid().NotNullable().PrimaryKey()
				.WithColumn("trip_id").AsGuid().NotNullable()
				.WithColumn("invitation_link_id").AsGuid().NotNullable()
				.WithColumn("requester_id").AsGuid().NotNullable()
				.WithColumn("requested_at").AsDateTime().NotNullable()
				.WithColumn("status").AsInt16().NotNullable()
				.WithColumn("reviewed_by").AsGuid().Nullable()
				.WithColumn("reviewed_at").AsDateTime().Nullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			// foreign keys
			Create.ForeignKey("FK_access_requests_trips")
				.FromTable("access_requests").ForeignColumn("trip_id")
				.ToTable("trips").PrimaryColumn("id");

			Create.ForeignKey("FK_access_requests_invitation_links")
				.FromTable("access_requests").ForeignColumn("invitation_link_id")
				.ToTable("invitation_links").PrimaryColumn("id");

			Create.ForeignKey("FK_access_requests_requester_id")
				.FromTable("access_requests").ForeignColumn("requester_id")
				.ToTable("users").PrimaryColumn("id");

			Create.ForeignKey("FK_access_requests_reviewed_by")
				.FromTable("access_requests").ForeignColumn("reviewed_by")
				.ToTable("users").PrimaryColumn("id");
		}
	}

	public override void Down()
	{
		if (Schema.Table("access_requests").Exists())
			Delete.Table("access_requests");
	}
}

