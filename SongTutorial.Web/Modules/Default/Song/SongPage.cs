namespace SongTutorial.Default.Pages;

[PageAuthorize(typeof(SongRow))]
public class SongPage : Controller
{
    [Route("Default/Song")]
    public ActionResult Index()
    {
        return this.GridPage<SongRow>("@/Default/Song/SongPage");
    }
}