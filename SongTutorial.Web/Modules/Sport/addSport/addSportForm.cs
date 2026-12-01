namespace SongTutorial.Sport.Forms;

[FormScript(InferKey = true)]
[BasedOnRow(typeof(addSportRow), CheckNames = true)]
public class addSportForm
{
    public string? Name { get; set; }
    public string? Type { get; set; }
    public int? NumberOfPlayers { get; set; }
}