using MyRow = SongTutorial.Movie.MovieRow;

namespace SongTutorial.Movie;

public interface IMovieRetrieveHandler : IRetrieveHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class MovieRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IMovieRetrieveHandler
{
}