using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using TMM.DatingApp.BL;
using TMM.DatingApp.BL.Models;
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
                User user = GetUserFromSession();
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

        public IActionResult MeetNewPeopleIndex(string gender = "All")
        {
            try
            {
                //Using the Session on startup
                var session_gender = HttpContext.Session.GetString("filter_gender");
                if (session_gender != gender && session_gender != null && session_gender != string.Empty) gender = session_gender;

                List<Interest> session_interests = HttpContext.Session.GetObject<List<Interest>>("filter_interests");

                List<PersonProfile> personProfiles = PersonProfileManager.Load();
                // Grab the current user
                User user = GetUserFromSession();
                // Grab all of the users rejections
                List<Rejection> rejections = RejectionManager.Load(user.Id);
                // Filter out the rejected profiles
                personProfiles = personProfiles.Where(p => !rejections.Any(r => r.RejectedProfileId == p.Id)).ToList();
                if (gender != "All")
                    personProfiles = personProfiles.Where(m => m.Gender == gender).ToList();

                List<PersonProfile> personProfilesFiltered = new List<PersonProfile>();
                bool haveFilteredInterests = false;
                if (session_interests != null)
                {
                    foreach (var personProfile in personProfiles)
                    {
                        foreach (var interest in session_interests)
                        {
                            if (personProfile.Interests.Any(i => i.Id == interest.Id)) { personProfilesFiltered.Add(personProfile); } 
                        }
                    }
                    haveFilteredInterests = true;
                }
                if (!(personProfilesFiltered.Count > 0) && !haveFilteredInterests) personProfilesFiltered = personProfiles;

                    return View("MeetingNewPeople/MeetPeopleIndexCard", personProfilesFiltered.Distinct());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IActionResult ViewProfile(int id)
        {
            if (id < 1) return View();
            return View("MeetingNewPeople/ViewProfile", PersonProfileManager.LoadById(id));
        }

        public IActionResult ViewMatchProfile(int id)
        {
            if (id < 1) return View();
            return View("Matches/ViewMatchProfile", PersonProfileManager.LoadById(id));
        }

        [HttpPost]
        public IActionResult Filter(List<int> selectedInterestIds, string selectedGender = "All")
        {
            HttpContext?.Session.SetString("filter_gender", selectedGender);

            List<Interest> interests = InterestManager.Load().Where(i => selectedInterestIds.Contains(i.Id)).ToList();

            HttpContext?.Session.SetObject("filter_interests", interests);


            return RedirectToAction("MeetNewPeopleIndex", new { gender = selectedGender });
        }

        [HttpPost]
        public IActionResult FindNearbyMatches(double Latitude, double Longitude, int radius = 10, string LocationSource = "custom", bool SaveAsHome = false)
        {
            try
            {
                // Get the current user
                User user = GetUserFromSession();
                int personId = PersonProfileManager.Load().First(p => p.UserId == user.Id).Id;

                // Save home location if requested
                if (SaveAsHome)
                {
                    HttpContext.Session.SetString("HomeLatitude", Latitude.ToString());
                    HttpContext.Session.SetString("HomeLongitude", Longitude.ToString());
                    HttpContext.Session.SetString("HasHomeLocation", "true");
                }

                // Check if user has home location
                bool hasHomeLocation = HttpContext.Session.GetString("HasHomeLocation") == "true";

                // Set ViewBag properties for the map
                ViewBag.LocationSet = true;
                ViewBag.UserLatitude = Latitude;
                ViewBag.UserLongitude = Longitude;
                ViewBag.Radius = radius;
                ViewBag.UseHomeLocation = LocationSource == "home";
                ViewBag.HasHomeLocation = hasHomeLocation;

                if (hasHomeLocation)
                {
                    ViewBag.HomeLatitude = double.Parse(HttpContext.Session.GetString("HomeLatitude") ?? "0");
                    ViewBag.HomeLongitude = double.Parse(HttpContext.Session.GetString("HomeLongitude") ?? "0");
                }

                // Get all profiles
                List<PersonProfile> personProfiles = PersonProfileManager.Load();

                // Grab all of the user's rejections
                List<Rejection> rejections = RejectionManager.Load(user.Id);

                // Filter out the rejected profiles and current user
                personProfiles = personProfiles.Where(p =>
                    p.Id != personId &&
                    !rejections.Any(r => r.RejectedProfileId == p.Id)).ToList();

                // Get existing matches to exclude them
                var matches = MatchManager.Load(personId);
                var matchedPersonIds = matches
                    .SelectMany(m => new[] { m.Person1, m.Person2 })
                    .Where(p => p.Id != personId)
                    .Select(p => p.Id)
                    .Distinct()
                    .ToHashSet();

                // Filter out already matched profiles
                personProfiles = personProfiles.Where(p => !matchedPersonIds.Contains(p.Id)).ToList();

                // Create a list for nearby matches
                var nearbyMatches = new List<object>();

                // For demo purposes, select 5 profiles to show as nearby
                // In a real implementation, you would use actual coordinates
                Random rnd = new Random();
                var selectedProfiles = personProfiles.OrderBy(x => rnd.Next()).Take(5).ToList();

                foreach (var profile in selectedProfiles)
                {
                    // Generate a random distance within the radius
                    double distance = rnd.NextDouble() * radius;

                    // Calculate random coordinates within radius
                    double angle = rnd.NextDouble() * 2 * Math.PI;
                    double lat_offset = distance * Math.Cos(angle) / 69.0; // Miles to degrees latitude
                    double lon_offset = distance * Math.Sin(angle) / (69.0 * Math.Cos(Latitude * Math.PI / 180)); // Miles to degrees longitude

                    double tempLat = Latitude + lat_offset;
                    double tempLon = Longitude + lon_offset;

                    // Format the distance string
                    string distanceDisplay = FormatDistance(distance);

                    // Add to nearby matches
                    nearbyMatches.Add(new
                    {
                        Profile = profile,
                        Distance = distance,
                        DisplayDistance = distanceDisplay,
                        TempLatitude = tempLat,
                        TempLongitude = tempLon
                    });
                }

                // Sort matches by distance
                nearbyMatches = nearbyMatches.OrderBy(m => ((dynamic)m).Distance).ToList();

                // Add to ViewBag for the view
                ViewBag.NearbyMatches = nearbyMatches;

                // Return the same view with all profiles
                return View("MeetingNewPeople/MeetPeopleIndexCard", personProfiles);
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error in FindNearbyMatches: {ex.Message}");

                // Redirect back to the meet people page
                return RedirectToAction("MeetNewPeopleIndex");
            }
        }

        // Helper method for session
        private User GetUserFromSession()
        {
            string userJson = HttpContext.Session.GetString("user");
            return JsonConvert.DeserializeObject<User>(userJson);
        }

        // Helper method to calculate distance between two points using Haversine formula
        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            // Earth radius in miles
            const double R = 3958.8;

            // Convert to radians
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            // Haversine formula
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double distance = R * c;

            return distance;
        }

        // Convert degrees to radians
        private double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }

        // Format distance for display
        private string FormatDistance(double distance)
        {
            if (distance < 1)
            {
                // Less than a mile
                return "Less than a mile away";
            }
            else if (distance < 10)
            {
                // Display with one decimal point for short distances
                return $"{distance:0.0} miles away";
            }
            else
            {
                // Round to whole miles for longer distances
                return $"{Math.Round(distance)} miles away";
            }
        }
    }
}