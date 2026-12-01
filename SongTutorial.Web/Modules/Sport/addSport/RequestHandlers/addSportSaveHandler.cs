using MyRow = SongTutorial.Sport.addSportRow;

namespace SongTutorial.Sport;

public interface IaddSportSaveHandler : ISaveHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class addSportSaveHandler(IRequestContext context) :
    SaveRequestHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IaddSportSaveHandler
{
}