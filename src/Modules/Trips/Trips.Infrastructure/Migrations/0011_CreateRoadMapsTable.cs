using FluentMigrator;

[Migration(0011)]
public class CreateRoadMapsTable : Migration
{
	public override void Up()
	{
		Create.Table("road_maps")
			.WithColumn("id").AsGuid().PrimaryKey()
			.WithColumn("trip_id").AsGuid().NotNullable()
			.WithColumn("date").AsDateTime().NotNullable()
			.WithColumn("name").AsString().NotNullable()
			.WithColumn("address").AsString().Nullable()
			.WithColumn("description").AsCustom("TEXT").Nullable()
			.WithColumn("avg_cost").AsString().Nullable()
			.WithColumn("created_at").AsDateTime().NotNullable()
			.WithColumn("updated_at").AsDateTime().NotNullable();
	}

	public override void Down() => Delete.Table("road_maps");
}
