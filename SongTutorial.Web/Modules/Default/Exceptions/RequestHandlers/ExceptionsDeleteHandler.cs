using MyRow = SongTutorial.Default.ExceptionsRow;

namespace SongTutorial.Default;

public interface IExceptionsDeleteHandler : IDeleteHandlerAsync<MyRow, DeleteRequest, DeleteResponse> { }

public class ExceptionsDeleteHandler(IRequestContext context) :
    DeleteRequestHandlerAsync<MyRow, DeleteRequest, DeleteResponse>(context),
    IExceptionsDeleteHandler
{
}