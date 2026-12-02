namespace SongTutorial.Default.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(SongRow), CheckNames = true)]
public class SongColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight]
    public int? Id { get; set; }

    [EditLink]
    public string? Title { get; set; }

    public string? Artist { get; set; }

    public string? Album { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public string? Platform { get; set; }

    public int? Duration { get; set; }

    [DisplayName("Play"), Width(100), AlignCenter]
    public string? YouTubeUrl { get; set; }
}