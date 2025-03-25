namespace TMM.DatingApp.UI.Controllers
{
    public class MatchController : Controller
    {
        public IActionResult Index()
        {
            try
            {
                //returning a list of the user's matches

                //User
                User user = HttpContext.Session.GetObject<User>("user");
                //grab the personId
                int personId = PersonProfileManager.Load().First(p => p.UserId == user.Id).Id;

                //find all their matches
                List<Match> matches = MatchManager.Load(personId);
                return View("UserMatchesCard", matches);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public IActionResult ViewProfile(int id)
        {
            return View(PersonProfileManager.LoadById(id));
        }
    }
}
