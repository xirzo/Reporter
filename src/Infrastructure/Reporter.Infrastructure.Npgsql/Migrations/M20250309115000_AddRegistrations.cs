using FluentMigrator;

namespace Reporter.Infrastructure.Npgsql.Migrations;

[Migration(20250309150600)]
internal class M20250309150600_AddRegistrations : Migration
{
    public override void Up()
    {
        Delete.Column("registration_id")
            .FromTable("reports");

        Create.Table("registrations")
            .WithColumn("registration_id").AsInt64().PrimaryKey().Identity()
            .WithColumn("report_id").AsInt64().NotNullable().ForeignKey("reports", "report_id");
    }

    public override void Down()
    {
        Alter.Table("reports")
            .AddColumn("registration_id")
            .AsString(MigrationsConstants.StringLength)
            .NotNullable()
            .WithDefaultValue(string.Empty);
        
        Delete.Table("registrations");
    }
}