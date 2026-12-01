using MyRow = SongTutorial.Administration.LanguageRow;

namespace SongTutorial.Administration;

public interface ILanguageDeleteHandler : IDeleteHandlerAsync<MyRow> { }

public class LanguageDeleteHandler(IRequestContext context)
    : DeleteRequestHandlerAsync<MyRow>(context), ILanguageDeleteHandler
{
}