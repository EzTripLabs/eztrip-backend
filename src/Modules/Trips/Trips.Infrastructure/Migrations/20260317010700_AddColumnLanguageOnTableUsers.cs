using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317010700)]
public class AddColumnLanguageOnTableUsers : Migration
{
	public override void Up()
	{
		if (!Schema.Table("users").Column("language").Exists())
		{
			Alter.Table("users")
				.AddColumn("language").AsString(8).NotNullable().WithDefaultValue("ptBR");
		}
	}

	public override void Down()
	{
		if (Schema.Table("users").Column("language").Exists())
		{
			Delete.Column("language").FromTable("users");
		}
	}
}
