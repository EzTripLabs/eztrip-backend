using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(0009)]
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
				.WithColumn("reviewed_at").AsDateTime().Nullable().WithDefault(SystemMethods.CurrentDateTime);
		}
	}

	public override void Down()
	{
		if (Schema.Table("access_requests").Exists())
			Delete.Table("access_requests");
	}
}

