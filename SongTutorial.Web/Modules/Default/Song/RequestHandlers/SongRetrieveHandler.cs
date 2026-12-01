using MyRow = SongTutorial.Default.SongRow;

namespace SongTutorial.Default;

public interface ISongRetrieveHandler : IRetrieveHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class SongRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    ISongRetrieveHandler
{
}