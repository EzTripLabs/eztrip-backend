using FluentMigrator;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317032500)]
public class CreatePackingListTables : Migration
{
	public override void Up()
	{
		CreatePackingLists();
		CreatePackingCategories();
		CreatePackingItems();
		SeedPackingListsForExistingTrips();
	}

	public override void Down()
	{
		Delete.Table("packing_list_items");
		Delete.Table("packing_list_categories");
		Delete.Table("packing_lists");
	}

	private void CreatePackingLists()
	{
		if (!Schema.Table("packing_lists").Exists())
		{
			Create.Table("packing_lists")
				.WithColumn("id").AsGuid().PrimaryKey()
				.WithColumn("trip_id").AsGuid().NotNullable()
				.WithColumn("user_id").AsGuid().NotNullable()
				.WithColumn("version").AsInt32().NotNullable()
				.WithColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			Create.UniqueConstraint("uq_packing_lists_trip_user")
				.OnTable("packing_lists")
				.Columns("trip_id", "user_id");

			Create.ForeignKey("fk_packing_lists_trips")
				.FromTable("packing_lists").ForeignColumn("trip_id")
				.ToTable("trips").PrimaryColumn("id");

			Create.ForeignKey("fk_packing_lists_users")
				.FromTable("packing_lists").ForeignColumn("user_id")
				.ToTable("users").PrimaryColumn("id");
		}
	}

	private void CreatePackingCategories()
	{
		if (!Schema.Table("packing_list_categories").Exists())
		{
			Create.Table("packing_list_categories")
				.WithColumn("id").AsGuid().PrimaryKey()
				.WithColumn("packing_list_id").AsGuid().NotNullable()
				.WithColumn("name").AsString(255).NotNullable()
				.WithColumn("template_key").AsString(100).Nullable()
				.WithColumn("sort_order").AsInt16().Nullable();

			Create.ForeignKey("fk_categories_packing_list")
				.FromTable("packing_list_categories").ForeignColumn("packing_list_id")
				.ToTable("packing_lists").PrimaryColumn("id")
				.OnDelete(System.Data.Rule.Cascade);
		}
	}

	private void CreatePackingItems()
	{
		if (!Schema.Table("packing_list_items").Exists())
		{
			Create.Table("packing_list_items")
				.WithColumn("id").AsGuid().PrimaryKey()
				.WithColumn("packing_list_id").AsGuid().NotNullable()
				.WithColumn("packing_list_category_id").AsGuid().NotNullable()
				.WithColumn("title").AsString(255).NotNullable()
				.WithColumn("is_checked").AsBoolean().NotNullable()
				.WithColumn("sort_order").AsInt16().Nullable();

			Create.ForeignKey("fk_items_packing_list")
				.FromTable("packing_list_items").ForeignColumn("packing_list_id")
				.ToTable("packing_lists").PrimaryColumn("id")
				.OnDelete(System.Data.Rule.Cascade);

			Create.ForeignKey("fk_items_category")
				.FromTable("packing_list_items").ForeignColumn("packing_list_category_id")
				.ToTable("packing_list_categories").PrimaryColumn("id")
				.OnDelete(System.Data.Rule.Cascade);
		}
	}

	private void SeedPackingListsForExistingTrips()
	{
		Execute.Sql(@"
			INSERT INTO packing_lists (id, trip_id, user_id, version, updated_at)
			SELECT
				uuidv7() as id,
				p.trip_id,
				p.user_id,
				0 as version,
				NOW() AT TIME ZONE 'UTC' as updated_at
			FROM participants p
			JOIN users u ON u.id = p.user_id
			WHERE
				p.active = true
				AND u.active = true
				AND NOT EXISTS (
					SELECT 1
					FROM packing_lists pl
					WHERE pl.trip_id = p.trip_id
					AND pl.user_id = p.user_id
				);
		");
	}
}
