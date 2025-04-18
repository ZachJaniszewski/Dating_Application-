using TMM.DatingApp.UI.ViewModels;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
                return View("Matches/UserMatchesCard", matches);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IActionResult MeetNewPeopleIndex(string gender = "All", List<Interest> interests = null)
        {
            try
            {
                List<PersonProfile> personProfiles = PersonProfileManager.Load();
                // Grab the current user
                User user = HttpContext.Session.GetObject<User>("user");

                // Grab all of the users rejections
                List<Rejection> rejections = RejectionManager.Load(user.Id);

                // Filter out the rejected profiles
                personProfiles = personProfiles.Where(p => !rejections.Any(r => r.RejectedProfileId == p.Id)).ToList();

                if (gender != "All")
                    personProfiles = personProfiles.Where(m => m.Gender == gender).ToList();
                if (interests != null && interests.Any())
                    personProfiles = personProfiles.Where(p => p.Interests.Any(i => interests.Contains(i))).ToList();

                return View("MeetingNewPeople/MeetPeopleIndexCard", personProfiles);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public IActionResult ViewProfile(int id)
        {
            return View("MeetingNewPeople/ViewProfile", PersonProfileManager.LoadById(id));
        }
        public IActionResult ViewMatchProfile(int id)
        {
            return View("MeetingNewPeople/ViewProfile", PersonProfileManager.LoadById(id));
        }

        [HttpPost]
        public IActionResult Filter(List<Interest> selectedInterests, string selectedGender = "All")
        {
            return RedirectToAction("MeetNewPeopleIndex", new { gender = selectedGender, interests = selectedInterests });
        }

    }
}


    

