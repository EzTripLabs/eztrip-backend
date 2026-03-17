using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317010100)]
public class CreateTableUsers : Migration
{
	public override void Down()
	{
		if (Schema.Table("users").Exists())
			Delete.Table("users");
	}

	public override void Up()
	{
		if (!Schema.Table("users").Exists())
		{
			Create.Table("users")
				.WithColumn("id").AsGuid().PrimaryKey()
				.WithColumn("name").AsString().NotNullable()
				.WithColumn("avatar_path").AsString().Nullable()
				.WithColumn("avatar_color").AsString(10).Nullable()
				.WithColumn("active").AsBoolean().NotNullable().WithDefaultValue(true)
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
				.WithColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);
		}
	}
}
