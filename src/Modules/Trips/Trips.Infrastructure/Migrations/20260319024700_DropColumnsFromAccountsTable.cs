//using FluentMigrator;

//namespace Trips.Infrastructure.Migrations;

//[Migration(20260319024700)]
//public class DropColumnsFromAccountsTable : Migration
//{
//	public override void Up()
//	{
//		if (Schema.Table("accounts").Exists())
//		{
//			if (Schema.Table("accounts").Column("refresh_token").Exists())
//			{
//				Delete.Column("refresh_token").FromTable("accounts");
//			}

//			if (Schema.Table("accounts").Column("refresh_token_expires_at").Exists())
//			{
//				Delete.Column("refresh_token_expires_at").FromTable("accounts");
//			}
//		}
//	}

//	public override void Down()
//	{
//		if (Schema.Table("accounts").Exists())
//		{
//			if (!Schema.Table("accounts").Column("refresh_token").Exists())
//			{
//				Alter.Table("accounts")
//					.AddColumn("refresh_token").AsString(255).Nullable();
//			}

//			if (!Schema.Table("accounts").Column("refresh_token_expires_at").Exists())
//			{
//				Alter.Table("accounts")
//					.AddColumn("refresh_token_expires_at").AsDateTime().Nullable();
//			}
//		}
//	}
//}
