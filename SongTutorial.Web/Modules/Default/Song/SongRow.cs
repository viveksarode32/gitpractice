namespace SongTutorial.Default;

[ConnectionKey("Default"), Module("Default"), TableName("Song")]
[DisplayText("Song"), InstanceName("Song")]
[ReadPermission("Administration:General")]
[ModifyPermission("Administration:General")]
[ServiceLookupPermission("Administration:General")]
public sealed class SongRow : Row<SongRow.RowFields>, IIdRow, INameRow
{
    [DisplayText("Id"), Identity, IdProperty, SortOrder(1), QuickSearch]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayText("Title"), Size(255), NotNull, QuickSearch, NameProperty]
    public string? Title { get => fields.Title[this]; set => fields.Title[this] = value; }

    [DisplayText("Artist"), Size(255), NotNull, QuickSearch]
    public string? Artist { get => fields.Artist[this]; set => fields.Artist[this] = value; }

    [DisplayText("Album"), Size(255)]
    public string? Album { get => fields.Album[this]; set => fields.Album[this] = value; }

    [DisplayText("Release Date")]
    public DateTime? ReleaseDate { get => fields.ReleaseDate[this]; set => fields.ReleaseDate[this] = value; }

    [DisplayText("Platform"), Size(255), QuickSearch]
    public string? Platform { get => fields.Platform[this]; set => fields.Platform[this] = value; }

    [DisplayText("Duration (Seconds)")]
    public int? Duration
    {
        get => fields.Duration[this];
        set => fields.Duration[this] = value;
    }

    [DisplayText("YouTube Link"), Size(500)]
    public string? YouTubeUrl
    {
        get => fields.YouTubeUrl[this];
        set => fields.YouTubeUrl[this] = value;
    }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id = null!;
        public StringField Title = null!;
        public StringField Artist = null!;
        public StringField Album = null!;
        public DateTimeField ReleaseDate = null!;
        public StringField Platform = null!;
        public Int32Field Duration = null!;
        public StringField YouTubeUrl = null!;
    }
}