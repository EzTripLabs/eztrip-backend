using System.Data;
using FluentMigrator;

namespace Trips.Infrastructure.Email.Migrations;

[Migration(20260516145500)]
public class CreateEmailSchemaMigration : Migration
{
    public override void Up()
    {
        Execute.Sql("CREATE SCHEMA IF NOT EXISTS email;");

        Create.Table("email_tracking").InSchema("email")
            .WithColumn("id").AsGuid().PrimaryKey()
            .WithColumn("message_id").AsGuid().Unique()
            .WithColumn("email_type").AsString(50).NotNullable()
            .WithColumn("recipient_email").AsString(255).NotNullable()
            .WithColumn("recipient_language").AsString(10).NotNullable().WithDefaultValue("ptBR")
            .WithColumn("status").AsString(20).NotNullable().WithDefaultValue("Queued")
            .WithColumn("subject").AsString(255).Nullable()
            .WithColumn("retry_count").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("max_retries").AsInt32().NotNullable().WithDefaultValue(5)
            .WithColumn("last_error").AsString(int.MaxValue).Nullable()
            .WithColumn("created_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("queued_at").AsDateTime().Nullable()
            .WithColumn("sent_at").AsDateTime().Nullable()
            .WithColumn("failed_at").AsDateTime().Nullable()
            .WithColumn("next_retry_at").AsDateTime().Nullable();

        Create.Table("email_dead_letter").InSchema("email")
            .WithColumn("id").AsGuid().PrimaryKey()
            .WithColumn("message_id").AsGuid().NotNullable()
            .WithColumn("final_error").AsString(int.MaxValue).NotNullable()
            .WithColumn("failed_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("resolved").AsBoolean().NotNullable().WithDefaultValue(false)
            .WithColumn("resolved_at").AsDateTime().Nullable()
            .WithColumn("resolved_by").AsString(100).Nullable();

        Create.ForeignKey("fk_dead_letter_message")
            .FromTable("email_dead_letter").InSchema("email").ForeignColumn("message_id")
            .ToTable("email_tracking").InSchema("email").PrimaryColumn("message_id")
            .OnDelete(Rule.Cascade);

        Create.Table("email_unsubscribe").InSchema("email")
            .WithColumn("id").AsGuid().PrimaryKey()
            .WithColumn("email").AsString(255).NotNullable().Unique()
            .WithColumn("reason").AsString(500).Nullable()
            .WithColumn("unsubscribed_at").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);
    }

    public override void Down()
    {
        Delete.Table("email_unsubscribe").InSchema("email");
        Delete.Table("email_dead_letter").InSchema("email");
        Delete.Table("email_tracking").InSchema("email");
        Execute.Sql("DROP SCHEMA IF EXISTS email;");
    }
}
