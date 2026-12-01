namespace SongTutorial.Sport.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(addSportRow), CheckNames = true)]
public class addSportColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight]
    public int? Id { get; set; }
    [EditLink]
    public string? Name { get; set; }
    public string? Type { get; set; }
    public int? NumberOfPlayers { get; set; }
}