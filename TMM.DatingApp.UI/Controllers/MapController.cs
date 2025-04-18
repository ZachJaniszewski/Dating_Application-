using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using TMM.DatingApp.UI.ViewModels;


namespace TMM.DatingApp.UI.Controllers
{
    public class MapController : Controller
    {
        public IActionResult Index()
        {

            var viewModel = new MapWithMatchesViewModel
            {
                Matches = new List<NearbyMatchViewModel>(),
                Radius = 25,
                LocationSet = false

            };

            return View("/Views/Location/Map.cshtml", viewModel);
        }

        [HttpPost]
        public IActionResult SaveLocation(double Latitude, double Longitude, int radius = 25)
        {
            try
            {
                //get the user from session
                User user = HttpContext.Session.GetObject<User>("user");
                if (user == null)
                {
                    TempData["ErrorMessage"] = "Log in to see potential matches";
                    return RedirectToAction("Index", "Home");
                }

                // Get all user profiles
                List<PersonProfile> allProfiles = PersonProfileManager.Load();
                int currentPersonId = PersonProfileManager.Load().First(p => p.UserId == user.Id).Id;

                // Find potential matches
                List<NearbyMatchViewModel> nearbyMatches = new List<NearbyMatchViewModel>();

                // Calculate how close the matches are within the radius
                foreach (var profile in allProfiles)
                {
                    // Ignore the current user
                    if (profile.Id == currentPersonId)
                        continue;

                    // Generate random location
                    Random random = new Random();
                    double maxRadius = 50;
                    double distance = random.NextDouble() * maxRadius;
                    double angle = random.NextDouble() * 360;

                    // Convert the latititude and longitude
                    double tempLat = Latitude + (distance / 69) * Math.Cos(angle * Math.PI / 180);
                    double tempLng = Longitude + (distance / 69) * Math.Sin(angle * Math.PI / 180);

                    // Show matches within the neaby radius
                    if (distance <= radius)
                    {
                        nearbyMatches.Add(new NearbyMatchViewModel
                        {
                            Profile = profile,
                            Distance = distance,
                            TempLatitude = tempLat,
                            TempLongitude = tempLng
                        });
                    }
                }

                // Sort the matches by distance
                nearbyMatches = nearbyMatches.OrderBy(m => m.Distance).ToList();

                // Create view model
                var viewModel = new MapWithMatchesViewModel
                {
                    Matches = nearbyMatches,
                    UserLatitude = Latitude,
                    UserLongitude = Longitude,
                    Radius = radius,
                    LocationSet = true
                };

                return View("/Views/Location/Map.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }
    }



}
