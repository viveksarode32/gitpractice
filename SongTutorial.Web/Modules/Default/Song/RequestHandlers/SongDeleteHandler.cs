using MyRow = SongTutorial.Default.SongRow;

namespace SongTutorial.Default;

public interface ISongDeleteHandler : IDeleteHandlerAsync<MyRow, DeleteRequest, DeleteResponse> { }

public class SongDeleteHandler(IRequestContext context) :
    DeleteRequestHandlerAsync<MyRow, DeleteRequest, DeleteResponse>(context),
    ISongDeleteHandler
{
}