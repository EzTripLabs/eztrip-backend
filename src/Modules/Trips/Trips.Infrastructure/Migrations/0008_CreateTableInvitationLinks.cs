using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(0008)]
public class CreateTableInvitationLinks : Migration
{
	public override void Up()
	{
		if (!Schema.Table("invitation_links").Exists())
		{
			Create.Table("invitation_links")
				.WithColumn("id").AsGuid().NotNullable().PrimaryKey()
				.WithColumn("trip_id").AsGuid().NotNullable()
				.WithColumn("token_hash").AsString(255).Nullable()
				.WithColumn("expires_at").AsDateTime().NotNullable()
				.WithColumn("revoked").AsBoolean().NotNullable().WithDefaultValue(false)
				.WithColumn("created_by").AsGuid().NotNullable()
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime);
		}
	}

	public override void Down()
	{
		if (Schema.Table("invitation_links").Exists())
			Delete.Table("invitation_links");
	}
}

