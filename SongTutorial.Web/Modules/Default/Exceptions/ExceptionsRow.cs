namespace SongTutorial.Default;

[ConnectionKey("Default"), Module("Default"), TableName("Exceptions")]
[DisplayText("Exceptions"), InstanceName("Exceptions")]
[ReadPermission("Administration:General")]
[ModifyPermission("Administration:General")]
[ServiceLookupPermission("Administration:General")]
public sealed class ExceptionsRow : Row<ExceptionsRow.RowFields>, IIdRow, INameRow
{
    [DisplayText("Id"), Identity, IdProperty]
    public long? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayText("Guid"), Column("GUID"), NotNull]
    public Guid? Guid { get => fields.Guid[this]; set => fields.Guid[this] = value; }

    [DisplayText("Application Name"), Size(50), NotNull, QuickSearch, NameProperty]
    public string? ApplicationName { get => fields.ApplicationName[this]; set => fields.ApplicationName[this] = value; }

    [DisplayText("Machine Name"), Size(50), NotNull]
    public string? MachineName { get => fields.MachineName[this]; set => fields.MachineName[this] = value; }

    [DisplayText("Creation Date"), NotNull]
    public DateTime? CreationDate { get => fields.CreationDate[this]; set => fields.CreationDate[this] = value; }

    [DisplayText("Type"), Size(100), NotNull]
    public string? Type { get => fields.Type[this]; set => fields.Type[this] = value; }

    [DisplayText("Is Protected"), NotNull]
    public bool? IsProtected { get => fields.IsProtected[this]; set => fields.IsProtected[this] = value; }

    [DisplayText("Host"), Size(100)]
    public string? Host { get => fields.Host[this]; set => fields.Host[this] = value; }

    [DisplayText("Url"), Size(500)]
    public string? Url { get => fields.Url[this]; set => fields.Url[this] = value; }

    [DisplayText("Http Method"), Column("HTTPMethod"), Size(10)]
    public string? HttpMethod { get => fields.HttpMethod[this]; set => fields.HttpMethod[this] = value; }

    [DisplayText("Ip Address"), Column("IPAddress"), Size(40)]
    public string? IpAddress { get => fields.IpAddress[this]; set => fields.IpAddress[this] = value; }

    [DisplayText("Source"), Size(100)]
    public string? Source { get => fields.Source[this]; set => fields.Source[this] = value; }

    [DisplayText("Message"), Size(1000)]
    public string? Message { get => fields.Message[this]; set => fields.Message[this] = value; }

    [DisplayText("Detail")]
    public string? Detail { get => fields.Detail[this]; set => fields.Detail[this] = value; }

    [DisplayText("Status Code")]
    public int? StatusCode { get => fields.StatusCode[this]; set => fields.StatusCode[this] = value; }

    [DisplayText("Sql"), Column("SQL")]
    public string? Sql { get => fields.Sql[this]; set => fields.Sql[this] = value; }

    [DisplayText("Deletion Date")]
    public DateTime? DeletionDate { get => fields.DeletionDate[this]; set => fields.DeletionDate[this] = value; }

    [DisplayText("Full Json")]
    public string? FullJson { get => fields.FullJson[this]; set => fields.FullJson[this] = value; }

    [DisplayText("Error Hash")]
    public int? ErrorHash { get => fields.ErrorHash[this]; set => fields.ErrorHash[this] = value; }

    [DisplayText("Duplicate Count"), NotNull]
    public int? DuplicateCount { get => fields.DuplicateCount[this]; set => fields.DuplicateCount[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int64Field Id = null!;
        public GuidField Guid = null!;
        public StringField ApplicationName = null!;
        public StringField MachineName = null!;
        public DateTimeField CreationDate = null!;
        public StringField Type = null!;
        public BooleanField IsProtected = null!;
        public StringField Host = null!;
        public StringField Url = null!;
        public StringField HttpMethod = null!;
        public StringField IpAddress = null!;
        public StringField Source = null!;
        public StringField Message = null!;
        public StringField Detail = null!;
        public Int32Field StatusCode = null!;
        public StringField Sql = null!;
        public DateTimeField DeletionDate = null!;
        public StringField FullJson = null!;
        public Int32Field ErrorHash = null!;
        public Int32Field DuplicateCount = null!;

    }
}