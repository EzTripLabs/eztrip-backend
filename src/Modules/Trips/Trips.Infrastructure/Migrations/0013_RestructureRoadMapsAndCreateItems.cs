using FluentMigrator;

[Migration(0013)]
public class RestructureRoadMapsAndCreateItems : Migration
{
	public override void Up()
	{
		Delete.Column("content").FromTable("road_maps");
		Delete.Column("generated_at").FromTable("road_maps");

		Alter.Table("road_maps")
			.AddColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
			.AddColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

		Create.Table("road_map_items")
			.WithColumn("id").AsGuid().PrimaryKey()
			.WithColumn("road_map_id").AsGuid().NotNullable().ForeignKey("road_maps", "id")
			.WithColumn("date").AsDateTime().NotNullable()
			.WithColumn("name").AsString().NotNullable()
			.WithColumn("expected_time").AsString().NotNullable()
			.WithColumn("address").AsString().Nullable()
			.WithColumn("description").AsCustom("TEXT").Nullable()
			.WithColumn("avg_cost").AsString().Nullable()
			.WithColumn("created_at").AsDateTime().NotNullable()
			.WithColumn("updated_at").AsDateTime().NotNullable();
	}

	public override void Down()
	{
		Delete.Table("road_map_items");

		Delete.Column("created_at").FromTable("road_maps");
		Delete.Column("updated_at").FromTable("road_maps");

		Alter.Table("road_maps")
			.AddColumn("content").AsCustom("TEXT").NotNullable()
			.AddColumn("generated_at").AsDateTime().NotNullable();
	}
}
