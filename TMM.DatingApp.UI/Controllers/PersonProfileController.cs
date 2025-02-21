using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Principal;
using TMM.DatingApp.BL;
using TMM.DatingApp.BL.Models;

namespace TMM.DatingApp.UI.Controllers
{
    public class PersonProfileController : Controller
    {
        // GET: PersonProfileController
        //public ActionResult Index()
        //{
        //    return View();
        //}

        //// GET: PersonProfileController/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        // GET: PersonProfileController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PersonProfileController/Create
        [HttpPost]
        public IActionResult Create(PersonProfile profile)
        {
            try
            {
                profile.UserId = UserManager.Load().Last().Id;
                int results = PersonProfileManager.Insert(profile);

                if (results != 0)
                {
                    //TODO:Eventual Redirect to matches 
                    return RedirectToAction(nameof(Index), "Home");
                }
                else
                {
                    //TODO: return error to user
                    throw new Exception("Failed to create User");
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: PersonProfileController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PersonProfileController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PersonProfileController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PersonProfileController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
