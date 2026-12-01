using MyRow = SongTutorial.Default.ExceptionsRow;

namespace SongTutorial.Default;

public interface IExceptionsRetrieveHandler : IRetrieveHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class ExceptionsRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IExceptionsRetrieveHandler
{
}