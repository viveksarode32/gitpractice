namespace SongTutorial.Movie.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(MovieRow), CheckNames = true)]
public class MovieColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight]
    public int? Id { get; set; }
    [EditLink]
    public string? Title { get; set; }
    public string? Director { get; set; }
    public string? Genre { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public int? Runtime { get; set; }
}