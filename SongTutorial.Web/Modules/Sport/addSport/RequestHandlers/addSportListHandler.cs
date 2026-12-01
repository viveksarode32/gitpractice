using MyRow = SongTutorial.Sport.addSportRow;

namespace SongTutorial.Sport;

public interface IaddSportListHandler : IListHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>> { }

public class addSportListHandler(IRequestContext context) :
    ListRequestHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IaddSportListHandler
{
}