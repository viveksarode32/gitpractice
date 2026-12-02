namespace SongTutorial.Default.Forms;

[FormScript(InferKey = true)]
[BasedOnRow(typeof(SongRow), CheckNames = true)]
public class SongForm
{
    public string? Title { get; set; }
    public string? Artist { get; set; }
    public string? Album { get; set; }
    public DateTime? ReleaseDate { get; set; }

    public string Platform { get; set; }
    public int? Duration { get; set; }
    public string? YouTubeUrl { get; set; }
}