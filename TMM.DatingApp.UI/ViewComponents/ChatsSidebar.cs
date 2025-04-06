using TMM.DatingApp.BL;
using Microsoft.AspNetCore.Mvc;

namespace TMM.DatingApp.UI.ViewComponents
{
    public class Sidebar : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            // Grab the user from the session
            var user = HttpContext?.Session.GetObject<User>("user");

            // Grab the person profile id
            int personId = PersonProfileManager.Load().First(p => p.UserId == user.Id).Id;

            // Grab all the matches
            var matches = MatchManager.Load(personId);

            // Filter the matches to only show the ones that are active and not the current user
            IEnumerable<Match> matchesExcludingUserP1 = matches.Where(m => m.Person1.Id != personId);
            IEnumerable<Match> matchesExcludingUserP2 = matches.Where(m => m.Person2.Id != personId);

            // Combine the two lists and remove duplicate records
            var combinedMatches = matchesExcludingUserP1.Union(matchesExcludingUserP2).Distinct();

            return View("Sidebar", combinedMatches);
        }
    }
}
