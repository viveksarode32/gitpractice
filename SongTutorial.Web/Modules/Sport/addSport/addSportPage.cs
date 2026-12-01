namespace SongTutorial.Sport.Pages;

[PageAuthorize(typeof(addSportRow))]
public class addSportPage : Controller
{
    [Route("Sport/addSport")]
    public ActionResult Index()
    {
        return this.GridPage<addSportRow>("@/Sport/addSport/addSportPage");
    }
}