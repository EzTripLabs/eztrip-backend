using FluentMigrator;
using Trips.Infrastructure.Extensions;

namespace Trips.Infrastructure.Migrations;

[Migration(20260317011000)]
public class CreateTableNotifications : Migration
{
	public override void Up()
	{
		if (Schema.Table("notifications").Exists())
			return;

		Create.Table("notifications")
			.WithColumn("id").AsGuid().PrimaryKey()
			.WithColumn("trip_id").AsGuid().Nullable()
			.WithColumn("user_id").AsGuid().NotNullable()
			.WithColumn("type").AsInt16().NotNullable()
			.WithColumn("reference_id").AsGuid().NotNullable()
			.WithColumn("status").AsInt16().NotNullable()
			.WithColumn("payload_json").AsJson().NotNullable()
			.WithColumn("created_at").AsDateTime().NotNullable()
			.WithColumn("status_changed_at").AsDateTime().Nullable();

		// foreign keys
		Create.ForeignKey("FK_notifications_trips")
			.FromTable("notifications").ForeignColumn("trip_id")
			.ToTable("trips").PrimaryColumn("id");

		Create.ForeignKey("FK_notifications_users")
			.FromTable("notifications").ForeignColumn("user_id")
			.ToTable("users").PrimaryColumn("id");

		// Indice para listagem de notificaçoes do usuario por viagem
		Create.Index("ix_notifications_user_trip_status")
			.OnTable("notifications")
			.OnColumn("user_id").Ascending()
			.OnColumn("trip_id").Ascending()
			.OnColumn("status").Ascending();

		// Indice critico para resolver notificaçoes em massa
		Create.Index("ix_notifications_reference_pending")
			.OnTable("notifications")
			.OnColumn("type").Ascending()
			.OnColumn("reference_id").Ascending()
			.WithOptions()
			.NonClustered();
	}

	public override void Down()
	{
		if (!Schema.Table("notifications").Exists())
			return;

		Delete.Table("notifications");
	}
}
