using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317103000)]
public class CreateTableAccountActionTokens : Migration
{
	public override void Up()
	{
		if (!Schema.Table("account_action_tokens").Exists())
		{
			Create.Table("account_action_tokens")
				.WithColumn("id").AsGuid().PrimaryKey()
				.WithColumn("account_id").AsGuid().ForeignKey("accounts", "id").NotNullable()
				.WithColumn("token_hash").AsString(128).NotNullable().Unique()
				.WithColumn("type").AsString(50).NotNullable()
				.WithColumn("expires_at").AsDateTime().NotNullable()
				.WithColumn("used_at").AsDateTime().Nullable()
				.WithColumn("revoked_at").AsDateTime().Nullable()
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
				.WithColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			Create.Index("IX_account_action_tokens_account_id_type")
				.OnTable("account_action_tokens")
				.OnColumn("account_id").Ascending()
				.OnColumn("type").Ascending();
		}
	}

	public override void Down()
	{
		if (Schema.Table("account_action_tokens").Exists())
			Delete.Table("account_action_tokens");
	}
}
