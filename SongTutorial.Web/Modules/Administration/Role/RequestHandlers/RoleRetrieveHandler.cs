using MyRow = SongTutorial.Administration.RoleRow;

namespace SongTutorial.Administration;

public interface IRoleRetrieveHandler : IRetrieveHandlerAsync<MyRow> { }
public class RoleRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandlerAsync<MyRow>(context), IRoleRetrieveHandler
{
}