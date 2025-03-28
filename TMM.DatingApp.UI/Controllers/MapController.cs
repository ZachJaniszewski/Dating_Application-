using Microsoft.AspNetCore.Mvc;

namespace TMM.DatingApp.UI.Controllers
{
    public class MapController : Controller
    {
        public IActionResult Index()
        {
            return View("/Views/Location/Map.cshtml");
        }

        [HttpPost]
        public IActionResult SaveLocation(double Latitude, double Longitude)
        {
            // Convert coordinates to strings and then store the info in session
            HttpContext.Session.SetString("UserLatitude", Latitude.ToString());
            HttpContext.Session.SetString("UserLongitude", Longitude.ToString());

            // Make sure the user's location is saved
            TempData["SuccessMessage"] = "Your location has been saved successfully!";

            // Redirect back to the homepage once the location is saved
            return RedirectToAction("Index", "Home");
        }


    }
}