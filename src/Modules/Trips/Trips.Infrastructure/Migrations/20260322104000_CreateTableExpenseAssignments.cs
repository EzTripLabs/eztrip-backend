using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260322104000)]
public class CreateTableExpenseAssignments : Migration
{
	public override void Down()
	{
		if (Schema.Table("expense_assignments").Exists())
			Delete.Table("expense_assignments");
	}

	public override void Up()
	{
		if (!Schema.Table("expense_assignments").Exists())
		{
			Create.Table("expense_assignments")
				.WithColumn("id").AsGuid().PrimaryKey()

				.WithColumn("expense_id").AsGuid().NotNullable()
				.WithColumn("user_id").AsGuid().NotNullable()

				.WithColumn("owed_amount").AsDecimal(18, 2).NotNullable();

			Create.ForeignKey("fk_assignment_expense")
				.FromTable("expense_assignments").ForeignColumn("expense_id")
				.ToTable("expenses").PrimaryColumn("id")
				.OnDelete(System.Data.Rule.Cascade);

			Create.ForeignKey("fk_assignment_user")
				.FromTable("expense_assignments").ForeignColumn("user_id")
				.ToTable("users").PrimaryColumn("id");

			Create.Index("ux_expense_user")
				.OnTable("expense_assignments")
				.OnColumn("expense_id").Ascending()
				.OnColumn("user_id").Ascending()
				.WithOptions().Unique();
		}
	}
}
