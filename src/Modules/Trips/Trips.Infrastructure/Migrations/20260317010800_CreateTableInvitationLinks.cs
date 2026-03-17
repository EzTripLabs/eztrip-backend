using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317010800)]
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
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			// foreign keys
			Create.ForeignKey("FK_invitation_links_trips")
				.FromTable("invitation_links").ForeignColumn("trip_id")
				.ToTable("trips").PrimaryColumn("id");

			Create.ForeignKey("FK_invitation_links_users")
				.FromTable("invitation_links").ForeignColumn("created_by")
				.ToTable("users").PrimaryColumn("id");
		}
	}

	public override void Down()
	{
		if (Schema.Table("invitation_links").Exists())
			Delete.Table("invitation_links");
	}
}

