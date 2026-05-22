using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317010500)]
public class CreateParticipantsTable : Migration
{
	public override void Up()
	{
		if (!Schema.Table("participants").Exists())
		{
			Create.Table("participants")
				.WithColumn("trip_id").AsGuid().NotNullable()
				.WithColumn("user_id").AsGuid().NotNullable()
				.WithColumn("is_admin").AsBoolean().NotNullable().WithDefaultValue(false)
				.WithColumn("active").AsBoolean().NotNullable().WithDefaultValue(true)
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
				.WithColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			// chave primária composta
			Create.PrimaryKey("PK_participants")
				.OnTable("participants")
				.Columns("trip_id", "user_id");

			// foreign keys
			Create.ForeignKey("FK_participants_trips")
				.FromTable("participants").ForeignColumn("trip_id")
				.ToTable("trips").PrimaryColumn("id");

			Create.ForeignKey("FK_participants_users")
				.FromTable("participants").ForeignColumn("user_id")
				.ToTable("users").PrimaryColumn("id");
		}
	}

	public override void Down()
	{
		if (Schema.Table("participants").Exists())
			Delete.Table("participants");
	}
}
