using FluentMigrator;

namespace SongTutorial.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20261201_1630)]
public class DefaultDB_20261201_1630_SongYouTubeUrl : AutoReversingMigration
{
    public override void Up()
    {
        Alter.Table("Song")
            .AddColumn("YouTubeUrl").AsString(500).Nullable();
    }
}
