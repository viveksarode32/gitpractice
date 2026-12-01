using MyRow = SongTutorial.Administration.UserRow;

namespace SongTutorial.Administration;

public interface IUserListHandler : IListHandlerAsync<MyRow, UserListRequest, ListResponse<MyRow>> { }

public class UserListHandler(IRequestContext context)
    : ListRequestHandlerAsync<MyRow, UserListRequest, ListResponse<MyRow>>(context), IUserListHandler
{
}
