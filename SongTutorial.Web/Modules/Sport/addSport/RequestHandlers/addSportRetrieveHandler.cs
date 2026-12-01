using MyRow = SongTutorial.Sport.addSportRow;

namespace SongTutorial.Sport;

public interface IaddSportRetrieveHandler : IRetrieveHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class addSportRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IaddSportRetrieveHandler
{
}