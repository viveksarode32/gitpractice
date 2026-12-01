using MyRow = SongTutorial.Movie.MovieRow;

namespace SongTutorial.Movie;

public interface IMovieDeleteHandler : IDeleteHandlerAsync<MyRow, DeleteRequest, DeleteResponse> { }

public class MovieDeleteHandler(IRequestContext context) :
    DeleteRequestHandlerAsync<MyRow, DeleteRequest, DeleteResponse>(context),
    IMovieDeleteHandler
{
}