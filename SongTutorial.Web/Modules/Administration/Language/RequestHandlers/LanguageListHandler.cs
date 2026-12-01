using MyRow = SongTutorial.Administration.LanguageRow;

namespace SongTutorial.Administration;

public interface ILanguageListHandler : IListHandlerAsync<MyRow> { }

public class LanguageListHandler(IRequestContext context)
    : ListRequestHandlerAsync<MyRow>(context), ILanguageListHandler
{
}