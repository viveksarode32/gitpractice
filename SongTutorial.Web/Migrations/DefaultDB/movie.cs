using FluentMigrator;

namespace SongTutorial.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20261128_1200)]
public class movie
    : AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("Movie")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()
            .WithColumn("Title").AsString(255).NotNullable()
            .WithColumn("Director").AsString(255).Nullable()
            .WithColumn("Genre").AsString(100).Nullable()
            .WithColumn("ReleaseDate").AsDate().Nullable()
            .WithColumn("Runtime").AsInt32().Nullable();
    }
}