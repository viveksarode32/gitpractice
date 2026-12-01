using MyRow = SongTutorial.Default.ExceptionsRow;

namespace SongTutorial.Default;

public interface IExceptionsListHandler : IListHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>> { }

public class ExceptionsListHandler(IRequestContext context) :
    ListRequestHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IExceptionsListHandler
{
}