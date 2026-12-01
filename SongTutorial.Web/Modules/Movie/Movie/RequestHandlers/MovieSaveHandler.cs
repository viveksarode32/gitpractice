using MyRow = SongTutorial.Movie.MovieRow;

namespace SongTutorial.Movie;

public interface IMovieSaveHandler : ISaveHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class MovieSaveHandler(IRequestContext context) :
    SaveRequestHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IMovieSaveHandler
{
}