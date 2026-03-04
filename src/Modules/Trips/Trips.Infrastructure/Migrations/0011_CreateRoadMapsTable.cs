using FluentMigrator;

[Migration(0011)]
public class CreateRoadMapsTable : Migration
{
	public override void Up()
	{
		Create.Table("road_maps")
			.WithColumn("id").AsGuid().PrimaryKey()
			.WithColumn("trip_id").AsGuid().NotNullable()
			.WithColumn("content").AsCustom("TEXT").NotNullable()
			.WithColumn("generated_at").AsDateTime().NotNullable();
	}

	public override void Down() => Delete.Table("road_maps");
}
