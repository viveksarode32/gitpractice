using MyRow = SongTutorial.Default.ExceptionsRow;

namespace SongTutorial.Default;

public interface IExceptionsSaveHandler : ISaveHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class ExceptionsSaveHandler(IRequestContext context) :
    SaveRequestHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IExceptionsSaveHandler
{
}