using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317010200)]
public class CreateTableAccounts : Migration
{
	public override void Down()
	{
		if (Schema.Table("accounts").Exists())
			Delete.Table("accounts");
	}

	public override void Up()
	{
		if (!Schema.Table("accounts").Exists())
		{
			Create.Table("accounts")
				.WithColumn("id").AsGuid().PrimaryKey()
				.WithColumn("user_id").AsGuid().ForeignKey("users", "id").NotNullable().Unique() // garante 1:1 entre account e user
				.WithColumn("email").AsString(150).NotNullable().Unique()
				.WithColumn("password_hash").AsString(255).NotNullable()
				.WithColumn("refresh_token").AsString(255).Nullable()
				.WithColumn("refresh_token_expires_at").AsDateTime().Nullable()
				.WithColumn("active").AsBoolean().NotNullable().WithDefaultValue(true)
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
				.WithColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);
		}
	}
}
