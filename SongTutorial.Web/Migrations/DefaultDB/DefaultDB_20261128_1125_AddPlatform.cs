using FluentMigrator;

namespace SongTutorial.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20261128_1125)]
public class DefaultDB_20261128_1125_AddPlatform
    : AutoReversingMigration
{
    public override void Up()
    {
        Alter.Table("Song")
            .AddColumn("Platform")
            .AsString(255)
            .Nullable();
    }
}