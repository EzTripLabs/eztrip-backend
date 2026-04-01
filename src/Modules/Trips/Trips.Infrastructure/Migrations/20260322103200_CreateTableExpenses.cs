using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260322103200)]
public class CreateTableExpenses : Migration
{
	public override void Down()
	{
		if (Schema.Table("expenses").Exists())
			Delete.Table("expenses");
	}

	public override void Up()
	{
		if (!Schema.Table("expenses").Exists())
		{
			Create.Table("expenses")
				.WithColumn("id").AsGuid().PrimaryKey()

				.WithColumn("trip_id").AsGuid().NotNullable()

				.WithColumn("title").AsString(200).NotNullable()

				.WithColumn("description").AsString(200).Nullable()

				.WithColumn("category").AsString(50).NotNullable()

				.WithColumn("total_amount").AsDecimal(18, 2).NotNullable()

				.WithColumn("currency").AsString(3).NotNullable()

				.WithColumn("payment_receipt_storage_path").AsString(500).Nullable()

				.WithColumn("paid_by_user_id").AsGuid().NotNullable()

				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)

				.WithColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			Create.ForeignKey("fk_expenses_trip")
				.FromTable("expenses").ForeignColumn("trip_id")
				.ToTable("trips").PrimaryColumn("id");

			Create.ForeignKey("fk_expenses_user")
				.FromTable("expenses").ForeignColumn("paid_by_user_id")
				.ToTable("users").PrimaryColumn("id");
		}
	}
}
