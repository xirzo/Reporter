using FluentMigrator;

namespace Reporter.Infrastructure.Npgsql.Migrations;

[Migration(20250309115000)]
internal class M20250309115000_InitialMigration : Migration
{
    public override void Up()
    {
        Create.Table("actions")
            .WithColumn("action_id").AsInt64().PrimaryKey().Identity()
            .WithColumn("type").AsString(MigrationsConstants.StringLength).NotNullable()
            .WithColumn("item_id").AsInt64().NotNullable()
            .WithColumn("date").AsDateTime().NotNullable();

        Create.Table("reports")
            .WithColumn("report_id").AsInt64().PrimaryKey().Identity()
            .WithColumn("registration_id").AsInt64().NotNullable()
            .WithColumn("item_id").AsInt64().NotNullable()
            .WithColumn("start_time").AsDateTime().NotNullable()
            .WithColumn("end_time").AsDateTime().NotNullable()
            .WithColumn("status").AsString(MigrationsConstants.StringLength).NotNullable()
            .WithColumn("ratio").AsDouble().Nullable()
            .WithColumn("payments_amount").AsInt64().Nullable();
    }

    public override void Down()
    {
        Delete.Table("actions");
        Delete.Table("reports");
    }
}