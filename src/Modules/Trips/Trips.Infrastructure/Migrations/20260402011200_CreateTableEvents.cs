using System.Data;
using FluentMigrator;
using Trips.Infrastructure.Extensions;

namespace Trips.Infrastructure.Migrations;

[Migration(20260402011200)]
public class CreateTableEvents : Migration
{
	public override void Up()
	{
		if (Schema.Table("events").Exists() == false)
		{
			Create.Table("events")
				.WithColumn("id").AsGuid().PrimaryKey()
				.WithColumn("trip_id").AsGuid().NotNullable()
				.WithColumn("name").AsString().NotNullable()
				.WithColumn("description").AsCustom("TEXT").NotNullable()
				.WithColumn("address").AsString().NotNullable()
				.WithColumn("start_at").AsDateTime().NotNullable()
				.WithColumn("end_at").AsDateTime().Nullable()
				.WithColumn("metadata").AsJson().NotNullable().WithDefaultValue("{}")
				.WithColumn("created_by").AsGuid().Nullable() // Pode ser nulo se for criado pelo sistema/IA
				.WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
				.WithColumn("updated_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

			Create.ForeignKey("fk_events_trips")
				.FromTable("events").ForeignColumn("trip_id")
				.ToTable("trips").PrimaryColumn("id")
				.OnDelete(Rule.Cascade);

			Create.ForeignKey("fk_events_users")
				.FromTable("events").ForeignColumn("created_by")
				.ToTable("users").PrimaryColumn("id")
				.OnDelete(Rule.SetNull);
		}
	}

	public override void Down()
	{
		if (Schema.Table("events").Exists())
			Delete.Table("events");
	}
}
