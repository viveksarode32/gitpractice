namespace SongTutorial.Default.Pages;

[PageAuthorize(typeof(ExceptionsRow))]
public class ExceptionsPage : Controller
{
    [Route("Default/Exceptions")]
    public ActionResult Index()
    {
        return this.GridPage<ExceptionsRow>("@/Default/Exceptions/ExceptionsPage");
    }
}