namespace SongTutorial.Default.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(ExceptionsRow), CheckNames = true)]
public class ExceptionsColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight]
    public long? Id { get; set; }
    public Guid? Guid { get; set; }
    [EditLink]
    public string? ApplicationName { get; set; }
    public string? MachineName { get; set; }
    public DateTime? CreationDate { get; set; }
    public string? Type { get; set; }
    public bool? IsProtected { get; set; }
    public string? Host { get; set; }
    public string? Url { get; set; }
    public string? HttpMethod { get; set; }
    public string? IpAddress { get; set; }
    public string? Source { get; set; }
    public string? Message { get; set; }
    public string? Detail { get; set; }
    public int? StatusCode { get; set; }
    public string? Sql { get; set; }
    public DateTime? DeletionDate { get; set; }
    public string? FullJson { get; set; }
    public int? ErrorHash { get; set; }
    public int? DuplicateCount { get; set; }
}