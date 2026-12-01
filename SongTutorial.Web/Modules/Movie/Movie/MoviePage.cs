namespace SongTutorial.Movie.Pages;

[PageAuthorize(typeof(MovieRow))]
public class MoviePage : Controller
{
    [Route("Movie/Movie")]
    public ActionResult Index()
    {
        return this.GridPage<MovieRow>("@/Movie/Movie/MoviePage");
    }
}