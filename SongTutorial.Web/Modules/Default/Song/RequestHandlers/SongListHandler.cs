using MyRow = SongTutorial.Default.SongRow;

namespace SongTutorial.Default;

public interface ISongListHandler : IListHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>> { }

public class SongListHandler(IRequestContext context) :
    ListRequestHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>>(context),
    ISongListHandler
{
}