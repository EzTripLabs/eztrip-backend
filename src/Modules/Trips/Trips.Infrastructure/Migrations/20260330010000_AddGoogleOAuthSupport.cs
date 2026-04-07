using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260330010000)]
public class AddGoogleOAuthSupport : Migration
{
	public override void Up()
	{
		Alter.Table("accounts")
			.AlterColumn("password_hash").AsString(255).Nullable();

		if (!Schema.Table("external_identities").Exists())
		{
			Create.Table("external_identities")
				.WithColumn("id").AsGuid().PrimaryKey()
				.WithColumn("user_id").AsGuid().NotNullable().ForeignKey("users", "id").Unique()
				.WithColumn("provider").AsString(50).NotNullable()
				.WithColumn("provider_subject").AsString(255).NotNullable()
				.WithColumn("email").AsString(150).NotNullable()
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			Create.Index("ix_external_identities_provider_subject")
				.OnTable("external_identities")
				.OnColumn("provider").Ascending()
				.OnColumn("provider_subject").Ascending()
				.WithOptions()
				.Unique();
		}
	}

	public override void Down()
	{
		if (Schema.Table("external_identities").Exists())
		{
			Delete.Index("ix_external_identities_provider_subject").OnTable("external_identities");
			Delete.Table("external_identities");
		}

		Alter.Table("accounts")
			.AlterColumn("password_hash").AsString(255).NotNullable();
	}
}
