using MyRow = SongTutorial.Administration.UserRow;

namespace SongTutorial.Administration;

public interface IUserRetrieveHandler : IRetrieveHandlerAsync<MyRow> { }

public class UserRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandlerAsync<MyRow>(context), IUserRetrieveHandler
{
}