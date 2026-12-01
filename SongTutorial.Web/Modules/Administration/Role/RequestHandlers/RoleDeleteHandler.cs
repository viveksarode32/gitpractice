using MyRow = SongTutorial.Administration.RoleRow;

namespace SongTutorial.Administration;

public interface IRoleDeleteHandler : IDeleteHandlerAsync<MyRow> { }

public class RoleDeleteHandler(IRequestContext context)
    : DeleteRequestHandlerAsync<MyRow>(context), IRoleDeleteHandler
{
}