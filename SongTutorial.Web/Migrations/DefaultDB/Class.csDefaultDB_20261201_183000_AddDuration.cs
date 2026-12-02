using FluentMigrator;

namespace SongTutorial.Migrations.DefaultDB;

[Migration(20261201183000)]
public class DefaultDB_20261201_183000_AddDuration
    : AutoReversingMigration
{
    public override void Up()
    {
        Alter.Table("Song")
            .AddColumn("Duration")
            .AsInt32()
            .Nullable();
    }
}