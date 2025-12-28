using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(0006)]
public class CreateParticipantPermissionsTable : Migration
{
	public override void Up()
	{
		if (!Schema.Table("participant_permissions").Exists())
		{
			Create.Table("participant_permissions")
				.WithColumn("trip_id").AsGuid().NotNullable()
				.WithColumn("user_id").AsGuid().NotNullable()
				.WithColumn("module").AsString(100).NotNullable()
				.WithColumn("value").AsString(50).NotNullable();

			// chave primária composta
			Create.PrimaryKey("PK_participant_permissions")
				.OnTable("participant_permissions")
				.Columns("trip_id", "user_id", "module");

			// foreign keys
			Create.ForeignKey("FK_participant_permissions_participants")
				.FromTable("participant_permissions").ForeignColumns("trip_id", "user_id")
				.ToTable("participants").PrimaryColumns("trip_id", "user_id");
		}
	}

	public override void Down()
	{
		if (Schema.Table("participant_permissions").Exists())
			Delete.Table("participant_permissions");
	}
}

