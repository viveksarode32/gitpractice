namespace SongTutorial.Sport;

[ConnectionKey("Default"), Module("Sport"), TableName("Sport")]
[DisplayText("Add Sport"), InstanceName("Add Sport")]
[ReadPermission("Administration:General")]
[ModifyPermission("Administration:General")]
[ServiceLookupPermission("Administration:General")]
public sealed class addSportRow : Row<addSportRow.RowFields>, IIdRow, INameRow
{
    [DisplayText("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayText("Name"), Size(255), NotNull, QuickSearch, NameProperty]
    public string? Name { get => fields.Name[this]; set => fields.Name[this] = value; }

    [DisplayText("Type"), Size(100)]
    public string? Type { get => fields.Type[this]; set => fields.Type[this] = value; }

    [DisplayText("Number Of Players")]
    public int? NumberOfPlayers { get => fields.NumberOfPlayers[this]; set => fields.NumberOfPlayers[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id = null!;
        public StringField Name = null!;
        public StringField Type = null!;
        public Int32Field NumberOfPlayers = null!;

    }
}