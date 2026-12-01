namespace SongTutorial.Movie;

[ConnectionKey("Default"), Module("Movie"), TableName("Movie")]
[DisplayText("Movie"), InstanceName("Movie")]
[ReadPermission("Administration:General")]
[ModifyPermission("Administration:General")]
[ServiceLookupPermission("Administration:General")]
public sealed class MovieRow : Row<MovieRow.RowFields>, IIdRow, INameRow
{
    [DisplayText("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayText("Title"), Size(255), NotNull, QuickSearch, NameProperty]
    public string? Title { get => fields.Title[this]; set => fields.Title[this] = value; }

    [DisplayText("Director"), Size(255)]
    public string? Director { get => fields.Director[this]; set => fields.Director[this] = value; }

    [DisplayText("Genre"), Size(100)]
    public string? Genre { get => fields.Genre[this]; set => fields.Genre[this] = value; }

    [DisplayText("Release Date")]
    public DateTime? ReleaseDate { get => fields.ReleaseDate[this]; set => fields.ReleaseDate[this] = value; }

    [DisplayText("Runtime")]
    public int? Runtime { get => fields.Runtime[this]; set => fields.Runtime[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id = null!;
        public StringField Title = null!;
        public StringField Director = null!;
        public StringField Genre = null!;
        public DateTimeField ReleaseDate = null!;
        public Int32Field Runtime = null!;

    }
}