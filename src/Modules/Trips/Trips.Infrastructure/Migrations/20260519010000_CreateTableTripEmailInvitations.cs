using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260519010000)]
public class CreateTableTripEmailInvitations : Migration
{
	private const string TABLE_NAME = "email_invitations";

	public override void Up()
	{
		if (!Schema.Table(TABLE_NAME).Exists())
		{
			Create.Table(TABLE_NAME)
				.WithColumn("id").AsGuid().NotNullable().PrimaryKey()
				.WithColumn("trip_id").AsGuid().NotNullable()
				.WithColumn("inviter_id").AsGuid().NotNullable()
				.WithColumn("email").AsString(255).NotNullable()
				.WithColumn("token_hash").AsString(255).NotNullable()
				.WithColumn("accepted_at").AsDateTime().Nullable()
				.WithColumn("revoked_at").AsDateTime().Nullable()
				.WithColumn("expires_at").AsDateTime().NotNullable()
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			Create.ForeignKey("FK_email_invitations_trips")
				.FromTable(TABLE_NAME).ForeignColumn("trip_id")
				.ToTable("trips").PrimaryColumn("id");

			Create.ForeignKey("FK_email_invitations_users")
				.FromTable(TABLE_NAME).ForeignColumn("inviter_id")
				.ToTable("users").PrimaryColumn("id");
		}
	}

	public override void Down()
	{
		if (Schema.Table(TABLE_NAME).Exists())
			Delete.Table(TABLE_NAME);
	}
}
