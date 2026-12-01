
using FluentMigrator;

namespace SongTutorial.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20261127_1630)]
public class DefaultDB_20261127_1630_SongTable : AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("Song")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()
            .WithColumn("Title").AsString(255).NotNullable()
            .WithColumn("Artist").AsString(255).NotNullable()
            .WithColumn("Album").AsString(255).Nullable()
            .WithColumn("ReleaseDate").AsDate().Nullable();
    }
}
