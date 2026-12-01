using MyRow = SongTutorial.Administration.RoleRow;

namespace SongTutorial.Administration;

public interface IRoleListHandler : IListHandlerAsync<MyRow> { }

public class RoleListHandler(IRequestContext context)
    : ListRequestHandlerAsync<MyRow>(context), IRoleListHandler
{
}