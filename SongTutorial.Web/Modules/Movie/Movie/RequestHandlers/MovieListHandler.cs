using MyRow = SongTutorial.Movie.MovieRow;

namespace SongTutorial.Movie;

public interface IMovieListHandler : IListHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>> { }

public class MovieListHandler(IRequestContext context) :
    ListRequestHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IMovieListHandler
{
}