using TMM.DatingApp.BL;
using TMM.DatingApp.UI.Extension;
using TMM.DatingApp.BL.Models;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace TMM.DatingApp.UI.Controllers
{
    //Editing and Deleting capabilities not yet added. 
    public class UserController : Controller
    {
        /* Regarding View for the User Create View:
         * Idea: Person clicking on create profile goes to UserController-Create here first.
         * Then only after User is successfully created, they are taken to the PersonProfileController-Create.
         * 
         * Other Notes:
         * Set a button to create a profile for now. **Create is not required in Sprint 1
         * 
         * 
        */

        public IActionResult Create()  
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create([FromBody] User user)
        {
            try
            {
                int results = UserManager.Insert(user);
                User? newUser = null;

                if (results == 1)
                {
                    newUser = UserManager.Load().LastOrDefault()!;
                }

                if (newUser != null)
                {
                    return Json(new { success = true, redirectUrl = Url.Action("Create", "PersonProfile") });
                }
                else
                {
                    return Json(new { success = false, message = "Error occurred creating user" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult Login(string returnUrl)
        {
            TempData["returnUrl"] = returnUrl;
            ViewBag.Title = "Login";
            return View();
        }
        [HttpPost]
        public IActionResult Login(User user)
        {
            try
            {
                bool result = UserManager.Login(user);
                SetUser(user);

                if (TempData["returnUrl"] != null)
                    return Redirect(TempData["returnUrl"]?.ToString());

                return RedirectToAction(nameof(Index), "Home");  
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Login";
                ViewBag.Error = ex.Message;
                return View(user);
            }

        }
        //**Don't need to worry about in Sprint 1!
        //public IActionResult Seed() //Seed is for if pulling up List<User>
        //{
        //    UserManager.Seed();
        //    return View();
        //}


        public IActionResult Logout()
        {
            ViewBag.Title = "Logout";
            SetUser(null);
            return RedirectToAction(nameof(Index), "Home");
        }

        private void SetUser(User user)
        {
            /* TODO: If displaying a "Welcome _____" message in the navbar, 
                 * decide whether to display UserName or the Person's name.
                 * We can keep the UserName to have in session, but also have a similar method in PersonProfile.
                 * We probably should "Welcome" user with their name instead of their UserName.
                 */

            if (user != null)
            {
                HttpContext.Session.SetObject("user", user);
                HttpContext.Session.SetObject("username", "Welcome, " + user.UserName);
                //HttpContext.Session.SetObject("username", user.UserName);
            }
            else
            {
                HttpContext.Session.Remove("user");
                HttpContext.Session.Remove("username");
            }
        }
    }
}
