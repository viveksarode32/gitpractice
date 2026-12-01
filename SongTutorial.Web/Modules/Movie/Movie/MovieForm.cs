namespace SongTutorial.Movie.Forms;

[FormScript(InferKey = true)]
[BasedOnRow(typeof(MovieRow), CheckNames = true)]
public class MovieForm
{
    public string? Title { get; set; }
    public string? Director { get; set; }
    public string? Genre { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public int? Runtime { get; set; }
}