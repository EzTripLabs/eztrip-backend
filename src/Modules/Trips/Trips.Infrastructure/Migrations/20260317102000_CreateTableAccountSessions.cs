using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317102000)]
public class CreateTableAccountSessions : Migration
{
	public override void Up()
	{
		if (!Schema.Table("account_sessions").Exists())
		{
			Create.Table("account_sessions")
				.WithColumn("id").AsGuid().PrimaryKey()
				.WithColumn("account_id").AsGuid().ForeignKey("accounts", "id").NotNullable()
				.WithColumn("refresh_token_hash").AsString(128).NotNullable().Unique()
				.WithColumn("expires_at").AsDateTime().NotNullable()
				.WithColumn("revoked_at").AsDateTime().Nullable()
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
				.WithColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			Create.Index("IX_account_sessions_account_id")
				.OnTable("account_sessions")
				.OnColumn("account_id").Ascending();
		}
	}

	public override void Down()
	{
		if (Schema.Table("account_sessions").Exists())
			Delete.Table("account_sessions");
	}
}
