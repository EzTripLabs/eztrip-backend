using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317101000)]
public class AddAccountSecurityState : Migration
{
	public override void Up()
	{
		if (Schema.Table("accounts").Exists())
		{
			if (!Schema.Table("accounts").Column("email_verified_at").Exists())
			{
				Alter.Table("accounts")
					.AddColumn("email_verified_at").AsDateTime().Nullable();
			}

			if (!Schema.Table("accounts").Column("password_changed_at").Exists())
			{
				Alter.Table("accounts")
					.AddColumn("password_changed_at").AsDateTime().Nullable();
			}
		}
	}

	public override void Down()
	{
		if (Schema.Table("accounts").Exists())
		{
			if (Schema.Table("accounts").Column("password_changed_at").Exists())
				Delete.Column("password_changed_at").FromTable("accounts");

			if (Schema.Table("accounts").Column("email_verified_at").Exists())
				Delete.Column("email_verified_at").FromTable("accounts");
		}
	}
}
