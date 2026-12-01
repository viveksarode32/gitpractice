using
    FluentMigrator;

namespace SongTutorial.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20261128_1244)]
public class Default_20261128_1244_AddSport
    : AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("Sport")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()
            .WithColumn("Name").AsString(255).NotNullable()
            .WithColumn("Type").AsString(100).Nullable()
            .WithColumn("NumberOfPlayers").AsInt32().Nullable();
    }
}
