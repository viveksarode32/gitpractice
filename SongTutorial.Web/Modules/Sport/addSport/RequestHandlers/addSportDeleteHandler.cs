using MyRow = SongTutorial.Sport.addSportRow;

namespace SongTutorial.Sport;

public interface IaddSportDeleteHandler : IDeleteHandlerAsync<MyRow, DeleteRequest, DeleteResponse> { }

public class addSportDeleteHandler(IRequestContext context) :
    DeleteRequestHandlerAsync<MyRow, DeleteRequest, DeleteResponse>(context),
    IaddSportDeleteHandler
{
}